using Domain.Abstractions;
using MediatR;

namespace Application.Features.Auth.Commands.RefreshToken;

public sealed record RefreshTokenCommand(string RefreshToken) : IRequest<Result<RefreshTokenResultDto>>;
