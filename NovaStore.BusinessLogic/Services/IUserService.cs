using Microsoft.AspNetCore.Identity;
using NovaStore.DataAccess.Models;
using NovaStore.DataAccess.ViewModels;

namespace NovaStore.BusinessLogic.Services;

public interface IUserService
{
    Task<(ApplicationUser? User, IdentityResult Result)> Register(RegisterInput input);

    Task<(ApplicationUser? User, SignInResult Result)> Login(LoginInput input);

    Task<ApplicationUser?> FindById(string id);

    Task<bool> IsInRole(ApplicationUser user, string role);

    Task<IdentityResult> UpdateProfile(ApplicationUser user, ProfileInput input);

    Task<bool> AddFavorite(string userId, int productId);

    Task<bool> RemoveFavorite(string userId, int productId);

    Task SignOut();
}
