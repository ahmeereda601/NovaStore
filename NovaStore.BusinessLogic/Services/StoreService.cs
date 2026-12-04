using NovaStore.DataAccess.Models;
using NovaStore.DataAccess.Repositories;

namespace NovaStore.BusinessLogic.Services;

public sealed class StoreService(IStoreRepository repository) : IStoreService
{
    public List<CustomerAccount> Accounts() => repository.Accounts();

    public CustomerAccount? FindAccount(string email) =>
        repository.FindAccount(email);

    public CustomerAccount? FindAccount(int id) =>
        repository.FindAccount(id);

    public bool AddAccount(CustomerAccount account) =>
        repository.AddAccount(account);

    public bool UpdateAccount(CustomerAccount account) =>
        repository.UpdateAccount(account);

    public bool DeleteAccount(int id) =>
        repository.DeleteAccount(id);

    public bool AddFavorite(int accountId, int productId) =>
        repository.AddFavorite(accountId, productId);

    public bool RemoveFavorite(int accountId, int productId) =>
        repository.RemoveFavorite(accountId, productId);

    public List<Product> Products() => repository.Products().Select(WithReviewRating).ToList();

    public Product? Find(int id)
    {
        var product = repository.Find(id);
        return product is null ? null : WithReviewRating(product);
    }

    public void Upsert(Product item) => repository.Upsert(item);

    public void Delete(int id) => repository.Delete(id);

    public List<Category> Categories() => repository.Categories();

    public bool AddCategory(Category category) =>
        repository.AddCategory(category);

    public bool UpdateCategory(Category category) =>
        repository.UpdateCategory(category);

    public bool DeleteCategory(int id) =>
        repository.DeleteCategory(id);

    public List<Order> Orders() => repository.Orders();

    public void AddOrder(Order order) => repository.AddOrder(order);

    public void UpdateStatus(string id, string status) =>
        repository.UpdateStatus(id, status);

    public List<ProductReview> Reviews(int productId) => repository.Reviews(productId);

    public RatingSummary GetRatingSummary(int productId)
    {
        var reviews = repository.Reviews(productId);
        var counts = Enumerable.Range(1, 5).Select(star => reviews.Count(x => x.Rating == star)).ToArray();
        return new RatingSummary
        {
            Total = reviews.Count,
            Counts = counts,
            Average = reviews.Count == 0 ? 0 : Math.Round(reviews.Average(x => x.Rating), 1)
        };
    }

    public bool AddReview(int productId, int customerId, string customerName, ReviewInput input)
    {
        if (repository.Find(productId) is null || repository.FindAccount(customerId) is null ||
            input.Rating is < 1 or > 5 || string.IsNullOrWhiteSpace(input.Text) || input.Text.Trim().Length is < 3 or > 2000)
            return false;

        return repository.AddReview(new ProductReview
        {
            ProductId = productId,
            CustomerId = customerId,
            CustomerName = customerName.Trim(),
            Rating = input.Rating,
            Text = input.Text.Trim(),
            SubmittedAt = DateTime.UtcNow
        });
    }

    public bool AddHelpfulVote(int reviewId, int customerId) => repository.AddHelpfulVote(reviewId, customerId);

    private Product WithReviewRating(Product product)
    {
        var summary = GetRatingSummary(product.Id);
        product.Rating = summary.Average;
        return product;
    }
}
