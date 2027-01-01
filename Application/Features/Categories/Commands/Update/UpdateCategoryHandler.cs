using Application.Abstractions.Interfaces;
using Application.Abstractions.Interfaces.Repositories;
using Application.Abstractions.Interfaces.Services;
using Application.Exceptions;
using Domain.Abstractions;
using Domain.Entities.Category;
using MediatR;

namespace Application.Features.Categories.Commands.Update;

internal class UpdateCategoryHandler
    (
        IGenericRepository<Category> categoryWriteRepo,
        IReadOnlyRepository<Category> categoryReadRepo,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService
    ): IRequestHandler<UpdateCategoryCommand, Result>
{
    public async Task<Result> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        if (currentUserService.IsAdmin == false)
            return Result<Guid>.Failure(Error.Forbidden("Forbidden", "You do not have permission to access this resource."));

        try
        {
            var category = await categoryWriteRepo.GetByIdAsync(request.Id, cancellationToken);

            if (category is null)
                return Result.Failure(Error.NotFound(ErrorCatalog.Category.NotFound, $"Category with id {request.Id} not found."));

            if (request.NameAr is not null && !request.NameAr.Equals(category.NameAr, StringComparison.OrdinalIgnoreCase))
            {
                if (await categoryReadRepo.AnyAsync(c => c.Id != request.Id && c.NameAr == request.NameAr, cancellationToken))
                    return Result.Failure(Error.Conflict(ErrorCatalog.Category.NameArExists, $"Category with the same Arabic name already exists. Conflicted name is : {request.NameAr}"));

                var nameArResult = category.SetNameAr(request.NameAr);

                if (nameArResult.IsFailure)
                    return nameArResult;
            }

            if (request.NameEn is not null && !request.NameEn.Equals(category.NameEn, StringComparison.OrdinalIgnoreCase))
            {
                if (await categoryReadRepo.AnyAsync(c => c.Id != request.Id && c.NameEn == request.NameEn, cancellationToken))
                    return Result.Failure(Error.Conflict(ErrorCatalog.Category.NameEnExists, $"Category with the same Arabic name already exists. Conflicted name is : {request.NameEn}"));

                var nameEnResult = category.SetNameEn(request.NameEn);

                if (nameEnResult.IsFailure)
                    return nameEnResult;
            }

            if (request.DescriptionAr is not null)
                category.SetDescriptionAr(request.DescriptionAr);

            if (request.DescriptionEn is not null)
                category.SetDescriptionEn(request.DescriptionEn);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        catch (DuplicationException e)
        {
            return Result<Guid>.Failure(Error.Conflict($"Category.Conflict", $"A category with the same {e.Value} already exists."));
        }
    }
}
