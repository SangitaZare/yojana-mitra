using YojanaMitra.Application.Villages;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Households.Dtos;

/// <summary>The family profile page. Members come head first.</summary>
public sealed record HouseholdDetailDto(
    int Id,
    string YojanaPatraNo,
    VillageDto Village,
    RationCardType RationCardType,
    HouseType HouseType,
    CookingFuel CookingFuel,
    bool HasLpgConnection,
    int? AnnualIncomeRupees,
    DateTime CreatedAtUtc,
    IReadOnlyList<PersonDto> Members);
