using System.ComponentModel.DataAnnotations;

namespace API.Requests.Auth;

public class LoginRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
