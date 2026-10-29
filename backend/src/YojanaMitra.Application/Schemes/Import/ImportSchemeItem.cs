using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Schemes.Import;

/// <summary>One scheme as sent by the trusted import client. Rules are never imported.</summary>
public sealed record ImportSchemeItem(
    string Code,
    string NameEn,
    string NameMr,
    string NameHi,
    SchemeLevel Level,
    SchemeCategory Category,
    string? BenefitEn,
    string? BenefitMr,
    string? BenefitHi,
    string? OfficialUrl,
    string? SourceUrl);
