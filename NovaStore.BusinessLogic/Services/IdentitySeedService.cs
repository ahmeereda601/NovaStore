using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NovaStore.DataAccess.Models;

namespace NovaStore.BusinessLogic.Services;

public sealed class IdentitySeedService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IConfiguration configuration,
    ILogger<IdentitySeedService> logger,
    IStoreService store)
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
                logger.LogWarning(
                    "The default Admin account was not created because AdminSeedPassword is not configured.");
            }
            else
            {
                admin = new ApplicationUser
                {
                    UserName = "admin",
                    FullName = "NovaStore Admin"
                };

                var userResult = await userManager.CreateAsync(admin, adminPassword);
                EnsureSucceeded(userResult, "Could not create the default Admin account.");
            }
        }

        if (admin is not null && !await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
            EnsureSucceeded(roleResult, "Could not assign the Admin role to the default account.");
        }

        await MigrateLegacyAccountsAsync();
    }

    private async Task MigrateLegacyAccountsAsync()
    {
        foreach (var account in store.Accounts())
        {
            var user = await userManager.FindByEmailAsync(account.Email);
            if (user is null)
            {
                var baseName = account.Email.Split('@', 2)[0];
                if (string.IsNullOrWhiteSpace(baseName))
                    baseName = $"customer{account.Id}";

                var userName = baseName;
                var suffix = 0;
                while (await userManager.FindByNameAsync(userName) is not null)
                {
                    suffix++;
                    userName = $"{baseName}{account.Id}{suffix}";
                }

                user = new ApplicationUser
                {
                    UserName = userName,
                    Email = account.Email,
                    FullName = account.FullName,
                    PhoneNumber = account.Phone,
                    StoreAccountId = account.Id,
                    CreatedAt = account.CreatedAt,
                    PasswordHash = string.IsNullOrWhiteSpace(account.PasswordHash)
                        ? null
                        : account.PasswordHash
                };

                var createResult = await userManager.CreateAsync(user);
                EnsureSucceeded(createResult, $"Could not migrate account {account.Id}.");
            }
            else if (user.StoreAccountId != account.Id)
            {
                user.StoreAccountId = account.Id;
                var updateResult = await userManager.UpdateAsync(user);
                EnsureSucceeded(updateResult, $"Could not link account {account.Id}.");
            }

            if (!await userManager.IsInRoleAsync(user, "Admin") &&
                !await userManager.IsInRoleAsync(user, "User"))
            {
                var roleResult = await userManager.AddToRoleAsync(user, "User");
                EnsureSucceeded(roleResult, $"Could not assign the User role to account {account.Id}.");
            }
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
