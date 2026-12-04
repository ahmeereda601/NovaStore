using System.ComponentModel.DataAnnotations;

namespace NovaStore.DataAccess.Reviews;

public class ProductReview
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string CustomerId { get; set; } = "";

    [Required, StringLength(80)]
    public string CustomerName { get; set; } = "";

    [Range(1, 5)]
    public int Rating { get; set; }

    [Required, StringLength(2000, MinimumLength = 3)]
    public string Text { get; set; } = "";

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public List<string> HelpfulCustomerIds { get; set; } = new();
    public int HelpfulCount => HelpfulCustomerIds.Count;
}
