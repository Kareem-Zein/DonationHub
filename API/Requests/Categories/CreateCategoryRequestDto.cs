namespace API.Requests.Categories;

public sealed record CreateCategoryRequestDto(string NameAr, string NameEn, string? DescriptionAr = null, string? DescriptionEn = null);
