using YojanaMitra.Domain.Common;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Domain.Entities;

/// <summary>A member of a household. Only the last 4 Aadhaar digits are ever stored.</summary>
public class Person : IAuditable, ISoftDeletable
{
    public int Id { get; set; }
    public int HouseholdId { get; set; }
    public Household Household { get; set; } = null!;
    public bool IsHead { get; set; }
    public string FullNameEn { get; set; } = string.Empty;
    public string? FullNameMr { get; set; }
    public Gender Gender { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public RelationToHead RelationToHead { get; set; }
    public MaritalStatus MaritalStatus { get; set; }
    public string? Occupation { get; set; }
    /// <summary>Last 4 digits only. The database rejects anything that is not exactly 4 digits.</summary>
    public string? AadhaarLast4 { get; set; }
    /// <summary>Stored for contact, always shown masked in the UI.</summary>
    public string? Mobile { get; set; }
    public bool IsStudent { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }

    public ICollection<ConsentRecord> Consents { get; set; } = [];
    public ICollection<PersonFact> Facts { get; set; } = [];
    public ICollection<PersonDocument> Documents { get; set; } = [];
    public ICollection<SchemeApplication> Applications { get; set; } = [];
}
