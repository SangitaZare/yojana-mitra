namespace YojanaMitra.Domain.Entities;

/// <summary>One run of the eligibility engine for one person.</summary>
public class EligibilityCheck
{
    public int Id { get; set; }
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public DateTime CheckedAtUtc { get; set; }
    public int CheckedByUserId { get; set; }
    public User CheckedByUser { get; set; } = null!;

    public ICollection<EligibilityResult> Results { get; set; } = [];
}
