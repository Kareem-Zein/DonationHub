namespace API.Requests.Campaigns;

public sealed record CreateCampaignRequestDto
    (
        string TitleAr, 
        string TitleEn, 
        decimal GoalAmount, 
        DateTime EndDate, 
        string? DescriptionAr = null, 
        string? DescriptionEn = null
    );
