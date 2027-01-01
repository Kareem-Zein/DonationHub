using FluentValidation;

namespace Application.Features.Categories.Commands.Update
{
    internal sealed class UpdateCategoryValidator : AbstractValidator<UpdateCategoryCommand>
    {
        public UpdateCategoryValidator()
        {
            RuleFor(c => c.NameAr)
                .Must(name => name is null || !string.IsNullOrWhiteSpace(name))
                .WithMessage("Arabic name cannot be empty.")
                .MaximumLength(100)
                .WithMessage("Arabic name must not exceed 100 characters.");

            RuleFor(c => c.NameEn)
                .Must(name => name is null || !string.IsNullOrWhiteSpace(name))
                .WithMessage("English name cannot be empty.")
                .MaximumLength(100)
                .WithMessage("English name must not exceed 100 characters.");
        }
    }
}
