using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Documents.Dtos;

/// <summary>A document on the family profile. The stored file key never leaves the server.</summary>
public sealed record PersonDocumentDto(
    int Id,
    int PersonId,
    int DocumentTypeId,
    string ContentType,
    long SizeBytes,
    DocumentStatus Status,
    string? RejectionReason,
    string UploadedByName,
    DateTime CreatedAtUtc,
    string? VerifiedByName,
    DateTime? VerifiedAtUtc);
