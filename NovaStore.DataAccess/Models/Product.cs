
using System.ComponentModel.DataAnnotations;

namespace NovaStore.DataAccess.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, StringLength(80)]
    public string Category { get; set; } = "";

    public string Description { get; set; } = "";

    public string DescriptionAr { get; set; } = "";

    [Range(0, 1000000)]
    public decimal Price { get; set; }

    [Range(0, 1000000)]
    public decimal OldPrice { get; set; }

    [StringLength(2048)]
    public string Image { get; set; } = "";

    [Range(0, int.MaxValue)]
    public int Stock { get; set; } = 20;

    public bool Featured { get; set; }

    [StringLength(80)]
    public string Badge { get; set; } = "";

    [Range(0, 5)]
    public double Rating { get; set; } = 4.8;
}
