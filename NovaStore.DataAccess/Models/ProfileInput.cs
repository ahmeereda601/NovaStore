using System.ComponentModel.DataAnnotations;

namespace NovaStore.DataAccess.Models;

public class ProfileInput
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Phone, StringLength(30)]
    public string Phone { get; set; } = "";
}
