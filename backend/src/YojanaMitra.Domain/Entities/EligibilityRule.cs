using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Domain.Entities;

/// <summary>One condition of a scheme, stored as data, e.g. LandAcres GreaterThan "0".</summary>
public class EligibilityRule
{
    public int Id { get; set; }
    public int SchemeId { get; set; }
    public Scheme Scheme { get; set; } = null!;
    public string FactKey { get; set; } = string.Empty;
    public FactDefinition Fact { get; set; } = null!;
    public RuleOperator Operator { get; set; }
    public string Value { get; set; } = string.Empty;
    public RuleType RuleType { get; set; }
    public string ReasonEn { get; set; } = string.Empty;
    public string ReasonMr { get; set; } = string.Empty;
    public string ReasonHi { get; set; } = string.Empty;
}
