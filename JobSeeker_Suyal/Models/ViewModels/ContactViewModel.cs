using System.ComponentModel.DataAnnotations;

namespace JobSeeker_Suyal.Models.ViewModels;

public class ContactViewModel
{
    [Required(ErrorMessage = "Enter your name.")]
    [StringLength(120)]
    [Display(Name = "Your name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose a subject.")]
    [StringLength(120)]
    public string Subject { get; set; } = "General enquiry";

    [Required(ErrorMessage = "Write a short message.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Write between 10 and 2000 characters.")]
    [Display(Name = "Message")]
    public string Message { get; set; } = string.Empty;
}
