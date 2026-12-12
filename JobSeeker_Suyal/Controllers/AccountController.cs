using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JobSeeker_Suyal.Controllers;

public class AccountController : BaseController
{
    private readonly SignInManager<User> _signInManager;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        ILogger<AccountController> logger)
        : base(userManager)
    {
        _signInManager = signInManager;
        _logger = logger;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard");
        }

        return View(new RegisterPageViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterSeeker(JobSeekerRegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return RegisterView(model, "seeker");
        }

        if (await UserManager.FindByEmailAsync(model.Email) is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "An account already uses this email address.");
            return RegisterView(model, "seeker");
        }

        var user = new JobSeeker
        {
            FullName = model.FullName.Trim(),
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            EmailConfirmed = true,
            Headline = model.Headline?.Trim(),
            Skills = model.Skills?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var created = await UserManager.CreateAsync(user, model.Password);
        if (!created.Succeeded)
        {
            AddErrors(created);
            return RegisterView(model, "seeker");
        }

        var roleResult = await UserManager.AddToRoleAsync(user, RoleNames.JobSeeker);
        if (!roleResult.Succeeded)
        {
            await UserManager.DeleteAsync(user);
            AddErrors(roleResult);
            return RegisterView(model, "seeker");
        }

        _logger.LogInformation("New job seeker registered: {Email}", user.Email);
        TempData["Success"] = "Your job seeker account is ready. Sign in to start applying.";
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterCompany(CompanyRegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return RegisterView(model, "company");
        }

        if (await UserManager.FindByEmailAsync(model.Email) is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "An account already uses this email address.");
            return RegisterView(model, "company");
        }

        var user = new Company
        {
            FullName = model.FullName.Trim(),
            CompanyName = model.CompanyName.Trim(),
            Location = model.Location.Trim(),
            Website = string.IsNullOrWhiteSpace(model.Website) ? null : model.Website.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            EmailConfirmed = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var created = await UserManager.CreateAsync(user, model.Password);
        if (!created.Succeeded)
        {
            AddErrors(created);
            return RegisterView(model, "company");
        }

        var roleResult = await UserManager.AddToRoleAsync(user, RoleNames.Company);
        if (!roleResult.Succeeded)
        {
            await UserManager.DeleteAsync(user);
            AddErrors(roleResult);
            return RegisterView(model, "company");
        }

        _logger.LogInformation("New company registered: {Email}", user.Email);
        TempData["Success"] = "Your company account is ready. Sign in to publish your first vacancy.";
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard");
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await UserManager.FindByEmailAsync(model.Email.Trim());

        // The same message is used for an unknown email, a wrong password and an
        // inactive account so an attacker cannot discover which accounts exist.
        if (user is null || !user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            user.LastLoginAt = DateTime.UtcNow;
            await UserManager.UpdateAsync(user);

            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToDashboard(user);
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Too many failed attempts. Try again in 10 minutes.");
        }
        else
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
        }

        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        TempData["Success"] = "You have been signed out.";
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    private IActionResult RegisterView(object postedModel, string tab)
    {
        var page = new RegisterPageViewModel { ActiveTab = tab };

        if (postedModel is JobSeekerRegisterViewModel seeker)
        {
            page.Seeker = seeker;
        }
        else if (postedModel is CompanyRegisterViewModel company)
        {
            page.Company = company;
        }

        return View("Register", page);
    }

    private void AddErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}
