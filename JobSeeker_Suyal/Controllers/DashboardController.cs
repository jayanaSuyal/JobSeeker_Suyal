using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JobSeeker_Suyal.Controllers;

[Authorize]
public class DashboardController : BaseController
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(UserManager<User> userManager, IDashboardService dashboardService)
        : base(userManager)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        var user = await GetCurrentUserAsync();
        return user is null ? Challenge() : RedirectToDashboard(user);
    }

    [Authorize(Roles = RoleNames.Company)]
    public async Task<IActionResult> Company()
    {
        var company = await GetCurrentCompanyAsync();
        if (company is null)
        {
            return Forbid();
        }

        return View(await _dashboardService.GetCompanyDashboardAsync(company));
    }

    [Authorize(Roles = RoleNames.JobSeeker)]
    public async Task<IActionResult> Seeker()
    {
        var seeker = await GetCurrentJobSeekerAsync();
        if (seeker is null)
        {
            return Forbid();
        }

        return View(await _dashboardService.GetSeekerDashboardAsync(seeker));
    }

    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Admin()
    {
        var model = await _dashboardService.GetAdminDashboardAsync();
        return View(model);
    }
}
