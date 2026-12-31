using Application.Features.Auth.LogoutCommand;
using Application.Features.Auth.Queries.ProfileQuery;
using Domain.Abstractions;

namespace Application.Abstractions.Interfaces.Services;

public interface IAuthService
{
    Task<Result> LogoutAsync(LogoutCommandDto dto, CancellationToken cancellationToken);
    Task<Result<ProfileQueryDto>> ProfileAsync(CancellationToken cancellationToken);
}
