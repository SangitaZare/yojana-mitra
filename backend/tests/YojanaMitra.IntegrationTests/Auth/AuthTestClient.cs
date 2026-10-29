using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using YojanaMitra.Api.Contracts.Auth;

namespace YojanaMitra.IntegrationTests.Auth;

/// <summary>
/// Small helpers around HttpClient. Cookies are handled by hand (HandleCookies = false), so each
/// test controls exactly which refresh token it sends.
/// </summary>
public static class AuthTestClient
{
    public const string RefreshCookieName = "ym_refresh";

    /// <summary>Same JSON settings as the API: camelCase and enums as text.</summary>
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    public static Task<HttpResponseMessage> LoginAsync(this HttpClient client, string mobile, string password) =>
        client.PostAsJsonAsync("/api/auth/login", new LoginRequest(mobile, password));

    public static async Task<string> LoginForAccessTokenAsync(this HttpClient client, string mobile, string password)
    {
        var response = await client.LoginAsync(mobile, password);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<AccessTokenResponse>();
        return body!.AccessToken;
    }

    public static Task<HttpResponseMessage> PostWithRefreshCookieAsync(this HttpClient client, string path, string? refreshToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, path);
        if (refreshToken is not null)
        {
            request.Headers.Add("Cookie", $"{RefreshCookieName}={refreshToken}");
        }
        return client.SendAsync(request);
    }

    public static Task<HttpResponseMessage> GetWithTokenAsync(this HttpClient client, string path, string accessToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return client.SendAsync(request);
    }

    /// <summary>The full Set-Cookie header for the refresh token, e.g. "ym_refresh=abc; path=/api/auth; secure; ...".</summary>
    public static string GetRefreshSetCookie(this HttpResponseMessage response) =>
        response.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith(RefreshCookieName + "=", StringComparison.Ordinal));

    public static string GetRefreshToken(this HttpResponseMessage response)
    {
        var setCookie = response.GetRefreshSetCookie();
        var value = setCookie[(RefreshCookieName.Length + 1)..];
        return value[..value.IndexOf(';')];
    }
}
