namespace YojanaMitra.Application.Auth;

/// <summary>Sign-in rules, bound from the "Auth" section of appsettings.</summary>
public class AuthSettings
{
    public const string SectionName = "Auth";

    public int MaxFailedLoginAttempts { get; set; } = 5;
    public int LockoutMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 7;
}
