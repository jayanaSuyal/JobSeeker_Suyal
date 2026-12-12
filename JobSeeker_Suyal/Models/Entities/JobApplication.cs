using System.ComponentModel.DataAnnotations;
using JobSeeker_Suyal.Models.Enums;

namespace JobSeeker_Suyal.Models.Entities;

/// <summary>The link between a job seeker and a vacancy they applied for.</summary>
public class JobApplication
{
    public int Id { get; set; }

    public int JobId { get; set; }

    public Job Job { get; set; } = null!;

    [Required]
    public string JobSeekerId { get; set; } = string.Empty;

    public JobSeeker JobSeeker { get; set; } = null!;

    [StringLength(1000)]
    [Display(Name = "Cover note")]
    public string? CoverNote { get; set; }

    [StringLength(260)]
    public string? CvFilePath { get; set; }

    [StringLength(260)]
    [Display(Name = "CV file")]
    public string? CvOriginalName { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public bool HasCv => !string.IsNullOrWhiteSpace(CvFilePath);

    public bool IsWithdrawn => Status == ApplicationStatus.Withdrawn;

    /// <summary>Applies a company decision to the application.</summary>
    public void ChangeStatus(ApplicationStatus status)
    {
        if (status == ApplicationStatus.Withdrawn)
        {
            throw new InvalidOperationException("Use Withdraw to withdraw an application.");
        }

        if (IsWithdrawn)
        {
            throw new InvalidOperationException("A withdrawn application cannot change status.");
        }

        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>Withdraws the application unless it has already been accepted.</summary>
    public void Withdraw()
    {
        if (Status == ApplicationStatus.Accepted)
        {
            throw new InvalidOperationException("An accepted application cannot be withdrawn.");
        }

        Status = ApplicationStatus.Withdrawn;
        UpdatedAt = DateTime.UtcNow;
    }
}
