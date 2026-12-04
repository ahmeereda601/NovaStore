using System.Text.Json;
using NovaStore.BusinessLogic.Services;
using NovaStore.DataAccess.Models;

namespace NovaStore.Presentation;

public static class CartExtensions
{
    private const string Key = "nova_cart";

    public static List<CartLine> GetCart(this ISession session)
    {
        var cartJson = session.GetString(Key) ?? "[]";
        return JsonSerializer.Deserialize<List<CartLine>>(cartJson) ?? new();
    }

    public static void SetCart(this ISession session, List<CartLine> cart)
    {
        var cartJson = JsonSerializer.Serialize(cart);
        session.SetString(Key, cartJson);
    }

    public static List<CartDisplay> Details(this ISession session, IStoreService store)
    {
        return session.GetCart()
            .Select(line => new CartDisplay
            {
                Product = store.Find(line.ProductId)!,
                Quantity = line.Quantity
            })
            .Where(line => line.Product is not null)
            .ToList();
    }
}
