using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Domain.Entities;

/// <summary>The outcome for one scheme within a check, with the reasons shown to the Sahayak.</summary>
public class EligibilityResult
{
    public int CheckId { get; set; }
    public EligibilityCheck Check { get; set; } = null!;
    public int SchemeId { get; set; }
    public Scheme Scheme { get; set; } = null!;
    public EligibilityOutcome Outcome { get; set; }
    public string ReasonsJson { get; set; } = "[]";
    public string MissingFactsJson { get; set; } = "[]";
}
