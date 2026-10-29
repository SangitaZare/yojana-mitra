using YojanaMitra.Domain.Common;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Domain.Entities;

/// <summary>A family registered by a Sahayak. Its Yojana Patra number is printed on the family card.</summary>
public class Household : IAuditable, ISoftDeletable
{
    public int Id { get; set; }
    public int VillageId { get; set; }
    public Village Village { get; set; } = null!;
    /// <summary>For example "YM-26-00418". Unique.</summary>
    public string YojanaPatraNo { get; set; } = string.Empty;
    public RationCardType RationCardType { get; set; }
    public HouseType HouseType { get; set; }
    public CookingFuel CookingFuel { get; set; }
    public bool HasLpgConnection { get; set; }
    /// <summary>Approximate yearly family income in rupees, if known. A number (not a band) so income limits stay in the rules data.</summary>
    public int? AnnualIncomeRupees { get; set; }
    public int CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }

    public ICollection<Person> Members { get; set; } = [];
    public ICollection<HouseholdFact> Facts { get; set; } = [];
}
