using NovaStore.DataAccess.Models;

namespace NovaStore.DataAccess.ViewModels;

public class CartDisplay
{
    public Product Product { get; set; } = new();
    public int Quantity { get; set; }
    public decimal Total => Product.Price * Quantity;
}
