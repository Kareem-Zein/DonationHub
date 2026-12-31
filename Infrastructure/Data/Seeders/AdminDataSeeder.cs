using Application.Abstractions.Interfaces.Services;
using Application.Features.Auth.Commands.RegisterUser;
using Domain.Enums;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure.Data.Seeders;

public class AdminDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var adminOptions = scope.ServiceProvider.GetRequiredService<IOptions<SeedAdminOptions>>().Value;
        var identityService = scope.ServiceProvider.GetRequiredService<IIdentityService>();

        if (await identityService.IsEmailExistsAsync(adminOptions.Email))
            return;

        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var result = await mediator.Send(new RegisterUserCommand(adminOptions.Email, adminOptions.FullName, adminOptions.Password, Language.EN, AppRole.Admin), CancellationToken.None);

        if (result.IsFailure)
            throw new InvalidOperationException(result.Errors[0].Message);
    }
}
