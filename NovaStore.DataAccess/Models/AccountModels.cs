using System.ComponentModel.DataAnnotations;

namespace NovaStore.DataAccess.Models;

public class CustomerAccount
{
    public int Id { get; set; }

    public string FullName { get; set; } = "";

    public string Email { get; set; } = "";

    public string Phone { get; set; } = "";

    public string PasswordHash { get; set; } = "";

    public List<int> FavoriteProductIds { get; set; } = new();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class RegisterInput
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string FullName { get; set; } = "";

    [Required, StringLength(32, MinimumLength = 3)]
    [RegularExpression(@"^[A-Za-z0-9._-]+$",
        ErrorMessage = "Use letters, numbers, periods, underscores, or hyphens for your username.")]
    public string UserName { get; set; } = "";

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please enter your phone number.")]
    [Phone, StringLength(30)]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Please enter a password.")]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "Password must be at least 8 characters long.")]
    [RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z0-9\s]).+$",
        ErrorMessage = "Password must include a number, uppercase and lowercase letters, and a special character.")]
    public string Password { get; set; } = "";

    [Required, Compare(nameof(Password),
        ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = "";
}

public class LoginInput
{
    [Display(Name = "Username or email")]
    [Required, StringLength(256, ErrorMessage = "Enter your username or email address.")]
    public string UserNameOrEmail { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";

    [Required]
    [RegularExpression("^(Admin|User)$", ErrorMessage = "Choose a valid account type.")]
    public string AccountType { get; set; } = "User";

    public bool RememberMe { get; set; }
}

public class ProfileInput
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Phone, StringLength(30)]
    public string Phone { get; set; } = "";
}
