using MediatR;
using YojanaMitra.Application.Common.Models;
using YojanaMitra.Application.Households.Dtos;

namespace YojanaMitra.Application.Households.GetHouseholds;

/// <param name="Search">Part of a member's name (English or Marathi) or of the Yojana Patra number.</param>
public sealed record GetHouseholdsQuery(int? VillageId, string? Search, int Page = 1, int PageSize = 20)
    : IRequest<PagedResult<HouseholdListItemDto>>;
