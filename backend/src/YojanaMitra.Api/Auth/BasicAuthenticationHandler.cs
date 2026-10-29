using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace YojanaMitra.Api.Auth;

/// <summary>
/// HTTP Basic authentication for one machine client only (POST /api/import/schemes).
/// Basic auth sends the password with every request, so it must only ever be used over HTTPS.
/// </summary>
public class BasicAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IOptions<ImportClientOptions> importClient)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!AuthenticationHeaderValue.TryParse(Request.Headers.Authorization, out var header)
            || !string.Equals(header.Scheme, "Basic", StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrEmpty(header.Parameter))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        string decoded;
        try
        {
            decoded = Encoding.UTF8.GetString(Convert.FromBase64String(header.Parameter));
        }
        catch (FormatException)
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid Basic authorization header"));
        }

        var separator = decoded.IndexOf(':');
        var expected = importClient.Value;
        if (separator < 0 || string.IsNullOrEmpty(expected.Username) || string.IsNullOrEmpty(expected.Password))
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid credentials"));
        }

        var username = decoded[..separator];
        var password = decoded[(separator + 1)..];

        // Non-short-circuit "&" and fixed-time compare: timing reveals nothing about which part was wrong.
        if (!(FixedTimeEquals(username, expected.Username) & FixedTimeEquals(password, expected.Password)))
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid credentials"));
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, username), new Claim(AppClaimTypes.Client, AuthPolicies.ImportClientName)],
            Scheme.Name);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers.WWWAuthenticate = "Basic realm=\"yojana-mitra-import\", charset=\"UTF-8\"";
        return base.HandleChallengeAsync(properties);
    }

    private static bool FixedTimeEquals(string actual, string expected) =>
        CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(actual)),
            SHA256.HashData(Encoding.UTF8.GetBytes(expected)));
}
