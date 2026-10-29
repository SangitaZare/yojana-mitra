namespace YojanaMitra.Application.Households.Dtos;

/// <summary>One row of the villagers list.</summary>
public sealed record HouseholdListItemDto(
    int Id,
    string YojanaPatraNo,
    string HeadNameEn,
    string? HeadNameMr,
    int VillageId,
    string VillageNameEn,
    string VillageNameMr,
    int MemberCount,
    DateTime CreatedAtUtc);
