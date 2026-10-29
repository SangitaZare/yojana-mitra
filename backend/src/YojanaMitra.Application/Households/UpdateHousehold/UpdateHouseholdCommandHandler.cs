using MediatR;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Application.Households.Inputs;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Households.UpdateHousehold;

public class UpdateHouseholdCommandHandler(
    IApplicationDbContext db,
    VillageAccess access,
    ICurrentUser currentUser,
    TimeProvider timeProvider) : IRequestHandler<UpdateHouseholdCommand>
{
    public async Task Handle(UpdateHouseholdCommand request, CancellationToken cancellationToken)
    {
        var household = await db.FindHouseholdAsync(access, request.Id, cancellationToken);
        if (request.Household.VillageId != household.VillageId)
        {
            // Moving a family is allowed only into one of the user's own villages.
            await access.EnsureCanWriteToVillageAsync(request.Household.VillageId, cancellationToken);
        }

        request.Household.ApplyTo(household);
        db.AddAudit(currentUser.UserId, "HouseholdUpdated", nameof(Household), household.Id, timeProvider.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(cancellationToken);
    }
}
