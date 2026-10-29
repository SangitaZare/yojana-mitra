using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Households.Inputs;

/// <param name="AadhaarLast4">Only the last 4 digits. A full Aadhaar number is rejected.</param>
/// <param name="Mobile">
/// 10 digits. When editing, leave it empty to keep the current number (the browser never
/// receives the full number, so it cannot send it back).
/// </param>
public sealed record PersonDetailsInput(
    string FullNameEn,
    string? FullNameMr,
    Gender Gender,
    DateOnly DateOfBirth,
    MaritalStatus MaritalStatus,
    string? Occupation,
    string? AadhaarLast4,
    string? Mobile,
    bool IsStudent);
