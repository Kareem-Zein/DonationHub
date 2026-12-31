using API.Requests.Auth;
using Application.Abstractions.Interfaces.Services;
using Application.Features.Auth.Commands.Login;
using Application.Features.Auth.Commands.LoginCommand;
using Application.Features.Auth.Commands.Logout;
using Application.Features.Auth.Commands.RefreshToken;
using Application.Features.Auth.Commands.RegisterUser;
using Application.Features.Auth.Queries.ProfileQuery;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController(IAuthService authService, ISender sender) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<ActionResult<LoginCommandResultDto>> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new LoginCommand(dto.Email, dto.Password));
            return result.ToActionResult(HttpContext);
        }
        
        [HttpPost("register")]
        public async Task<ActionResult<Guid>> RegisterAsync(RegisterRequestDto dto, CancellationToken cancellationToken)
        {
            var prefferLanguage = Language.EN;
            Enum.TryParse(dto.PrefferLanguage, out prefferLanguage);

            var result = await sender.Send(new RegisterUserCommand(dto.Email, dto.FullName, dto.Password, prefferLanguage, Domain.Enums.AppRole.Donor), cancellationToken);
            return result.IsFailure ? result.ToActionResult(HttpContext) : Created("auth/users", result.Value!);
        }
        
        [HttpPost("refresh")]
        public async Task<ActionResult<RefreshTokenResultDto>> RefreshAsync(RefreshTokenRequestDto dto, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new RefreshTokenCommand(dto.RefreshToken), cancellationToken);
            return result.ToActionResult(HttpContext);
        }
        
        [HttpPost("logout")]
        public async Task<ActionResult> Logout(LogoutRequestDto dto, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new LogoutCommand(dto.RefreshToken), cancellationToken);
            return result.ToActionResult(HttpContext);
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<ProfileQueryDto>> Profile(CancellationToken cancellationToken)
        {
            var result = await authService.ProfileAsync(cancellationToken);
            return result.ToActionResult(HttpContext);
        }
    }
}
