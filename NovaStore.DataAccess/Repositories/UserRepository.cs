using Microsoft.AspNetCore.Identity;
using NovaStore.DataAccess.Models;

namespace NovaStore.DataAccess.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserRepository(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<ApplicationUser?> FindById(string id) =>
        await _userManager.FindByIdAsync(id);

    public async Task<ApplicationUser?> FindByEmail(string email) =>
        await _userManager.FindByEmailAsync(email);

    public async Task<ApplicationUser?> FindByUserName(string userName) =>
        await _userManager.FindByNameAsync(userName);
}
