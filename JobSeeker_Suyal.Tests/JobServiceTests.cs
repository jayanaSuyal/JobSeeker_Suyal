using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;
using JobSeeker_Suyal.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace JobSeeker_Suyal.Tests;

/// <summary>Tests for listing, pagination and ownership rules enforced by JobService.</summary>
public class JobServiceTests
{
    [Fact]
    public async Task SearchAsync_PagesOpenVacancies_TenOnTheFirstPageAndTwoOnTheSecond()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var companyA = TestData.CreateCompany("company-a");
        var companyB = TestData.CreateCompany("company-b", "Company B");

        context.AddRange(category, companyA, companyB);
        context.AddRange(Enumerable.Range(1, 10).Select(i =>
            TestData.CreateJob(i, companyA.Id, title: $"Company A role {i}")));
        context.AddRange(Enumerable.Range(11, 2).Select(i =>
            TestData.CreateJob(i, companyB.Id, title: $"Company B role {i}")));
        context.Add(TestData.CreateJob(20, companyA.Id, title: "Expired role", deadlineInDays: -1));
        context.Add(TestData.CreateJob(21, companyA.Id, title: "Closed role", isActive: false));
        await context.SaveChangesAsync();

        var service = TestData.CreateJobService(context);

        var firstPage = await service.SearchAsync(new JobQuery { OnlyOpen = true }, 1, 10);
        var secondPage = await service.SearchAsync(new JobQuery { OnlyOpen = true }, 2, 10);

        Assert.Equal(12, firstPage.TotalCount);
        Assert.Equal(10, firstPage.Count);
        Assert.Equal(2, firstPage.TotalPages);
        Assert.True(firstPage.HasNextPage);
        Assert.False(firstPage.HasPreviousPage);

        Assert.Equal(2, secondPage.Count);
        Assert.Equal(2, secondPage.PageIndex);
        Assert.True(secondPage.HasPreviousPage);
        Assert.False(secondPage.HasNextPage);
    }

    [Fact]
    public async Task SearchAsync_ClampsAnOutOfRangePageNumber()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var company = TestData.CreateCompany("company-a");
        context.AddRange(category, company);
        context.AddRange(Enumerable.Range(1, 3).Select(i => TestData.CreateJob(i, company.Id)));
        await context.SaveChangesAsync();

        var service = TestData.CreateJobService(context);
        var page = await service.SearchAsync(new JobQuery(), 99, 10);

        Assert.Equal(1, page.PageIndex);
        Assert.Equal(3, page.Count);
    }

    [Fact]
    public async Task SearchAsync_FiltersByTitleCategoryLocationAndType()
    {
        await using var context = TestData.CreateContext();
        var it = TestData.CreateCategory(1, "Information Technology");
        var design = TestData.CreateCategory(2, "Design");
        var company = TestData.CreateCompany("company-a");

        context.AddRange(it, design, company);
        var backend = TestData.CreateJob(1, company.Id, it.Id, "Backend Developer");
        var designer = TestData.CreateJob(2, company.Id, design.Id, "Product Designer");
        designer.Location = "Pokhara";
        designer.JobType = JobType.PartTime;
        context.AddRange(backend, designer);
        await context.SaveChangesAsync();

        var service = TestData.CreateJobService(context);

        Assert.Single((await service.SearchAsync(new JobQuery { Search = "Backend" }, 1)).ToList());
        Assert.Single((await service.SearchAsync(new JobQuery { CategoryId = design.Id }, 1)).ToList());
        Assert.Single((await service.SearchAsync(new JobQuery { Location = "Pokhara" }, 1)).ToList());
        Assert.Single((await service.SearchAsync(new JobQuery { JobType = JobType.PartTime }, 1)).ToList());
    }

    [Fact]
    public async Task CreateAsync_AssignsTheOwningCompanyAndTrimsInput()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var company = TestData.CreateCompany("company-a");
        context.AddRange(category, company);
        await context.SaveChangesAsync();

        var service = TestData.CreateJobService(context);
        var form = new JobFormViewModel
        {
            Title = "  Junior Developer  ",
            CategoryId = category.Id,
            JobType = JobType.FullTime,
            Location = "  Lalitpur ",
            Description = "A role with enough characters to satisfy the validation rule.",
            Deadline = DateTime.Today.AddDays(14),
            IsActive = true
        };

        var job = await service.CreateAsync(form, company);

        Assert.Equal("Junior Developer", job.Title);
        Assert.Equal("Lalitpur", job.Location);
        Assert.Equal(company.Id, job.CompanyId);
        Assert.True(job.Id > 0);
    }

    [Fact]
    public async Task UpdateAsync_IsRejected_WhenAnotherCompanyTriesToEditTheJob()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var owner = TestData.CreateCompany("company-a");
        var other = TestData.CreateCompany("company-b", "Company B");
        var job = TestData.CreateJob(1, owner.Id, category.Id, "Original title");
        context.AddRange(category, owner, other, job);
        await context.SaveChangesAsync();

        var service = TestData.CreateJobService(context);
        var form = BuildForm(category.Id, "Stolen title");

        var updated = await service.UpdateAsync(job.Id, form, other);
        var reloaded = await context.Jobs.AsNoTracking().SingleAsync(j => j.Id == job.Id);

        Assert.False(updated);
        Assert.Equal("Original title", reloaded.Title);
    }

    [Fact]
    public async Task UpdateAsync_IsAllowed_ForTheOwningCompany()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var owner = TestData.CreateCompany("company-a");
        var job = TestData.CreateJob(1, owner.Id, category.Id, "Original title");
        context.AddRange(category, owner, job);
        await context.SaveChangesAsync();

        var service = TestData.CreateJobService(context);
        var form = BuildForm(category.Id, "Improved title");

        var updated = await service.UpdateAsync(job.Id, form, owner);
        var reloaded = await context.Jobs.AsNoTracking().SingleAsync(j => j.Id == job.Id);

        Assert.True(updated);
        Assert.Equal("Improved title", reloaded.Title);
    }

    [Fact]
    public async Task DeleteAsync_IsRejected_WhenTheCompanyDoesNotOwnTheJob()
    {
        await using var context = TestData.CreateContext();
        var category = TestData.CreateCategory();
        var owner = TestData.CreateCompany("company-a");
        var other = TestData.CreateCompany("company-b", "Company B");
        context.AddRange(category, owner, other, TestData.CreateJob(1, owner.Id));
        await context.SaveChangesAsync();

        var service = TestData.CreateJobService(context);
        var deleted = await service.DeleteAsync(1, other);

        Assert.False(deleted);
        Assert.Equal(1, await context.Jobs.CountAsync());
    }

    [Fact]
    public async Task DeleteAsync_RemovesTheOwnersJobAndItsCvFiles()
    {
        await using var context = TestData.CreateContext();
        var storage = new FakeFileStorage();
        var category = TestData.CreateCategory();
        var owner = TestData.CreateCompany("company-a");
        var seeker = TestData.CreateSeeker("seeker-1");
        var job = TestData.CreateJob(1, owner.Id);
        context.AddRange(category, owner, seeker, job);
        context.Add(new Models.Entities.JobApplication
        {
            Id = 1,
            JobId = job.Id,
            JobSeekerId = seeker.Id,
            CvFilePath = "cvs/example.pdf",
            Status = ApplicationStatus.Pending
        });
        await context.SaveChangesAsync();

        var service = TestData.CreateJobService(context, storage);
        var deleted = await service.DeleteAsync(job.Id, owner);

        Assert.True(deleted);
        Assert.Empty(await context.Jobs.ToListAsync());
        Assert.Contains("cvs/example.pdf", storage.DeletedPaths);
    }

    private static JobFormViewModel BuildForm(int categoryId, string title) => new()
    {
        Title = title,
        CategoryId = categoryId,
        JobType = JobType.FullTime,
        Location = "Kathmandu",
        Description = "A clear description that comfortably exceeds the minimum character count.",
        Deadline = DateTime.Today.AddDays(20),
        IsActive = true
    };
}
