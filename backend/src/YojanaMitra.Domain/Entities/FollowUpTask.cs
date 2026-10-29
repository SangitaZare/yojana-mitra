using YojanaMitra.Domain.Common;

namespace YojanaMitra.Domain.Entities;

/// <summary>A to-do for a Sahayak, e.g. "collect bank passbook photo".</summary>
public class FollowUpTask : IAuditable
{
    public int Id { get; set; }
    public int AssignedToUserId { get; set; }
    public User AssignedToUser { get; set; } = null!;
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public int? ApplicationId { get; set; }
    public SchemeApplication? Application { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
    public bool IsDone { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
