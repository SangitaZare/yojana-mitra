namespace YojanaMitra.Application.Documents.Dtos;

/// <summary>A document waiting for review.</summary>
/// <param name="UploadedByMe">True for the reviewer's own uploads, which someone else must verify.</param>
public sealed record VerificationQueueItemDto(
    int Id,
    int DocumentTypeId,
    string ContentType,
    long SizeBytes,
    int PersonId,
    string PersonNameEn,
    string? PersonNameMr,
    int HouseholdId,
    string YojanaPatraNo,
    string VillageNameEn,
    string VillageNameMr,
    string UploadedByName,
    bool UploadedByMe,
    DateTime CreatedAtUtc);
