namespace YojanaMitra.Domain.Entities;

public class District
{
    public int Id { get; set; }
    /// <summary>Local Government Directory code. Empty until real pilot-area codes are added.</summary>
    public int? LgdCode { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameMr { get; set; } = string.Empty;

    public ICollection<Taluka> Talukas { get; set; } = [];
}
