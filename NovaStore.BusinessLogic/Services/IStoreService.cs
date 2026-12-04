using NovaStore.DataAccess.Models;

namespace NovaStore.BusinessLogic.Services;

public interface IStoreService
{
    List<CustomerAccount> Accounts();
    CustomerAccount? FindAccount(string email);
    CustomerAccount? FindAccount(int id);
    bool AddAccount(CustomerAccount account);
    bool UpdateAccount(CustomerAccount account);
    bool DeleteAccount(int id);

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

    bool AddFavorite(int accountId, int productId);
    bool RemoveFavorite(int accountId, int productId);

    List<ProductReview> Reviews(int productId);
    RatingSummary GetRatingSummary(int productId);
    bool AddReview(int productId, int customerId, string customerName, ReviewInput input);
    bool AddHelpfulVote(int reviewId, int customerId);
}
