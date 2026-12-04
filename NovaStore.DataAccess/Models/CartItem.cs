using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace NovaStore.DataAccess.Models;

public class CartItem
{
    public string CartId { get; set; } = "";

    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [JsonIgnore]
    public Cart? Cart { get; set; }
}
