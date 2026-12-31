using Application.Features.Auth.Queries.ProfileQuery;
using Domain.Abstractions;

namespace Application.Abstractions.Interfaces.Services;

public interface IAuthService
{
    Task<Result<ProfileQueryDto>> ProfileAsync(CancellationToken cancellationToken);
}
