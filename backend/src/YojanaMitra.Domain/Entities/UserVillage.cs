namespace YojanaMitra.Domain.Entities;

/// <summary>Link table: which villages a Sahayak or Supervisor works in (many-to-many).</summary>
public class UserVillage
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int VillageId { get; set; }
    public Village Village { get; set; } = null!;
}
