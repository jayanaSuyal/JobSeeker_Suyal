using System.ComponentModel.DataAnnotations;

namespace JobSeeker_Suyal.Models.Enums;

public enum ApplicationStatus
{
    [Display(Name = "Pending")]
    Pending = 0,

    [Display(Name = "Under review")]
    UnderReview = 1,

    [Display(Name = "Shortlisted")]
    Shortlisted = 2,

    [Display(Name = "Accepted")]
    Accepted = 3,

    [Display(Name = "Rejected")]
    Rejected = 4,

    [Display(Name = "Withdrawn")]
    Withdrawn = 5
}

public static class ApplicationStatusExtensions
{
    public static string ToDisplayName(this ApplicationStatus status) => status switch
    {
        ApplicationStatus.Pending => "Pending",
        ApplicationStatus.UnderReview => "Under review",
        ApplicationStatus.Shortlisted => "Shortlisted",
        ApplicationStatus.Accepted => "Accepted",
        ApplicationStatus.Rejected => "Rejected",
        ApplicationStatus.Withdrawn => "Withdrawn",
        _ => status.ToString()
    };

    public static string ToCssClass(this ApplicationStatus status) => status switch
    {
        ApplicationStatus.Pending => "status-pending",
        ApplicationStatus.UnderReview => "status-review",
        ApplicationStatus.Shortlisted => "status-shortlisted",
        ApplicationStatus.Accepted => "status-accepted",
        ApplicationStatus.Rejected => "status-rejected",
        ApplicationStatus.Withdrawn => "status-withdrawn",
        _ => "status-pending"
    };
}
