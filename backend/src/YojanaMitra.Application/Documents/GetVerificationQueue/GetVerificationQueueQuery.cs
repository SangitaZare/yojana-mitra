using MediatR;
using YojanaMitra.Application.Common.Models;
using YojanaMitra.Application.Documents.Dtos;

namespace YojanaMitra.Application.Documents.GetVerificationQueue;

/// <summary>Documents waiting for review in the user's villages, oldest first.</summary>
public sealed record GetVerificationQueueQuery(int? VillageId, int Page = 1, int PageSize = 20)
    : IRequest<PagedResult<VerificationQueueItemDto>>;
