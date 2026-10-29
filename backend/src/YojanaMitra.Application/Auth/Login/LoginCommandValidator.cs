using FluentValidation;

namespace YojanaMitra.Application.Auth.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(c => c.Mobile)
            .NotEmpty()
            .Matches(@"^[6-9]\d{9}$").WithMessage("Enter a 10-digit mobile number.");

        RuleFor(c => c.Password)
            .NotEmpty()
            .MaximumLength(128);
    }
}
