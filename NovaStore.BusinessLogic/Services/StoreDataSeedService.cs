using Microsoft.EntityFrameworkCore;
using NovaStore.DataAccess;
using NovaStore.DataAccess.Repositories;

namespace NovaStore.BusinessLogic.Services;

public sealed class StoreDataSeedService
{
    private readonly ApplicationDbContext _db;
    private readonly JsonStoreRepository _legacyData;

    public StoreDataSeedService(ApplicationDbContext db, JsonStoreRepository legacyData)
    {
        _db = db;
        _legacyData = legacyData;
    }

    public void Seed()
    {
        SeedProducts();
        SeedCategories();
        SeedOrders();
    }

    private void SeedProducts()
    {
        if (_db.Products.Any())
            return;

        var products = _legacyData.Products();
        if (products.Count == 0)
            return;

        SeedWithIdentityInsert("Products", () =>
        {
            _db.Products.AddRange(products);
            _db.SaveChanges();
        });
    }

    private void SeedCategories()
    {
        if (_db.Categories.Any())
            return;

        var categories = _legacyData.Categories();
        if (categories.Count == 0)
            return;

        SeedWithIdentityInsert("Categories", () =>
        {
            _db.Categories.AddRange(categories);
            _db.SaveChanges();
        });
    }

    private void SeedOrders()
    {
        if (_db.Orders.Any())
            return;

        var orders = _legacyData.Orders();
        if (orders.Count == 0)
            return;

        _db.Orders.AddRange(orders);
        _db.SaveChanges();
    }

    private void SeedWithIdentityInsert(string table, Action seed)
    {
        var connection = _db.Database.GetDbConnection();
        var shouldClose = connection.State != System.Data.ConnectionState.Open;
        if (shouldClose)
            _db.Database.OpenConnection();

        try
        {
            var enableIdentityInsert = table switch
            {
                "Products" => "SET IDENTITY_INSERT [Products] ON",
                "Categories" => "SET IDENTITY_INSERT [Categories] ON",
                _ => throw new ArgumentOutOfRangeException(nameof(table))
            };
            var disableIdentityInsert = table switch
            {
                "Products" => "SET IDENTITY_INSERT [Products] OFF",
                "Categories" => "SET IDENTITY_INSERT [Categories] OFF",
                _ => throw new ArgumentOutOfRangeException(nameof(table))
            };

            _db.Database.ExecuteSqlRaw(enableIdentityInsert);
            seed();
            _db.Database.ExecuteSqlRaw(disableIdentityInsert);
        }
        finally
        {
            if (shouldClose)
                _db.Database.CloseConnection();
        }
    }
}
