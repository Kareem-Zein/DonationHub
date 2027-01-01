using Application.Abstractions.Interfaces;
using Application.Abstractions.Interfaces.Repositories;
using Application.Abstractions.Interfaces.Services;
using Application.Exceptions;
using Domain.Abstractions;
using Domain.Entities;
using Domain.Entities.Category;
using Domain.ValueObjects;
using MediatR;

namespace Application.Features.Campaigns.Create;

internal class CreateCampaignHandler
    (
        IGenericRepository<Campaign> writeRepo,
        IReadOnlyRepository<Category> categoryReadRepo,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider
    ): IRequestHandler<CreateCampaignCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateCampaignCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (!await categoryReadRepo.AnyAsync(c => c.Id == request.CategoryId, cancellationToken))
                return Result<Guid>.Failure(Error.NotFound(ErrorCatalog.Category.NotFound, "Category not found."));

            var campaign = Campaign.Create(
                request.TitleAr, request.TitleEn,
                request.DescriptionAr, request.DescriptionEn, 
                Money.Create("USD", request.GoalAmount).Value!,
                request.EndDate, request.CategoryId, 
                currentUserService.GetCurrentUserId(), timeProvider.GetUtcNow());

            if (campaign.IsFailure)
                return Result<Guid>.Failure(campaign.Errors.ToArray());

            await writeRepo.AddAsync(campaign.Value!, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(campaign.Value!.Id);
        }
        catch (DuplicationException e)
        {
            return Result<Guid>.Failure(Error.Conflict($"Campaign.{e.Value}Exists", $"A campaign with the same {e.Value} already exists."));
        }
    }
}
