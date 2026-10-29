using FluentValidation;

namespace YojanaMitra.Application.Households.Inputs;

public class ConsentInputValidator : AbstractValidator<ConsentInput>
{
    public ConsentInputValidator()
    {
        RuleFor(c => c.Given).Equal(true).WithMessage("Record the villager's consent before saving their details.");
        RuleFor(c => c.Method).IsInEnum();
    }
}
