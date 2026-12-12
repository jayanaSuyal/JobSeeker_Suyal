using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;
using JobSeeker_Suyal.Models.ViewModels;
using JobSeeker_Suyal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JobSeeker_Suyal.Controllers;

public class JobsController : BaseController
{
    private const int PageSize = 10;

    private readonly IJobService _jobService;
    private readonly IApplicationService _applicationService;
    private readonly IJobPostingPaymentService _paymentService;

    public JobsController(
        UserManager<User> userManager,
        IJobService jobService,
        IApplicationService applicationService,
        IJobPostingPaymentService paymentService)
        : base(userManager)
    {
        _jobService = jobService;
        _applicationService = applicationService;
        _paymentService = paymentService;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(
        string? q,
        int? categoryId,
        string? location,
        JobType? jobType,
        string? companyId,
        int page = 1)
    {
        var query = new JobQuery
        {
            Search = q,
            CategoryId = categoryId,
            Location = location,
            JobType = jobType,
            CompanyId = companyId,
            OnlyOpen = true
        };

        var model = new JobSearchViewModel
        {
            Query = query,
            Jobs = await _jobService.SearchAsync(query, page, PageSize),
            Categories = await _jobService.GetCategoriesAsync(),
            Locations = await _jobService.GetLocationsAsync()
        };

        return View(model);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var job = await _jobService.GetDetailsAsync(id);
        if (job is null)
        {
            return NotFound();
        }

        var currentUser = await GetCurrentUserAsync();
        var isOwner = currentUser is Company company && company.CanManage(job);
        var isAdmin = currentUser is Admin;

        // Closed and expired vacancies stay visible only to their owner and administrators.
        if (!job.IsOpen && !isOwner && !isAdmin)
        {
            return NotFound();
        }

        var model = new JobDetailsViewModel
        {
            Job = job,
            IsOwner = isOwner,
            ApplicationCount = await _applicationService.CountByJobAsync(job.Id),
            SimilarJobs = await _jobService.GetSimilarAsync(job, 3)
        };

        if (currentUser is JobSeeker seeker)
        {
            var application = await _applicationService.GetByJobAndSeekerAsync(job.Id, seeker.Id);
            model.HasApplied = application is not null;
            model.ExistingApplicationStatus = application?.Status;
        }

        var companyJobs = await _jobService.GetCompanyJobsAsync(job.CompanyId);
        model.CompanyOpenJobs = companyJobs.Count(j => j.IsOpen);

        return View(model);
    }

    [Authorize(Roles = RoleNames.Company)]
    public async Task<IActionResult> MyJobs()
    {
        var company = await GetCurrentCompanyAsync();
        if (company is null)
        {
            return Forbid();
        }

        var jobs = await _jobService.GetCompanyJobsAsync(company.Id);
        return View(jobs.Select(JobSummaryViewModel.FromEntity).ToList());
    }

    [Authorize(Roles = RoleNames.Company)]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var company = await GetCurrentCompanyAsync();
        if (company is null)
        {
            return Forbid();
        }

        return View(await BuildFormPageAsync(new JobFormViewModel(), isEdit: false, company: company));
    }

    [Authorize(Roles = RoleNames.Company)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(JobFormViewModel model)
    {
        var company = await GetCurrentCompanyAsync();
        if (company is null)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildFormPageAsync(model, isEdit: false, company: company));
        }

        if (await _jobService.RequiresPaymentAsync(company))
        {
            var returnUrl = Url.Action(nameof(PaymentCallback), "Jobs", values: null, protocol: Request.Scheme)!;
            var payment = await _paymentService.StartPaymentAsync(model, company, returnUrl);
            if (!payment.Success || string.IsNullOrWhiteSpace(payment.RedirectUrl))
            {
                ModelState.AddModelError(string.Empty, payment.ErrorMessage ?? "Could not start payment.");
                return View(await BuildFormPageAsync(model, isEdit: false, company: company));
            }

            return Redirect(payment.RedirectUrl);
        }

        try
        {
            var job = await _jobService.CreateAsync(model, company);
            TempData["Success"] = "Your vacancy has been published.";
            return RedirectToAction(nameof(Details), new { id = job.Id });
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(nameof(model.CategoryId), exception.Message);
            return View(await BuildFormPageAsync(model, isEdit: false, company: company));
        }
    }

    [Authorize(Roles = RoleNames.Company)]
    [HttpGet]
    public async Task<IActionResult> PaymentCallback(string? pidx, string? status, string? purchase_order_id)
    {
        var company = await GetCurrentCompanyAsync();
        if (company is null)
        {
            return Forbid();
        }

        if (string.IsNullOrWhiteSpace(pidx))
        {
            TempData["Error"] = "Missing payment reference. If you were charged, contact support with your Khalti details.";
            return RedirectToAction(nameof(MyJobs));
        }

        // If the user canceled at Khalti, don't call lookup as a "success" attempt; still verify for safety.
        if (string.Equals(status, "User canceled", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "Payment was canceled. The vacancy was not published.";
            return RedirectToAction(nameof(Create));
        }

        var result = await _paymentService.ConfirmPaymentAsync(pidx, company);
        if (!result.Success || !result.JobId.HasValue)
        {
            TempData["Error"] = result.Message;
            return RedirectToAction(nameof(Create));
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = result.JobId.Value });
    }

    [Authorize(Roles = RoleNames.Company)]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var job = await _jobService.GetDetailsAsync(id);
        if (job is null)
        {
            return NotFound();
        }

        var company = await GetCurrentCompanyAsync();
        if (company is null || !company.CanManage(job))
        {
            return Forbid();
        }

        return View(await BuildFormPageAsync(ToForm(job), isEdit: true, jobId: job.Id, company: company));
    }

    [Authorize(Roles = RoleNames.Company)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, JobFormViewModel model)
    {
        var job = await _jobService.GetDetailsAsync(id);
        if (job is null)
        {
            return NotFound();
        }

        var company = await GetCurrentCompanyAsync();
        if (company is null || !company.CanManage(job))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildFormPageAsync(model, isEdit: true, jobId: id, company: company));
        }

        try
        {
            var updated = await _jobService.UpdateAsync(id, model, company);
            if (!updated)
            {
                return Forbid();
            }

            TempData["Success"] = "The vacancy has been updated.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(nameof(model.CategoryId), exception.Message);
            return View(await BuildFormPageAsync(model, isEdit: true, jobId: id, company: company));
        }
    }

    [Authorize(Roles = RoleNames.Company)]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var job = await _jobService.GetDetailsAsync(id);
        if (job is null)
        {
            return NotFound();
        }

        var company = await GetCurrentCompanyAsync();
        if (company is null || !company.CanManage(job))
        {
            return Forbid();
        }

        return View(job);
    }

    [Authorize(Roles = RoleNames.Company)]
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var company = await GetCurrentCompanyAsync();
        if (company is null)
        {
            return Forbid();
        }

        var deleted = await _jobService.DeleteAsync(id, company);
        if (!deleted)
        {
            return Forbid();
        }

        TempData["Success"] = "The vacancy and its applications have been deleted.";
        return RedirectToAction(nameof(MyJobs));
    }

    private async Task<JobFormPageViewModel> BuildFormPageAsync(
        JobFormViewModel form,
        bool isEdit,
        int jobId = 0,
        Company? company = null)
    {
        var postedCount = company is null ? 0 : await _jobService.CountByCompanyAsync(company.Id);
        var requiresPayment = !isEdit && company is not null && await _jobService.RequiresPaymentAsync(company);

        return new JobFormPageViewModel
        {
            Form = form,
            Categories = await _jobService.GetCategoriesAsync(),
            IsEdit = isEdit,
            JobId = jobId,
            RequiresPayment = requiresPayment,
            FreePostsRemaining = Math.Max(0, _paymentService.FreeJobPosts - postedCount),
            PostedCount = postedCount,
            PaymentAmountPaisa = _paymentService.PostingFeePaisa,
            FreeJobPosts = _paymentService.FreeJobPosts
        };
    }

    private static JobFormViewModel ToForm(Job job)
    {
        return new JobFormViewModel
        {
            Title = job.Title,
            Description = job.Description,
            Requirements = job.Requirements,
            Location = job.Location,
            JobType = job.JobType,
            SalaryMin = job.SalaryMin,
            SalaryMax = job.SalaryMax,
            CategoryId = job.CategoryId,
            Deadline = job.Deadline,
            IsActive = job.IsActive
        };
    }
}
