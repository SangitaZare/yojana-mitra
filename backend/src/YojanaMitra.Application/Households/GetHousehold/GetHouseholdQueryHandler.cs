using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Exceptions;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Application.Households.Dtos;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Households.GetHousehold;

public class GetHouseholdQueryHandler(IApplicationDbContext db, VillageAccess access, IMapper mapper)
    : IRequestHandler<GetHouseholdQuery, HouseholdDetailDto>
{
    public async Task<HouseholdDetailDto> Handle(GetHouseholdQuery request, CancellationToken cancellationToken)
    {
        var household = await db.Households
            .AsNoTracking()
            .Where(h => h.Id == request.Id)
            .ProjectTo<HouseholdDetailDto>(mapper.ConfigurationProvider)
            .SingleOrDefaultAsync(cancellationToken);

        // Another village's family looks exactly like a missing one.
        if (household is null || !await access.CanAccessVillageAsync(household.Village.Id, cancellationToken))
        {
            throw new NotFoundException(nameof(Household), request.Id);
        }

        return household;
    }
}
