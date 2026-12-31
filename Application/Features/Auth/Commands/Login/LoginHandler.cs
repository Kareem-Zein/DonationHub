using Application.Abstractions.Interfaces.Services;
using Application.Features.Auth.Commands.LoginCommand;
using Domain.Abstractions;
using MediatR;

namespace Application.Features.Auth.Commands.Login;

internal class LoginHandler
    (
        IIdentityService identityService,
        IRefreshTokenService refreshTokenService,
        IJwtService jwtService
    ) : IRequestHandler<LoginCommand, Result<LoginCommandResultDto>>
{
    public async Task<Result<LoginCommandResultDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var loginResult = await identityService.LoginAsync(request, cancellationToken);

        if (loginResult.IsFailure)
            return Result<LoginCommandResultDto>.Failure(loginResult.Errors.ToArray());

        var result = loginResult.Value!;

        if (!result.IsActive)
            return Result<LoginCommandResultDto>.Failure(Error.Forbidden("Auth.AccountDeactivated", "Account deactivated"));

        var refreshToken = await refreshTokenService.NewRefreshTokenAsync(result.UserId, cancellationToken);

        if (refreshToken.IsFailure)
            return Result<LoginCommandResultDto>.Failure(refreshToken.Errors.ToArray());

        var jwt = jwtService.GenerateAccessToken(new(result.UserId, result.Email, result.UserName, result.Roles.AsReadOnly()));

        return Result<LoginCommandResultDto>.Success(new(jwt.AccessToken, jwt.ExpireAtUtc, refreshToken.Value!));
    }
}
