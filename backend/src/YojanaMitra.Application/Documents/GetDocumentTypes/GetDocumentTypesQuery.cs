using MediatR;
using YojanaMitra.Application.Documents.Dtos;

namespace YojanaMitra.Application.Documents.GetDocumentTypes;

public sealed record GetDocumentTypesQuery : IRequest<IReadOnlyList<DocumentTypeDto>>;
