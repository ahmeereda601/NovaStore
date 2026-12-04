using Microsoft.AspNetCore.Identity;
using NovaStore.DataAccess.Models;

namespace NovaStore.DataAccess.Repositories;

public sealed class UserRepository(UserManager<ApplicationUser> userManager)
    : IUserRepository
{
    public Task<ApplicationUser?> FindById(string id) =>
        userManager.FindByIdAsync(id);

    public Task<ApplicationUser?> FindByEmail(string email) =>
        userManager.FindByEmailAsync(email);

    public Task<ApplicationUser?> FindByUserName(string userName) =>
        userManager.FindByNameAsync(userName);
}
