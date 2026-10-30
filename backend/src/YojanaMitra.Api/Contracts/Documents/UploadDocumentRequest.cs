namespace YojanaMitra.Api.Contracts.Documents;

/// <summary>multipart/form-data: the document type and the file (PDF, JPG or PNG, at most 5 MB).</summary>
public sealed class UploadDocumentRequest
{
    public int DocumentTypeId { get; set; }
    public IFormFile? File { get; set; }
}
