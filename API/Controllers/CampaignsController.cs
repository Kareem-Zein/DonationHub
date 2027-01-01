using API.Requests.Campaigns;
using Application.Features.Campaigns.Create;
using Application.Features.Campaigns.Delete;
using Application.Features.Campaigns.Update;
using Asp.Versioning;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("/api/{version:apiVersion}/[controller]")]
[ApiVersion(1)]
[Authorize(Roles = nameof(AppRole.Admin))]
public class CampaignsController(ISender sender) : ControllerBase
{
    [HttpPost("{categoryId}")]
    public async Task<ActionResult<Guid>> Create(Guid categoryId, [FromBody] CreateCampaignRequestDto request, CancellationToken cancellationToken)
    {
        var command = new CreateCampaignCommand(
                categoryId,
                request.TitleAr,
                request.TitleEn,
                request.GoalAmount,
                request.EndDate,
                request.DescriptionAr,
                request.DescriptionEn
            );

        var result = await sender.Send(command, cancellationToken);

        return result.IsFailure ? result.ToActionResult(HttpContext) : Created($"campaigns/{result.Value!}", result.Value!);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(Guid id, [FromBody] UpdateCampaignRequestDto request, CancellationToken cancellationToken)
    {
        var command = new UpdateCampaignCommand
            (
                request.RowVersion,
                id,
                request.TitleAr,
                request.TitleEn,
                request.GoalAmount,
                request.EndDate,
                request.DescriptionAr,
                request.DescriptionEn
            );

        var result = await sender.Send(command, cancellationToken);

        return result.ToActionResult(HttpContext);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteCampaignCommand(id), cancellationToken);
        return result.ToActionResult(HttpContext);
    }
}
