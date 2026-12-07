using Microsoft.EntityFrameworkCore;
using NovaStore.DataAccess;
using NovaStore.DataAccess.Repositories;

namespace NovaStore.BusinessLogic.Services;

public sealed class StoreDataSeedService
{
    private readonly ApplicationDbContext _db;
    private readonly JsonStoreRepository _legacyData;

    private static readonly Dictionary<int, (decimal Price, decimal OldPrice)> EgyptianPrices = new()
    {
        [1] = (7950.00m, 10450.00m),
        [2] = (4150.00m, 5550.00m),
        [3] = (3850.00m, 5050.00m),
        [4] = (3100.00m, 4150.00m),
        [5] = (18000.00m, 20950.00m),
        [6] = (6550.00m, 8650.00m),
        [7] = (9950.00m, 12950.00m),
        [8] = (2200.00m, 3050.00m),
        [9] = (5000.00m, 6700.00m),
        [10] = (2100.00m, 2850.00m),
        [11] = (2950.00m, 4150.00m),
        [12] = (4600.00m, 6250.00m),
        [13] = (63750.00m, 69550.00m),
        [14] = (66650.00m, 75350.00m),
        [15] = (39400.00m, 43450.00m),
        [16] = (26050.00m, 30700.00m),
        [17] = (52150.00m, 57950.00m),
        [18] = (30700.00m, 34750.00m),
        [19] = (55050.00m, 63750.00m),
        [20] = (34150.00m, 37650.00m),
        [21] = (80950.00m, 91750.00m),
        [22] = (53950.00m, 62050.00m),
        [23] = (74200.00m, 82450.00m),
        [24] = (20850.00m, 24650.00m),
        [25] = (1600.00m, 2000.00m),
        [26] = (2400.00m, 3000.00m),
        [27] = (65950.00m, 74200.00m),
        [28] = (35050.00m, 39350.00m),
        [29] = (9600.00m, 11700.00m),
        [30] = (5850.00m, 7500.00m),
        [31] = (6250.00m, 7950.00m),
        [32] = (5400.00m, 6700.00m),
        [33] = (12550.00m, 15100.00m),
        [34] = (10450.00m, 12550.00m),
        [35] = (11150.00m, 13150.00m),
        [36] = (3550.00m, 4750.00m),
        [37] = (13950.00m, 15950.00m),
        [38] = (7550.00m, 9550.00m),
        [39] = (9150.00m, 10750.00m),
        [40] = (4750.00m, 5950.00m),
        [41] = (32150.00m, 36750.00m),
        [42] = (29850.00m, 34450.00m),
        [43] = (54950.00m, 64950.00m),
        [44] = (2400.00m, 3050.00m),
        [45] = (1300.00m, 1750.00m),
        [46] = (1100.00m, 1450.00m),
        [47] = (8750.00m, 10750.00m),
        [48] = (13150.00m, 15950.00m),
        [49] = (5950.00m, 7550.00m),
        [50] = (4750.00m, 5950.00m),
        [51] = (6750.00m, 7950.00m),
        [52] = (3950.00m, 5150.00m),
        [53] = (2150.00m, 2750.00m),
        [54] = (1950.00m, 2600.00m),
        [55] = (10400.00m, 12550.00m),
        [56] = (3550.00m, 4650.00m),
        [57] = (5000.00m, 6450.00m),
        [58] = (1600.00m, 2100.00m),
        [59] = (2500.00m, 3200.00m),
        [60] = (1750.00m, 2300.00m),
        [61] = (3900.00m, 5000.00m),
        [62] = (6800.00m, 8600.00m),
        [63] = (7450.00m, 9550.00m),
        [64] = (2650.00m, 3450.00m),
        [65] = (2050.00m, 2550.00m),
        [66] = (850.00m, 1150.00m),
        [67] = (2800.00m, 3600.00m),
        [68] = (5950.00m, 7750.00m),
        [69] = (2200.00m, 2850.00m),
        [70] = (3550.00m, 4450.00m),
        [71] = (3900.00m, 4950.00m),
        [72] = (5050.00m, 6100.00m),
        [73] = (5750.00m, 7150.00m),
        [74] = (4600.00m, 5600.00m),
        [75] = (4200.00m, 5250.00m),
        [76] = (2300.00m, 2900.00m),
        [77] = (1200.00m, 1550.00m),
        [78] = (2450.00m, 3150.00m),
        [79] = (1400.00m, 1800.00m),
        [80] = (850.00m, 1100.00m),
        [81] = (650.00m, 800.00m),
        [82] = (600.00m, 750.00m),
        [83] = (2200.00m, 2750.00m),
        [84] = (1600.00m, 2050.00m),
        [85] = (900.00m, 1200.00m),
        [86] = (800.00m, 1000.00m),
        [87] = (13700.00m, 15950.00m),
        [88] = (1800.00m, 2300.00m),
        [89] = (600.00m, 800.00m),
        [90] = (1950.00m, 2500.00m),
        [91] = (2600.00m, 3350.00m),
        [92] = (3100.00m, 4050.00m),
        [93] = (4150.00m, 5200.00m),
        [94] = (9750.00m, 12200.00m),
        [95] = (1700.00m, 2250.00m),
        [96] = (5200.00m, 6250.00m),
        [97] = (2400.00m, 3100.00m),
        [98] = (3300.00m, 4150.00m),
        [99] = (550.00m, 700.00m),
        [100] = (800.00m, 1000.00m),
        [101] = (1050.00m, 1300.00m),
        [102] = (1200.00m, 1500.00m),
        [103] = (900.00m, 1150.00m),
        [104] = (700.00m, 900.00m),
        [105] = (26200.00m, 31450.00m),
        [106] = (8000.00m, 9750.00m),
        [107] = (20950.00m, 24450.00m),
        [108] = (6600.00m, 8350.00m),
        [109] = (10100.00m, 12200.00m),
        [110] = (7650.00m, 9400.00m),
        [111] = (1350.00m, 1800.00m),
        [112] = (1250.00m, 1600.00m),
        [113] = (1500.00m, 1950.00m),
        [114] = (1900.00m, 2450.00m),
        [115] = (2650.00m, 3350.00m),
        [116] = (1300.00m, 1650.00m),
    };

    public StoreDataSeedService(ApplicationDbContext db, JsonStoreRepository legacyData)
    {
        _db = db;
        _legacyData = legacyData;
    }

    public void Seed()
    {
        SeedProducts();
        UpdateProductPrices();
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

    private void UpdateProductPrices()
    {
        var productIds = EgyptianPrices.Keys.ToArray();
        var products = _db.Products
            .Where(product => productIds.Contains(product.Id))
            .ToList();

        var hasChanges = false;

        foreach (var product in products)
        {
            var newPrice = EgyptianPrices[product.Id];

            if (product.Price == newPrice.Price && product.OldPrice == newPrice.OldPrice)
                continue;

            product.Price = newPrice.Price;
            product.OldPrice = newPrice.OldPrice;
            hasChanges = true;
        }

        if (hasChanges)
            _db.SaveChanges();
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
