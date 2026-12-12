using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace JobSeeker_Suyal.Tests;

/// <summary>Tests for the application rules: open jobs, one application per role, ownership.</summary>
public class ApplicationServiceTests
{
    [Fact]
    public async Task ApplyAsync_RejectsAClosedVacancy()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var company = TestData.CreateCompany("company-a");
        var seeker = TestData.CreateSeeker("seeker-1");
        var job = TestData.CreateJob(1, company.Id, category.Id, isActive: false);
        context.AddRange(category, company, seeker, job);
        await context.SaveChangesAsync();

        var service = TestData.CreateApplicationService(context);
        var result = await service.ApplyAsync(job.Id, seeker, "I would like to apply.", TestData.PdfFile());

        Assert.False(result.Success);
        Assert.Contains("closed", result.Error, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, await context.Applications.CountAsync());
    }

    [Fact]
    public async Task ApplyAsync_RejectsAnExpiredVacancy()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var company = TestData.CreateCompany("company-a");
        var seeker = TestData.CreateSeeker("seeker-1");
        var job = TestData.CreateJob(1, company.Id, category.Id, deadlineInDays: -1);
        context.AddRange(category, company, seeker, job);
        await context.SaveChangesAsync();

        var service = TestData.CreateApplicationService(context);
        var result = await service.ApplyAsync(job.Id, seeker, null, TestData.PdfFile());

        Assert.False(result.Success);
        Assert.Equal(0, await context.Applications.CountAsync());
    }

    [Fact]
    public async Task ApplyAsync_StoresTheCoverNoteAndPrivateCvPath()
    {
        await using var context = TestData.CreateContext();
        var storage = new FakeFileStorage();
        var category = TestData.CreateCategory();
        var company = TestData.CreateCompany("company-a");
        var seeker = TestData.CreateSeeker("seeker-1");
        var job = TestData.CreateJob(1, company.Id);
        context.AddRange(category, company, seeker, job);
        await context.SaveChangesAsync();

        var service = TestData.CreateApplicationService(context, storage);
        var result = await service.ApplyAsync(job.Id, seeker, "  I have five years of C# experience.  ", TestData.PdfFile("my-cv.pdf"));

        Assert.True(result.Success);
        Assert.NotNull(result.Application);
        Assert.StartsWith("cvs/", result.Application.CvFilePath);
        Assert.Equal("my-cv.pdf", result.Application.CvOriginalName);
        Assert.Equal("I have five years of C# experience.", result.Application.CoverNote);
        Assert.Equal(ApplicationStatus.Pending, result.Application.Status);
        Assert.Single(storage.SavedPaths);
        Assert.Equal(1, await context.Applications.CountAsync());
    }

    [Fact]
    public async Task ApplyAsync_RejectsASecondApplicationForTheSameVacancy()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var company = TestData.CreateCompany("company-a");
        var seeker = TestData.CreateSeeker("seeker-1");
        var job = TestData.CreateJob(1, company.Id);
        context.AddRange(category, company, seeker, job);
        await context.SaveChangesAsync();

        var service = TestData.CreateApplicationService(context);
        var first = await service.ApplyAsync(job.Id, seeker, null, TestData.PdfFile());
        var second = await service.ApplyAsync(job.Id, seeker, "Again", TestData.PdfFile());

        Assert.True(first.Success);
        Assert.False(second.Success);
        Assert.Contains("already applied", second.Error, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(1, await context.Applications.CountAsync());
    }

    [Fact]
    public async Task UpdateStatusAsync_RejectsACompanyThatDoesNotOwnTheJob()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var owner = TestData.CreateCompany("company-a");
        var other = TestData.CreateCompany("company-b", "Company B");
        var seeker = TestData.CreateSeeker("seeker-1");
        var job = TestData.CreateJob(1, owner.Id);
        context.AddRange(category, owner, other, seeker, job);
        context.Add(new JobApplication
        {
            Id = 1,
            JobId = job.Id,
            JobSeekerId = seeker.Id,
            Status = ApplicationStatus.Pending
        });
        await context.SaveChangesAsync();

        var service = TestData.CreateApplicationService(context);
        var changed = await service.UpdateStatusAsync(1, other, ApplicationStatus.Shortlisted);
        var reloaded = await context.Applications.AsNoTracking().SingleAsync();

        Assert.False(changed);
        Assert.Equal(ApplicationStatus.Pending, reloaded.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_IsAllowed_ForTheOwningCompany()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var owner = TestData.CreateCompany("company-a");
        var seeker = TestData.CreateSeeker("seeker-1");
        var job = TestData.CreateJob(1, owner.Id);
        context.AddRange(category, owner, seeker, job);
        context.Add(new JobApplication
        {
            Id = 1,
            JobId = job.Id,
            JobSeekerId = seeker.Id,
            Status = ApplicationStatus.Pending
        });
        await context.SaveChangesAsync();

        var service = TestData.CreateApplicationService(context);
        var changed = await service.UpdateStatusAsync(1, owner, ApplicationStatus.Shortlisted);
        var reloaded = await context.Applications.AsNoTracking().SingleAsync();

        Assert.True(changed);
        Assert.Equal(ApplicationStatus.Shortlisted, reloaded.Status);
    }

    [Fact]
    public async Task WithdrawAsync_RejectsAnotherSeeker()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var owner = TestData.CreateCompany("company-a");
        var seeker = TestData.CreateSeeker("seeker-1");
        var other = TestData.CreateSeeker("seeker-2", "Other Seeker");
        var job = TestData.CreateJob(1, owner.Id);
        context.AddRange(category, owner, seeker, other, job);
        context.Add(new JobApplication
        {
            Id = 1,
            JobId = job.Id,
            JobSeekerId = seeker.Id,
            Status = ApplicationStatus.Pending
        });
        await context.SaveChangesAsync();

        var service = TestData.CreateApplicationService(context);
        var withdrawn = await service.WithdrawAsync(1, other);
        var reloaded = await context.Applications.AsNoTracking().SingleAsync();

        Assert.False(withdrawn);
        Assert.Equal(ApplicationStatus.Pending, reloaded.Status);
    }

    [Fact]
    public async Task GetJobApplicationsAsync_ReturnsNullForAnUnauthorisedCompany()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var owner = TestData.CreateCompany("company-a");
        var other = TestData.CreateCompany("company-b", "Company B");
        var job = TestData.CreateJob(1, owner.Id);
        context.AddRange(category, owner, other, job);
        await context.SaveChangesAsync();

        var service = TestData.CreateApplicationService(context);

        Assert.Null(await service.GetJobApplicationsAsync(job.Id, other));
        Assert.NotNull(await service.GetJobApplicationsAsync(job.Id, owner));
    }
}
