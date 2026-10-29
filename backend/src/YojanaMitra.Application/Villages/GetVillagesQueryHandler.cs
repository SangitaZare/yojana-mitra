using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Security;

namespace YojanaMitra.Application.Villages;

public class GetVillagesQueryHandler(IApplicationDbContext db, VillageAccess access, IMapper mapper)
    : IRequestHandler<GetVillagesQuery, IReadOnlyList<VillageDto>>
{
    public async Task<IReadOnlyList<VillageDto>> Handle(GetVillagesQuery request, CancellationToken cancellationToken)
    {
        var query = db.Villages.AsNoTracking();
        var allowed = await access.GetAllowedVillageIdsAsync(cancellationToken);
        if (allowed is not null)
        {
            var villageIds = allowed.ToArray();
            query = query.Where(v => villageIds.Contains(v.Id));
        }

        return await query
            .OrderBy(v => v.NameEn)
            .ProjectTo<VillageDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
