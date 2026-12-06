using System.ComponentModel.DataAnnotations;

namespace NovaStore.DataAccess.ViewModels;

public class RegisterInput
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string FullName { get; set; } = "";

    [Required, StringLength(32, MinimumLength = 3)]
    [RegularExpression(@"^[A-Za-z0-9._-]+$",
        ErrorMessage = "Use letters, numbers, periods, underscores, or hyphens for your username.")]
    public string UserName { get; set; } = "";

    [Required, EmailAddress, StringLength(150)]
    [RegularExpression(@"^[^@\s]+@[^@\s.]+(?:\.[^@\s.]+)+$",
        ErrorMessage = "Enter an email address with a domain and extension, such as name@domain.com.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please enter your phone number.")]
    [RegularExpression(@"^01[0125]\d{8}$",
        ErrorMessage = "Enter a valid 11-digit Egyptian mobile number.")]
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
