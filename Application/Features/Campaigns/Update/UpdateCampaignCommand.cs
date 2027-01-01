using Domain.Abstractions;
using MediatR;

namespace Application.Features.Campaigns.Update;

public sealed record UpdateCampaignCommand
    (
        byte[] RowVersion,
        Guid Id,
        string? TitleAr = null,
        string? TitleEn = null,
        decimal? GoalAmount = null,
        DateTime? EndDate = null,
        string? DescriptionAr = null,
        string? DescriptionEn = null,
        Guid? NewCategoryId = null
    ) : IRequest<Result>;
