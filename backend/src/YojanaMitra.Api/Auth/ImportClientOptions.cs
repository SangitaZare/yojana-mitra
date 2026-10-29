namespace YojanaMitra.Api.Auth;

/// <summary>Credentials of the trusted machine client that imports schemes. Kept in user-secrets / env vars.</summary>
public class ImportClientOptions
{
    public const string SectionName = "ImportClient";

    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
