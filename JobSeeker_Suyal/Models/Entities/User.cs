using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace JobSeeker_Suyal.Models.Entities;

/// <summary>
/// Abstract base for every account in the portal. It holds the state and behaviour
/// shared by all account types; concrete account types supply their own identity.
/// </summary>
public abstract class User : IdentityUser
{
    [Required]
    [StringLength(120)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginAt { get; set; }

    /// <summary>Human-readable account type used by the interface and admin area.</summary>
    public abstract string AccountType { get; }

    /// <summary>
    /// Polymorphic method: each account type decides what to show as its public name.
    /// </summary>
    public abstract string GetDisplayName();
}
