using FluentValidation;

namespace Application.Features.Campaigns.Create;

internal class CreateCampaignValidator : AbstractValidator<CreateCampaignCommand>
{
    public CreateCampaignValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.TitleAr)
            .NotEmpty()
            .WithMessage("Title in Arabic is required.")
            .MaximumLength(100).WithMessage("Title in Arabic must not exceed 100 characters.");

        RuleFor(x => x.TitleEn)
            .NotEmpty()
            .WithMessage("Title in English is required.")
            .MaximumLength(100).WithMessage("Title in English must not exceed 100 characters.");

        RuleFor(x => x.GoalAmount)
            .GreaterThan(0)
            .WithMessage("Goal amount must be greater than zero.");

        RuleFor(x => x.EndDate)
            .GreaterThan(timeProvider.GetUtcNow().UtcDateTime)
            .WithMessage("End date must be in the future.");
    }
}
