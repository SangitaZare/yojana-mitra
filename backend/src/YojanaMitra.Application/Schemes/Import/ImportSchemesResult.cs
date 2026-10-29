namespace YojanaMitra.Application.Schemes.Import;

/// <param name="Skipped">Codes of verified schemes that the import did not touch.</param>
public sealed record ImportSchemesResult(int Created, int Updated, IReadOnlyList<string> Skipped);
