namespace NovaStore.DataAccess.Legacy;

public class LegacyCustomerAccount
{
    public int Id { get; set; }

    public string FullName { get; set; } = "";

    public string Email { get; set; } = "";

    public string Phone { get; set; } = "";

    public string PasswordHash { get; set; } = "";

    public List<int> FavoriteProductIds { get; set; } = new();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
