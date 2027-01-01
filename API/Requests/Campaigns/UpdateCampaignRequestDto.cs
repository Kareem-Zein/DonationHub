namespace API.Requests.Campaigns;

public sealed record UpdateCampaignRequestDto
    (
        byte[] RowVersion,
        string? TitleAr = null,
        string? TitleEn = null,
        decimal? GoalAmount = null,
        DateTime? EndDate = null,
        string? DescriptionAr = null,
        string? DescriptionEn = null,
        Guid? NewCategoryId = null
    );
