namespace NovaStore.DataAccess.Models;

public class CartDisplay
{
    public Product Product { get; set; } = new();
    public int Quantity { get; set; }
    public decimal Total => Product.Price * Quantity;
}
