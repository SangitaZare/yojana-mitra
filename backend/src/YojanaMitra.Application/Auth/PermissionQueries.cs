using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;

namespace YojanaMitra.Application.Auth;

public static class PermissionQueries
{
    /// <summary>All permission codes a user has through any of their roles, sorted.</summary>
    public static async Task<string[]> GetPermissionCodesAsync(this IApplicationDbContext db, int userId, CancellationToken cancellationToken) =>
        await db.UserRoles
            .Where(ur => ur.UserId == userId)
            .SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.Code))
            .Distinct()
            .OrderBy(code => code)
            .ToArrayAsync(cancellationToken);
}
