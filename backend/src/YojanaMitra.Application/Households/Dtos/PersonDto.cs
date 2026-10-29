using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Households.Dtos;

/// <summary>
/// A family member as sent to the browser. Privacy: only the last 4 digits of the mobile number
/// leave the server (the full number is never sent), and Aadhaar is only ever stored as last 4.
/// </summary>
public sealed record PersonDto(
    int Id,
    bool IsHead,
    string FullNameEn,
    string? FullNameMr,
    Gender Gender,
    DateOnly DateOfBirth,
    RelationToHead RelationToHead,
    MaritalStatus MaritalStatus,
    string? Occupation,
    string? AadhaarLast4,
    string? MobileLast4,
    bool IsStudent,
    ConsentDto? LatestConsent);
