using Infrastructure.Extensions;
using Infrastructure.Options;

namespace API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAllOptions(this IServiceCollection services)
    {
        services
            .AddOptionsWithValidateOnStart<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations();

        return 
            services.AddInfrastructureOptions();
    }
}
