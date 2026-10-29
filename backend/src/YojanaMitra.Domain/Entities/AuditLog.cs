namespace YojanaMitra.Domain.Entities;

/// <summary>Who did what, and when. Never put personal data (names, Aadhaar, mobile) in Action or Details.</summary>
public class AuditLog
{
    public long Id { get; set; }
    public int? UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public DateTime AtUtc { get; set; }
    public string? Details { get; set; }
}
