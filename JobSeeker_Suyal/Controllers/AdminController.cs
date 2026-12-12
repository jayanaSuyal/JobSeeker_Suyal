using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.ViewModels;
using JobSeeker_Suyal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobSeeker_Suyal.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class AdminController : BaseController
{
    private const int PageSize = 10;

    private readonly IJobService _jobService;

    public AdminController(UserManager<User> userManager, IJobService jobService)
        : base(userManager)
    {
        _jobService = jobService;
    }

    public async Task<IActionResult> Users(string? search, string? accountType, int page = 1)
    {
        var users = UserManager.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            users = users.Where(u =>
                u.FullName.Contains(term) ||
                (u.Email != null && u.Email.Contains(term)) ||
                (u is Company && ((Company)u).CompanyName.Contains(term)));
        }

        users = accountType switch
        {
            "Company" => users.OfType<Company>(),
            "JobSeeker" => users.OfType<JobSeeker>(),
            "Admin" => users.OfType<Admin>(),
            "Inactive" => users.Where(u => !u.IsActive),
            _ => users
        };

        var pageOfUsers = await PaginatedList<User>.CreateAsync(
            users.OrderByDescending(u => u.CreatedAt),
            page,
            PageSize);

        var rows = pageOfUsers
            .Select(UserRowViewModel.FromEntity)
            .ToList();

        return View(new AdminUsersViewModel
        {
            Users = new PaginatedList<UserRowViewModel>(
                rows,
                pageOfUsers.TotalCount,
                pageOfUsers.PageIndex,
                pageOfUsers.PageSize),
            Search = search,
            AccountType = accountType,
            CurrentUserId = CurrentUserId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUser(string id)
    {
        var user = await UserManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (user.Id == CurrentUserId)
        {
            TempData["Error"] = "You cannot deactivate your own administrator account.";
            return RedirectToAction(nameof(Users));
        }

        if (user.IsActive && user is Admin)
        {
            var activeAdmins = await UserManager.Users.OfType<Admin>().CountAsync(a => a.IsActive);
            if (activeAdmins <= 1)
            {
                TempData["Error"] = "At least one active administrator must remain.";
                return RedirectToAction(nameof(Users));
            }
        }

        user.IsActive = !user.IsActive;
        var result = await UserManager.UpdateAsync(user);

        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? $"{user.GetDisplayName()} has been {(user.IsActive ? "reactivated" : "deactivated")}."
            : "The account could not be updated.";

        return RedirectToAction(nameof(Users));
    }

    public async Task<IActionResult> Jobs(string? search, int page = 1)
    {
        var query = new JobQuery
        {
            Search = search,
            OnlyOpen = false
        };

        return View(new AdminJobsViewModel
        {
            Search = search,
            Jobs = await _jobService.SearchAsync(query, page, PageSize)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleJob(int id)
    {
        var job = await _jobService.GetDetailsAsync(id);
        if (job is null)
        {
            return NotFound();
        }

        await _jobService.SetActiveAsync(id, !job.IsActive);
        TempData["Success"] = job.IsActive
            ? "The vacancy has been closed."
            : "The vacancy has been reopened.";

        return RedirectToAction(nameof(Jobs));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteJob(int id)
    {
        var deleted = await _jobService.AdminDeleteAsync(id);
        TempData[deleted ? "Success" : "Error"] = deleted
            ? "The vacancy and its applications have been removed."
            : "The vacancy could not be removed.";

        return RedirectToAction(nameof(Jobs));
    }
}
