using Application.Abstractions.Interfaces.Services;
using Domain.Abstractions;
using MediatR;

namespace Application.Features.Auth.Queries.ProfileQuery;

internal sealed class ProfileHandler 
    (
        ICurrentUserService currentUserService,
        IIdentityService identityService
    ): IRequestHandler<ProfileQuery, Result<ProfileQueryDto>>
{
    public async Task<Result<ProfileQueryDto>> Handle(ProfileQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.GetCurrentUserId();

        if (userId == Guid.Empty)
            return Result<ProfileQueryDto>.Failure(Error.Unauthorized("Auth.UnAuthonticated", "Un authenticated"));

        return await identityService.ProfileAsync(userId, cancellationToken);
    }
}
