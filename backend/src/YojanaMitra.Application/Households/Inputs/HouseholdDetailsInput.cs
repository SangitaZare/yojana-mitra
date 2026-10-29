using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Households.Inputs;

public sealed record HouseholdDetailsInput(
    int VillageId,
    RationCardType RationCardType,
    HouseType HouseType,
    CookingFuel CookingFuel,
    bool HasLpgConnection,
    int? AnnualIncomeRupees);
