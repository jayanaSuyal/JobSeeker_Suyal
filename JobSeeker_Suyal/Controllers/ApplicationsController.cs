using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;
using JobSeeker_Suyal.Models.ViewModels;
using JobSeeker_Suyal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JobSeeker_Suyal.Controllers;

[Authorize]
public class ApplicationsController : BaseController
{
    private readonly IApplicationService _applicationService;
    private readonly IJobService _jobService;
    private readonly IFileStorage _fileStorage;

    public ApplicationsController(
        UserManager<User> userManager,
        IApplicationService applicationService,
        IJobService jobService,
        IFileStorage fileStorage)
        : base(userManager)
    {
        _applicationService = applicationService;
        _jobService = jobService;
        _fileStorage = fileStorage;
    }

    [Authorize(Roles = RoleNames.JobSeeker)]
    [HttpGet]
    public async Task<IActionResult> Apply(int id)
    {
        var seeker = await GetCurrentJobSeekerAsync();
        if (seeker is null)
        {
            return Forbid();
        }

        var job = await _jobService.GetDetailsAsync(id);
        if (job is null)
        {
            return NotFound();
        }

        if (!job.IsOpen)
        {
            TempData["Error"] = "This vacancy is closed and is no longer accepting applications.";
            return RedirectToAction("Index", "Jobs");
        }

        var existing = await _applicationService.GetByJobAndSeekerAsync(id, seeker.Id);
        if (existing is not null)
        {
            TempData["Info"] = "You have already applied for this vacancy.";
            return RedirectToAction("Details", "Jobs", new { id });
        }

        return View(new ApplyPageViewModel
        {
            Job = job,
            Form = new ApplyJobViewModel { JobId = job.Id }
        });
    }

    [Authorize(Roles = RoleNames.JobSeeker)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(ApplyJobViewModel model)
    {
        var seeker = await GetCurrentJobSeekerAsync();
        if (seeker is null)
        {
            return Forbid();
        }

        var job = await _jobService.GetDetailsAsync(model.JobId);
        if (job is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(new ApplyPageViewModel { Job = job, Form = model });
        }

        var result = await _applicationService.ApplyAsync(job.Id, seeker, model.CoverNote, model.Cv);
        if (!result.Success)
        {
            var error = result.Error ?? "The application could not be saved.";
            var cvRelated = error.Contains("PDF", StringComparison.OrdinalIgnoreCase) ||
                            error.Contains("2 MB", StringComparison.OrdinalIgnoreCase) ||
                            error.Contains("file", StringComparison.OrdinalIgnoreCase);

            ModelState.AddModelError(cvRelated ? nameof(model.Cv) : string.Empty, error);
            return View(new ApplyPageViewModel { Job = job, Form = model });
        }

        TempData["Success"] = "Your application has been submitted. You can track its status here.";
        return RedirectToAction(nameof(MyApplications));
    }

    [Authorize(Roles = RoleNames.JobSeeker)]
    public async Task<IActionResult> MyApplications()
    {
        var seeker = await GetCurrentJobSeekerAsync();
        if (seeker is null)
        {
            return Forbid();
        }

        var applications = (await _applicationService.GetSeekerApplicationsAsync(seeker.Id))
            .Select(ApplicationSummaryViewModel.FromEntity)
            .ToList();

        return View(new MyApplicationsViewModel
        {
            Applications = applications,
            Total = applications.Count,
            Pending = applications.Count(a => a.Status == ApplicationStatus.Pending),
            Shortlisted = applications.Count(a => a.Status == ApplicationStatus.Shortlisted),
            Accepted = applications.Count(a => a.Status == ApplicationStatus.Accepted),
            Rejected = applications.Count(a => a.Status == ApplicationStatus.Rejected),
            Withdrawn = applications.Count(a => a.Status == ApplicationStatus.Withdrawn)
        });
    }

    [Authorize(Roles = RoleNames.JobSeeker)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Withdraw(int id)
    {
        var seeker = await GetCurrentJobSeekerAsync();
        if (seeker is null)
        {
            return Forbid();
        }

        var withdrawn = await _applicationService.WithdrawAsync(id, seeker);
        TempData[withdrawn ? "Success" : "Error"] = withdrawn
            ? "Your application has been withdrawn."
            : "This application can no longer be withdrawn.";

        return RedirectToAction(nameof(MyApplications));
    }

    [Authorize(Roles = RoleNames.Company)]
    public async Task<IActionResult> ForJob(int id)
    {
        var company = await GetCurrentCompanyAsync();
        if (company is null)
        {
            return Forbid();
        }

        var applications = await _applicationService.GetJobApplicationsAsync(id, company);
        if (applications is null)
        {
            return Forbid();
        }

        var job = await _jobService.GetDetailsAsync(id);
        if (job is null)
        {
            return NotFound();
        }

        return View(new JobApplicantsViewModel
        {
            Job = job,
            Applications = applications.Select(ApplicationSummaryViewModel.FromEntity).ToList(),
            AllowedStatuses = new[]
            {
                ApplicationStatus.Pending,
                ApplicationStatus.UnderReview,
                ApplicationStatus.Shortlisted,
                ApplicationStatus.Accepted,
                ApplicationStatus.Rejected
            }
        });
    }

    [Authorize(Roles = RoleNames.Company)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, ApplicationStatus status)
    {
        var company = await GetCurrentCompanyAsync();
        if (company is null)
        {
            return Forbid();
        }

        var application = await _applicationService.GetByIdAsync(id);
        if (application is null)
        {
            return NotFound();
        }

        var updated = await _applicationService.UpdateStatusAsync(id, company, status);
        TempData[updated ? "Success" : "Error"] = updated
            ? "Application status updated."
            : "The status could not be updated.";

        return RedirectToAction(nameof(ForJob), new { id = application.JobId });
    }

    /// <summary>
    /// CVs live outside wwwroot, so every download passes through this permission check.
    /// </summary>
    [Authorize]
    public async Task<IActionResult> DownloadCv(int id)
    {
        var application = await _applicationService.GetByIdAsync(id);
        if (application is null)
        {
            return NotFound();
        }

        var currentUser = await GetCurrentUserAsync();
        var allowed = currentUser switch
        {
            Admin => true,
            Company company => company.CanManage(application.Job),
            JobSeeker seeker => application.JobSeekerId == seeker.Id,
            _ => false
        };

        if (!allowed)
        {
            return Forbid();
        }

        if (!application.HasCv || !_fileStorage.Exists(application.CvFilePath))
        {
            return NotFound();
        }

        var physicalPath = _fileStorage.GetPhysicalPath(application.CvFilePath!);
        return PhysicalFile(
            physicalPath,
            "application/pdf",
            application.CvOriginalName ?? "cv.pdf",
            enableRangeProcessing: true);
    }
}
