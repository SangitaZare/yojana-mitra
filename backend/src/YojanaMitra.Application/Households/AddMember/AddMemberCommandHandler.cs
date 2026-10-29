using MediatR;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Application.Households.Inputs;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Households.AddMember;

public class AddMemberCommandHandler(
    IApplicationDbContext db,
    VillageAccess access,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : IRequestHandler<AddMemberCommand, int>
{
    public async Task<int> Handle(AddMemberCommand request, CancellationToken cancellationToken)
    {
        var household = await db.FindHouseholdAsync(access, request.HouseholdId, cancellationToken);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var person = new Person { HouseholdId = household.Id, IsHead = false, RelationToHead = request.RelationToHead };
        request.Person.ApplyTo(person);
        person.Consents.Add(new ConsentRecord { GivenAtUtc = now, CollectedByUserId = currentUser.UserId, Method = request.Consent.Method });

        db.People.Add(person);
        await db.SaveChangesAsync(cancellationToken);

        db.AddAudit(currentUser.UserId, "MemberAdded", nameof(Person), person.Id, now);
        await db.SaveChangesAsync(cancellationToken);
        return person.Id;
    }
}
