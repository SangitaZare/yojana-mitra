using FluentValidation;

namespace YojanaMitra.Application.Households.GetHouseholds;

public class GetHouseholdsQueryValidator : AbstractValidator<GetHouseholdsQuery>
{
    public GetHouseholdsQueryValidator()
    {
        RuleFor(q => q.Page).GreaterThanOrEqualTo(1);
        RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
        RuleFor(q => q.Search).MaximumLength(100);
    }
}
