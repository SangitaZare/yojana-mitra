namespace YojanaMitra.Domain.Enums;

/// <summary>Workflow: Draft → CollectingDocuments → ReadyToApply → Applied → UnderVerification → Approved | Rejected → BenefitReceived.</summary>
public enum ApplicationStatus
{
    Draft,
    CollectingDocuments,
    ReadyToApply,
    Applied,
    UnderVerification,
    Approved,
    Rejected,
    BenefitReceived,
}
