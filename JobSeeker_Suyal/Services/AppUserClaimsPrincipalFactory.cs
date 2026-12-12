using System.Security.Claims;
using JobSeeker_Suyal.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace JobSeeker_Suyal.Services;

/// <summary>
/// Adds the user's display name and account type to the cookie so the layout can
/// render the correct navigation without an extra database read on every request.
/// </summary>
public class AppUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<User, IdentityRole>
{
    public AppUserClaimsPrincipalFactory(
        UserManager<User> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<IdentityOptions> options)
        : base(userManager, roleManager, options)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(User user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim("FullName", user.FullName));
        identity.AddClaim(new Claim("DisplayName", user.GetDisplayName()));
        identity.AddClaim(new Claim("AccountType", user.AccountType));
        return identity;
    }
}
