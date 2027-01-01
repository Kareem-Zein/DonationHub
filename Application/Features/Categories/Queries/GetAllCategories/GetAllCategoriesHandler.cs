using Application.Abstractions.Interfaces.Repositories;
using Application.Abstractions.Interfaces.Services;
using Application.Features.Categories.Queries.GetById;
using Domain.Abstractions;
using Domain.Entities.Category;
using MediatR;

namespace Application.Features.Categories.Queries.GetAllCategories;

internal class GetAllCategoriesHandler
    (
        IReadOnlyRepository<Category> repo,
        IAnonymousUserService anonymousUserService
    ): IRequestHandler<GetAllCategoriesQuery, Result<List<CategoryResponseDto>>>
{
    public async Task<Result<List<CategoryResponseDto>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        return (await repo.ListAsync(c => new CategoryResponseDto
        {
            Name = anonymousUserService.GetLanguage() == Domain.Enums.Language.AR ? c.NameAr : c.NameEn,
            Description = anonymousUserService.GetLanguage() == Domain.Enums.Language.AR ? c.DescriptionAr : c.DescriptionEn,
            Id = c.Id
        }, cancellationToken)).ToList();
    }
}
