using NovaStore.DataAccess.Models;
using NovaStore.DataAccess.Reviews;

namespace NovaStore.DataAccess.ViewModels;

public class ProductDetailsViewModel
{
    public Product Product { get; set; } = new();
    public List<ProductReview> Reviews { get; set; } = new();
    public RatingSummary Rating { get; set; } = new();
    public ReviewInput ReviewInput { get; set; } = new();
    public bool IsAuthenticated { get; set; }
    public bool HasReviewed { get; set; }
    public string? CurrentCustomerId { get; set; }
}
