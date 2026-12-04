using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NovaStore.DataAccess.Models;
using NovaStore.DataAccess.Repositories;

namespace NovaStore.BusinessLogic.Services;

public sealed class UserService(
    IUserRepository users,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IStoreService store) : IUserService
{
    public async Task<(ApplicationUser? User, IdentityResult Result)> RegisterAsync(
        RegisterInput input)
    {
        var userName = input.UserName.Trim();
        var email = input.Email.Trim();

        if (await users.FindByUserNameAsync(userName) is not null)
            return (null, Failed("DuplicateUserName", "That username is already in use."));

        if (await users.FindByEmailAsync(email) is not null || store.FindAccount(email) is not null)
            return (null, Failed("DuplicateEmail", "That email address is already registered."));

        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            FullName = input.FullName.Trim(),
            PhoneNumber = input.Phone.Trim()
        };

        IdentityResult createResult;
        try
        {
            createResult = await userManager.CreateAsync(user, input.Password);
        }
        catch (DbUpdateException)
        {
            if (await users.FindByUserNameAsync(userName) is not null)
                return (null, Failed("DuplicateUserName", "That username is already in use."));
            if (await users.FindByEmailAsync(email) is not null)
                return (null, Failed("DuplicateEmail", "That email address is already registered."));
            throw;
        }
        if (!createResult.Succeeded)
            return (null, createResult);

        var roleResult = await userManager.AddToRoleAsync(user, "User");
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            return (null, roleResult);
        }

        var account = new CustomerAccount
        {
            FullName = user.FullName,
            Email = email,
            Phone = input.Phone.Trim()
        };

        if (!store.AddAccount(account))
        {
            await userManager.DeleteAsync(user);
            return (null, Failed("DuplicateEmail", "That email address is already registered."));
        }

        user.StoreAccountId = account.Id;
        var linkResult = await userManager.UpdateAsync(user);
        if (!linkResult.Succeeded)
        {
            store.DeleteAccount(account.Id);
            await userManager.DeleteAsync(user);
            return (null, linkResult);
        }

        await signInManager.SignInAsync(user, isPersistent: false);
        return (user, IdentityResult.Success);
    }

    public async Task<(ApplicationUser? User, SignInResult Result)> LoginAsync(
        LoginInput input)
    {
        var login = input.UserNameOrEmail.Trim();
        var user = login.Contains('@')
            ? await users.FindByEmailAsync(login)
            : await users.FindByUserNameAsync(login);

        if (user is null)
            return (null, SignInResult.Failed);

        var passwordResult = await signInManager.CheckPasswordSignInAsync(
            user,
            input.Password,
            lockoutOnFailure: true);
        if (!passwordResult.Succeeded)
            return (null, passwordResult);

        var assignedRole = await userManager.IsInRoleAsync(user, input.AccountType);
        if (!assignedRole)
            return (null, SignInResult.Failed);

        await signInManager.SignInAsync(user, input.RememberMe);
        return (user, SignInResult.Success);
    }

    public Task<ApplicationUser?> FindByIdAsync(string id) =>
        users.FindByIdAsync(id);

    public Task<bool> IsInRoleAsync(ApplicationUser user, string role) =>
        userManager.IsInRoleAsync(user, role);

    public async Task<IdentityResult> UpdateProfileAsync(
        ApplicationUser user,
        ProfileInput input)
    {
        var email = input.Email.Trim();
        var existingUser = await users.FindByEmailAsync(email);
        if (existingUser is not null && existingUser.Id != user.Id)
            return Failed("DuplicateEmail", "That email address is already used by another account.");

        var account = user.StoreAccountId is int accountId
            ? store.FindAccount(accountId)
            : null;
        var existingAccount = store.FindAccount(email);
        if (existingAccount is not null && existingAccount.Id != account?.Id)
            return Failed("DuplicateEmail", "That email address is already used by another account.");

        if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            IdentityResult emailResult;
            try
            {
                emailResult = await userManager.SetEmailAsync(user, email);
            }
            catch (DbUpdateException)
            {
                var conflictingUser = await users.FindByEmailAsync(email);
                if (conflictingUser is not null && conflictingUser.Id != user.Id)
                    return Failed("DuplicateEmail", "That email address is already used by another account.");
                throw;
            }
            if (!emailResult.Succeeded)
                return emailResult;
        }

        user.FullName = input.FullName.Trim();
        var phoneResult = await userManager.SetPhoneNumberAsync(user, input.Phone.Trim());
        if (!phoneResult.Succeeded)
            return phoneResult;

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
            return updateResult;

        if (account is not null)
        {
            account.FullName = user.FullName;
            account.Email = email;
            account.Phone = input.Phone.Trim();
            if (!store.UpdateAccount(account))
                return Failed("DuplicateEmail", "That email address is already used by another account.");
        }

        await signInManager.RefreshSignInAsync(user);
        return IdentityResult.Success;
    }

    public Task SignOutAsync() => signInManager.SignOutAsync();

    private static IdentityResult Failed(string code, string description) =>
        IdentityResult.Failed(new IdentityError { Code = code, Description = description });
}
