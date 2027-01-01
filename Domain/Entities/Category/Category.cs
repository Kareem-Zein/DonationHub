using Domain.Abstractions;
using Domain.Entities.Base;

namespace Domain.Entities.Category;

public sealed class Category : SoftDeletableEntity
{
    public string NameAr { get; private set; } = null!;
    public string NameEn { get; private set; } = null!;
    public string? DescriptionAr { get; private set; }
    public string? DescriptionEn { get; private set; }

    private Category() { }

    public static Result<Category> Create(
        string nameAr,
        string nameEn,
        string? descriptionAr,
        string? descriptionEn,
        DateTimeOffset timeNow)
    {
        if (timeNow == default)
            return Result<Category>.Failure(CategoryError.TimeNowRequired);

        var category = new Category();

        var nameResult = category.SetName(nameAr, nameEn);

        if (nameResult.IsFailure)
            return Result<Category>.Failure(nameResult.Errors.ToArray());

        category.SetDescription(descriptionAr, descriptionEn);
        category.SetCreatedAtUtc(timeNow);

        return Result<Category>.Success(category);
    }

    public Result SetName(string nameAr, string nameEn)
    {
        var errors = new List<Error>();

        var nameArResult = SetNameAr(nameAr);
        var nameEnResult = SetNameEn(nameEn);

        errors.AddRange(nameArResult.Errors);
        errors.AddRange(nameEnResult.Errors);

        if (errors.Count > 0)
            return Result.Failure(errors.ToArray());

        return Result.Success();
    }

    public Result SetNameAr(string nameAr)
    {
        if (string.IsNullOrWhiteSpace(nameAr))
            return Result.Failure(CategoryError.NameArRequired);

        NameAr = nameAr.Trim();

        return Result.Success();
    }
    
    public Result SetNameEn(string nameEn)
    {
        if (string.IsNullOrWhiteSpace(nameEn))
            return Result.Failure(CategoryError.NameEnRequired);

        NameEn = nameEn.Trim();

        return Result.Success();
    }

    public void SetDescription(string? descriptionAr, string? descriptionEn)
    {
        SetDescriptionAr(descriptionAr);
        SetDescriptionEn(descriptionEn);
    }
    
    
    public void SetDescriptionAr(string? descriptionAr)
    {
        DescriptionAr = descriptionAr?.Trim();
    }
    
    public void SetDescriptionEn(string? descriptionEn)
    {
        DescriptionEn = descriptionEn?.Trim();
    }

    public Result EnsureCanDelete(bool hasCampaigns)
        => hasCampaigns ? Result.Failure(CategoryError.DeleteRestrict) : Result.Success();
}