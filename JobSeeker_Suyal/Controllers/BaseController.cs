using System.Security.Claims;
using JobSeeker_Suyal.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JobSeeker_Suyal.Controllers;

/// <summary>
/// Shared controller behaviour. Every controller inherits this class, giving one
/// place for current-user lookups and role-based dashboard redirects.
/// </summary>
public abstract class BaseController : Controller
{
    protected BaseController(UserManager<User> userManager)
    {
        UserManager = userManager;
    }

    protected UserManager<User> UserManager { get; }

    protected string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    protected Task<User?> GetCurrentUserAsync() =>
        UserManager.GetUserAsync(User);

    protected async Task<Company?> GetCurrentCompanyAsync() =>
        await GetCurrentUserAsync() as Company;

    protected async Task<JobSeeker?> GetCurrentJobSeekerAsync() =>
        await GetCurrentUserAsync() as JobSeeker;

    protected IActionResult RedirectToDashboard(User user) => user switch
    {
        Admin => RedirectToAction("Admin", "Dashboard"),
        Company => RedirectToAction("Company", "Dashboard"),
        JobSeeker => RedirectToAction("Seeker", "Dashboard"),
        _ => RedirectToAction("Index", "Home")
    };
}
