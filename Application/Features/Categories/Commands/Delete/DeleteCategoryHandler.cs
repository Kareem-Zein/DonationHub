using Application.Abstractions.Interfaces;
using Application.Abstractions.Interfaces.Repositories;
using Application.Abstractions.Interfaces.Services;
using Domain.Abstractions;
using Domain.Entities;
using Domain.Entities.Category;
using MediatR;

namespace Application.Features.Categories.Commands.Delete;

internal class DeleteCategoryHandler
    (
        IGenericRepository<Category> writeRepo,
        IReadOnlyRepository<Campaign> campaignReadRepo,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService
    ): IRequestHandler<DeleteCategoryCommand, Result>
{
    public async Task<Result> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        if (currentUserService.IsAdmin == false)
            return Result<Guid>.Failure(Error.Forbidden("Forbidden", "You do not have permission to access this resource."));

        var category = await writeRepo.GetByIdAsync(request.Id, cancellationToken);

        if (category is null)
        {
            return Result.Failure(Error.NotFound(ErrorCatalog.Category.NotFound, "Category not found"));
        }

        var canDelete = category.EnsureCanDelete(await campaignReadRepo.AnyAsync(ca => ca.CategoryId == request.Id, cancellationToken, true));

        if (canDelete.IsFailure)
            return canDelete;

        writeRepo.Remove(category);

        return await unitOfWork.SaveChangesAsync(cancellationToken) > 0 ? 
            Result.Success() : 
            Result.Failure(Error.Failure(ErrorCatalog.Category.DeleteFailed, "Failed to delete category"));
    }
}
