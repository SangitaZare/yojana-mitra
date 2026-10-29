using FluentValidation;
using YojanaMitra.Application.Households.Inputs;

namespace YojanaMitra.Application.Households.RecordConsent;

public class RecordConsentCommandValidator : AbstractValidator<RecordConsentCommand>
{
    public RecordConsentCommandValidator()
    {
        RuleFor(c => c.Consent).NotNull().SetValidator(new ConsentInputValidator());
    }
}
