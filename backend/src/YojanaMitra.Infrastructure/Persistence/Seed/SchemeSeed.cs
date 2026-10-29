using YojanaMitra.Domain.Entities;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Infrastructure.Persistence.Seed;

/// <summary>
/// Only PM-KISAN is verified and active. Every other scheme is seeded inactive, with
/// NeedsVerification = true and no rules, benefit text or links, until an Admin verifies it
/// from official sources.
/// </summary>
public static class SchemeSeed
{
    public const int PmKisanId = 1;

    public static readonly Scheme[] Schemes =
    [
        new()
        {
            Id = PmKisanId, Code = "PM_KISAN",
            NameEn = "Pradhan Mantri Kisan Samman Nidhi (PM-KISAN)",
            NameMr = "प्रधानमंत्री किसान सन्मान निधी (पीएम-किसान)",
            NameHi = "प्रधानमंत्री किसान सम्मान निधि (पीएम-किसान)",
            Level = SchemeLevel.Central, Category = SchemeCategory.Farmers,
            BenefitEn = "₹6,000 per year in 3 instalments of ₹2,000",
            BenefitMr = "दरवर्षी ₹६,००० (₹२,००० चे ३ हप्ते)",
            BenefitHi = "हर साल ₹6,000 (₹2,000 की 3 किस्तें)",
            OfficialUrl = "https://pmkisan.gov.in",
            SourceUrl = "https://www.myscheme.gov.in/schemes/pm-kisan",
            LastVerifiedOn = new DateOnly(2026, 10, 29),
            NeedsVerification = false, IsActive = true,
            CreatedAtUtc = SeedConstants.SeededAtUtc,
        },
        Unverified(2, "NSAP_IGNOAPS", SchemeLevel.Central, SchemeCategory.Pensions,
            "Indira Gandhi National Old Age Pension Scheme (NSAP)",
            "इंदिरा गांधी राष्ट्रीय वृद्धापकाळ निवृत्तीवेतन योजना",
            "इंदिरा गांधी राष्ट्रीय वृद्धावस्था पेंशन योजना"),
        Unverified(3, "PM_UJJWALA", SchemeLevel.Central, SchemeCategory.Women,
            "Pradhan Mantri Ujjwala Yojana",
            "प्रधानमंत्री उज्ज्वला योजना",
            "प्रधानमंत्री उज्ज्वला योजना"),
        Unverified(4, "SANJAY_GANDHI_NIRADHAR", SchemeLevel.State, SchemeCategory.Pensions,
            "Sanjay Gandhi Niradhar Anudan Yojana",
            "संजय गांधी निराधार अनुदान योजना",
            "संजय गांधी निराधार अनुदान योजना"),
        Unverified(5, "PM_JAY", SchemeLevel.Central, SchemeCategory.Health,
            "Ayushman Bharat PM-JAY",
            "आयुष्मान भारत प्रधानमंत्री जन आरोग्य योजना",
            "आयुष्मान भारत प्रधानमंत्री जन आरोग्य योजना"),
        Unverified(6, "PMAY_G", SchemeLevel.Central, SchemeCategory.Housing,
            "Pradhan Mantri Awas Yojana – Gramin (PMAY-G)",
            "प्रधानमंत्री आवास योजना – ग्रामीण",
            "प्रधानमंत्री आवास योजना – ग्रामीण"),
        Unverified(7, "ATAL_PENSION", SchemeLevel.Central, SchemeCategory.Pensions,
            "Atal Pension Yojana",
            "अटल पेन्शन योजना",
            "अटल पेंशन योजना"),
        Unverified(8, "MAHADBT_SCHOLARSHIPS", SchemeLevel.State, SchemeCategory.Students,
            "MahaDBT scholarships",
            "महाडीबीटी शिष्यवृत्ती",
            "महाडीबीटी छात्रवृत्ति"),
    ];

    /// <summary>PM-KISAN documents: Aadhaar, 7/12 extract, Aadhaar-linked bank passbook.</summary>
    public static readonly SchemeDocument[] SchemeDocuments =
    [
        new() { SchemeId = PmKisanId, DocumentTypeId = DocumentTypeSeed.AadhaarId, IsMandatory = true },
        new() { SchemeId = PmKisanId, DocumentTypeId = DocumentTypeSeed.LandRecordId, IsMandatory = true },
        new() { SchemeId = PmKisanId, DocumentTypeId = DocumentTypeSeed.BankPassbookId, IsMandatory = true },
    ];

    private static Scheme Unverified(int id, string code, SchemeLevel level, SchemeCategory category,
        string nameEn, string nameMr, string nameHi) => new()
    {
        Id = id, Code = code, Level = level, Category = category,
        NameEn = nameEn, NameMr = nameMr, NameHi = nameHi,
        NeedsVerification = true, IsActive = false,
        CreatedAtUtc = SeedConstants.SeededAtUtc,
    };
}
