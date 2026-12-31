using FluentValidation;

namespace Application.Features.Auth.Commands.Login;

internal class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(r => r.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email not valid");

        RuleFor(r => r.Password)
            .NotEmpty().WithMessage("Password is required");
    }
}
