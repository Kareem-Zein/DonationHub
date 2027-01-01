using FluentValidation;

namespace Application.Features.Campaigns.Update;

internal class UpdateCampaignValidator : AbstractValidator<UpdateCampaignCommand>
{
    public UpdateCampaignValidator(TimeProvider timeProvider)
    {
        RuleFor(r => r.TitleAr)
            .Must(v => v is null || !string.IsNullOrWhiteSpace(v)).WithMessage("Title ar required")
            .Must(v => v is null || v.Length <= 100).WithMessage("Title ar must not exceed 100 characters");

        RuleFor(r => r.TitleEn)
            .Must(v => v is null || !string.IsNullOrWhiteSpace(v)).WithMessage("Title en required")
            .Must(v => v is null || v.Length <= 100).WithMessage("Title en must not exceed 100 characters");

        RuleFor(r => r.RowVersion)
            .NotEmpty().WithMessage("Row version is required");

        RuleFor(x => x.GoalAmount)
           .GreaterThan(0)
           .WithMessage("Goal amount must be greater than zero.");

        RuleFor(x => x.EndDate)
            .GreaterThan(timeProvider.GetUtcNow().UtcDateTime)
            .WithMessage("End date must be in the future.");
    }
}
