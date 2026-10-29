namespace YojanaMitra.Api.RateLimiting;

/// <summary>Bound from the "RateLimiting" section of appsettings.</summary>
public class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    /// <summary>Requests per window, per IP address, for login / refresh / import.</summary>
    public int AuthPermitLimit { get; set; } = 10;
    public int AuthWindowSeconds { get; set; } = 60;
}
