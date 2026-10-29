using YojanaMitra.Domain.Common;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Domain.Entities;

/// <summary>A government scheme. Stays inactive until an Admin verifies it from official sources.</summary>
public class Scheme : IAuditable
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string NameMr { get; set; } = string.Empty;
    public string NameHi { get; set; } = string.Empty;
    public SchemeLevel Level { get; set; }
    public SchemeCategory Category { get; set; }
    public string BenefitEn { get; set; } = string.Empty;
    public string BenefitMr { get; set; } = string.Empty;
    public string BenefitHi { get; set; } = string.Empty;
    public string? OfficialUrl { get; set; }
    public string? SourceUrl { get; set; }
    public DateOnly? LastVerifiedOn { get; set; }
    public int? LastVerifiedByUserId { get; set; }
    public User? LastVerifiedByUser { get; set; }
    public bool NeedsVerification { get; set; } = true;
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<EligibilityRule> Rules { get; set; } = [];
    public ICollection<SchemeDocument> Documents { get; set; } = [];
}
