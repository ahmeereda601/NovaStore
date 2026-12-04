using System.Text.Json;
using NovaStore.DataAccess.Models;
using NovaStore.DataAccess.Reviews;
using NovaStore.DataAccess.Serialization;

namespace NovaStore.DataAccess.Repositories;

public class JsonStoreRepository
{
    readonly object gate = new();
    readonly string folder = Path.Combine(AppContext.BaseDirectory, "App_Data");

    readonly JsonSerializerOptions opts = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public JsonStoreRepository()
    {
        opts.Converters.Add(new FlexibleStringJsonConverter());
        Directory.CreateDirectory(folder);

        var legacy = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "bin", "Debug", "net10.0", "App_Data")
        );

        foreach (var name in new[]
        {
            "products.json",
            "orders.json",
            "accounts.json",
            "categories.json",
            "reviews.json"
        })
        {
            var target = Path.Combine(folder, name);
            var source = Path.Combine(legacy, name);

            if (!File.Exists(target) && File.Exists(source))
                File.Copy(source, target);
        }

        if (!File.Exists(Path.Combine(folder, "products.json")))
            Save("products.json", Seed());

        // Add the seven new products without duplicating existing products.
        var products = Products();
        Console.WriteLine($"DEBUG: Repository loaded {products.Count} products from {Path.Combine(folder, "products.json")}");

        // Migrate the obsolete generic Home category without changing product identities or data.
        var productsChanged = false;
        foreach (var product in products)
        {
            var category = product.Category.Trim();
            var migratedCategory = category.Equals("Home", StringComparison.OrdinalIgnoreCase)
                ? product.Id == 10 ? "Kitchen products" : "Home & Furniture"
                : category.Equals("Home and furniture", StringComparison.OrdinalIgnoreCase)
                    ? "Home & Furniture"
                    : category.Equals("Home appliances", StringComparison.OrdinalIgnoreCase)
                        ? "Home Appliances"
                        : category;

            if (product.Category != migratedCategory)
            {
                product.Category = migratedCategory;
                productsChanged = true;
            }
        }

        var newProducts = new List<Product>
        {
            new()
            {
                Id = 13,
                Name = "HONOR Smartphone",
                Category = "Electronics",
                Description = "A modern HONOR smartphone with a sleek design and reliable everyday performance.",
                Price = 499,
                OldPrice = 549,
                Image = "/images/honor-smartphone.webp",
                Stock = 15,
                Featured = true,
                Badge = "NEW",
                Rating = 4.8
            },
            new()
            {
                Id = 14,
                Name = "ASUS VivoBook Laptop",
                Category = "Electronics",
                Description = "An ASUS VivoBook laptop designed for productivity, study and everyday tasks.",
                Price = 699,
                OldPrice = 749,
                Image = "/images/asus-vivobook.webp",
                Stock = 10,
                Featured = true,
                Badge = "POPULAR",
                Rating = 4.9
            },
            new()
            {
                Id = 15,
                Name = "Designer Baseball Cap",
                Category = "Accessories",
                Description = "A casual baseball cap with a versatile design for everyday outfits.",
                Price = 24,
                OldPrice = 30,
                Image = "/images/designer-cap.webp",
                Stock = 25,
                Featured = false,
                Badge = "NEW",
                Rating = 4.7
            },
            new()
            {
                Id = 16,
                Name = "Leather Travel Bag",
                Category = "Accessories",
                Description = "A stylish leather bag combining practical storage with a timeless look.",
                Price = 119,
                OldPrice = 149,
                Image = "/images/leather-travel-bag.webp",
                Stock = 12,
                Featured = true,
                Badge = "BEST SELLER",
                Rating = 4.9
            },
            new()
            {
                Id = 17,
                Name = "Wireless Pro Earbuds",
                Category = "Audio",
                Description = "Wireless earbuds offering convenient listening in a compact design.",
                Price = 89,
                OldPrice = 119,
                Image = "/images/wireless-earbuds.webp",
                Stock = 20,
                Featured = true,
                Badge = "TRENDING",
                Rating = 4.8
            },
            new()
            {
                Id = 18,
                Name = "White Graphic T-Shirt",
                Category = "Fashion",
                Description = "A white printed T-shirt with a casual everyday style.",
                Price = 24,
                OldPrice = 29,
                Image = "/images/white-printed-tshirt.webp",
                Stock = 30,
                Featured = false,
                Badge = "NEW",
                Rating = 4.7
            },
            new()
            {
                Id = 19,
                Name = "Black Graphic T-Shirt",
                Category = "Fashion",
                Description = "A black printed T-shirt with a distinctive colorful design.",
                Price = 29,
                OldPrice = 35,
                Image = "/images/black-printed-tshirt.webp",
                Stock = 25,
                Featured = true,
                Badge = "POPULAR",
                Rating = 4.9
            }
        };

        foreach (var product in newProducts)
        {
            if (!products.Any(p => p.Id == product.Id))
            {
                products.Add(product);
                productsChanged = true;
            }
        }

        if (productsChanged)
            Save("products.json", products);

        if (!File.Exists(Path.Combine(folder, "orders.json")))
            Save("orders.json", new List<Order>());

        if (!File.Exists(Path.Combine(folder, "accounts.json")))
            Save("accounts.json", new List<ApplicationUser>());

        if (!File.Exists(Path.Combine(folder, "reviews.json")))
            Save("reviews.json", new List<ProductReview>());

        var existingCategories = File.Exists(Path.Combine(folder, "categories.json"))
            ? Categories()
            : new List<Category>();

        var categoriesChanged = !File.Exists(Path.Combine(folder, "categories.json"));
        foreach (var category in existingCategories.ToList())
        {
            if (category.Name.Equals("Home", StringComparison.OrdinalIgnoreCase) &&
                !Products().Any(product => product.Category.Equals(category.Name, StringComparison.OrdinalIgnoreCase)))
            {
                existingCategories.Remove(category);
                categoriesChanged = true;
                continue;
            }

            var renamedCategory = category.Name.Equals("Home and furniture", StringComparison.OrdinalIgnoreCase)
                ? "Home & Furniture"
                : category.Name.Equals("Home appliances", StringComparison.OrdinalIgnoreCase)
                    ? "Home Appliances"
                    : category.Name;
            if (category.Name != renamedCategory)
            {
                category.Name = renamedCategory;
                categoriesChanged = true;
            }
        }

        foreach (var duplicateGroup in existingCategories
            .GroupBy(category => category.Name, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1))
        {
            var primary = duplicateGroup.First();
            foreach (var duplicate in duplicateGroup.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(primary.Description))
                    primary.Description = duplicate.Description;
                existingCategories.Remove(duplicate);
                categoriesChanged = true;
            }
        }

        var nextCategoryId = existingCategories.Count == 0
            ? 1
            : existingCategories.Max(x => x.Id) + 1;

        foreach (var categoryName in Products()
            .Select(x => x.Category)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order())
        {
            if (!existingCategories.Any(x =>
                x.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase)))
            {
                existingCategories.Add(new Category
                {
                    Id = nextCategoryId++,
                    Name = categoryName
                });
                categoriesChanged = true;
            }
        }

        if (categoriesChanged)
            Save("categories.json", existingCategories);
    }

    List<T> Read<T>(string name)
    {
        lock (gate)
        {
            var path = Path.Combine(folder, name);

            if (!File.Exists(path))
                return new();

            return JsonSerializer.Deserialize<List<T>>(
                File.ReadAllText(path), opts
            ) ?? new();
        }
    }

    void Save<T>(string name, List<T> data)
    {
        lock (gate)
        {
            var file = Path.Combine(folder, name);
            var tmp = file + ".tmp";

            File.WriteAllText(tmp, JsonSerializer.Serialize(data, opts));
            File.Move(tmp, file, true);
        }
    }

    public List<ApplicationUser> LegacyAccounts() =>
        Read<JsonElement>("accounts.json")
            .Select(account => new ApplicationUser
            {
                LegacyCustomerId = GetInt(account, "Id"),
                FullName = GetString(account, "FullName"),
                Email = GetString(account, "Email"),
                PhoneNumber = GetString(account, "PhoneNumber", "Phone"),
                PasswordHash = GetString(account, "PasswordHash"),
                FavoriteProductIds = GetIntList(account, "FavoriteProductIds"),
                CreatedAt = GetDateTime(account, "CreatedAt")
            })
            .Where(account => account.LegacyCustomerId.HasValue)
            .ToList();

    private static string GetString(JsonElement element, params string[] names)
    {
        var value = FindProperty(element, names);
        if (value is null)
            return "";

        return value.Value.ValueKind switch
        {
            JsonValueKind.String => value.Value.GetString() ?? "",
            JsonValueKind.Number => value.Value.GetRawText(),
            _ => ""
        };
    }

    private static int? GetInt(JsonElement element, params string[] names)
    {
        var value = FindProperty(element, names);
        if (value is null)
            return null;

        if (value.Value.ValueKind == JsonValueKind.Number &&
            value.Value.TryGetInt32(out var number))
            return number;

        return int.TryParse(GetString(element, names), out number) ? number : null;
    }

    private static List<int> GetIntList(JsonElement element, string name)
    {
        var value = FindProperty(element, name);
        if (value is null || value.Value.ValueKind != JsonValueKind.Array)
            return new();

        return value.Value.EnumerateArray()
            .Where(item => item.ValueKind == JsonValueKind.Number && item.TryGetInt32(out _))
            .Select(item => item.GetInt32())
            .ToList();
    }

    private static DateTime GetDateTime(JsonElement element, string name)
    {
        var value = FindProperty(element, name);
        return value is not null && value.Value.ValueKind == JsonValueKind.String &&
               value.Value.TryGetDateTime(out var createdAt)
            ? createdAt
            : DateTime.UtcNow;
    }

    private static JsonElement? FindProperty(JsonElement element, params string[] names)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (names.Any(name => property.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                return property.Value;
        }

        return null;
    }

    public void MigrateLegacyCustomerIds(IReadOnlyDictionary<int, string> customerIds)
    {
        lock (gate)
        {
            var reviews = Read<ProductReview>("reviews.json");
            var changed = false;

            foreach (var review in reviews)
            {
                if (int.TryParse(review.CustomerId, out var customerId) &&
                    customerIds.TryGetValue(customerId, out var userId))
                {
                    review.CustomerId = userId;
                    changed = true;
                }

                for (var i = 0; i < review.HelpfulCustomerIds.Count; i++)
                {
                    if (int.TryParse(review.HelpfulCustomerIds[i], out customerId) &&
                        customerIds.TryGetValue(customerId, out userId))
                    {
                        review.HelpfulCustomerIds[i] = userId;
                        changed = true;
                    }
                }
            }

            if (changed)
                Save("reviews.json", reviews);
        }
    }

    public List<Product> Products() =>
        Read<Product>("products.json");

    public Product? Find(int id) =>
        Products().FirstOrDefault(x => x.Id == id);

    public void Upsert(Product item)
    {
        lock (gate)
        {
            var all = Products();

            if (item.Id == 0)
            {
                item.Id = all.Count == 0 ? 1 : all.Max(x => x.Id) + 1;
                all.Add(item);
            }
            else
            {
                var index = all.FindIndex(x => x.Id == item.Id);

                if (index >= 0)
                    all[index] = item;
                else
                    all.Add(item);
            }

            Save("products.json", all);
        }
    }

    public void Delete(int id)
    {
        lock (gate)
        {
            var all = Products();
            all.RemoveAll(x => x.Id == id);
            Save("products.json", all);
        }
    }

    public List<Category> Categories() =>
        Read<Category>("categories.json");

    public bool AddCategory(Category category)
    {
        lock (gate)
        {
            var all = Categories();

            if (all.Any(x =>
                x.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase)))
                return false;

            category.Id = all.Count == 0 ? 1 : all.Max(x => x.Id) + 1;

            all.Add(category);
            Save("categories.json", all);

            return true;
        }
    }

    public bool UpdateCategory(Category category)
    {
        lock (gate)
        {
            var all = Categories();

            if (all.Any(x =>
                x.Id != category.Id &&
                x.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase)))
                return false;

            var existing = all.FirstOrDefault(x => x.Id == category.Id);

            if (existing is null)
                return false;

            var oldName = existing.Name;

            existing.Name = category.Name;
            existing.Description = category.Description;

            foreach (var product in Products().Where(x =>
                x.Category.Equals(oldName, StringComparison.OrdinalIgnoreCase)))
            {
                product.Category = category.Name;
                Upsert(product);
            }

            Save("categories.json", all);

            return true;
        }
    }

    public bool DeleteCategory(int id)
    {
        lock (gate)
        {
            var all = Categories();
            var category = all.FirstOrDefault(x => x.Id == id);

            if (category is null ||
                Products().Any(x =>
                    x.Category.Equals(category.Name, StringComparison.OrdinalIgnoreCase)))
                return false;

            all.Remove(category);
            Save("categories.json", all);

            return true;
        }
    }

    public List<Order> Orders() =>
        Read<Order>("orders.json")
            .OrderByDescending(x => x.CreatedAt)
            .ToList();

    public void AddOrder(Order order)
    {
        lock (gate)
        {
            var all = Orders();
            all.Add(order);
            Save("orders.json", all);
        }
    }

    public void UpdateStatus(string id, string status)
    {
        lock (gate)
        {
            var all = Orders();
            var o = all.FirstOrDefault(x => x.Id == id);

            if (o != null)
            {
                o.Status = status;
                Save("orders.json", all);
            }
        }
    }

    public List<ProductReview> Reviews(int productId) => Read<ProductReview>("reviews.json")
        .Where(review => review.ProductId == productId)
        .OrderByDescending(review => review.SubmittedAt)
        .ToList();

    public bool AddReview(ProductReview review)
    {
        lock (gate)
        {
            var all = Read<ProductReview>("reviews.json");
            if (string.IsNullOrWhiteSpace(review.CustomerId) ||
                all.Any(x => x.ProductId == review.ProductId && x.CustomerId == review.CustomerId))
                return false;
            review.Id = all.Count == 0 ? 1 : all.Max(x => x.Id) + 1;
            all.Add(review);
            Save("reviews.json", all);
            return true;
        }
    }

    public bool AddHelpfulVote(int reviewId, string customerId)
    {
        lock (gate)
        {
            var all = Read<ProductReview>("reviews.json");
            var review = all.FirstOrDefault(x => x.Id == reviewId);
            if (review is null || string.IsNullOrWhiteSpace(customerId) || review.CustomerId == customerId ||
                review.HelpfulCustomerIds.Contains(customerId))
                return false;
            review.HelpfulCustomerIds.Add(customerId);
            Save("reviews.json", all);
            return true;
        }
    }

    static List<Product> Seed()
    {
        string ImageUrl(string id) =>
            "https://images.unsplash.com/" + id + "?auto=format&fit=crop&w=900&q=85";

        return new()
        {
            new()
            {
                Id = 1,
                Name = "Studio Wireless Headphones",
                Category = "Audio",
                Description = "Immersive sound, premium comfort and a beautifully minimal design.",
                Price = 189,
                OldPrice = 249,
                Image = ImageUrl("photo-1505740420928-5e560c06d30e"),
                Featured = true,
                Badge = "BEST SELLER",
                Rating = 4.9
            },
            new()
            {
                Id = 2,
                Name = "Minimalist Wrist Watch",
                Category = "Accessories",
                Description = "A timeless statement for everyday moments.",
                Price = 149,
                OldPrice = 199,
                Image = ImageUrl("photo-1523275335684-37898b6baf30"),
                Featured = true,
                Badge = "NEW",
                Rating = 4.8
            },
            new()
            {
                Id = 3,
                Name = "Urban Everyday Sneakers",
                Category = "Fashion",
                Description = "Clean silhouettes, lasting comfort and effortless versatility.",
                Price = 129,
                OldPrice = 169,
                Image = ImageUrl("photo-1542291026-7eec264c27ff"),
                Featured = true,
                Badge = "HOT",
                Rating = 4.9
            },
            new()
            {
                Id = 4,
                Name = "Modern Desk Lamp",
                Category = "Home",
                Description = "Warm up your workspace with sculptural contemporary lighting.",
                Price = 89,
                OldPrice = 119,
                Image = ImageUrl("photo-1507473885765-e6ed057f782c"),
                Rating = 4.7
            },
            new()
            {
                Id = 5,
                Name = "Classic Camera",
                Category = "Electronics",
                Description = "Capture the everyday in extraordinary detail.",
                Price = 429,
                OldPrice = 499,
                Image = ImageUrl("photo-1516035069371-29a1b244cc32"),
                Badge = "POPULAR",
                Rating = 4.8
            },
            new()
            {
                Id = 6,
                Name = "Leather Weekend Bag",
                Category = "Fashion",
                Description = "Refined utility for your next adventure.",
                Price = 219,
                OldPrice = 289,
                Image = ImageUrl("photo-1553062407-98eeb64c6a62"),
                Rating = 4.9
            },
            new()
            {
                Id = 7,
                Name = "Smart Fitness Watch",
                Category = "Electronics",
                Description = "Stay connected and move with purpose.",
                Price = 199,
                OldPrice = 259,
                Image = ImageUrl("photo-1579586337278-3befd40fd17a"),
                Badge = "NEW",
                Rating = 4.7
            },
            new()
            {
                Id = 8,
                Name = "Premium Sunglasses",
                Category = "Accessories",
                Description = "Distinctive eyewear made for sunny days.",
                Price = 79,
                OldPrice = 109,
                Image = ImageUrl("photo-1511499767150-a48a237f0083"),
                Rating = 4.8
            },
            new()
            {
                Id = 9,
                Name = "Portable Bluetooth Speaker",
                Category = "Audio",
                Description = "Bold audio in a compact, take-anywhere package.",
                Price = 119,
                OldPrice = 159,
                Image = ImageUrl("photo-1608043152269-423dbba4e7e1"),
                Rating = 4.6
            },
            new()
            {
                Id = 10,
                Name = "Ceramic Coffee Set",
                Category = "Home",
                Description = "Elevate the small rituals of every morning.",
                Price = 59,
                OldPrice = 79,
                Image = ImageUrl("photo-1514228742587-6b1558fcca3d"),
                Rating = 4.9
            },
            new()
            {
                Id = 11,
                Name = "Everyday Backpack",
                Category = "Fashion",
                Description = "An essential carry for your everyday essentials.",
                Price = 99,
                OldPrice = 139,
                Image = ImageUrl("photo-1553062407-98eeb64c6a62"),
                Rating = 4.7
            },
            new()
            {
                Id = 12,
                Name = "Wireless Earbuds",
                Category = "Audio",
                Description = "Seamless listening with a pocket-sized design.",
                Price = 109,
                OldPrice = 149,
                Image = ImageUrl("photo-1606220588913-b3aacb4d2f46"),
                Badge = "TRENDING",
                Rating = 4.8
            }
        };
    }
}
