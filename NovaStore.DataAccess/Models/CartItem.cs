using System.ComponentModel.DataAnnotations;

namespace NovaStore.DataAccess.Models;

public class CartItem
{
    public string CartId { get; set; } = "";

    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    public Cart? Cart { get; set; }
}
