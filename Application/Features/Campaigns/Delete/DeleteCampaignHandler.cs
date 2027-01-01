using Application.Abstractions.Interfaces;
using Application.Abstractions.Interfaces.Repositories;
using Domain.Abstractions;
using Domain.Entities;
using MediatR;

namespace Application.Features.Campaigns.Delete;

internal class DeleteCampaignHandler
    (
        IGenericRepository<Campaign> writeRepo,
        IUnitOfWork unitOfWork
    ): IRequestHandler<DeleteCampaignCommand, Result>
{
    public async Task<Result> Handle(DeleteCampaignCommand request, CancellationToken cancellationToken)
    {
        var campaign = await writeRepo.GetByIdAsync(request.Id, cancellationToken);

        if (campaign is null)
            return Result.Failure(Error.NotFound("Campaign.NotFound", "Campaign not found."));

        writeRepo.Remove(campaign);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
