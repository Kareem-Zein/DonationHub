using Domain.Enums;

namespace Application.Abstractions.Interfaces.Services;

public interface ICurrentUserService
{
    Guid GetCurrentUserId();
    Language GetLanguage();
    bool IsInRole(AppRole role);

    bool IsAdmin { get; }
}
