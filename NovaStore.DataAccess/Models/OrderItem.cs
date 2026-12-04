using System.Text.Json.Serialization;

namespace NovaStore.DataAccess.Models;

public class OrderItem
{
    public int Id { get; set; }

    public string OrderId { get; set; } = "";

    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string Image { get; set; } = "";

    [JsonIgnore]
    public Order? Order { get; set; }
}
