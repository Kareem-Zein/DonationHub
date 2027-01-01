using Domain.Abstractions;
using MediatR;

namespace Application.Features.Campaigns.Create;

public sealed record CreateCampaignCommand
    (
        Guid CategoryId,
        string TitleAr,
        string TitleEn,
        decimal GoalAmount,
        DateTime EndDate,
        string? DescriptionAr = null,
        string? DescriptionEn = null
    ) : IRequest<Result<Guid>>;
