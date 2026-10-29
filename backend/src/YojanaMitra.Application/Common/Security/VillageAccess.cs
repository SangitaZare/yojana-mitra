using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Exceptions;

namespace YojanaMitra.Application.Common.Security;

/// <summary>
/// Data scope rule: Sahayaks and Supervisors work only with households in their assigned villages;
/// Admins see every village. Households outside the scope behave as if they do not exist (404),
/// so their existence is not revealed.
/// </summary>
public class VillageAccess(IApplicationDbContext db, ICurrentUser currentUser)
{
    public const string AdminRoleName = "Admin";

    private bool _loaded;
    private HashSet<int>? _allowedVillageIds;

    /// <summary>The village ids this user may see, or null when the user may see all villages.</summary>
    public async Task<IReadOnlySet<int>?> GetAllowedVillageIdsAsync(CancellationToken cancellationToken)
    {
        if (!_loaded)
        {
            var isAdmin = await db.UserRoles.AnyAsync(
                ur => ur.UserId == currentUser.UserId && ur.Role.Name == AdminRoleName, cancellationToken);

            _allowedVillageIds = isAdmin
                ? null
                : (await db.UserVillages
                    .Where(uv => uv.UserId == currentUser.UserId)
                    .Select(uv => uv.VillageId)
                    .ToListAsync(cancellationToken)).ToHashSet();
            _loaded = true;
        }

        return _allowedVillageIds;
    }

    public async Task<bool> CanAccessVillageAsync(int villageId, CancellationToken cancellationToken)
    {
        var allowed = await GetAllowedVillageIdsAsync(cancellationToken);
        return allowed is null || allowed.Contains(villageId);
    }

    /// <summary>For writes into a village (register, move a family): 403 if outside the user's villages.</summary>
    public async Task EnsureCanWriteToVillageAsync(int villageId, CancellationToken cancellationToken)
    {
        if (!await CanAccessVillageAsync(villageId, cancellationToken))
        {
            throw new ForbiddenException("You can only work with families in your own villages.");
        }
    }
}
