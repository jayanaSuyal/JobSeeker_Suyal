using System.Diagnostics;
using JobSeeker_Suyal.Models;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.ViewModels;
using JobSeeker_Suyal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JobSeeker_Suyal.Controllers;

public class HomeController : BaseController
{
    private readonly IDashboardService _dashboardService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        UserManager<User> userManager,
        IDashboardService dashboardService,
        ILogger<HomeController> logger)
        : base(userManager)
    {
        _dashboardService = dashboardService;
        _logger = logger;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var model = await _dashboardService.GetHomeAsync();
        return View(model);
    }

    [AllowAnonymous]
    public IActionResult About() => View();

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Contact() => View(new ContactViewModel());

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Contact(ContactViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // A production build would queue this message or send an email. For the
        // assignment the enquiry is logged and acknowledged to the visitor.
        _logger.LogInformation(
            "Contact enquiry from {Email} ({Subject}): {Message}",
            model.Email,
            model.Subject,
            model.Message);

        TempData["Success"] = "Thanks for getting in touch. Our team replies within one working day.";
        return RedirectToAction(nameof(Contact));
    }

    [AllowAnonymous]
    public IActionResult Privacy() => View();

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [ActionName("StatusCode")]
    public IActionResult StatusCodePage(int code = 404)
    {
        Response.StatusCode = code;
        return View(code);
    }
}
