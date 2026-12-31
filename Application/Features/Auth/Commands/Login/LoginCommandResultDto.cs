namespace Application.Features.Auth.Commands.LoginCommand;

public record LoginCommandResultDto(string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc, string RefreshToken);
