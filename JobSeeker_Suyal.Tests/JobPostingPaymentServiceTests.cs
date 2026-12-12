using JobSeeker_Suyal.Data.Repositories;
using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;
using JobSeeker_Suyal.Models.ViewModels;
using JobSeeker_Suyal.Services;
using JobSeeker_Suyal.Services.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace JobSeeker_Suyal.Tests;

/// <summary>Tests the "payment required after 3rd post" rule and Khalti verification flow.</summary>
public class JobPostingPaymentServiceTests
{
    [Fact]
    public async Task RequiresPaymentAsync_IsFalse_WhenCompanyHasFewerThanThreePosts()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var company = TestData.CreateCompany("company-a");
        context.AddRange(category, company);
        context.AddRange(TestData.CreateJob(1, company.Id, title: "Role 1"), TestData.CreateJob(2, company.Id, title: "Role 2"));
        await context.SaveChangesAsync();

        var service = TestData.CreateJobService(context);

        Assert.False(await service.RequiresPaymentAsync(company)); // 2 posts => 3rd is still free
        Assert.Equal(2, await service.CountByCompanyAsync(company.Id));
    }

    [Fact]
    public async Task RequiresPaymentAsync_IsTrue_FromFourthPost_Onward()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var company = TestData.CreateCompany("company-a");
        context.AddRange(category, company);
        context.AddRange(
            TestData.CreateJob(1, company.Id, title: "Role 1"),
            TestData.CreateJob(2, company.Id, title: "Role 2"),
            TestData.CreateJob(3, company.Id, title: "Role 3"));
        await context.SaveChangesAsync();

        var service = TestData.CreateJobService(context);

        Assert.True(await service.RequiresPaymentAsync(company)); // 3 posts used => 4th requires payment
        Assert.Equal(3, await service.CountByCompanyAsync(company.Id));
    }

    [Fact]
    public async Task ConfirmPaymentAsync_CreatesJobOnlyAfterCompletedVerification()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var company = TestData.CreateCompany("company-a");
        context.AddRange(category, company);
        await context.SaveChangesAsync();

        var paymentRepo = new JobPostingPaymentRepository(context);
        var jobRepo = new JobSeeker_Suyal.Data.Repositories.JobRepository(context);
        var categoryRepo = new JobSeeker_Suyal.Data.Repositories.CategoryRepository(context);
        var khalti = new FakeKhaltiPaymentService(new KhaltiLookupResponse
        {
            Pidx = "pidx_test_123",
            Status = "Completed",
            TotalAmount = 1,
            TransactionId = "TXN123"
        });

        var service = new JobPostingPaymentService(
            paymentRepo, jobRepo, categoryRepo, khalti,
            Options.Create(new KhaltiOptions { FreeJobPosts = 3, PostingFeePaisa = 1, WebsiteUrl = "http://localhost:5208/" }),
            NullLogger<JobPostingPaymentService>.Instance);

        var form = new JobFormViewModel
        {
            Title = "Paid Role",
            CategoryId = category.Id,
            JobType = JobType.FullTime,
            Location = "Kathmandu",
            Deadline = DateTime.Today.AddDays(10),
            Description = "This is a paid posting created only after Khalti verification succeeds.",
            IsActive = true
        };

        context.JobPostingPayments.Add(new JobPostingPayment
        {
            CompanyId = company.Id,
            Pidx = "pidx_test_123",
            PurchaseOrderId = "ORDER-1",
            PurchaseOrderName = "Job posting: Paid Role",
            AmountPaisa = 1,
            Status = JobPostingPaymentStatus.Pending,
            PendingJobJson = System.Text.Json.JsonSerializer.Serialize(form),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var result = await service.ConfirmPaymentAsync("pidx_test_123", company);

        Assert.True(result.Success);
        Assert.NotNull(result.JobId);
        Assert.Equal(1, context.Jobs.Count());
        var job = await context.Jobs.SingleAsync();
        Assert.Equal("Paid Role", job.Title);
        Assert.Equal(company.Id, job.CompanyId);

        var payment = await context.JobPostingPayments.SingleAsync();
        Assert.Equal(JobPostingPaymentStatus.Completed, payment.Status);
        Assert.Equal(job.Id, payment.CreatedJobId);
        Assert.Equal("TXN123", payment.TransactionId);
    }

    [Fact]
    public async Task ConfirmPaymentAsync_DoesNotCreateJob_WhenPaymentNotCompleted()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var company = TestData.CreateCompany("company-a");
        context.AddRange(category, company);
        await context.SaveChangesAsync();

        var service = new JobPostingPaymentService(
            new JobPostingPaymentRepository(context),
            new JobSeeker_Suyal.Data.Repositories.JobRepository(context),
            new JobSeeker_Suyal.Data.Repositories.CategoryRepository(context),
            new FakeKhaltiPaymentService(new KhaltiLookupResponse { Pidx = "pidx_pending", Status = "Pending", TotalAmount = 1 }),
            Options.Create(new KhaltiOptions { FreeJobPosts = 3, PostingFeePaisa = 1 }),
            NullLogger<JobPostingPaymentService>.Instance);

        var form = new JobFormViewModel
        {
            Title = "Unpaid Role",
            CategoryId = category.Id,
            JobType = JobType.FullTime,
            Location = "Kathmandu",
            Deadline = DateTime.Today.AddDays(10),
            Description = "This should not be created because payment is pending.",
            IsActive = true
        };

        context.JobPostingPayments.Add(new JobPostingPayment
        {
            CompanyId = company.Id,
            Pidx = "pidx_pending",
            PurchaseOrderId = "ORDER-2",
            PurchaseOrderName = "Job posting: Unpaid Role",
            AmountPaisa = 1,
            Status = JobPostingPaymentStatus.Pending,
            PendingJobJson = System.Text.Json.JsonSerializer.Serialize(form),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var result = await service.ConfirmPaymentAsync("pidx_pending", company);

        Assert.False(result.Success);
        Assert.Equal(0, context.Jobs.Count());
        Assert.Equal(JobPostingPaymentStatus.Pending, (await context.JobPostingPayments.SingleAsync()).Status);
    }

    [Fact]
    public async Task ConfirmPaymentAsync_IsIdempotent_WhenAlreadyCompleted()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var company = TestData.CreateCompany("company-a");
        context.AddRange(category, company);
        var job = TestData.CreateJob(1, company.Id, title: "Existing Paid Job");
        context.Add(job);
        await context.SaveChangesAsync();

        context.JobPostingPayments.Add(new JobPostingPayment
        {
            CompanyId = company.Id,
            Pidx = "pidx_done",
            PurchaseOrderId = "ORDER-3",
            PurchaseOrderName = "Job posting: Existing",
            AmountPaisa = 1,
            Status = JobPostingPaymentStatus.Completed,
            CreatedJobId = job.Id,
            PendingJobJson = "{}",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var service = new JobPostingPaymentService(
            new JobPostingPaymentRepository(context),
            new JobSeeker_Suyal.Data.Repositories.JobRepository(context),
            new JobSeeker_Suyal.Data.Repositories.CategoryRepository(context),
            new FakeKhaltiPaymentService(new KhaltiLookupResponse { Pidx = "pidx_done", Status = "Completed", TotalAmount = 1 }),
            Options.Create(new KhaltiOptions { FreeJobPosts = 3, PostingFeePaisa = 1 }),
            NullLogger<JobPostingPaymentService>.Instance);

        var result = await service.ConfirmPaymentAsync("pidx_done", company);

        Assert.True(result.Success);
        Assert.Equal(job.Id, result.JobId);
        Assert.Equal(1, context.Jobs.Count()); // no duplicate
    }

    [Fact]
    public async Task ConfirmPaymentAsync_Rejects_WhenAmountDoesNotMatch()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var company = TestData.CreateCompany("company-a");
        context.AddRange(category, company);
        await context.SaveChangesAsync();

        var service = new JobPostingPaymentService(
            new JobPostingPaymentRepository(context),
            new JobSeeker_Suyal.Data.Repositories.JobRepository(context),
            new JobSeeker_Suyal.Data.Repositories.CategoryRepository(context),
            new FakeKhaltiPaymentService(new KhaltiLookupResponse { Pidx = "pidx_amt", Status = "Completed", TotalAmount = 999, TransactionId = "TXN_BAD" }),
            Options.Create(new KhaltiOptions { FreeJobPosts = 3, PostingFeePaisa = 1 }),
            NullLogger<JobPostingPaymentService>.Instance);

        var form = new JobFormViewModel
        {
            Title = "Tampered Role",
            CategoryId = category.Id,
            JobType = JobType.FullTime,
            Location = "Kathmandu",
            Deadline = DateTime.Today.AddDays(10),
            Description = "Should not be created because the paid amount does not match.",
            IsActive = true
        };

        context.JobPostingPayments.Add(new JobPostingPayment
        {
            CompanyId = company.Id,
            Pidx = "pidx_amt",
            PurchaseOrderId = "ORDER-4",
            PurchaseOrderName = "Job posting: Tampered Role",
            AmountPaisa = 1,
            Status = JobPostingPaymentStatus.Pending,
            PendingJobJson = System.Text.Json.JsonSerializer.Serialize(form),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var result = await service.ConfirmPaymentAsync("pidx_amt", company);

        Assert.False(result.Success);
        Assert.Equal(0, context.Jobs.Count());
        Assert.Equal(JobPostingPaymentStatus.Failed, (await context.JobPostingPayments.SingleAsync()).Status);
    }

    private sealed class FakeKhaltiPaymentService : IKhaltiPaymentService
    {
        private readonly KhaltiLookupResponse _lookup;
        public FakeKhaltiPaymentService(KhaltiLookupResponse lookup) => _lookup = lookup;

        public Task<KhaltiInitiateResponse> InitiateAsync(KhaltiInitiateRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult(new KhaltiInitiateResponse { Pidx = "pidx_new", PaymentUrl = "https://test-pay.khalti.com/?pidx=pidx_new" });

        public Task<KhaltiLookupResponse> LookupAsync(string pidx, CancellationToken cancellationToken = default) =>
            Task.FromResult(_lookup);
    }
}
