using MediatR;
using Microsoft.Extensions.Logging;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Exceptions;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Application.Households;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Documents.DeleteDocument;

public class DeleteDocumentCommandHandler(
    IApplicationDbContext db,
    VillageAccess access,
    ICurrentUser currentUser,
    IFileStorage storage,
    TimeProvider timeProvider,
    ILogger<DeleteDocumentCommandHandler> logger) : IRequestHandler<DeleteDocumentCommand>
{
    public async Task Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await db.FindDocumentAsync(access, request.Id, cancellationToken);
        if (document.Status == DocumentStatus.Verified)
        {
            throw new ConflictException("A verified document cannot be deleted.");
        }

        db.PersonDocuments.Remove(document);
        db.AddAudit(currentUser.UserId, "DocumentDeleted", nameof(PersonDocument), document.Id, timeProvider.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(cancellationToken);

        // The file goes only after the row is gone. If this fails, an unused file is left behind,
        // which is harmless; the other order could leave a row pointing at a missing file.
        try
        {
            await storage.DeleteAsync(document.StoredFileKey, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Stored file of deleted document {DocumentId} could not be removed", document.Id);
        }
    }
}
