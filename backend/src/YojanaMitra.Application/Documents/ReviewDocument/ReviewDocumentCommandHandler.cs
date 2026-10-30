using MediatR;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Exceptions;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Application.Households;
using YojanaMitra.Domain.Entities;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Documents.ReviewDocument;

public class ReviewDocumentCommandHandler(
    IApplicationDbContext db,
    VillageAccess access,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : IRequestHandler<ReviewDocumentCommand>
{
    public async Task Handle(ReviewDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await db.FindDocumentAsync(access, request.Id, cancellationToken);

        // Four-eyes rule: the person who uploaded a document cannot also approve it.
        if (document.UploadedByUserId == currentUser.UserId)
        {
            throw new ForbiddenException("Someone else must review a document you uploaded.");
        }
        if (document.Status != DocumentStatus.Uploaded)
        {
            throw new ConflictException("This document has already been reviewed.");
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        document.Status = request.Approve ? DocumentStatus.Verified : DocumentStatus.Rejected;
        document.RejectionReason = request.Approve ? null : request.RejectionReason!.Trim();
        document.VerifiedByUserId = currentUser.UserId;
        document.VerifiedAtUtc = now;

        db.AddAudit(currentUser.UserId, request.Approve ? "DocumentVerified" : "DocumentRejected", nameof(PersonDocument), document.Id, now);
        await db.SaveChangesAsync(cancellationToken);
    }
}
