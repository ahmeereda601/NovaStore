using System.ComponentModel.DataAnnotations;

namespace NovaStore.DataAccess.ViewModels;

public class ProfileInput
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please enter your phone number.")]
    [RegularExpression(@"^01[0125]\d{8}$",
        ErrorMessage = "Enter a valid 11-digit Egyptian mobile number.")]
    public string Phone { get; set; } = "";

    [StringLength(300)]
    public string? Address { get; set; }

    [StringLength(80)]
    public string? City { get; set; }
}
