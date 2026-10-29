using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Schemes.Import;

/// <summary>
/// Imports scheme descriptions from a trusted machine client. Safety rules:
/// new schemes are always inactive and need verification; verified schemes are never changed;
/// eligibility rules are never imported (an Admin adds them after checking official sources).
/// </summary>
public class ImportSchemesCommandHandler(
    IApplicationDbContext db,
    ILogger<ImportSchemesCommandHandler> logger) : IRequestHandler<ImportSchemesCommand, ImportSchemesResult>
{
    public async Task<ImportSchemesResult> Handle(ImportSchemesCommand request, CancellationToken cancellationToken)
    {
        var codes = request.Schemes.Select(s => s.Code).ToList();
        var existing = await db.Schemes
            .Where(s => codes.Contains(s.Code))
            .ToDictionaryAsync(s => s.Code, cancellationToken);

        int created = 0, updated = 0;
        var skipped = new List<string>();

        foreach (var item in request.Schemes)
        {
            if (!existing.TryGetValue(item.Code, out var scheme))
            {
                scheme = new Scheme { Code = item.Code, NeedsVerification = true, IsActive = false };
                db.Schemes.Add(scheme);
                created++;
            }
            else if (!scheme.NeedsVerification)
            {
                skipped.Add(item.Code);
                continue;
            }
            else
            {
                updated++;
            }

            scheme.NameEn = item.NameEn;
            scheme.NameMr = item.NameMr;
            scheme.NameHi = item.NameHi;
            scheme.Level = item.Level;
            scheme.Category = item.Category;
            scheme.BenefitEn = item.BenefitEn ?? string.Empty;
            scheme.BenefitMr = item.BenefitMr ?? string.Empty;
            scheme.BenefitHi = item.BenefitHi ?? string.Empty;
            scheme.OfficialUrl = item.OfficialUrl;
            scheme.SourceUrl = item.SourceUrl;
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Scheme import: {Created} created, {Updated} updated, {Skipped} verified schemes skipped",
            created, updated, skipped.Count);

        return new ImportSchemesResult(created, updated, skipped);
    }
}
