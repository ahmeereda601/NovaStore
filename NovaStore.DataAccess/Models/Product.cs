using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace NovaStore.DataAccess.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, StringLength(80)]
    public string Category { get; set; } = "";

    public string Description { get; set; } = "";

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

public class ProductReview
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int CustomerId { get; set; }

    [Required, StringLength(80)]
    public string CustomerName { get; set; } = "";

    [Range(1, 5)]
    public int Rating { get; set; }

    [Required, StringLength(2000, MinimumLength = 3)]
    public string Text { get; set; } = "";
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public List<int> HelpfulCustomerIds { get; set; } = new();
    public int HelpfulCount => HelpfulCustomerIds.Count;
}

public class ReviewInput
{
    [Range(1, 5, ErrorMessage = "Choose a rating from 1 to 5 stars.")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Write a review before submitting.")]
    [StringLength(2000, MinimumLength = 3, ErrorMessage = "Review text must be between 3 and 2,000 characters.")]
    public string Text { get; set; } = "";
}

public class RatingSummary
{
    public double Average { get; set; }
    public int Total { get; set; }
    public int[] Counts { get; set; } = new int[5];
    public double[] Percentages => Counts.Select(count => Total == 0 ? 0 : count * 100.0 / Total).ToArray();
}

public class ProductDetailsViewModel
{
    public Product Product { get; set; } = new();
    public List<ProductReview> Reviews { get; set; } = new();
    public RatingSummary Rating { get; set; } = new();
    public ReviewInput ReviewInput { get; set; } = new();
    public bool IsAuthenticated { get; set; }
    public bool HasReviewed { get; set; }
    public int? CurrentCustomerId { get; set; }
}

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = "";

    [StringLength(300)]
    public string Description { get; set; } = "";
}

public class CartLine
{
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}

public class CartDisplay
{
    public Product Product { get; set; } = new();
    public int Quantity { get; set; }
    public decimal Total => Product.Price * Quantity;
}

public class CheckoutInput : IValidatableObject
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(80, MinimumLength = 2,
        ErrorMessage = "Name must be between 2 and 80 characters.")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Please enter your email.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please enter your phone number.")]
    [RegularExpression(@"^01[0125]\d{8}$",
        ErrorMessage = "Enter a valid Egyptian phone number.")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Please enter your delivery address.")]
    [StringLength(300)]
    public string Address { get; set; } = "";

    [Required(ErrorMessage = "Please enter your city.")]
    [StringLength(80)]
    public string City { get; set; } = "";

    [StringLength(1000)]
    public string? Notes { get; set; }

    [Required, RegularExpression("^(Cash|Card|Wallet)$",
        ErrorMessage = "Please select a valid payment method.")]
    public string PaymentMethod { get; set; } = "Cash";

    [System.Text.Json.Serialization.JsonIgnore]
    [StringLength(80, MinimumLength = 2)]
    public string? CardholderName { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    [RegularExpression(@"^[\d\s-]{13,23}$",
        ErrorMessage = "Enter a valid demo card number.")]
    public string? CardNumber { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    [RegularExpression("^(0?[1-9]|1[0-2])$",
        ErrorMessage = "Enter a valid expiry month.")]
    public string? ExpiryMonth { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    [RegularExpression("^\\d{2}$",
        ErrorMessage = "Enter a valid expiry year.")]
    public string? ExpiryYear { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    [RegularExpression("^\\d{3,4}$",
        ErrorMessage = "Enter a valid CVV format.")]
    public string? CVV { get; set; }

    [RegularExpression("^(Vodafone Cash|Orange Cash|Etisalat Cash|WE Pay)$",
        ErrorMessage = "Please choose a wallet provider.")]
    public string? WalletProvider { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    [RegularExpression(@"^01[0125]\d{8}$",
        ErrorMessage = "Enter a valid Egyptian wallet phone number.")]
    public string? WalletPhone { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext context)
    {
        if (PaymentMethod == "Card")
        {
            if (string.IsNullOrWhiteSpace(CardholderName) ||
                CardholderName.Trim().Length < 2)
            {
                yield return new ValidationResult(
                    "Enter the cardholder name.",
                    new[] { nameof(CardholderName) });
            }

            var number = new string(
                (CardNumber ?? "").Where(char.IsDigit).ToArray());

            if (number.Length < 13 || number.Length > 19)
            {
                yield return new ValidationResult(
                    "Enter a valid demo card number.",
                    new[] { nameof(CardNumber) });
            }

            if (!int.TryParse(ExpiryMonth, out var month) ||
                month < 1 || month > 12)
            {
                yield return new ValidationResult(
                    "Enter a valid expiry month.",
                    new[] { nameof(ExpiryMonth) });
            }

            if (!int.TryParse(ExpiryYear, out var year) ||
                year < DateTime.UtcNow.Year % 100)
            {
                yield return new ValidationResult(
                    "Enter a valid expiry year.",
                    new[] { nameof(ExpiryYear) });
            }
            else if (year == DateTime.UtcNow.Year % 100 &&
                     int.TryParse(ExpiryMonth, out month) &&
                     month < DateTime.UtcNow.Month)
            {
                yield return new ValidationResult(
                    "This expiry date has passed.",
                    new[] { nameof(ExpiryMonth) });
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                CVV ?? "", @"^\d{3,4}$"))
            {
                yield return new ValidationResult(
                    "Enter a valid CVV format.",
                    new[] { nameof(CVV) });
            }
        }
        else if (PaymentMethod == "Wallet")
        {
            if (!new[] { "Vodafone Cash", "Orange Cash",
                "Etisalat Cash", "WE Pay" }.Contains(WalletProvider))
            {
                yield return new ValidationResult(
                    "Please choose a wallet provider.",
                    new[] { nameof(WalletProvider) });
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                WalletPhone ?? "", @"^01[0125]\d{8}$"))
            {
                yield return new ValidationResult(
                    "Enter a valid Egyptian wallet phone number.",
                    new[] { nameof(WalletPhone) });
            }
        }
        else if (PaymentMethod != "Cash")
        {
            yield return new ValidationResult(
                "Please select a valid payment method.",
                new[] { nameof(PaymentMethod) });
        }
    }
}

public class Order
{
    public string Id { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public CheckoutInput Customer { get; set; } = new();
    public List<OrderItem> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal Shipping { get; set; }
    public decimal Total => Subtotal + Shipping;
    public string Status { get; set; } = "New";
}

public class OrderItem
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public string Image { get; set; } = "";
}
