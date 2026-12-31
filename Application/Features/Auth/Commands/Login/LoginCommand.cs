using Application.Features.Auth.Commands.LoginCommand;
using Domain.Abstractions;
using MediatR;

namespace Application.Features.Auth.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<Result<LoginCommandResultDto>>;
