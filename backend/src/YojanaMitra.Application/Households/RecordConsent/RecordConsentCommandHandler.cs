using MediatR;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Households.RecordConsent;

public class RecordConsentCommandHandler(
    IApplicationDbContext db,
    VillageAccess access,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : IRequestHandler<RecordConsentCommand>
{
    public async Task Handle(RecordConsentCommand request, CancellationToken cancellationToken)
    {
        var person = await db.FindPersonAsync(access, request.PersonId, cancellationToken);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        db.ConsentRecords.Add(new ConsentRecord
        {
            PersonId = person.Id, GivenAtUtc = now, CollectedByUserId = currentUser.UserId, Method = request.Consent.Method,
        });
        db.AddAudit(currentUser.UserId, "ConsentRecorded", nameof(Person), person.Id, now);
        await db.SaveChangesAsync(cancellationToken);
    }
}
