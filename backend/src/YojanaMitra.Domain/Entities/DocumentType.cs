namespace YojanaMitra.Domain.Entities;

/// <summary>A kind of document, e.g. Aadhaar card or 7/12 extract, with tips on how to get it.</summary>
public class DocumentType
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string NameMr { get; set; } = string.Empty;
    public string NameHi { get; set; } = string.Empty;
    public string HowToGetEn { get; set; } = string.Empty;
    public string HowToGetMr { get; set; } = string.Empty;
    public string HowToGetHi { get; set; } = string.Empty;
    public string? HelpUrl { get; set; }
}
