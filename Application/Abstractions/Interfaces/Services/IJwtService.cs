using Application.Features.Auth.DTOs;

namespace Application.Abstractions.Interfaces.Services;

public interface IJwtService
{
    (string AccessToken, DateTimeOffset ExpireAtUtc) GenerateAccessToken(AccessTokenRequirements dto);
}