using Application.Abstractions.Interfaces.Repositories;
using Application.Abstractions.Interfaces.Services;
using Domain.Abstractions;
using Domain.Entities.Category;
using MediatR;

namespace Application.Features.Categories.Queries.GetById;

internal class GetCategoryByIdHandler
    (
        IReadOnlyRepository<Category> categoryReadRepo,
        IAnonymousUserService anonymousUserService
    ): IRequestHandler<GetCategoryByIdQuery, Result<CategoryResponseDto>>
{
    public async Task<Result<CategoryResponseDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await categoryReadRepo.FirstOrDefaultAsync(c => new CategoryResponseDto
        {
            Name = anonymousUserService.GetLanguage() == Domain.Enums.Language.AR ? c.NameAr : c.NameEn,
            Description = anonymousUserService.GetLanguage() == Domain.Enums.Language.AR ? c.DescriptionAr : c.DescriptionEn,
            Id = c.Id
        }, c => c.Id == request.Id, cancellationToken);

        if (result is null)
            return Result<CategoryResponseDto>.Failure(Error.NotFound(ErrorCatalog.Category.NotFound, "Category not found"));

        return result;
    }
}
