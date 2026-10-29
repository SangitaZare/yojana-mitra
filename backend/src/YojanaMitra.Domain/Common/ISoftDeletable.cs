namespace YojanaMitra.Domain.Common;

/// <summary>Entities that are hidden instead of erased when deleted, so history and audit stay intact.</summary>
public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
    DateTime? DeletedAtUtc { get; set; }
}
