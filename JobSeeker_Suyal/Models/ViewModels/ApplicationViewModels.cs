using System.ComponentModel.DataAnnotations;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;

namespace JobSeeker_Suyal.Models.ViewModels;

public class ApplyJobViewModel
{
    public int JobId { get; set; }

    [StringLength(1000, ErrorMessage = "Keep your cover note under 1000 characters.")]
    [Display(Name = "Cover note")]
    public string? CoverNote { get; set; }

    [Required(ErrorMessage = "Attach your CV as a PDF.")]
    [Display(Name = "CV (PDF, max 2 MB)")]
    public IFormFile? Cv { get; set; }
}

public class ApplyPageViewModel
{
    public Job Job { get; set; } = null!;
    public ApplyJobViewModel Form { get; set; } = new();
}

public class ApplicationSummaryViewModel
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string? CompanyLocation { get; set; }
    public string SeekerId { get; set; } = string.Empty;
    public string SeekerName { get; set; } = string.Empty;
    public string SeekerEmail { get; set; } = string.Empty;
    public string? SeekerHeadline { get; set; }
    public string? SeekerSkills { get; set; }
    public string? CoverNote { get; set; }
    public string? CvOriginalName { get; set; }
    public bool HasCv { get; set; }
    public ApplicationStatus Status { get; set; }
    public DateTime AppliedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime Deadline { get; set; }
    public bool IsJobOpen { get; set; }

    public static ApplicationSummaryViewModel FromEntity(JobApplication application) => new()
    {
        Id = application.Id,
        JobId = application.JobId,
        JobTitle = application.Job?.Title ?? "Job",
        CompanyId = application.Job?.CompanyId ?? string.Empty,
        CompanyName = application.Job?.Company?.GetDisplayName() ?? "Company",
        CompanyLocation = application.Job?.Company?.Location,
        SeekerId = application.JobSeekerId,
        SeekerName = application.JobSeeker?.GetDisplayName() ?? "Job seeker",
        SeekerEmail = application.JobSeeker?.Email ?? string.Empty,
        SeekerHeadline = application.JobSeeker?.Headline,
        SeekerSkills = application.JobSeeker?.Skills,
        CoverNote = application.CoverNote,
        CvOriginalName = application.CvOriginalName,
        HasCv = application.HasCv,
        Status = application.Status,
        AppliedAt = application.AppliedAt,
        UpdatedAt = application.UpdatedAt,
        Deadline = application.Job?.Deadline ?? default,
        IsJobOpen = application.Job?.IsOpen ?? false
    };
}

public class JobApplicantsViewModel
{
    public Job Job { get; set; } = null!;
    public IReadOnlyList<ApplicationSummaryViewModel> Applications { get; set; } = Array.Empty<ApplicationSummaryViewModel>();
    public IReadOnlyList<ApplicationStatus> AllowedStatuses { get; set; } = Array.Empty<ApplicationStatus>();
}

public class MyApplicationsViewModel
{
    public IReadOnlyList<ApplicationSummaryViewModel> Applications { get; set; } = Array.Empty<ApplicationSummaryViewModel>();
    public int Total { get; set; }
    public int Pending { get; set; }
    public int Shortlisted { get; set; }
    public int Accepted { get; set; }
    public int Rejected { get; set; }
    public int Withdrawn { get; set; }
}
