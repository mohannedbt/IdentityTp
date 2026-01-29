using System.ComponentModel.DataAnnotations;

namespace IdentityTP.Models;

public class RegisterVM
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required, DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = "";

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string City { get; set; } = "";
}