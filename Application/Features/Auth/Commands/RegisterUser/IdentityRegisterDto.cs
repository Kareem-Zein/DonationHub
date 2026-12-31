using Domain.Enums;

namespace Application.Features.Auth.Commands.RegisterUser;

public class IdentityRegisterDto
{
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public Language PrefferLanguage { get; set; }
    public AppRole Role { get; set; }
}
