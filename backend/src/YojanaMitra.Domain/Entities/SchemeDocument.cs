namespace YojanaMitra.Domain.Entities;

/// <summary>Link table: which documents a scheme needs (many-to-many).</summary>
public class SchemeDocument
{
    public int SchemeId { get; set; }
    public Scheme Scheme { get; set; } = null!;
    public int DocumentTypeId { get; set; }
    public DocumentType DocumentType { get; set; } = null!;
    public bool IsMandatory { get; set; }
}
