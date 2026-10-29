using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Domain.Entities;

/// <summary>A wizard question. The wizard is built from this table, so new questions need no code change.</summary>
public class FactDefinition
{
    /// <summary>Primary key, e.g. "OwnsLandInOwnName".</summary>
    public string Key { get; set; } = string.Empty;
    public FactDataType DataType { get; set; }
    public FactScope Scope { get; set; }
    public string QuestionEn { get; set; } = string.Empty;
    public string QuestionMr { get; set; } = string.Empty;
    public string QuestionHi { get; set; } = string.Empty;
    /// <summary>1 personal, 2 family, 3 income, 4 land, 5 house and gas, 6 review.</summary>
    public int WizardStep { get; set; }
    /// <summary>Allowed values for Enum questions, as a JSON array. Null for other types.</summary>
    public string? OptionsJson { get; set; }
    public int DisplayOrder { get; set; }
}
