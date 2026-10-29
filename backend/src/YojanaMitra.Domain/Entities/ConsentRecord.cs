using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Domain.Entities;

/// <summary>Proof that a villager agreed before their details were saved.</summary>
public class ConsentRecord
{
    public int Id { get; set; }
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public DateTime GivenAtUtc { get; set; }
    public int CollectedByUserId { get; set; }
    public User CollectedByUser { get; set; } = null!;
    public ConsentMethod Method { get; set; }
}
