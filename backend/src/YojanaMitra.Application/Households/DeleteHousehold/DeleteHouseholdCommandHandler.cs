using MediatR;
using Microsoft.Extensions.Logging;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Households.DeleteHousehold;

public class DeleteHouseholdCommandHandler(
    IApplicationDbContext db,
    VillageAccess access,
    ICurrentUser currentUser,
    TimeProvider timeProvider,
    ILogger<DeleteHouseholdCommandHandler> logger) : IRequestHandler<DeleteHouseholdCommand>
{
    public async Task Handle(DeleteHouseholdCommand request, CancellationToken cancellationToken)
    {
        var household = await db.FindHouseholdAsync(access, request.Id, cancellationToken);

        db.Households.Remove(household); // the interceptor turns this into IsDeleted = true
        db.AddAudit(currentUser.UserId, "HouseholdDeleted", nameof(Household), household.Id, timeProvider.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Household {HouseholdId} deleted by user {UserId}", household.Id, currentUser.UserId);
    }
}
