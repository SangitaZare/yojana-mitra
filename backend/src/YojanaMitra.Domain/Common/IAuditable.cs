namespace YojanaMitra.Domain.Common;

/// <summary>Entities with created/updated timestamps. Set automatically when saving.</summary>
public interface IAuditable
{
    DateTime CreatedAtUtc { get; set; }
    DateTime? UpdatedAtUtc { get; set; }
}
