using Domain.Abstractions;
using MediatR;

namespace Application.Features.Auth.Commands.Logout;

public sealed record LogoutCommand(string RefreshToken) : IRequest<Result>;
