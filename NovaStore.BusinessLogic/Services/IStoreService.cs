using NovaStore.DataAccess.Models;
using NovaStore.DataAccess.Legacy;
using NovaStore.DataAccess.Reviews;
using NovaStore.DataAccess.ViewModels;

namespace NovaStore.BusinessLogic.Services;

public interface IStoreService
{
    List<LegacyCustomerAccount> LegacyAccounts();
    void MigrateLegacyCustomerIds(IReadOnlyDictionary<int, string> customerIds);

    List<Product> Products();
    Product? Find(int id);
    void Upsert(Product item);
    void Delete(int id);

    Cart? CartForUser(string userId);
    void SaveCart(string userId, Cart cart);

    List<Category> Categories();
    bool AddCategory(Category category);
    bool UpdateCategory(Category category);
    bool DeleteCategory(int id);

    List<Order> Orders();
    void AddOrder(Order order);
    void UpdateStatus(string id, string status);

    List<ProductReview> Reviews(int productId);
    RatingSummary GetRatingSummary(int productId);
    bool AddReview(int productId, string customerId, string customerName, ReviewInput input);
    bool AddHelpfulVote(int reviewId, string customerId);
}
