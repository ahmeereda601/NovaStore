using Microsoft.EntityFrameworkCore;
using NovaStore.DataAccess.Legacy;
using NovaStore.DataAccess.Models;
using NovaStore.DataAccess.Reviews;

namespace NovaStore.DataAccess.Repositories;

public sealed class EfStoreRepository : IStoreRepository
{
    private readonly ApplicationDbContext _db;
    private readonly JsonStoreRepository _legacyData;

    public EfStoreRepository(ApplicationDbContext db, JsonStoreRepository legacyData)
    {
        _db = db;
        _legacyData = legacyData;
    }

    public List<LegacyCustomerAccount> LegacyAccounts() =>
        _legacyData.LegacyAccounts();

    public void MigrateLegacyCustomerIds(IReadOnlyDictionary<int, string> customerIds) =>
        _legacyData.MigrateLegacyCustomerIds(customerIds);

    public List<Product> Products() =>
        _db.Products.AsNoTracking().OrderBy(product => product.Id).ToList();

    public Product? Find(int id) =>
        _db.Products.Find(id);

    public void Upsert(Product item)
    {
        if (item.Id == 0)
        {
            _db.Products.Add(item);
        }
        else
        {
            var existing = _db.Products.Find(item.Id);

            if (existing is null)
                _db.Products.Add(item);
            else
            {
                _db.Entry(existing).CurrentValues.SetValues(item);
                item = existing;
            }
        }

        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var product = _db.Products.Find(id);
        if (product is null)
            return;

        var cartItems = _db.CartItems.Where(item => item.ProductId == id);
        _db.CartItems.RemoveRange(cartItems);
        _db.Products.Remove(product);
        _db.SaveChanges();
    }

    public Cart? CartForUser(string userId) =>
        _db.Carts.AsNoTracking()
            .Include(cart => cart.Items)
            .FirstOrDefault(cart => cart.UserId == userId);

    public void SaveCart(string userId, Cart cart)
    {
        var existing = _db.Carts
            .Include(savedCart => savedCart.Items)
            .FirstOrDefault(savedCart => savedCart.UserId == userId);

        if (existing is null)
        {
            cart.UserId = userId;
            cart.Items = cart.Items
                .GroupBy(item => item.ProductId)
                .Select(group => new CartItem
                {
                    ProductId = group.Key,
                    Quantity = group.Sum(item => item.Quantity)
                })
                .ToList();
            _db.Carts.Add(cart);
        }
        else
        {
            var items = cart.Items
                .GroupBy(item => item.ProductId)
                .Select(group => new CartItem
                {
                    ProductId = group.Key,
                    Quantity = group.Sum(item => item.Quantity)
                })
                .ToList();

            foreach (var savedItem in existing.Items.ToList())
            {
                var updatedItem = items.FirstOrDefault(item =>
                    item.ProductId == savedItem.ProductId);

                if (updatedItem is null)
                    existing.Items.Remove(savedItem);
                else
                {
                    savedItem.Quantity = updatedItem.Quantity;
                    items.Remove(updatedItem);
                }
            }

            foreach (var newItem in items)
                existing.Items.Add(newItem);
        }

        _db.SaveChanges();
    }

    public List<Category> Categories() =>
        _db.Categories.AsNoTracking().OrderBy(category => category.Name).ToList();

    public bool AddCategory(Category category)
    {
        if (_db.Categories.Any(existing => existing.Name == category.Name))
            return false;

        _db.Categories.Add(category);
        _db.SaveChanges();
        return true;
    }

    public bool UpdateCategory(Category category)
    {
        if (_db.Categories.Any(existing =>
                existing.Id != category.Id && existing.Name == category.Name))
            return false;

        var existing = _db.Categories.Find(category.Id);
        if (existing is null)
            return false;

        var oldName = existing.Name;
        existing.Name = category.Name;
        existing.Description = category.Description;

        foreach (var product in _db.Products.Where(product => product.Category == oldName))
            product.Category = category.Name;

        _db.SaveChanges();
        return true;
    }

    public bool DeleteCategory(int id)
    {
        var category = _db.Categories.Find(id);
        if (category is null ||
            _db.Products.Any(product => product.Category == category.Name))
            return false;

        _db.Categories.Remove(category);
        _db.SaveChanges();
        return true;
    }

    public List<Order> Orders() =>
        _db.Orders.AsNoTracking()
            .Include(order => order.Items)
            .OrderByDescending(order => order.CreatedAt)
            .ToList();

    public void AddOrder(Order order)
    {
        _db.Orders.Add(order);
        _db.SaveChanges();
    }

    public void UpdateStatus(string id, string status)
    {
        var order = _db.Orders.Find(id);
        if (order is null)
            return;

        order.Status = status;
        _db.SaveChanges();
    }

    public List<ProductReview> Reviews(int productId) =>
        _legacyData.Reviews(productId);

    public bool AddReview(ProductReview review) =>
        _db.Products.Any(product => product.Id == review.ProductId) &&
        _legacyData.AddReview(review);

    public bool AddHelpfulVote(int reviewId, string customerId) =>
        _legacyData.AddHelpfulVote(reviewId, customerId);
}
