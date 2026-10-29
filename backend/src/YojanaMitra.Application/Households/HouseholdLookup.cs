using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Exceptions;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Households;

/// <summary>Loads households / people for editing, respecting the village scope (outside it = 404).</summary>
public static class HouseholdLookup
{
    public static async Task<Household> FindHouseholdAsync(
        this IApplicationDbContext db, VillageAccess access, int householdId, CancellationToken cancellationToken)
    {
        var household = await db.Households.SingleOrDefaultAsync(h => h.Id == householdId, cancellationToken);
        if (household is null || !await access.CanAccessVillageAsync(household.VillageId, cancellationToken))
        {
            throw new NotFoundException(nameof(Household), householdId);
        }
        return household;
    }

    public static async Task<Person> FindPersonAsync(
        this IApplicationDbContext db, VillageAccess access, int personId, CancellationToken cancellationToken)
    {
        var person = await db.People.Include(p => p.Household).SingleOrDefaultAsync(p => p.Id == personId, cancellationToken);
        if (person is null || !await access.CanAccessVillageAsync(person.Household.VillageId, cancellationToken))
        {
            throw new NotFoundException(nameof(Person), personId);
        }
        return person;
    }

    /// <summary>Audit entry with ids only, never names, mobile numbers or Aadhaar.</summary>
    public static void AddAudit(this IApplicationDbContext db, int userId, string action, string entityName, int entityId, DateTime now) =>
        db.AuditLogs.Add(new AuditLog
        {
            UserId = userId, Action = action, EntityName = entityName, EntityId = entityId.ToString(), AtUtc = now,
        });
}
