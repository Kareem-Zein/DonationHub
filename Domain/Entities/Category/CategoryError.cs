using Domain.Abstractions;

namespace Domain.Entities.Category;

public static class CategoryError
{
    public static Error TimeNowRequired => Error.Validation("Category.TimeNowRequired", "Creation time must be provided.");
    public static Error NameArRequired => Error.Validation("Category.NameArRequired", "Arabic name is required.");
    public static Error NameEnRequired => Error.Validation("Category.NameEnRequired", "English name is required.");
    public static Error DeleteRestrict => Error.Validation("Category.DeleteRestrict", "Cannot delete category because it has associated donations.");
}
