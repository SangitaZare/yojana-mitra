using MediatR;

namespace YojanaMitra.Application.Schemes.Import;

public sealed record ImportSchemesCommand(IReadOnlyList<ImportSchemeItem> Schemes) : IRequest<ImportSchemesResult>;
