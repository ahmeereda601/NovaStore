using NovaStore.DataAccess.Models;
using NovaStore.DataAccess.Legacy;
using NovaStore.DataAccess.Reviews;
using NovaStore.DataAccess.Repositories;
using NovaStore.DataAccess.ViewModels;

namespace NovaStore.BusinessLogic.Services;

public sealed class StoreService : IStoreService
{
    private readonly IStoreRepository _repository;

    public StoreService(IStoreRepository repository)
    {
        _repository = repository;
    }

    public List<LegacyCustomerAccount> LegacyAccounts() => _repository.LegacyAccounts();

    public void MigrateLegacyCustomerIds(IReadOnlyDictionary<int, string> customerIds) =>
        _repository.MigrateLegacyCustomerIds(customerIds);

    public List<Product> Products() => _repository.Products().Select(WithReviewRating).ToList();

    public Product? Find(int id)
    {
        var product = _repository.Find(id);
        return product is null ? null : WithReviewRating(product);
    }

    public void Upsert(Product item) => _repository.Upsert(item);

    public void Delete(int id) => _repository.Delete(id);

    public Cart? CartForUser(string userId) => _repository.CartForUser(userId);

    public void SaveCart(string userId, Cart cart) => _repository.SaveCart(userId, cart);

    public List<Category> Categories() => _repository.Categories();

    public bool AddCategory(Category category) =>
        _repository.AddCategory(category);

    public bool UpdateCategory(Category category) =>
        _repository.UpdateCategory(category);

    public bool DeleteCategory(int id) =>
        _repository.DeleteCategory(id);

    public List<Order> Orders() => _repository.Orders();

    public void AddOrder(Order order) => _repository.AddOrder(order);

    public void UpdateStatus(string id, string status) =>
        _repository.UpdateStatus(id, status);

    public List<ProductReview> Reviews(int productId) => _repository.Reviews(productId);

    public RatingSummary GetRatingSummary(int productId)
    {
        var reviews = _repository.Reviews(productId);
        var counts = Enumerable.Range(1, 5).Select(star => reviews.Count(x => x.Rating == star)).ToArray();
        return new RatingSummary
        {
            Total = reviews.Count,
            Counts = counts,
            Average = reviews.Count == 0 ? 0 : Math.Round(reviews.Average(x => x.Rating), 1)
        };
    }

    public bool AddReview(int productId, string customerId, string customerName, ReviewInput input)
    {
        if (_repository.Find(productId) is null || string.IsNullOrWhiteSpace(customerId) ||
            input.Rating is < 1 or > 5 || string.IsNullOrWhiteSpace(input.Text) || input.Text.Trim().Length is < 3 or > 2000)
            return false;

        return _repository.AddReview(new ProductReview
        {
            ProductId = productId,
            CustomerId = customerId,
            CustomerName = customerName.Trim(),
            Rating = input.Rating,
            Text = input.Text.Trim(),
            SubmittedAt = DateTime.UtcNow
        });
    }

    public bool AddHelpfulVote(int reviewId, string customerId) => _repository.AddHelpfulVote(reviewId, customerId);

    private Product WithReviewRating(Product product)
    {
        var summary = GetRatingSummary(product.Id);
        product.Rating = summary.Average;
        return product;
    }
}
