using FluentValidation;

namespace YojanaMitra.Application.Documents.UploadDocument;

public class UploadDocumentCommandValidator : AbstractValidator<UploadDocumentCommand>
{
    public UploadDocumentCommandValidator()
    {
        RuleFor(c => c.DocumentTypeId).GreaterThan(0);
        RuleFor(c => c.Length)
            .GreaterThan(0).WithMessage("Choose a file to upload.")
            .LessThanOrEqualTo(FileSignatures.MaxSizeBytes).WithMessage("The file is larger than 5 MB.")
            .OverridePropertyName("File");
    }
}
