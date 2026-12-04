using NovaStore.DataAccess.Models;

namespace NovaStore.DataAccess.Repositories;

public interface IUserRepository
{
    Task<ApplicationUser?> FindByIdAsync(string id);

    Task<ApplicationUser?> FindByEmailAsync(string email);

    Task<ApplicationUser?> FindByUserNameAsync(string userName);
}
