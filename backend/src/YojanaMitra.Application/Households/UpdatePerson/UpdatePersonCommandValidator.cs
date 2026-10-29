using FluentValidation;
using YojanaMitra.Application.Households.Inputs;

namespace YojanaMitra.Application.Households.UpdatePerson;

public class UpdatePersonCommandValidator : AbstractValidator<UpdatePersonCommand>
{
    public UpdatePersonCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(c => c.Person).NotNull().SetValidator(new PersonDetailsInputValidator(timeProvider));
        RuleFor(c => c.RelationToHead).IsInEnum();
    }
}
