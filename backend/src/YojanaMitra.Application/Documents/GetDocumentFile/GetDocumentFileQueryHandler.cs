using MediatR;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Application.Documents.Dtos;
using YojanaMitra.Application.Households;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Documents.GetDocumentFile;

public class GetDocumentFileQueryHandler(
    IApplicationDbContext db,
    VillageAccess access,
    ICurrentUser currentUser,
    IFileStorage storage,
    TimeProvider timeProvider) : IRequestHandler<GetDocumentFileQuery, DocumentFile>
{
    public async Task<DocumentFile> Handle(GetDocumentFileQuery request, CancellationToken cancellationToken)
    {
        var document = await db.FindDocumentAsync(access, request.Id, cancellationToken);

        // Identity documents are sensitive: record who opened which one.
        db.AddAudit(currentUser.UserId, "DocumentViewed", nameof(PersonDocument), document.Id, timeProvider.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(cancellationToken);

        return new DocumentFile(await storage.OpenReadAsync(document.StoredFileKey, cancellationToken), document.ContentType);
    }
}
