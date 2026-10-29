using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Models;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Application.Households.Dtos;

namespace YojanaMitra.Application.Households.GetHouseholds;

public class GetHouseholdsQueryHandler(IApplicationDbContext db, VillageAccess access, IMapper mapper)
    : IRequestHandler<GetHouseholdsQuery, PagedResult<HouseholdListItemDto>>
{
    public async Task<PagedResult<HouseholdListItemDto>> Handle(GetHouseholdsQuery request, CancellationToken cancellationToken)
    {
        var query = db.Households.AsNoTracking();

        // Village scope first: a Sahayak never even counts other villages' families.
        var allowed = await access.GetAllowedVillageIdsAsync(cancellationToken);
        if (allowed is not null)
        {
            var villageIds = allowed.ToArray();
            query = query.Where(h => villageIds.Contains(h.VillageId));
        }

        if (request.VillageId is { } villageId)
        {
            query = query.Where(h => h.VillageId == villageId);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(h =>
                h.YojanaPatraNo.Contains(search)
                || h.Members.Any(m => m.FullNameEn.Contains(search) || (m.FullNameMr != null && m.FullNameMr.Contains(search))));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(h => h.CreatedAtUtc)
            .ThenByDescending(h => h.Id)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ProjectTo<HouseholdListItemDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return new PagedResult<HouseholdListItemDto>(items, request.Page, request.PageSize, totalCount);
    }
}
