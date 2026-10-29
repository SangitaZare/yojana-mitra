namespace YojanaMitra.Api.Auth;

/// <summary>
/// The refresh token lives in an httpOnly cookie: JavaScript (and so an XSS attack) can never read it.
/// SameSite=Strict stops other sites from sending it; Path limits it to the auth endpoints.
/// </summary>
public static class RefreshTokenCookie
{
    public const string Name = "ym_refresh";

    public static void Set(HttpResponse response, string token, DateTime expiresAtUtc) =>
        response.Cookies.Append(Name, token, CreateOptions(expiresAtUtc));

    public static void Clear(HttpResponse response) =>
        response.Cookies.Delete(Name, CreateOptions(null));

    public static string? Read(HttpRequest request) =>
        request.Cookies.TryGetValue(Name, out var value) ? value : null;

    private static CookieOptions CreateOptions(DateTime? expiresAtUtc) => new()
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Path = "/api/auth",
        Expires = expiresAtUtc,
        IsEssential = true,
    };
}
