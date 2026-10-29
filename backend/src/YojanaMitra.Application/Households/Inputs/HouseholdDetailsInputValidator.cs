using FluentValidation;

namespace YojanaMitra.Application.Households.Inputs;

public class HouseholdDetailsInputValidator : AbstractValidator<HouseholdDetailsInput>
{
    public HouseholdDetailsInputValidator()
    {
        RuleFor(h => h.VillageId).GreaterThan(0).WithMessage("Choose a village.");
        RuleFor(h => h.RationCardType).IsInEnum();
        RuleFor(h => h.HouseType).IsInEnum();
        RuleFor(h => h.CookingFuel).IsInEnum();
        RuleFor(h => h.AnnualIncomeRupees)
            .InclusiveBetween(0, 100_000_000).When(h => h.AnnualIncomeRupees is not null)
            .WithMessage("Income must be between ₹0 and ₹10 crore.");
    }
}
