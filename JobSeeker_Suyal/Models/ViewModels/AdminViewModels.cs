using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;

namespace JobSeeker_Suyal.Models.ViewModels;

public class UserRowViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string AccountType { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }

    public static UserRowViewModel FromEntity(User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        DisplayName = user.GetDisplayName(),
        Email = user.Email ?? string.Empty,
        AccountType = user.AccountType,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt,
        LastLoginAt = user.LastLoginAt
    };
}

public class AdminUsersViewModel
{
    public PaginatedList<UserRowViewModel> Users { get; set; } = new(Array.Empty<UserRowViewModel>(), 0, 1, 10);
    public string? Search { get; set; }
    public string? AccountType { get; set; }
    public string? CurrentUserId { get; set; }
}

public class AdminJobsViewModel
{
    public PaginatedList<Job> Jobs { get; set; } = new(Array.Empty<Job>(), 0, 1, 10);
    public string? Search { get; set; }
}
