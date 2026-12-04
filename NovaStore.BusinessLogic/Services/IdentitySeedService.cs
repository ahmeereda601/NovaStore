using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NovaStore.DataAccess.Models;
using NovaStore.DataAccess.Legacy;

namespace NovaStore.BusinessLogic.Services;

public sealed class IdentitySeedService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;
    private readonly ILogger<IdentitySeedService> _logger;
    private readonly IStoreService _store;

    public IdentitySeedService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager,
        IConfiguration configuration, ILogger<IdentitySeedService> logger, IStoreService store)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _logger = logger;
        _store = store;
    }

    private static readonly string[] Roles = ["Admin", "User"];

    public async Task Seed()
    {
        foreach (var role in Roles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                var roleResult = await _roleManager.CreateAsync(new IdentityRole(role));
                EnsureSucceeded(roleResult, $"Could not create the {role} role.");
            }
        }

        var admin = await _userManager.FindByNameAsync("admin");
        if (admin is null)
        {
            var adminPassword = _configuration["AdminSeedPassword"];
            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                _logger.LogWarning(
                    "The default Admin account was not created because AdminSeedPassword is not configured.");
            }
            else
            {
                admin = new ApplicationUser
                {
                    UserName = "admin",
                    FullName = "NovaStore Admin"
                };

                var userResult = await _userManager.CreateAsync(admin, adminPassword);
                EnsureSucceeded(userResult, "Could not create the default Admin account.");
            }
        }

        if (admin is not null && !await _userManager.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await _userManager.AddToRoleAsync(admin, "Admin");
            EnsureSucceeded(roleResult, "Could not assign the Admin role to the default account.");
        }

        await MigrateLegacyAccounts();
    }

    private async Task MigrateLegacyAccounts()
    {
        var customerIds = new Dictionary<int, string>();

        foreach (var account in _store.LegacyAccounts())
        {
            var user = await _userManager.FindByEmailAsync(account.Email);
            user ??= await _userManager.Users
                .FirstOrDefaultAsync(existingUser => existingUser.LegacyCustomerId == account.Id);

            if (user is null)
            {
                var baseName = account.Email.Split('@', 2)[0];
                if (string.IsNullOrWhiteSpace(baseName))
                    baseName = $"customer{account.Id}";

                var userName = baseName;
                var suffix = 0;
                while (await _userManager.FindByNameAsync(userName) is not null)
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
                    LegacyCustomerId = account.Id,
                    FavoriteProductIds = account.FavoriteProductIds.ToList(),
                    CreatedAt = account.CreatedAt,
                    PasswordHash = string.IsNullOrWhiteSpace(account.PasswordHash)
                        ? null
                        : account.PasswordHash
                };

                var createResult = await _userManager.CreateAsync(user);
                EnsureSucceeded(createResult, $"Could not migrate account {account.Id}.");
            }
            else if (user.LegacyCustomerId != account.Id)
            {
                var linkedUser = await _userManager.Users
                    .FirstOrDefaultAsync(existingUser =>
                        existingUser.LegacyCustomerId == account.Id);

                if (linkedUser is not null && linkedUser.Id != user.Id)
                {
                    _logger.LogWarning(
                        "Could not link legacy account {AccountId}; it is already linked to another Identity user.",
                        account.Id);
                }
                else
                {
                    user.LegacyCustomerId = account.Id;
                    var updateResult = await _userManager.UpdateAsync(user);
                    EnsureSucceeded(updateResult, $"Could not link account {account.Id}.");
                }
            }

            if (user.FavoriteProductIds.Count == 0 && account.FavoriteProductIds.Count > 0)
            {
                user.FavoriteProductIds = account.FavoriteProductIds.ToList();
                var favoritesResult = await _userManager.UpdateAsync(user);
                EnsureSucceeded(favoritesResult, $"Could not migrate favorites for account {account.Id}.");
            }

            if (!await _userManager.IsInRoleAsync(user, "Admin") &&
                !await _userManager.IsInRoleAsync(user, "User"))
            {
                var roleResult = await _userManager.AddToRoleAsync(user, "User");
                EnsureSucceeded(roleResult, $"Could not assign the User role to account {account.Id}.");
            }

            customerIds[account.Id] = user.Id;
        }

        _store.MigrateLegacyCustomerIds(customerIds);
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
