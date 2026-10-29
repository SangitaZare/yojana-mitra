using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;

namespace YojanaMitra.Infrastructure.Persistence;

/// <summary>
/// "YM-26-00422": two-digit year + the next value of a SQL Server SEQUENCE. A sequence hands out
/// each number once, even when two Sahayaks register families at the same moment.
/// </summary>
public class YojanaPatraNumberGenerator(YojanaMitraDbContext db, TimeProvider timeProvider) : IYojanaPatraNumberGenerator
{
    public const string SequenceName = "YojanaPatraNumbers";

    public async Task<string> NextAsync(CancellationToken cancellationToken)
    {
        // ToListAsync (not SingleAsync): SQL Server does not allow NEXT VALUE FOR inside the
        // sub-query EF would wrap around the SQL for SingleAsync.
        var values = await db.Database
            .SqlQueryRaw<int>($"SELECT NEXT VALUE FOR dbo.{SequenceName} AS [Value]")
            .ToListAsync(cancellationToken);

        var year = timeProvider.GetUtcNow().Year % 100;
        return $"YM-{year:D2}-{values.Single():D5}";
    }
}
