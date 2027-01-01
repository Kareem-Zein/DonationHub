using API.Requests.Categories;
using Application.Features.Categories.Commands.Create;
using Application.Features.Categories.Commands.Delete;
using Application.Features.Categories.Commands.Update;
using Asp.Versioning;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion(1)]
    [Authorize(Roles = nameof(AppRole.Admin))]
    public class CategoriesController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<Guid>> Create(CreateCategoryRequestDto request, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new CreateCategoryCommand(request.NameAr, request.NameEn, request.DescriptionAr, request.DescriptionEn), cancellationToken);
            return result.IsFailure ? result.ToActionResult(HttpContext) : Created($"categories/{result.Value!}", result.Value!);
        }
        
        
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, UpdateCategoryRequestDto request, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new UpdateCategoryCommand(id, request.NameAr, request.NameEn, request.DescriptionAr, request.DescriptionEn), cancellationToken);
            return result.IsFailure ? result.ToActionResult(HttpContext) : Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new DeleteCategoryCommand(id), cancellationToken);
            return result.IsFailure ? result.ToActionResult(HttpContext) : NoContent();
        }
    }
}
