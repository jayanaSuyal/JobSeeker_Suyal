using System.ComponentModel.DataAnnotations;

namespace JobSeeker_Suyal.Models.Entities;

/// <summary>An Elevate staff member who moderates the portal.</summary>
public class Admin : User
{
    [StringLength(80)]
    public string? Department { get; set; }

    public override string AccountType => "Admin";

    public override string GetDisplayName() =>
        string.IsNullOrWhiteSpace(FullName) ? "Elevate Administrator" : FullName;
}
