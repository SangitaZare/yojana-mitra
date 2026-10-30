using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Documents.Dtos;

namespace YojanaMitra.Application.Documents.GetDocumentTypes;

public class GetDocumentTypesQueryHandler(IApplicationDbContext db, IMapper mapper)
    : IRequestHandler<GetDocumentTypesQuery, IReadOnlyList<DocumentTypeDto>>
{
    public async Task<IReadOnlyList<DocumentTypeDto>> Handle(GetDocumentTypesQuery request, CancellationToken cancellationToken) =>
        await db.DocumentTypes
            .AsNoTracking()
            .OrderBy(t => t.Id)
            .ProjectTo<DocumentTypeDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
}
