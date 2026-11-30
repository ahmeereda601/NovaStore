using System.ComponentModel.DataAnnotations;
namespace NovaStore.DataAccess.Models;
public class Product { public int Id {get;set;} [Required,StringLength(100)] public string Name {get;set;}=""; [Required] public string Category {get;set;}=""; public string Description {get;set;}=""; [Range(0,1000000)] public decimal Price {get;set;} public decimal OldPrice {get;set;} public string Image {get;set;}=""; public int Stock {get;set;}=20; public bool Featured {get;set;} public string Badge {get;set;}=""; public double Rating {get;set;}=4.8; }
public class Category { public int Id {get;set;} [Required,StringLength(80)] public string Name {get;set;}=""; [StringLength(300)] public string Description {get;set;}=""; }
public class CartLine {public int ProductId {get;set;} public int Quantity {get;set;} }
public class CartDisplay {public Product Product {get;set;}=new();public int Quantity {get;set;} public decimal Total=>Product.Price*Quantity;}

public class CheckoutInput : IValidatableObject
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, RegularExpression(@"^01[0125]\d{8}$")]
    public string Phone { get; set; } = "";

    [Required] public string Address { get; set; } = "";
    [Required] public string City { get; set; } = "";
    public string Notes { get; set; } = "";

    [Required]
    public string PaymentMethod { get; set; } = "Cash";

    [System.Text.Json.Serialization.JsonIgnore]
    public string CardholderName { get; set; } = "";

    [System.Text.Json.Serialization.JsonIgnore]
    public string CardNumber { get; set; } = "";

    [System.Text.Json.Serialization.JsonIgnore]
    public string ExpiryMonth { get; set; } = "";

    [System.Text.Json.Serialization.JsonIgnore]
    public string ExpiryYear { get; set; } = "";

    [System.Text.Json.Serialization.JsonIgnore]
    public string CVV { get; set; } = "";

    public string WalletProvider { get; set; } = "";

    [System.Text.Json.Serialization.JsonIgnore]
    public string WalletPhone { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (PaymentMethod == "Card")
        {
            if (string.IsNullOrWhiteSpace(CardholderName) ||
                CardholderName.Trim().Length < 2)
                yield return new("Invalid cardholder name");

            var number = new string((CardNumber ?? "")
                .Where(char.IsDigit).ToArray());

            if (number.Length < 13 || number.Length > 19)
                yield return new("Invalid card number");

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                CVV ?? "", @"^\d{3,4}$"))
                yield return new("Invalid CVV");

            if (!int.TryParse(ExpiryMonth, out var month) ||
                !int.TryParse(ExpiryYear, out var year) ||
                month < 1 || month > 12 ||
                year < DateTime.UtcNow.Year % 100 ||
                (year == DateTime.UtcNow.Year % 100 &&
                 month < DateTime.UtcNow.Month))
            {
                yield return new("Invalid or expired card");
            }
        }
        else if (PaymentMethod == "Wallet")
        {
            if (!new[] { "Vodafone Cash", "Orange Cash",
                "Etisalat Cash", "WE Pay" }.Contains(WalletProvider))
                yield return new("Select a valid wallet");

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                WalletPhone ?? "", @"^01[0125]\d{8}$"))
                yield return new("Invalid wallet phone");
        }
        else if (PaymentMethod != "Cash")
        {
            yield return new("Invalid payment method");
        }
    }
}

public class Order {public string Id {get;set;}="";public DateTime CreatedAt {get;set;}=DateTime.UtcNow;public CheckoutInput Customer {get;set;}=new();public List<OrderItem> Items {get;set;}=new();public decimal Subtotal {get;set;} public decimal Shipping {get;set;} public decimal Total=>Subtotal+Shipping;public string Status {get;set;}="New";}
public class OrderItem {public string Name {get;set;}="";public decimal Price {get;set;}public int Quantity {get;set;} public string Image {get;set;}="";}
