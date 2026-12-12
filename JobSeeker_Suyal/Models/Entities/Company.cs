using System.ComponentModel.DataAnnotations;

namespace JobSeeker_Suyal.Models.Entities;

/// <summary>An employer that publishes vacancies through Elevate.</summary>
public class Company : User
{
    [Required]
    [StringLength(150)]
    [Display(Name = "Company name")]
    public string CompanyName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Location { get; set; } = string.Empty;

    [StringLength(200)]
    [Url]
    public string? Website { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    public ICollection<Job> Jobs { get; set; } = new List<Job>();

    public override string AccountType => "Company";

    public override string GetDisplayName() =>
        string.IsNullOrWhiteSpace(CompanyName) ? "Company" : CompanyName;

    /// <summary>
    /// Encapsulated ownership rule used by the service layer before any change.
    /// A company may only manage a job that it published.
    /// </summary>
    public bool CanManage(Job job) =>
        job is not null &&
        !string.IsNullOrEmpty(job.CompanyId) &&
        string.Equals(job.CompanyId, Id, StringComparison.Ordinal);
}
