using MediatR;

namespace YojanaMitra.Application.Documents.UploadDocument;

/// <param name="Content">The uploaded file. The handler checks its real type from the first bytes.</param>
/// <param name="Length">Size in bytes, as received.</param>
public sealed record UploadDocumentCommand(int PersonId, int DocumentTypeId, Stream Content, long Length) : IRequest<int>;
