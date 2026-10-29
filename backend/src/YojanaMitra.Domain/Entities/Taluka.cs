namespace YojanaMitra.Domain.Entities;

public class Taluka
{
    public int Id { get; set; }
    public int? LgdCode { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameMr { get; set; } = string.Empty;
    public int DistrictId { get; set; }
    public District District { get; set; } = null!;

    public ICollection<Village> Villages { get; set; } = [];
}
