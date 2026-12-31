using Application.Abstractions.Interfaces.Services;
using Domain.Abstractions;
using MediatR;

namespace Application.Features.Auth.Commands.Logout;

internal sealed class LogoutHandler(IRefreshTokenService refreshTokenService) : IRequestHandler<LogoutCommand, Result>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
        => await refreshTokenService.RevokeAsync(request.RefreshToken, cancellationToken);
}
