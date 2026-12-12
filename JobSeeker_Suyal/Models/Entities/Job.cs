using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JobSeeker_Suyal.Models.Enums;

namespace JobSeeker_Suyal.Models.Entities;

/// <summary>A vacancy published by a company.</summary>
public class Job
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(5000)]
    public string Description { get; set; } = string.Empty;

    [StringLength(3000)]
    public string? Requirements { get; set; }

    [Required]
    [StringLength(100)]
    public string Location { get; set; } = string.Empty;

    public JobType JobType { get; set; } = JobType.FullTime;

    [Range(0, 100_000_000)]
    [Display(Name = "Minimum salary (NPR)")]
    public decimal? SalaryMin { get; set; }

    [Range(0, 100_000_000)]
    [Display(Name = "Maximum salary (NPR)")]
    public decimal? SalaryMax { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    [Required]
    public string CompanyId { get; set; } = string.Empty;

    public Company? Company { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Application deadline")]
    public DateTime Deadline { get; set; } = DateTime.Today.AddDays(30);

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();

    /// <summary>
    /// Encapsulated business rule: a vacancy accepts applications only while it is
    /// active and its deadline has not passed.
    /// </summary>
    [NotMapped]
    public bool IsOpen => IsActive && Deadline.Date >= DateTime.UtcNow.Date;

    [NotMapped]
    public bool IsExpired => Deadline.Date < DateTime.UtcNow.Date;

    /// <summary>Closes the vacancy without deleting its application history.</summary>
    public void Close()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>Re-opens a vacancy whose deadline has not passed.</summary>
    public void Reopen()
    {
        if (IsExpired)
        {
            throw new InvalidOperationException("An expired job cannot be re-opened without a new deadline.");
        }

        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>Updates the editable details and records the change time.</summary>
    public void UpdateDetails(
        string title,
        string description,
        string? requirements,
        string location,
        JobType jobType,
        decimal? salaryMin,
        decimal? salaryMax,
        int categoryId,
        DateTime deadline)
    {
        Title = title;
        Description = description;
        Requirements = requirements;
        Location = location;
        JobType = jobType;
        SalaryMin = salaryMin;
        SalaryMax = salaryMax;
        CategoryId = categoryId;
        Deadline = deadline.Date;
        UpdatedAt = DateTime.UtcNow;
    }
}
