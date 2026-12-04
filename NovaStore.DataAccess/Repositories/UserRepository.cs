using Microsoft.AspNetCore.Identity;
using NovaStore.DataAccess.Models;

namespace NovaStore.DataAccess.Repositories;

public sealed class UserRepository(UserManager<ApplicationUser> userManager)
    : IUserRepository
{
    public async Task<ApplicationUser?> FindById(string id) =>
        await userManager.FindByIdAsync(id);

    public async Task<ApplicationUser?> FindByEmail(string email) =>
        await userManager.FindByEmailAsync(email);

    public async Task<ApplicationUser?> FindByUserName(string userName) =>
        await userManager.FindByNameAsync(userName);
}
