namespace YojanaMitra.Domain.Entities;

/// <summary>One wizard answer about the whole family, e.g. FamilyPaidIncomeTax = "false". Asked once, used for every member.</summary>
public class HouseholdFact
{
    public int HouseholdId { get; set; }
    public Household Household { get; set; } = null!;
    public string FactKey { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public DateTime UpdatedAtUtc { get; set; }
}
