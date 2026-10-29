using FluentValidation;

namespace YojanaMitra.Application.Households.Inputs;

public class PersonDetailsInputValidator : AbstractValidator<PersonDetailsInput>
{
    public PersonDetailsInputValidator(TimeProvider timeProvider)
    {
        RuleFor(p => p.FullNameEn).NotEmpty().MaximumLength(150);
        RuleFor(p => p.FullNameMr).MaximumLength(150);
        RuleFor(p => p.Gender).IsInEnum();
        RuleFor(p => p.MaritalStatus).IsInEnum();
        RuleFor(p => p.Occupation).MaximumLength(100);

        RuleFor(p => p.DateOfBirth)
            .Must(dob => dob <= Today(timeProvider)).WithMessage("Date of birth cannot be in the future.")
            .Must(dob => dob > Today(timeProvider).AddYears(-120)).WithMessage("Check the date of birth (more than 120 years ago).");

        // Privacy rule: never accept a full Aadhaar number, only the last 4 digits.
        RuleFor(p => p.AadhaarLast4)
            .Matches(@"^\d{4}$").When(p => !string.IsNullOrEmpty(p.AadhaarLast4))
            .WithMessage("Enter only the last 4 digits of Aadhaar.");

        RuleFor(p => p.Mobile)
            .Matches(@"^[6-9]\d{9}$").When(p => !string.IsNullOrEmpty(p.Mobile))
            .WithMessage("Enter a 10-digit mobile number.");
    }

    private static DateOnly Today(TimeProvider timeProvider) =>
        DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
}
