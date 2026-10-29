using FluentValidation;
using YojanaMitra.Application.Households.Inputs;

namespace YojanaMitra.Application.Households.UpdateHousehold;

public class UpdateHouseholdCommandValidator : AbstractValidator<UpdateHouseholdCommand>
{
    public UpdateHouseholdCommandValidator()
    {
        RuleFor(c => c.Household).NotNull().SetValidator(new HouseholdDetailsInputValidator());
    }
}
