using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Application.Documents.Dtos;
using YojanaMitra.Application.Households;

namespace YojanaMitra.Application.Documents.GetHouseholdDocuments;

public class GetHouseholdDocumentsQueryHandler(IApplicationDbContext db, VillageAccess access, IMapper mapper)
    : IRequestHandler<GetHouseholdDocumentsQuery, IReadOnlyList<PersonDocumentDto>>
{
    public async Task<IReadOnlyList<PersonDocumentDto>> Handle(GetHouseholdDocumentsQuery request, CancellationToken cancellationToken)
    {
        // 404 for a missing family or one outside the user's villages.
        await db.FindHouseholdAsync(access, request.HouseholdId, cancellationToken);

        return await db.PersonDocuments
            .AsNoTracking()
            .Where(d => d.Person.HouseholdId == request.HouseholdId)
            .OrderByDescending(d => d.CreatedAtUtc)
            .ThenByDescending(d => d.Id)
            .ProjectTo<PersonDocumentDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
