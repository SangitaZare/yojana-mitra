using FluentValidation;
using YojanaMitra.Application.Households.Inputs;

namespace YojanaMitra.Application.Households.RegisterHousehold;

public class RegisterHouseholdCommandValidator : AbstractValidator<RegisterHouseholdCommand>
{
    public RegisterHouseholdCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(c => c.Household).NotNull().SetValidator(new HouseholdDetailsInputValidator());
        RuleFor(c => c.Head).NotNull().SetValidator(new PersonDetailsInputValidator(timeProvider));
        RuleFor(c => c.Consent).NotNull().SetValidator(new ConsentInputValidator());
    }
}
