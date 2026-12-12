using System.ComponentModel.DataAnnotations;

namespace JobSeeker_Suyal.Models.Entities;

/// <summary>A person looking for work through Elevate.</summary>
public class JobSeeker : User
{
    [StringLength(120)]
    [Display(Name = "Professional headline")]
    public string? Headline { get; set; }

    [StringLength(300)]
    [Display(Name = "Skills")]
    public string? Skills { get; set; }

    [StringLength(1000)]
    public string? Bio { get; set; }

    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();

    public override string AccountType => "JobSeeker";

    public override string GetDisplayName() =>
        string.IsNullOrWhiteSpace(FullName) ? "Job seeker" : FullName;

    /// <summary>Encapsulated rule: an application always belongs to this seeker.</summary>
    public bool Owns(JobApplication application) =>
        application is not null && application.JobSeekerId == Id;
}
