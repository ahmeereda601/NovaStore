using NovaStore.DataAccess.Models;
using NovaStore.DataAccess.Legacy;
using NovaStore.DataAccess.Reviews;

namespace NovaStore.DataAccess.Repositories;

public interface IStoreRepository
{
    List<LegacyCustomerAccount> Accounts();
    LegacyCustomerAccount? FindAccount(string email);
    LegacyCustomerAccount? FindAccount(int id);
    bool AddAccount(LegacyCustomerAccount account);
    bool UpdateAccount(LegacyCustomerAccount account);
    bool DeleteAccount(int id);

    bool AddFavorite(int accountId, int productId);
    bool RemoveFavorite(int accountId, int productId);

    List<Product> Products();
    Product? Find(int id);
    void Upsert(Product item);
    void Delete(int id);

    List<Category> Categories();
    bool AddCategory(Category category);
    bool UpdateCategory(Category category);
    bool DeleteCategory(int id);

    List<Order> Orders();
    void AddOrder(Order order);
    void UpdateStatus(string id, string status);

    List<ProductReview> Reviews(int productId);
    bool AddReview(ProductReview review);
    bool AddHelpfulVote(int reviewId, int customerId);
}
