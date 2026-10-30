using MediatR;

namespace YojanaMitra.Application.Documents.DeleteDocument;

/// <summary>Removes a wrong upload. Verified documents are kept as evidence and cannot be deleted.</summary>
public sealed record DeleteDocumentCommand(int Id) : IRequest;
