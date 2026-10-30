using FluentValidation;

namespace YojanaMitra.Application.Documents.ReviewDocument;

public class ReviewDocumentCommandValidator : AbstractValidator<ReviewDocumentCommand>
{
    public ReviewDocumentCommandValidator()
    {
        RuleFor(c => c.RejectionReason)
            .NotEmpty().WithMessage("Say why the document is rejected, so it can be fixed.")
            .When(c => !c.Approve);
        RuleFor(c => c.RejectionReason).MaximumLength(300);
    }
}
