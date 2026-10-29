namespace YojanaMitra.Infrastructure.Persistence.Seed;

public static class SeedConstants
{
    /// <summary>Fixed timestamp for seeded rows. Must never use DateTime.UtcNow, or every migration would see a "change".</summary>
    public static readonly DateTime SeededAtUtc = new(2026, 10, 29, 0, 0, 0, DateTimeKind.Utc);
}
