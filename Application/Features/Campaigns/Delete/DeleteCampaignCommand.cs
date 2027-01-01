using Domain.Abstractions;
using MediatR;

namespace Application.Features.Campaigns.Delete;

public sealed record DeleteCampaignCommand(Guid Id) : IRequest<Result>;
