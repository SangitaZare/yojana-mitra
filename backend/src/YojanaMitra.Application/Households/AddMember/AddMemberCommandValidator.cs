using FluentValidation;
using YojanaMitra.Application.Households.Inputs;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Households.AddMember;

public class AddMemberCommandValidator : AbstractValidator<AddMemberCommand>
{
    public AddMemberCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(c => c.Person).NotNull().SetValidator(new PersonDetailsInputValidator(timeProvider));
        RuleFor(c => c.Consent).NotNull().SetValidator(new ConsentInputValidator());
        RuleFor(c => c.RelationToHead)
            .IsInEnum()
            .NotEqual(RelationToHead.Self).WithMessage("The family already has a head; choose how this member is related.");
    }
}
