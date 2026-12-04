using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NovaStore.DataAccess.Models;
using NovaStore.DataAccess.Repositories;
using NovaStore.DataAccess.ViewModels;

namespace NovaStore.BusinessLogic.Services;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IStoreService _store;

    public UserService(IUserRepository users, UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager, IStoreService store)
    {
        _users = users;
        _userManager = userManager;
        _signInManager = signInManager;
        _store = store;
    }

    public async Task<(ApplicationUser? User, IdentityResult Result)> Register(RegisterInput input)
    {
        var userName = input.UserName.Trim();
        var email = input.Email.Trim();

        if (await _users.FindByEmail(email) is not null)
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
            createResult = await _userManager.CreateAsync(user, input.Password);
        }
        catch (DbUpdateException)
        {
            if (await _users.FindByUserName(userName) is not null)
                return (null, Failed("DuplicateUserName", "That username is already in use."));
            if (await _users.FindByEmail(email) is not null)
                return (null, Failed("DuplicateEmail", "That email address is already registered."));
            throw;
        }
        if (!createResult.Succeeded)
            return (null, createResult);

        var roleResult = await _userManager.AddToRoleAsync(user, "User");
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return (null, roleResult);
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return (user, IdentityResult.Success);
    }

    public async Task<(ApplicationUser? User, SignInResult Result)> Login(LoginInput input)
    {
        var login = input.UserNameOrEmail.Trim();
        var user = login.Contains('@')
            ? await _users.FindByEmail(login)
            : await _users.FindByUserName(login);

        if (user is null)
            return (null, SignInResult.Failed);

        var passwordResult = await _signInManager.CheckPasswordSignInAsync(
            user,
            input.Password,
            lockoutOnFailure: true);
        if (!passwordResult.Succeeded)
            return (null, passwordResult);

        var assignedRole = await _userManager.IsInRoleAsync(user, input.AccountType);
        if (!assignedRole)
            return (null, SignInResult.Failed);

        await _signInManager.SignInAsync(user, input.RememberMe);
        return (user, SignInResult.Success);
    }

    public async Task<ApplicationUser?> FindById(string id) =>
        await _users.FindById(id);

    public async Task<bool> IsInRole(ApplicationUser user, string role) =>
        await _userManager.IsInRoleAsync(user, role);

    public async Task<IdentityResult> UpdateProfile(ApplicationUser user, ProfileInput input)
    {
        var email = input.Email.Trim();
        var existingUser = await _users.FindByEmail(email);
        if (existingUser is not null && existingUser.Id != user.Id)
            return Failed("DuplicateEmail", "That email address is already used by another account.");

        if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            IdentityResult emailResult;
            try
            {
                emailResult = await _userManager.SetEmailAsync(user, email);
            }
            catch (DbUpdateException)
            {
                var conflictingUser = await _users.FindByEmail(email);
                if (conflictingUser is not null && conflictingUser.Id != user.Id)
                    return Failed("DuplicateEmail", "That email address is already used by another account.");
                throw;
            }
            if (!emailResult.Succeeded)
                return emailResult;
        }

        user.FullName = input.FullName.Trim();
        user.Address = input.Address?.Trim();
        user.City = input.City?.Trim();
        var phoneResult = await _userManager.SetPhoneNumberAsync(user, input.Phone.Trim());
        if (!phoneResult.Succeeded)
            return phoneResult;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
            return updateResult;

        await _signInManager.RefreshSignInAsync(user);
        return IdentityResult.Success;
    }

    public async Task<bool> AddFavorite(string userId, int productId)
    {
        if (_store.Find(productId) is null)
            return false;

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return false;

        if (user.FavoriteProductIds.Contains(productId))
            return true;

        user.FavoriteProductIds = user.FavoriteProductIds.Append(productId).ToList();
        return (await _userManager.UpdateAsync(user)).Succeeded;
    }

    public async Task<bool> RemoveFavorite(string userId, int productId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return false;

        user.FavoriteProductIds = user.FavoriteProductIds
            .Where(favoriteId => favoriteId != productId)
            .ToList();
        return (await _userManager.UpdateAsync(user)).Succeeded;
    }

    public async Task SignOut() =>
        await _signInManager.SignOutAsync();

    private static IdentityResult Failed(string code, string description) =>
        IdentityResult.Failed(new IdentityError { Code = code, Description = description });
}
