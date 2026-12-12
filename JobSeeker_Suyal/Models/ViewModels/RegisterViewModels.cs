using System.ComponentModel.DataAnnotations;

namespace JobSeeker_Suyal.Models.ViewModels;

/// <summary>
/// Shared registration fields. JobSeekerRegisterViewModel and
/// CompanyRegisterViewModel inherit this class, so validation and account
/// creation code are written once.
/// </summary>
public abstract class RegisterViewModelBase
{
    [Required(ErrorMessage = "Enter your full name.")]
    [StringLength(120, MinimumLength = 2)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose a password.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Use at least 8 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirm your password.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Range(typeof(bool), "true", "true", ErrorMessage = "Please accept the terms to continue.")]
    public bool AcceptTerms { get; set; }
}

public class JobSeekerRegisterViewModel : RegisterViewModelBase
{
    [StringLength(120)]
    [Display(Name = "Professional headline")]
    [Placeholder("e.g. Frontend developer with 3 years' experience")]
    public string? Headline { get; set; }

    [StringLength(300)]
    [Display(Name = "Key skills")]
    [Placeholder("e.g. C#, JavaScript, SQL, communication")]
    public string? Skills { get; set; }
}

public class CompanyRegisterViewModel : RegisterViewModelBase
{
    [Required(ErrorMessage = "Enter your company name.")]
    [StringLength(150, MinimumLength = 2)]
    [Display(Name = "Company name")]
    public string CompanyName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter your company location.")]
    [StringLength(100)]
    [Display(Name = "Head office location")]
    [Placeholder("e.g. Kathmandu")]
    public string Location { get; set; } = string.Empty;

    [StringLength(200)]
    [Url(ErrorMessage = "Enter a full website address, for example https://example.com.")]
    [Display(Name = "Website (optional)")]
    [Placeholder("https://")]
    public string? Website { get; set; }

    [StringLength(1000)]
    [Display(Name = "About the company (optional)")]
    public string? Description { get; set; }
}

public class RegisterPageViewModel
{
    public JobSeekerRegisterViewModel Seeker { get; set; } = new();
    public CompanyRegisterViewModel Company { get; set; } = new();

    /// <summary>"seeker" or "company"; decides which tab stays open after a failed post.</summary>
    public string ActiveTab { get; set; } = "seeker";
}
