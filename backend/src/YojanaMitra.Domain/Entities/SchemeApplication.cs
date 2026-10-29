using YojanaMitra.Domain.Common;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Domain.Entities;

/// <summary>
/// An application by one person for one scheme, tracked until the benefit arrives.
/// Named SchemeApplication (table "Applications") because "Application" clashes with the YojanaMitra.Application namespace.
/// </summary>
public class SchemeApplication : IAuditable
{
    public int Id { get; set; }
    /// <summary>For example "APP-26-00982". Unique.</summary>
    public string Number { get; set; } = string.Empty;
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public int SchemeId { get; set; }
    public Scheme Scheme { get; set; } = null!;
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Draft;
    public string? OfficialReferenceNo { get; set; }
    public int CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;
    /// <summary>Concurrency token: SQL Server changes it on every update, so two conflicting edits are detected (409).</summary>
    public byte[] RowVersion { get; set; } = [];
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<ApplicationStatusHistory> StatusHistory { get; set; } = [];
}
