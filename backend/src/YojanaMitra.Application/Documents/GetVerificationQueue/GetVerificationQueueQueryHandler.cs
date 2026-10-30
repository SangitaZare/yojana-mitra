using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Models;
using YojanaMitra.Application.Common.Security;
using YojanaMitra.Application.Documents.Dtos;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Documents.GetVerificationQueue;

public class GetVerificationQueueQueryHandler(IApplicationDbContext db, VillageAccess access, ICurrentUser currentUser)
    : IRequestHandler<GetVerificationQueueQuery, PagedResult<VerificationQueueItemDto>>
{
    public async Task<PagedResult<VerificationQueueItemDto>> Handle(GetVerificationQueueQuery request, CancellationToken cancellationToken)
    {
        var query = db.PersonDocuments.AsNoTracking().Where(d => d.Status == DocumentStatus.Uploaded);

        var allowed = await access.GetAllowedVillageIdsAsync(cancellationToken);
        if (allowed is not null)
        {
            var villageIds = allowed.ToArray();
            query = query.Where(d => villageIds.Contains(d.Person.Household.VillageId));
        }

        if (request.VillageId is { } villageId)
        {
            query = query.Where(d => d.Person.Household.VillageId == villageId);
        }

        var userId = currentUser.UserId;
        var totalCount = await query.CountAsync(cancellationToken);
        // A hand-written Select instead of ProjectTo, because UploadedByMe depends on who is asking.
        var items = await query
            .OrderBy(d => d.CreatedAtUtc)
            .ThenBy(d => d.Id)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(d => new VerificationQueueItemDto(
                d.Id,
                d.DocumentTypeId,
                d.ContentType,
                d.SizeBytes,
                d.PersonId,
                d.Person.FullNameEn,
                d.Person.FullNameMr,
                d.Person.HouseholdId,
                d.Person.Household.YojanaPatraNo,
                d.Person.Household.Village.NameEn,
                d.Person.Household.Village.NameMr,
                d.UploadedByUser.FullName,
                d.UploadedByUserId == userId,
                d.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return new PagedResult<VerificationQueueItemDto>(items, request.Page, request.PageSize, totalCount);
    }
}
