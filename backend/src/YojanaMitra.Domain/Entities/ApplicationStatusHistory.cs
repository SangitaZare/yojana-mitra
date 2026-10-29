using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Domain.Entities;

/// <summary>One status change of an application: who changed it, when, and why.</summary>
public class ApplicationStatusHistory
{
    public int Id { get; set; }
    public int ApplicationId { get; set; }
    public SchemeApplication Application { get; set; } = null!;
    public ApplicationStatus? FromStatus { get; set; }
    public ApplicationStatus ToStatus { get; set; }
    public int ChangedByUserId { get; set; }
    public User ChangedByUser { get; set; } = null!;
    public DateTime ChangedAtUtc { get; set; }
    public string? Note { get; set; }
}
