using System.ComponentModel.DataAnnotations;

namespace NovaStore.DataAccess.Models;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = "";

    [StringLength(300)]
    public string Description { get; set; } = "";
}
