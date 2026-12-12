using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;

namespace JobSeeker_Suyal.Models.ViewModels;

public sealed record PortalStats(
    int ActiveJobs,
    int Companies,
    int JobSeekers,
    int Applications);

public class HomeViewModel
{
    public IReadOnlyList<Job> FeaturedJobs { get; set; } = Array.Empty<Job>();
    public IReadOnlyList<CategoryStat> Categories { get; set; } = Array.Empty<CategoryStat>();
    public PortalStats Stats { get; set; } = new(0, 0, 0, 0);
}

public class JobSummaryViewModel
{
    public Job Job { get; set; } = null!;
    public int ApplicationCount { get; set; }
    public int NewApplicationCount { get; set; }

    public static JobSummaryViewModel FromEntity(Job job)
    {
        var applications = job.Applications ?? Array.Empty<JobApplication>();
        return new JobSummaryViewModel
        {
            Job = job,
            ApplicationCount = applications.Count,
            NewApplicationCount = applications.Count(a => a.Status == Enums.ApplicationStatus.Pending)
        };
    }
}

public class CompanyDashboardViewModel
{
    public Company Company { get; set; } = null!;
    public int TotalJobs { get; set; }
    public int ActiveJobs { get; set; }
    public int TotalApplications { get; set; }
    public int PendingApplications { get; set; }
    public int ShortlistedApplications { get; set; }
    public int AcceptedApplications { get; set; }
    public IReadOnlyList<JobSummaryViewModel> Jobs { get; set; } = Array.Empty<JobSummaryViewModel>();
    public IReadOnlyList<ApplicationSummaryViewModel> RecentApplications { get; set; } = Array.Empty<ApplicationSummaryViewModel>();
}

public class SeekerDashboardViewModel
{
    public JobSeeker JobSeeker { get; set; } = null!;
    public int TotalApplications { get; set; }
    public int PendingApplications { get; set; }
    public int ShortlistedApplications { get; set; }
    public int AcceptedApplications { get; set; }
    public int RejectedApplications { get; set; }
    public IReadOnlyList<ApplicationSummaryViewModel> Applications { get; set; } = Array.Empty<ApplicationSummaryViewModel>();
    public IReadOnlyList<Job> RecommendedJobs { get; set; } = Array.Empty<Job>();
}

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }
    public int Companies { get; set; }
    public int JobSeekers { get; set; }
    public int Administrators { get; set; }
    public int InactiveUsers { get; set; }
    public int TotalJobs { get; set; }
    public int OpenJobs { get; set; }
    public int TotalApplications { get; set; }
    public IReadOnlyList<User> RecentUsers { get; set; } = Array.Empty<User>();
    public IReadOnlyList<Job> RecentJobs { get; set; } = Array.Empty<Job>();
    public IReadOnlyList<ApplicationSummaryViewModel> RecentApplications { get; set; } = Array.Empty<ApplicationSummaryViewModel>();
}
