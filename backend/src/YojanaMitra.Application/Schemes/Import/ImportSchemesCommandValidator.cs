using FluentValidation;

namespace YojanaMitra.Application.Schemes.Import;

public class ImportSchemesCommandValidator : AbstractValidator<ImportSchemesCommand>
{
    public ImportSchemesCommandValidator()
    {
        RuleFor(c => c.Schemes)
            .NotEmpty()
            .Must(s => s.Count <= 200).WithMessage("Import at most 200 schemes at a time.")
            .Must(s => s.Select(x => x.Code).Distinct().Count() == s.Count).WithMessage("Scheme codes must be unique.");

        RuleForEach(c => c.Schemes).ChildRules(scheme =>
        {
            scheme.RuleFor(s => s.Code).NotEmpty().Matches("^[A-Z0-9_]{2,50}$")
                .WithMessage("Code must be 2–50 capital letters, digits or underscores.");
            scheme.RuleFor(s => s.NameEn).NotEmpty().MaximumLength(200);
            scheme.RuleFor(s => s.NameMr).NotEmpty().MaximumLength(200);
            scheme.RuleFor(s => s.NameHi).NotEmpty().MaximumLength(200);
            scheme.RuleFor(s => s.Level).IsInEnum();
            scheme.RuleFor(s => s.Category).IsInEnum();
            scheme.RuleFor(s => s.BenefitEn).MaximumLength(300);
            scheme.RuleFor(s => s.BenefitMr).MaximumLength(300);
            scheme.RuleFor(s => s.BenefitHi).MaximumLength(300);
            scheme.RuleFor(s => s.OfficialUrl).Must(BeHttpsUrl).When(s => s.OfficialUrl is not null)
                .WithMessage("Official URL must be an https:// link.");
            scheme.RuleFor(s => s.SourceUrl).Must(BeHttpsUrl).When(s => s.SourceUrl is not null)
                .WithMessage("Source URL must be an https:// link.");
        });
    }

    private static bool BeHttpsUrl(string? url) =>
        url is { Length: <= 500 }
        && Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && uri.Scheme == Uri.UriSchemeHttps;
}
