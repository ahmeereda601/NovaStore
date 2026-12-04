using Microsoft.AspNetCore.Identity;

namespace NovaStore.DataAccess.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = "";

    public int? StoreAccountId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
