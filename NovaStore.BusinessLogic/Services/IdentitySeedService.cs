using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using NovaStore.DataAccess.Models;

namespace NovaStore.BusinessLogic.Services;

public sealed class IdentitySeedService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IConfiguration configuration)
{
    private static readonly string[] Roles = ["Admin", "User"];

    public async Task SeedAsync()
    {
        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                EnsureSucceeded(roleResult, $"Could not create the {role} role.");
            }
        }

        var admin = await userManager.FindByNameAsync("admin");
        if (admin is null)
        {
            var adminPassword = configuration["AdminSeedPassword"];
            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "Configure AdminSeedPassword through a secret provider before starting the application.");
            }

            admin = new ApplicationUser
            {
                UserName = "admin",
                FullName = "NovaStore Admin"
            };

            var userResult = await userManager.CreateAsync(admin, adminPassword);
            EnsureSucceeded(userResult, "Could not create the default Admin account.");
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
            EnsureSucceeded(roleResult, "Could not assign the Admin role to the default account.");
        }
    }

    private static void EnsureSucceeded(IdentityResult result, string message)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"{message} {string.Join(" ", result.Errors.Select(error => error.Description))}");
        }
    }
}
