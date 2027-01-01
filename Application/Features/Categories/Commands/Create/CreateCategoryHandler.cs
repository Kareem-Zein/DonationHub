using Application.Abstractions.Interfaces;
using Application.Abstractions.Interfaces.Repositories;
using Application.Abstractions.Interfaces.Services;
using Application.Exceptions;
using Domain.Abstractions;
using Domain.Entities.Category;
using MediatR;

namespace Application.Features.Categories.Commands.Create;

internal class CreateCategoryHandler
    (
        IReadOnlyRepository<Category> caregoryReadRepo,
        IGenericRepository<Category> categoryWriteRepo,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        ICurrentUserService currentUserService
    ): IRequestHandler<CreateCategoryCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        if (currentUserService.IsAdmin == false)
            return Result<Guid>.Failure(Error.Forbidden("Forbidden", "You do not have permission to access this resource."));

        try
        {
            var existingCategory = await caregoryReadRepo.FirstOrDefaultAsync(c => new
            {
                c.NameAr,
                c.NameEn
            }, c => c.NameAr == request.NameAr || c.NameEn == request.NameEn, cancellationToken);

            if (existingCategory != null)
            {
                bool isArConflicted = existingCategory.NameAr.Equals(request.NameAr, StringComparison.OrdinalIgnoreCase);

                if (isArConflicted)
                {
                    return Result<Guid>.Failure(Error.Conflict(ErrorCatalog.Category.NameArExists, $"Category with the same Arabic name already exists. Conflicted name is : {existingCategory.NameAr}"));
                }
                else
                {
                    return Result<Guid>.Failure(Error.Conflict(ErrorCatalog.Category.NameEnExists, $"Category with the same English name already exists. Conflicted name is : {existingCategory.NameEn}"));
                }
            }

            var entity = Category.Create(request.NameAr, request.NameEn, request.DescriptionAr, request.DescriptionEn, timeProvider.GetUtcNow());

            if (entity.IsFailure)
                return Result<Guid>.Failure(entity.Errors.ToArray());

            await categoryWriteRepo.AddAsync(entity.Value!, cancellationToken);
            var rowsEffected = await unitOfWork.SaveChangesAsync(cancellationToken);

            return rowsEffected > 0 ? Result<Guid>.Success(entity.Value!.Id) : Result<Guid>.Failure(Error.Failure(ErrorCatalog.Category.Failure, "Failed to create category."));
        }
        catch (DuplicationException e)
        {
            return Result<Guid>.Failure(Error.Conflict($"Category.{e.ColumnName}Exists", $"A category with the same {e.ColumnName} already exists."));
        }
    }
}
