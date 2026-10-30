using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Exceptions;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Documents;

public static class DocumentLookup
{
    /// <summary>Loads a document for its handler; outside the village scope it looks missing (404).</summary>
    public static async Task<PersonDocument> FindDocumentAsync(
        this IApplicationDbContext db, VillageAccess access, int documentId, CancellationToken cancellationToken)
    {
        // Person's query filter also hides documents of deleted members and families.
        var document = await db.PersonDocuments
            .Include(d => d.Person).ThenInclude(p => p.Household)
            .SingleOrDefaultAsync(d => d.Id == documentId, cancellationToken);
        if (document is null || !await access.CanAccessVillageAsync(document.Person.Household.VillageId, cancellationToken))
        {
            throw new NotFoundException(nameof(PersonDocument), documentId);
        }
        return document;
    }
}
