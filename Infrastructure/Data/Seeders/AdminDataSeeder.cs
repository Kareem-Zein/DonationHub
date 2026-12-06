using Application.Abstractions.Interfaces.Services;
using Domain.Enums;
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

        var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
        var result = await authService.RegisterAsync(new(adminOptions.Email, adminOptions.FullName, adminOptions.Password, Language.EN, AppRole.Admin), CancellationToken.None);

        if (result.IsFailure)
            throw new InvalidOperationException(result.Errors[0].Message);
    }
}
