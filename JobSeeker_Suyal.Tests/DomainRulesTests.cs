using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;

namespace JobSeeker_Suyal.Tests;

/// <summary>Tests for the behaviour that lives inside the domain classes.</summary>
public class DomainRulesTests
{
    [Fact]
    public void IsOpen_ReturnsTrue_WhenActiveAndDeadlineIsToday()
    {
        var job = TestData.CreateJob(1, "company-a", deadlineInDays: 0);

        Assert.True(job.IsOpen);
        Assert.False(job.IsExpired);
    }

    [Fact]
    public void IsOpen_ReturnsFalse_WhenDeadlineHasPassed()
    {
        var job = TestData.CreateJob(1, "company-a", deadlineInDays: -1);

        Assert.False(job.IsOpen);
        Assert.True(job.IsExpired);
    }

    [Fact]
    public void IsOpen_ReturnsFalse_WhenCompanyClosedTheVacancy()
    {
        var job = TestData.CreateJob(1, "company-a", isActive: false);

        Assert.False(job.IsOpen);
    }

    [Fact]
    public void Reopen_Throws_WhenTheDeadlineHasAlreadyPassed()
    {
        var job = TestData.CreateJob(1, "company-a", isActive: false, deadlineInDays: -2);

        Assert.Throws<InvalidOperationException>(job.Reopen);
    }

    [Fact]
    public void CanManage_OnlyAllowsTheOwningCompany()
    {
        var owner = TestData.CreateCompany("company-a");
        var other = TestData.CreateCompany("company-b", "Company B");
        var job = TestData.CreateJob(1, owner.Id);

        Assert.True(owner.CanManage(job));
        Assert.False(other.CanManage(job));
        Assert.False(owner.CanManage(null!));
    }

    [Fact]
    public void GetDisplayName_IsPolymorphicAcrossAccountTypes()
    {
        User seeker = TestData.CreateSeeker("seeker-1", "Sita Rai");
        User company = TestData.CreateCompany("company-a", "TechNepal Solutions");
        User admin = new Admin { Id = "admin-1", FullName = "Platform Admin" };

        Assert.Equal("Sita Rai", seeker.GetDisplayName());
        Assert.Equal("TechNepal Solutions", company.GetDisplayName());
        Assert.Equal("Platform Admin", admin.GetDisplayName());
    }

    [Fact]
    public void Withdraw_IsRejected_AfterAnOfferIsAccepted()
    {
        var application = new JobApplication
        {
            Id = 1,
            JobId = 1,
            JobSeekerId = "seeker-1",
            Status = ApplicationStatus.Accepted
        };

        Assert.Throws<InvalidOperationException>(application.Withdraw);
    }

    [Fact]
    public void ChangeStatus_IsRejected_ForWithdrawnApplications()
    {
        var application = new JobApplication
        {
            Id = 1,
            JobId = 1,
            JobSeekerId = "seeker-1",
            Status = ApplicationStatus.Withdrawn
        };

        Assert.Throws<InvalidOperationException>(() => application.ChangeStatus(ApplicationStatus.Shortlisted));
    }
}
