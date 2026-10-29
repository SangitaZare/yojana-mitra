namespace YojanaMitra.Domain.Entities;

/// <summary>One wizard answer about one person, e.g. OwnsLandInOwnName = "true".</summary>
public class PersonFact
{
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public string FactKey { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public DateTime UpdatedAtUtc { get; set; }
}
