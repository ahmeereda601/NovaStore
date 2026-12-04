using NovaStore.DataAccess.Models;

namespace NovaStore.DataAccess.Repositories;

public interface IUserRepository
{
    Task<ApplicationUser?> FindById(string id);

    Task<ApplicationUser?> FindByEmail(string email);

    Task<ApplicationUser?> FindByUserName(string userName);
}
