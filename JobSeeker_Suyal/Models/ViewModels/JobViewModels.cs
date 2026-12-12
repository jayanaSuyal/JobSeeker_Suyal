using System.ComponentModel.DataAnnotations;
using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;

namespace JobSeeker_Suyal.Models.ViewModels;

public class JobSearchViewModel
{
    public JobQuery Query { get; set; } = new();
    public PaginatedList<Job> Jobs { get; set; } = new(Array.Empty<Job>(), 0, 1, 10);
    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
    public IReadOnlyList<string> Locations { get; set; } = Array.Empty<string>();
}

public class JobFormViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Enter a job title.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Use between 3 and 120 characters.")]
    [Display(Name = "Job title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose a category.")]
    [Range(1, int.MaxValue, ErrorMessage = "Choose a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required]
    [Display(Name = "Employment type")]
    public JobType JobType { get; set; } = JobType.FullTime;

    [Required(ErrorMessage = "Enter the job location.")]
    [StringLength(100)]
    [Display(Name = "Location")]
    public string Location { get; set; } = string.Empty;

    [Range(0, 100_000_000, ErrorMessage = "Enter a valid amount.")]
    [Display(Name = "Minimum salary (NPR)")]
    public decimal? SalaryMin { get; set; }

    [Range(0, 100_000_000, ErrorMessage = "Enter a valid amount.")]
    [Display(Name = "Maximum salary (NPR)")]
    public decimal? SalaryMax { get; set; }

    [Required(ErrorMessage = "Choose an application deadline.")]
    [DataType(DataType.Date)]
    [Display(Name = "Application deadline")]
    public DateTime Deadline { get; set; } = DateTime.Today.AddDays(30);

    [Required(ErrorMessage = "Write a job description.")]
    [StringLength(5000, MinimumLength = 30, ErrorMessage = "Write at least 30 characters.")]
    public string Description { get; set; } = string.Empty;

    [StringLength(3000)]
    [Display(Name = "Requirements and skills")]
    public string? Requirements { get; set; }

    public bool IsActive { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Deadline.Date < DateTime.Today)
        {
            yield return new ValidationResult(
                "The deadline must be today or later.",
                new[] { nameof(Deadline) });
        }

        if (SalaryMin.HasValue && SalaryMax.HasValue && SalaryMin > SalaryMax)
        {
            yield return new ValidationResult(
                "The minimum salary cannot be greater than the maximum salary.",
                new[] { nameof(SalaryMin), nameof(SalaryMax) });
        }
    }
}

public class JobFormPageViewModel
{
    public JobFormViewModel Form { get; set; } = new();
    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
    public bool IsEdit { get; set; }
    public int JobId { get; set; }

    // Posting payment (Khalti)
    public bool RequiresPayment { get; set; }
    public int FreePostsRemaining { get; set; }
    public int PostedCount { get; set; }
    public int PaymentAmountPaisa { get; set; }
    public int FreeJobPosts { get; set; }
}

public class JobDetailsViewModel
{
    public Job Job { get; set; } = null!;
    public bool HasApplied { get; set; }
    public ApplicationStatus? ExistingApplicationStatus { get; set; }
    public bool IsOwner { get; set; }
    public int ApplicationCount { get; set; }
    public int CompanyOpenJobs { get; set; }
    public IReadOnlyList<Job> SimilarJobs { get; set; } = Array.Empty<Job>();
}
