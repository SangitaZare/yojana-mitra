using YojanaMitra.Application.Schemes.Import;

namespace YojanaMitra.Api.Contracts.Import;

public sealed record ImportSchemesRequest(IReadOnlyList<ImportSchemeItem> Schemes);
