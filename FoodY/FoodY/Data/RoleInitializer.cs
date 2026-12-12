using Microsoft.AspNetCore.Identity;

namespace FoodY.Data
{
    public static class RoleInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roleNames = { "Admin", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                    if (!roleResult.Succeeded)
                    {
                        Console.Error.WriteLine($"RoleInitializer: failed to create role '{roleName}': {string.Join("; ", roleResult.Errors.Select(e => e.Description))}");
                    }
                }
            }

            var adminEmail = "admin@gmail.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var createResult = await userManager.CreateAsync(adminUser, "Admin@123");
                if (!createResult.Succeeded)
                {
                    Console.Error.WriteLine($"RoleInitializer: failed to create admin user: {string.Join("; ", createResult.Errors.Select(e => e.Description))}");
                    return;
                }
            }

            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                var addResult = await userManager.AddToRoleAsync(adminUser, "Admin");
                if (!addResult.Succeeded)
                {
                    Console.Error.WriteLine($"RoleInitializer: failed to add admin to role: {string.Join("; ", addResult.Errors.Select(e => e.Description))}");
                }
            }
        }
    }
}