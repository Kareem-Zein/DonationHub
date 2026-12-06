using Domain.Enums;

namespace Application.Features.Auth.RegisterCommand;

public record RegisterUserCommandDto(string Email, string FullName, string Password, Language PrefferLanguage, AppRole Role);
