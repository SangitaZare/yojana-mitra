using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Exceptions;
using YojanaMitra.Application.Villages;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Auth.Me;

public class GetCurrentUserQueryHandler(IApplicationDbContext db) : IRequestHandler<GetCurrentUserQuery, CurrentUserDto>
{
    public async Task<CurrentUserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        // Separate small queries instead of one query loading two collections (which multiplies rows).
        var user = await db.Users
            .AsNoTracking()
            .Where(u => u.Id == request.UserId && u.IsActive)
            .Select(u => new { u.Id, u.FullName, u.PreferredLanguage })
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(User), request.UserId);

        var roles = await db.UserRoles
            .Where(ur => ur.UserId == user.Id)
            .Select(ur => ur.Role.Name)
            .OrderBy(name => name)
            .ToListAsync(cancellationToken);

        var villages = await db.UserVillages
            .Where(uv => uv.UserId == user.Id)
            .OrderBy(uv => uv.Village.NameEn)
            .Select(uv => new VillageDto(uv.VillageId, uv.Village.NameEn, uv.Village.NameMr))
            .ToListAsync(cancellationToken);

        var permissions = await db.GetPermissionCodesAsync(user.Id, cancellationToken);

        return new CurrentUserDto(
            user.Id, user.FullName, user.PreferredLanguage, roles, villages,
            permissions, MenuBuilder.Build(permissions));
    }
}
