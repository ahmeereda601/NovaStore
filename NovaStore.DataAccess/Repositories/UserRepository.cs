using Microsoft.AspNetCore.Identity;
using NovaStore.DataAccess.Models;

namespace NovaStore.DataAccess.Repositories;

public sealed class UserRepository(UserManager<ApplicationUser> userManager)
    : IUserRepository
{
    public Task<ApplicationUser?> FindByIdAsync(string id) =>
        userManager.FindByIdAsync(id);

    public Task<ApplicationUser?> FindByEmailAsync(string email) =>
        userManager.FindByEmailAsync(email);

    public Task<ApplicationUser?> FindByUserNameAsync(string userName) =>
        userManager.FindByNameAsync(userName);
}
