using YojanaMitra.Domain.Entities;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Infrastructure.Persistence.Seed;

/// <summary>
/// Wizard questions needed by the PM-KISAN rules (step 4, "land", as in the prototype).
/// More questions are added as other schemes are verified.
/// </summary>
public static class FactDefinitionSeed
{
    public const string OwnsLandInOwnName = "OwnsLandInOwnName";
    public const string LandAcres = "LandAcres";
    public const string InstitutionalLandholder = "InstitutionalLandholder";
    public const string FamilyPaidIncomeTax = "FamilyPaidIncomeTax";
    public const string GovtEmployeeInFamilyNonGroupD = "GovtEmployeeInFamilyNonGroupD";
    public const string MonthlyPensionNonGroupD = "MonthlyPensionNonGroupD";
    public const string PractisingProfessionalInFamily = "PractisingProfessionalInFamily";
    public const string ConstitutionalPostHolderInFamily = "ConstitutionalPostHolderInFamily";

    private const int LandStep = 4;

    public static readonly FactDefinition[] FactDefinitions =
    [
        new()
        {
            Key = OwnsLandInOwnName, DataType = FactDataType.Bool, Scope = FactScope.Person,
            WizardStep = LandStep, DisplayOrder = 1,
            QuestionEn = "Does this person own farm land in their own name?",
            QuestionMr = "या व्यक्तीच्या स्वतःच्या नावावर शेतजमीन आहे का?",
            QuestionHi = "क्या इस व्यक्ति के अपने नाम पर खेती की जमीन है?",
        },
        new()
        {
            Key = LandAcres, DataType = FactDataType.Number, Scope = FactScope.Person,
            WizardStep = LandStep, DisplayOrder = 2,
            QuestionEn = "How much land (in acres)?",
            QuestionMr = "किती जमीन आहे (एकरमध्ये)?",
            QuestionHi = "कितनी जमीन है (एकड़ में)?",
        },
        new()
        {
            Key = InstitutionalLandholder, DataType = FactDataType.Bool, Scope = FactScope.Person,
            WizardStep = LandStep, DisplayOrder = 3,
            QuestionEn = "Is the land held by an institution (trust, company, society) rather than the family?",
            QuestionMr = "ही जमीन कुटुंबाऐवजी एखाद्या संस्थेच्या (ट्रस्ट, कंपनी, संस्था) नावावर आहे का?",
            QuestionHi = "क्या यह जमीन परिवार के बजाय किसी संस्था (ट्रस्ट, कंपनी, सोसाइटी) के नाम पर है?",
        },
        new()
        {
            Key = FamilyPaidIncomeTax, DataType = FactDataType.Bool, Scope = FactScope.Household,
            WizardStep = LandStep, DisplayOrder = 4,
            QuestionEn = "Did anyone in the family pay income tax in the last assessment year?",
            QuestionMr = "कुटुंबातील कोणी मागील कर निर्धारण वर्षात आयकर (Income Tax) भरला का?",
            QuestionHi = "क्या परिवार में किसी ने पिछले कर निर्धारण वर्ष में आयकर (Income Tax) भरा?",
        },
        new()
        {
            Key = GovtEmployeeInFamilyNonGroupD, DataType = FactDataType.Bool, Scope = FactScope.Household,
            WizardStep = LandStep, DisplayOrder = 5,
            QuestionEn = "Is anyone in the family a serving or retired government / PSU employee? (Do not count Group D / Class IV / Multi Tasking Staff.)",
            QuestionMr = "कुटुंबातील कोणी सरकारी / सार्वजनिक उपक्रमातील कर्मचारी (सेवेत किंवा निवृत्त) आहे का? (गट ड / चतुर्थ श्रेणी / मल्टी टास्किंग स्टाफ धरू नका.)",
            QuestionHi = "क्या परिवार में कोई सरकारी / सार्वजनिक उपक्रम का कर्मचारी (सेवारत या सेवानिवृत्त) है? (समूह घ / चतुर्थ श्रेणी / मल्टी टास्किंग स्टाफ को न गिनें।)",
        },
        new()
        {
            Key = MonthlyPensionNonGroupD, DataType = FactDataType.Number, Scope = FactScope.Household,
            WizardStep = LandStep, DisplayOrder = 6,
            QuestionEn = "Highest monthly pension anyone in the family receives (₹)? Do not count Group D / Class IV / Multi Tasking Staff pensions. Enter 0 if none.",
            QuestionMr = "कुटुंबात कोणाला मिळणारे सर्वाधिक मासिक निवृत्तीवेतन किती (₹)? गट ड / चतुर्थ श्रेणी / मल्टी टास्किंग स्टाफचे निवृत्तीवेतन धरू नका. नसल्यास ० लिहा.",
            QuestionHi = "परिवार में किसी को मिलने वाली सबसे अधिक मासिक पेंशन कितनी है (₹)? समूह घ / चतुर्थ श्रेणी / मल्टी टास्किंग स्टाफ की पेंशन न गिनें। न हो तो 0 लिखें।",
        },
        new()
        {
            Key = PractisingProfessionalInFamily, DataType = FactDataType.Bool, Scope = FactScope.Household,
            WizardStep = LandStep, DisplayOrder = 7,
            QuestionEn = "Is anyone in the family a registered, practising doctor, engineer, lawyer, chartered accountant or architect?",
            QuestionMr = "कुटुंबातील कोणी नोंदणीकृत व व्यवसाय करणारे डॉक्टर, अभियंता, वकील, सनदी लेखापाल (CA) किंवा वास्तुविशारद आहे का?",
            QuestionHi = "क्या परिवार में कोई पंजीकृत और प्रैक्टिस करने वाला डॉक्टर, इंजीनियर, वकील, चार्टर्ड अकाउंटेंट या आर्किटेक्ट है?",
        },
        new()
        {
            Key = ConstitutionalPostHolderInFamily, DataType = FactDataType.Bool, Scope = FactScope.Household,
            WizardStep = LandStep, DisplayOrder = 8,
            QuestionEn = "Does or did anyone in the family hold a constitutional post, or serve as a minister, MP, MLA/MLC, mayor or Zilla Parishad chairperson?",
            QuestionMr = "कुटुंबातील कोणी घटनात्मक पदावर आहे / होते, किंवा मंत्री, खासदार, आमदार, महापौर किंवा जिल्हा परिषद अध्यक्ष आहे / होते का?",
            QuestionHi = "क्या परिवार में कोई संवैधानिक पद पर है / था, या मंत्री, सांसद, विधायक, महापौर या जिला परिषद अध्यक्ष है / था?",
        },
    ];
}
