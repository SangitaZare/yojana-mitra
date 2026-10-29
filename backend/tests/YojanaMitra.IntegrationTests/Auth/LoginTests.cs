using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using YojanaMitra.Api.Contracts.Auth;
using YojanaMitra.Infrastructure.Persistence.Seed;
using YojanaMitra.IntegrationTests.Database;

namespace YojanaMitra.IntegrationTests.Auth;

[Collection(DatabaseCollection.Name)]
public sealed class LoginTests(DatabaseFixture fixture) : IDisposable
{
    private readonly ApiFactory _factory = new(fixture.ConnectionString);
    private HttpClient Client => _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });

    [Fact]
    public async Task Login_ValidCredentials_ReturnsAccessToken_AndSafeRefreshCookie()
    {
        var user = await TestUsers.CreateAsync(fixture, IdentitySeed.SahayakRoleId);

        var response = await Client.LoginAsync(user.Mobile, TestUsers.Password);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AccessTokenResponse>();
        Assert.False(string.IsNullOrEmpty(body!.AccessToken));
        Assert.True(body.ExpiresAtUtc > DateTime.UtcNow);

        var cookie = response.GetRefreshSetCookie().ToLowerInvariant();
        Assert.Contains("httponly", cookie);
        Assert.Contains("secure", cookie);
        Assert.Contains("samesite=strict", cookie);
        Assert.Contains("path=/api/auth", cookie);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401ProblemDetails()
    {
        var user = await TestUsers.CreateAsync(fixture, IdentitySeed.SahayakRoleId);

        var response = await Client.LoginAsync(user.Mobile, "wrong-password");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Sign-in failed", problem!.Title);
    }

    [Fact]
    public async Task Login_UnknownMobile_GetsTheSameAnswerAsWrongPassword()
    {
        var response = await Client.LoginAsync(TestUsers.NewMobile(), "whatever");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Sign-in failed", problem!.Title);
    }

    [Fact]
    public async Task Login_InvalidMobileFormat_Returns400WithFieldError()
    {
        var response = await Client.LoginAsync("12345", "whatever");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("Mobile", problem!.Errors.Keys);
    }

    [Fact]
    public async Task Login_FiveWrongPasswords_LocksAccountFor15Minutes_EvenForTheRightPassword()
    {
        var user = await TestUsers.CreateAsync(fixture, IdentitySeed.SahayakRoleId);
        var client = Client;

        for (var attempt = 1; attempt <= 4; attempt++)
        {
            var wrong = await client.LoginAsync(user.Mobile, "wrong-password");
            Assert.Equal("Sign-in failed", (await wrong.Content.ReadFromJsonAsync<ProblemDetails>())!.Title);
        }

        var fifth = await client.LoginAsync(user.Mobile, "wrong-password");
        Assert.Equal(HttpStatusCode.Unauthorized, fifth.StatusCode);
        Assert.Equal("Account locked", (await fifth.Content.ReadFromJsonAsync<ProblemDetails>())!.Title);

        var rightPassword = await client.LoginAsync(user.Mobile, TestUsers.Password);
        Assert.Equal(HttpStatusCode.Unauthorized, rightPassword.StatusCode);
        Assert.Equal("Account locked", (await rightPassword.Content.ReadFromJsonAsync<ProblemDetails>())!.Title);

        await using var db = fixture.CreateContext();
        var lockoutEnd = await db.Users.Where(u => u.Id == user.Id).Select(u => u.LockoutEndUtc).SingleAsync();
        Assert.InRange(lockoutEnd!.Value, DateTime.UtcNow.AddMinutes(14), DateTime.UtcNow.AddMinutes(16));
    }

    [Fact]
    public async Task Login_Success_WritesAuditLog_WithoutPersonalData()
    {
        var user = await TestUsers.CreateAsync(fixture, IdentitySeed.SahayakRoleId);

        await Client.LoginForAccessTokenAsync(user.Mobile, TestUsers.Password);

        await using var db = fixture.CreateContext();
        var entry = await db.AuditLogs.SingleAsync(a => a.UserId == user.Id && a.Action == "LoginSucceeded");
        Assert.DoesNotContain(user.Mobile, $"{entry.Action} {entry.EntityId} {entry.Details}");
    }

    public void Dispose() => _factory.Dispose();
}
