using YojanaMitra.Domain.Entities;
using YojanaMitra.Domain.Enums;
using static YojanaMitra.Infrastructure.Persistence.Seed.FactDefinitionSeed;

namespace YojanaMitra.Infrastructure.Persistence.Seed;

/// <summary>PM-KISAN rules from PROJECT_BRIEF.md section 9: 2 include rules and 6 exclusion rules.</summary>
public static class EligibilityRuleSeed
{
    public static readonly EligibilityRule[] Rules =
    [
        // Include: ALL must be true.
        Rule(1, OwnsLandInOwnName, RuleOperator.Equals, "true", RuleType.Include,
            "Owns farm land in own name",
            "स्वतःच्या नावावर शेतजमीन आहे",
            "अपने नाम पर खेती की जमीन है"),
        Rule(2, LandAcres, RuleOperator.GreaterThan, "0", RuleType.Include,
            "Has farm land (more than 0 acres)",
            "शेतजमीन ० एकरपेक्षा जास्त आहे",
            "खेती की जमीन 0 एकड़ से अधिक है"),

        // Exclude: if ANY is true, the family is not eligible.
        Rule(3, InstitutionalLandholder, RuleOperator.Equals, "true", RuleType.Exclude,
            "Land is held by an institution",
            "जमीन संस्थेच्या नावावर आहे",
            "जमीन संस्था के नाम पर है"),
        Rule(4, FamilyPaidIncomeTax, RuleOperator.Equals, "true", RuleType.Exclude,
            "Someone in the family paid income tax in the last assessment year",
            "कुटुंबातील कोणी मागील कर निर्धारण वर्षात आयकर भरला आहे",
            "परिवार में किसी ने पिछले कर निर्धारण वर्ष में आयकर भरा है"),
        Rule(5, GovtEmployeeInFamilyNonGroupD, RuleOperator.Equals, "true", RuleType.Exclude,
            "Serving or retired government / PSU employee in the family (not Group D)",
            "कुटुंबात सेवेतील किंवा निवृत्त सरकारी / सार्वजनिक उपक्रम कर्मचारी आहे (गट ड नाही)",
            "परिवार में सेवारत या सेवानिवृत्त सरकारी / सार्वजनिक उपक्रम कर्मचारी है (समूह घ नहीं)"),
        Rule(6, MonthlyPensionNonGroupD, RuleOperator.GreaterOrEqual, "10000", RuleType.Exclude,
            "Monthly pension of ₹10,000 or more (not Group D)",
            "मासिक निवृत्तीवेतन ₹१०,००० किंवा जास्त (गट ड नाही)",
            "मासिक पेंशन ₹10,000 या अधिक (समूह घ नहीं)"),
        Rule(7, PractisingProfessionalInFamily, RuleOperator.Equals, "true", RuleType.Exclude,
            "Practising professional (doctor, engineer, lawyer, CA, architect) in the family",
            "कुटुंबात व्यवसाय करणारे व्यावसायिक (डॉक्टर, अभियंता, वकील, CA, वास्तुविशारद) आहेत",
            "परिवार में प्रैक्टिस करने वाला पेशेवर (डॉक्टर, इंजीनियर, वकील, CA, आर्किटेक्ट) है"),
        Rule(8, ConstitutionalPostHolderInFamily, RuleOperator.Equals, "true", RuleType.Exclude,
            "Constitutional post or elected office holder in the family",
            "कुटुंबात घटनात्मक पद किंवा लोकप्रतिनिधी पदधारक आहे",
            "परिवार में संवैधानिक पद या निर्वाचित पदधारक है"),
    ];

    private static EligibilityRule Rule(int id, string factKey, RuleOperator op, string value, RuleType type,
        string reasonEn, string reasonMr, string reasonHi) => new()
    {
        Id = id, SchemeId = SchemeSeed.PmKisanId, FactKey = factKey, Operator = op, Value = value,
        RuleType = type, ReasonEn = reasonEn, ReasonMr = reasonMr, ReasonHi = reasonHi,
    };
}
