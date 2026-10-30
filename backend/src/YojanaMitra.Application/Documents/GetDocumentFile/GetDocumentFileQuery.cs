using MediatR;
using YojanaMitra.Application.Documents.Dtos;

namespace YojanaMitra.Application.Documents.GetDocumentFile;

public sealed record GetDocumentFileQuery(int Id) : IRequest<DocumentFile>;
