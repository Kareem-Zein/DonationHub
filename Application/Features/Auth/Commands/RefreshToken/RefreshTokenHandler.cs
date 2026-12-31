using Application.Abstractions.Interfaces.Services;
using Domain.Abstractions;
using MediatR;

namespace Application.Features.Auth.Commands.RefreshToken;

internal class RefreshTokenHandler
    (
        IRefreshTokenService refreshTokenService,
        IIdentityService identityService,
        IJwtService jwtService
    ) : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenResultDto>>
{
    public async Task<Result<RefreshTokenResultDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var userId = await refreshTokenService.GetUserIdByTokenAsync(request.RefreshToken, cancellationToken);

        if (userId == Guid.Empty)
            return Result<RefreshTokenResultDto>.Failure(Error.Unauthorized("Auth.RefreshTokenInvalid", "Un authenticated"));

        var user = await identityService.GetUserDataByIdAsync(userId, cancellationToken);

        if (user.IsFailure)
            return Result<RefreshTokenResultDto>.Failure(user.Errors.ToArray());

        if (user.Value!.IsActive == false)
            return Result<RefreshTokenResultDto>.Failure(Error.Forbidden("Auth.AccountDeactivated", "Account deactivated"));

        var refreshToken = await refreshTokenService.RefreshAsync(request.RefreshToken, cancellationToken);

        if (refreshToken.IsFailure)
            return Result<RefreshTokenResultDto>.Failure(refreshToken.Errors.ToArray());

        var userData = user.Value!;

        var jwt = jwtService.GenerateAccessToken(new(userData.UserId, userData.Email, userData.UserName, userData.Roles));

        return Result<RefreshTokenResultDto>.Success(new(refreshToken.Value!, jwt.AccessToken, jwt.ExpireAtUtc));
    }
}
