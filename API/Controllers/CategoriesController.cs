using API.Requests.Categories;
using Application.Features.Categories.Commands.Create;
using Application.Features.Categories.Commands.Delete;
using Application.Features.Categories.Commands.Update;
using Application.Features.Categories.Queries.GetAllCategories;
using Application.Features.Categories.Queries.GetById;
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
            return result.IsFailure ? result.ToActionResult(HttpContext) : CreatedAtRoute(
                nameof(GetById),
                new { id = result.Value! },
                result.Value);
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

        [HttpGet("{id}", Name = nameof(GetById))]
        [AllowAnonymous]
        public async Task<ActionResult<CategoryResponseDto>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetCategoryByIdQuery(id), cancellationToken);
            return result.IsFailure ? result.ToActionResult(HttpContext) : Ok(result.Value!);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<CategoryResponseDto>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetAllCategoriesQuery(), cancellationToken);
            return result.IsFailure ? result.ToActionResult(HttpContext) : Ok(result.Value!);
        }
    }
}
