using Application.Abstractions.Interfaces;
using Application.Abstractions.Interfaces.Repositories;
using Application.Exceptions;
using Domain.Abstractions;
using Domain.Entities;
using Domain.Entities.Category;
using Domain.ValueObjects;
using MediatR;

namespace Application.Features.Campaigns.Update;

internal class UpdateCampaignHandler
    (
        IGenericRepository<Campaign> campaignWriteRepo,
        IReadOnlyRepository<Campaign> campaignReadRepo,
        IReadOnlyRepository<Category> categoryReadRepo,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider
    ): IRequestHandler<UpdateCampaignCommand, Result>
{
    public async Task<Result> Handle(UpdateCampaignCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var campaign = await campaignWriteRepo.GetByIdAsync(request.Id, cancellationToken);

            if (campaign is null)
                return Result.Failure(Error.NotFound("Campaign.NotFound", "Campaign not found."));

            if (campaign.RowVersion.SequenceEqual(request.RowVersion) == false)
                return Result.Failure(Error.Conflict("Campaign.ConcurrencyConflict", "Campaign has been modified by another user."));

            if (request.NewCategoryId is not null && request.NewCategoryId != campaign.CategoryId)
            {
                if (!await categoryReadRepo.AnyAsync(c => c.Id == request.NewCategoryId, cancellationToken))
                    return Result<Guid>.Failure(Error.NotFound(ErrorCatalog.Category.NotFound, "Category not found."));

                var categoryIdResult = campaign.SetCategoryId(request.NewCategoryId.Value);

                if (categoryIdResult.IsFailure)
                    return categoryIdResult;
            }

            if (!string.IsNullOrWhiteSpace(request.TitleAr) && !request.TitleAr.Equals(campaign.TitleAr, StringComparison.OrdinalIgnoreCase))
            {
                if (await campaignReadRepo.AnyAsync(c => c.TitleAr == request.TitleAr && c.Id != request.Id, cancellationToken))
                    return Result.Failure(Error.Conflict($"Campaign.TitleArExists", $"A campaign with the same {request.TitleAr} already exists."));
            }
        
            if (!string.IsNullOrWhiteSpace(request.TitleEn) && !request.TitleEn.Equals(campaign.TitleEn, StringComparison.OrdinalIgnoreCase))
            {
                if (await campaignReadRepo.AnyAsync(c => c.TitleEn == request.TitleEn && c.Id != request.Id, cancellationToken))
                    return Result.Failure(Error.Conflict($"Campaign.TitleEnExists", $"A campaign with the same {request.TitleEn} already exists."));
            }

            if (!string.IsNullOrWhiteSpace(request.TitleAr) || !string.IsNullOrWhiteSpace(request.TitleEn))
            {
               var updateTitleResult = campaign.UpdateTitle(request.TitleAr ?? campaign.TitleAr, request.TitleEn ?? campaign.TitleEn);

                if (updateTitleResult.IsFailure)
                    return updateTitleResult;
            }

            campaign.UpdateDescription(request.DescriptionAr ?? campaign.DescriptionAr, request.DescriptionEn ?? campaign.DescriptionEn);

            if (request.EndDate.HasValue && request.EndDate.Value.ToUniversalTime() != campaign.EndDateUtc)
            {
                var endDateResult = campaign.UpdateEndDate(request.EndDate.Value, timeProvider.GetUtcNow());

                if (endDateResult.IsFailure)
                    return endDateResult;
            }

            if (request.GoalAmount.HasValue && request.GoalAmount.Value != campaign.GoalAmount.Amount)
            {
                var goalAmountResult = campaign.UpdateGoalAmount(Money.Create("USD", request.GoalAmount.Value).Value!, timeProvider.GetUtcNow());

                if (goalAmountResult.IsFailure)
                    return goalAmountResult;
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        catch (DuplicationException e)
        {
            return Result<Guid>.Failure(Error.Conflict($"Campaign.Conflict", $"A campaign with the same {e.Value} already exists."));
        }
    }
}
