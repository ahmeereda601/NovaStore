namespace NovaStore.DataAccess.Models;

public class Cart
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string? UserId { get; set; }

    public List<CartItem> Items { get; set; } = new();
}
