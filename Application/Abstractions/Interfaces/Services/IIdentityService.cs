using Application.Features.Auth.Commands.Login;
using Application.Features.Auth.Commands.LoginCommand;
using Application.Features.Auth.Commands.RegisterUser;
using Application.Features.Auth.DTOs;
using Application.Features.Auth.Queries.ProfileQuery;
using Domain.Abstractions;

namespace Application.Abstractions.Interfaces.Services;

public interface IIdentityService
{
    Task<Result<LoginIdentityResponseDto>> LoginAsync(LoginCommand dto, CancellationToken cancellationToken);
    Task<Result<Guid>> RegisterAsync(IdentityRegisterDto dto, CancellationToken cancellationToken);
    Task<Result<UserDataDTO>> GetUserDataByIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<Result<ProfileQueryDto>> ProfileAsync(Guid userId, CancellationToken cancellationToken);

    Task<bool> IsEmailExistsAsync(string email);
}
