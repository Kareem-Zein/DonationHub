using System.ComponentModel.DataAnnotations;

namespace API.DTOs.Auth;

public class RegisterUserDto
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Email is not valid")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [MinLength(8, ErrorMessage = "Password required min 8 chars")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Full name is required")]
    [MinLength(3, ErrorMessage = "Full name required min 3 chars")]
    public string FullName { get; set; } = string.Empty;

    public string PrefferLanguage { get; set; } = string.Empty;
}
