using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;

namespace NovaStore.DataAccess.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = "";

    public string? Address { get; set; }

    public string? City { get; set; }

    public int? LegacyCustomerId { get; set; }

    public string FavoriteProductIdsData { get; set; } = "[]";

    [NotMapped]
    public List<int> FavoriteProductIds
    {
        get => JsonSerializer.Deserialize<List<int>>(FavoriteProductIdsData) ?? new();
        set => FavoriteProductIdsData = JsonSerializer.Serialize(value);
    }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
