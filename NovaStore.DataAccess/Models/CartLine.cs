using System.ComponentModel.DataAnnotations;

namespace NovaStore.DataAccess.Models;

public class CartLine
{
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
