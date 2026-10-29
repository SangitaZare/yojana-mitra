using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence.Seed;

public static class DocumentTypeSeed
{
    public const int AadhaarId = 1;
    public const int LandRecordId = 2;
    public const int BankPassbookId = 3;
    public const int RationCardId = 4;
    public const int IncomeCertificateId = 5;

    public static readonly DocumentType[] DocumentTypes =
    [
        new()
        {
            Id = AadhaarId, Code = "AADHAAR",
            NameEn = "Aadhaar card", NameMr = "आधार कार्ड", NameHi = "आधार कार्ड",
            HowToGetEn = "Enrol or update at an Aadhaar Seva Kendra",
            HowToGetMr = "आधार सेवा केंद्रात नोंदणी किंवा दुरुस्ती करा",
            HowToGetHi = "आधार सेवा केंद्र पर नामांकन या सुधार कराएं",
            HelpUrl = "https://uidai.gov.in",
        },
        new()
        {
            Id = LandRecordId, Code = "LAND_7_12",
            NameEn = "Land record: 7/12 extract (सातबारा)", NameMr = "७/१२ उतारा (सातबारा)", NameHi = "भूमि अभिलेख: 7/12 उतारा (सातबारा)",
            HowToGetEn = "Download from Mahabhumi or get it from the Talathi office",
            HowToGetMr = "महाभूमी संकेतस्थळावरून डाउनलोड करा किंवा तलाठी कार्यालयातून घ्या",
            HowToGetHi = "महाभूमि वेबसाइट से डाउनलोड करें या तलाठी कार्यालय से लें",
            HelpUrl = "https://bhulekh.mahabhumi.gov.in",
        },
        new()
        {
            Id = BankPassbookId, Code = "BANK_PASSBOOK",
            NameEn = "Bank passbook (first page, Aadhaar-linked account)", NameMr = "बँक पासबुक (पहिले पान, आधार-लिंक खाते)", NameHi = "बैंक पासबुक (पहला पन्ना, आधार से जुड़ा खाता)",
            HowToGetEn = "Ask the bank branch to link Aadhaar to the account",
            HowToGetMr = "बँक शाखेत जाऊन खात्याला आधार लिंक करून घ्या",
            HowToGetHi = "बैंक शाखा में जाकर खाते से आधार लिंक कराएं",
        },
        new()
        {
            Id = RationCardId, Code = "RATION_CARD",
            NameEn = "Ration card", NameMr = "रेशन कार्ड", NameHi = "राशन कार्ड",
            HowToGetEn = "Apply at the Tehsil supply office",
            HowToGetMr = "तहसील पुरवठा कार्यालयात अर्ज करा",
            HowToGetHi = "तहसील आपूर्ति कार्यालय में आवेदन करें",
        },
        new()
        {
            Id = IncomeCertificateId, Code = "INCOME_CERT",
            NameEn = "Income certificate", NameMr = "उत्पन्नाचा दाखला", NameHi = "आय प्रमाण पत्र",
            HowToGetEn = "Apply on Aaple Sarkar or at a Maha e-Seva Kendra",
            HowToGetMr = "आपले सरकार पोर्टलवर किंवा महा ई-सेवा केंद्रात अर्ज करा",
            HowToGetHi = "आपले सरकार पोर्टल पर या महा ई-सेवा केंद्र में आवेदन करें",
            HelpUrl = "https://aaplesarkar.mahaonline.gov.in",
        },
    ];
}
