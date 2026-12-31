namespace Application.Features.Auth.Commands.RefreshToken;

public record RefreshTokenResultDto(string RefreshToken, string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc);
