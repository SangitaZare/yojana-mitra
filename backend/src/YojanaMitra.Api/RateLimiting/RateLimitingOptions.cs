namespace YojanaMitra.Api.RateLimiting;

/// <summary>Bound from the "RateLimiting" section of appsettings.</summary>
public class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    /// <summary>Requests per window, per IP address, for login and import.</summary>
    public int AuthPermitLimit { get; set; } = 10;

    /// <summary>Requests per window, per IP address, for token refresh (every page load calls it).</summary>
    public int RefreshPermitLimit { get; set; } = 60;
    public int AuthWindowSeconds { get; set; } = 60;
}
