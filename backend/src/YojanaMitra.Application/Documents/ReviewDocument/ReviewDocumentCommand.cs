using MediatR;

namespace YojanaMitra.Application.Documents.ReviewDocument;

/// <summary>Verify (Approve = true) or reject a waiting document. A rejection needs a reason.</summary>
public sealed record ReviewDocumentCommand(int Id, bool Approve, string? RejectionReason) : IRequest;
