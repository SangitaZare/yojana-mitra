using YojanaMitra.Domain.Common;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Domain.Entities;

/// <summary>An uploaded document. The file itself lives outside wwwroot; only its key is stored here.</summary>
public class PersonDocument : IAuditable
{
    public int Id { get; set; }
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public int DocumentTypeId { get; set; }
    public DocumentType DocumentType { get; set; } = null!;
    public string StoredFileKey { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Uploaded;
    public int UploadedByUserId { get; set; }
    public User UploadedByUser { get; set; } = null!;
    /// <summary>Who verified or rejected the document, and when.</summary>
    public int? VerifiedByUserId { get; set; }
    public User? VerifiedByUser { get; set; }
    public DateTime? VerifiedAtUtc { get; set; }
    /// <summary>Why it was rejected (e.g. "photo is blurred"), so the Sahayak knows what to fix.</summary>
    public string? RejectionReason { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
