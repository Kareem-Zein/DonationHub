namespace API.Requests.Categories;

public sealed record UpdateCategoryRequestDto(string? NameAr = null, string? NameEn = null, string? DescriptionAr = null, string? DescriptionEn = null);
