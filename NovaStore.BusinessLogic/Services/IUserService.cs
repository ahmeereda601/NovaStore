using Microsoft.AspNetCore.Identity;
using NovaStore.DataAccess.Models;

namespace NovaStore.BusinessLogic.Services;

public interface IUserService
{
    Task<(ApplicationUser? User, IdentityResult Result)> RegisterAsync(RegisterInput input);

    Task<(ApplicationUser? User, SignInResult Result)> LoginAsync(LoginInput input);

    Task<ApplicationUser?> FindByIdAsync(string id);

    Task<bool> IsInRoleAsync(ApplicationUser user, string role);

    Task<IdentityResult> UpdateProfileAsync(ApplicationUser user, ProfileInput input);

    Task SignOutAsync();
}
