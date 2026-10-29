namespace YojanaMitra.Domain.Entities;

public class Village
{
    public int Id { get; set; }
    public int? LgdCode { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameMr { get; set; } = string.Empty;
    public int TalukaId { get; set; }
    public Taluka Taluka { get; set; } = null!;

    public ICollection<Household> Households { get; set; } = [];
}
