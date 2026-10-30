using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Application.Households;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Documents.UploadDocument;

public class UploadDocumentCommandHandler(
    IApplicationDbContext db,
    VillageAccess access,
    ICurrentUser currentUser,
    IFileStorage storage,
    TimeProvider timeProvider) : IRequestHandler<UploadDocumentCommand, int>
{
    public async Task<int> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
    {
        var person = await db.FindPersonAsync(access, request.PersonId, cancellationToken);

        if (!await db.DocumentTypes.AnyAsync(t => t.Id == request.DocumentTypeId, cancellationToken))
        {
            throw Invalid(nameof(request.DocumentTypeId), "Choose a document type from the list.");
        }

        // At most 5 MB (checked by the validator), so reading it into memory is fine.
        using var buffer = new MemoryStream();
        await request.Content.CopyToAsync(buffer, cancellationToken);
        var fileType = FileSignatures.Detect(buffer.GetBuffer().AsSpan(0, (int)Math.Min(buffer.Length, 16)))
            ?? throw Invalid("File", "Only PDF, JPG or PNG files are allowed.");

        buffer.Position = 0;
        var key = await storage.SaveAsync(buffer, fileType.Extension, cancellationToken);

        var document = new PersonDocument
        {
            PersonId = person.Id,
            DocumentTypeId = request.DocumentTypeId,
            StoredFileKey = key,
            ContentType = fileType.ContentType,
            SizeBytes = buffer.Length,
            UploadedByUserId = currentUser.UserId,
        };
        db.PersonDocuments.Add(document);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            // The row was not saved: do not leave an orphan file behind.
            await storage.DeleteAsync(key, CancellationToken.None);
            throw;
        }

        // The audit row needs the new id, so it is saved in a second step.
        db.AddAudit(currentUser.UserId, "DocumentUploaded", nameof(PersonDocument), document.Id, timeProvider.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(cancellationToken);

        return document.Id;
    }

    private static ValidationException Invalid(string property, string message) =>
        new([new ValidationFailure(property, message)]);
}
