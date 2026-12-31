using Application.Abstractions.Interfaces.Services;
using Application.Features.Auth.Queries.ProfileQuery;
using Domain.Abstractions;

namespace Application.Features.Auth;

internal sealed class AuthService(
    IIdentityService identityService,
    ICurrentUserService currentUserService) : IAuthService
{

    public async Task<Result<ProfileQueryDto>> ProfileAsync(CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetCurrentUserId();

        if (userId == Guid.Empty)
            return Result<ProfileQueryDto>.Failure(Error.Unauthorized("Auth.UnAuthonticated", "Un authenticated"));

        return await identityService.ProfileAsync(userId, cancellationToken);
    }
}
