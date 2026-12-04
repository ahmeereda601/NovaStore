using System.Text.Json;
using NovaStore.BusinessLogic.Services;
using NovaStore.DataAccess.Models;
using NovaStore.DataAccess.ViewModels;

namespace NovaStore.Presentation;

public static class CartExtensions
{
    private const string Key = "nova_cart";

    public static Cart GetCart(this ISession session)
    {
        var cartJson = session.GetString(Key) ?? "[]";
        using var document = JsonDocument.Parse(cartJson);
        if (document.RootElement.ValueKind == JsonValueKind.Array)
        {
            return new Cart
            {
                Items = JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new()
            };
        }

        return JsonSerializer.Deserialize<Cart>(cartJson) ?? new();
    }

    public static void SetCart(this ISession session, Cart cart)
    {
        var cartJson = JsonSerializer.Serialize(cart);
        session.SetString(Key, cartJson);
    }

    public static List<CartDisplay> Details(this ISession session, IStoreService store)
    {
        return session.GetCart().Items
            .Select(item => new CartDisplay
            {
                Product = store.Find(item.ProductId)!,
                Quantity = item.Quantity
            })
            .Where(item => item.Product is not null)
            .ToList();
    }
}
