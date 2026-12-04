using System.ComponentModel.DataAnnotations;

namespace NovaStore.DataAccess.ViewModels;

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
