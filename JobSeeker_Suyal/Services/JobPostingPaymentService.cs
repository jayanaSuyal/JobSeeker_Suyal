using System.Text.Json;
using JobSeeker_Suyal.Data.Repositories;
using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.ViewModels;
using JobSeeker_Suyal.Services.Payments;
using Microsoft.Extensions.Options;

namespace JobSeeker_Suyal.Services;

public record JobPostingPaymentStartResult(bool Success, string? RedirectUrl, string? ErrorMessage);

public interface IJobPostingPaymentService
{
    int FreeJobPosts { get; }
    int PostingFeePaisa { get; }
    Task<JobPostingPaymentStartResult> StartPaymentAsync(JobFormViewModel form, Company company, string returnUrl, CancellationToken cancellationToken = default);
    Task<PaymentConfirmResult> ConfirmPaymentAsync(string pidx, Company company, CancellationToken cancellationToken = default);
}

public class JobPostingPaymentService : IJobPostingPaymentService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IJobPostingPaymentRepository _paymentRepository;
    private readonly IJobRepository _jobRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IKhaltiPaymentService _khalti;
    private readonly KhaltiOptions _options;
    private readonly ILogger<JobPostingPaymentService> _logger;

    public JobPostingPaymentService(
        IJobPostingPaymentRepository paymentRepository,
        IJobRepository jobRepository,
        ICategoryRepository categoryRepository,
        IKhaltiPaymentService khalti,
        IOptions<KhaltiOptions> options,
        ILogger<JobPostingPaymentService> logger)
    {
        _paymentRepository = paymentRepository;
        _jobRepository = jobRepository;
        _categoryRepository = categoryRepository;
        _khalti = khalti;
        _options = options.Value;
        _logger = logger;
    }

    public int FreeJobPosts => _options.FreeJobPosts;
    public int PostingFeePaisa => _options.PostingFeePaisa;

    public async Task<JobPostingPaymentStartResult> StartPaymentAsync(
        JobFormViewModel form,
        Company company,
        string returnUrl,
        CancellationToken cancellationToken = default)
    {
        if (!await _categoryRepository.ExistsAsync(form.CategoryId))
        {
            return new JobPostingPaymentStartResult(false, null, "Choose a valid category.");
        }

        var purchaseOrderId = $"JOBPOST-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..40];
        var purchaseOrderName = $"Job posting: {TrimTitle(form.Title)}";

        KhaltiInitiateResponse initiate;
        try
        {
            initiate = await _khalti.InitiateAsync(new KhaltiInitiateRequest
            {
                ReturnUrl = returnUrl,
                WebsiteUrl = _options.WebsiteUrl,
                Amount = _options.PostingFeePaisa,
                PurchaseOrderId = purchaseOrderId,
                PurchaseOrderName = purchaseOrderName
            }, cancellationToken);
        }
        catch (Exception ex) when (ex is InvalidOperationException or HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "Could not initiate Khalti payment for company {CompanyId}", company.Id);
            return new JobPostingPaymentStartResult(false, null, "Could not start the Khalti payment. Check the Khalti configuration and try again.");
        }

        var payment = new JobPostingPayment
        {
            CompanyId = company.Id,
            Pidx = initiate.Pidx,
            PurchaseOrderId = purchaseOrderId,
            PurchaseOrderName = purchaseOrderName,
            AmountPaisa = _options.PostingFeePaisa,
            Status = JobPostingPaymentStatus.Pending,
            PendingJobJson = JsonSerializer.Serialize(form, JsonOptions),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _paymentRepository.AddAsync(payment);
        return new JobPostingPaymentStartResult(true, initiate.PaymentUrl, null);
    }

    public async Task<PaymentConfirmResult> ConfirmPaymentAsync(string pidx, Company company, CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByPidxAsync(pidx);
        if (payment is null)
        {
            return PaymentConfirmResult.Failed("Payment record was not found.");
        }

        if (!string.Equals(payment.CompanyId, company.Id, StringComparison.Ordinal))
        {
            return PaymentConfirmResult.Failed("This payment does not belong to your account.");
        }

        if (payment.Status == JobPostingPaymentStatus.Completed && payment.CreatedJobId.HasValue)
        {
            return PaymentConfirmResult.Ok("Payment already verified. Your vacancy is live.", payment.CreatedJobId.Value);
        }

        KhaltiLookupResponse lookup;
        try
        {
            lookup = await _khalti.LookupAsync(pidx, cancellationToken);
        }
        catch (Exception ex) when (ex is InvalidOperationException or HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "Could not verify Khalti payment {Pidx}", pidx);
            return PaymentConfirmResult.Failed("Could not verify the payment with Khalti. Please try again from your dashboard.");
        }

        payment.TransactionId = lookup.TransactionId;
        payment.UpdatedAt = DateTime.UtcNow;

        if (!string.Equals(lookup.Status, "Completed", StringComparison.OrdinalIgnoreCase))
        {
            payment.Status = MapStatus(lookup.Status);
            await _paymentRepository.UpdateAsync(payment);
            return PaymentConfirmResult.Failed($"Payment was not completed (status: {lookup.Status}). The vacancy was not published.");
        }

        if (lookup.TotalAmount != payment.AmountPaisa)
        {
            payment.Status = JobPostingPaymentStatus.Failed;
            await _paymentRepository.UpdateAsync(payment);
            return PaymentConfirmResult.Failed("Paid amount did not match the posting fee. The vacancy was not published.");
        }

        // Idempotent: if already completed, don't create a second job.
        if (payment.CreatedJobId.HasValue)
        {
            payment.Status = JobPostingPaymentStatus.Completed;
            payment.PaidAt ??= DateTime.UtcNow;
            await _paymentRepository.UpdateAsync(payment);
            return PaymentConfirmResult.Ok("Payment verified. Your vacancy is live.", payment.CreatedJobId.Value);
        }

        var form = JsonSerializer.Deserialize<JobFormViewModel>(payment.PendingJobJson, JsonOptions);
        if (form is null)
        {
            payment.Status = JobPostingPaymentStatus.Failed;
            await _paymentRepository.UpdateAsync(payment);
            return PaymentConfirmResult.Failed("The saved vacancy details could not be read. Please post the vacancy again.");
        }

        if (!await _categoryRepository.ExistsAsync(form.CategoryId))
        {
            payment.Status = JobPostingPaymentStatus.Failed;
            await _paymentRepository.UpdateAsync(payment);
            return PaymentConfirmResult.Failed("The selected category no longer exists. Please post the vacancy again.");
        }

        var job = new Job
        {
            Title = form.Title.Trim(),
            Description = form.Description.Trim(),
            Requirements = string.IsNullOrWhiteSpace(form.Requirements) ? null : form.Requirements.Trim(),
            Location = form.Location.Trim(),
            JobType = form.JobType,
            SalaryMin = form.SalaryMin,
            SalaryMax = form.SalaryMax,
            CategoryId = form.CategoryId,
            CompanyId = company.Id,
            Deadline = form.Deadline.Date,
            IsActive = form.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _jobRepository.AddAsync(job);

        payment.Status = JobPostingPaymentStatus.Completed;
        payment.PaidAt = DateTime.UtcNow;
        payment.CreatedJobId = job.Id;
        await _paymentRepository.UpdateAsync(payment);

        return PaymentConfirmResult.Ok("Payment verified. Your vacancy is now live.", job.Id);
    }

    private static JobPostingPaymentStatus MapStatus(string status) => status?.Trim().ToLowerInvariant() switch
    {
        "completed" => JobPostingPaymentStatus.Completed,
        "pending" => JobPostingPaymentStatus.Pending,
        "initiated" => JobPostingPaymentStatus.Pending,
        "expired" => JobPostingPaymentStatus.Expired,
        "user canceled" => JobPostingPaymentStatus.Canceled,
        _ => JobPostingPaymentStatus.Failed
    };

    private static string TrimTitle(string? title)
    {
        var value = string.IsNullOrWhiteSpace(title) ? "Vacancy" : title.Trim();
        return value.Length <= 60 ? value : value[..60];
    }
}
