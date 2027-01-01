using Application.Abstractions.Interfaces.Services;
using Domain.Enums;

namespace API.Services;

public class AnonymousUserService(IHttpContextAccessor httpContextAccessor) : IAnonymousUserService
{
    public Language GetLanguage()
    {
        var language = httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();

        if (string.IsNullOrWhiteSpace(language))
            return Language.EN;

        if (language.StartsWith("ar", StringComparison.OrdinalIgnoreCase))
            return Language.AR;

        return Language.EN;
    }
}
