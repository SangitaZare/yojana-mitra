using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;

namespace YojanaMitra.Application.Permissions;

public class GetPermissionsQueryHandler(IApplicationDbContext db) : IRequestHandler<GetPermissionsQuery, IReadOnlyList<PermissionDto>>
{
    public async Task<IReadOnlyList<PermissionDto>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken) =>
        await db.Permissions
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Select(p => new PermissionDto(p.Id, p.Code, p.Description))
            .ToListAsync(cancellationToken);
}
