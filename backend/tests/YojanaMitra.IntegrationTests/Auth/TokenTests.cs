using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using YojanaMitra.Application.Auth.Me;
using YojanaMitra.Application.Permissions;
using YojanaMitra.Infrastructure.Persistence.Seed;
using YojanaMitra.IntegrationTests.Database;

namespace YojanaMitra.IntegrationTests.Auth;

[Collection(DatabaseCollection.Name)]
public sealed class TokenTests(DatabaseFixture fixture) : IDisposable
{
    private readonly ApiFactory _factory = new(fixture.ConnectionString);
    private HttpClient Client => _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });

    [Fact]
    public async Task Me_WithoutToken_Returns401()
    {
        var response = await Client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_AsSahayak_ReturnsPermissionsVillagesAndMenu()
    {
        var user = await TestUsers.CreateAsync(fixture, IdentitySeed.SahayakRoleId);
        var client = Client;
        var token = await client.LoginForAccessTokenAsync(user.Mobile, TestUsers.Password);

        var me = await (await client.GetWithTokenAsync("/api/auth/me", token)).Content
            .ReadFromJsonAsync<CurrentUserDto>(AuthTestClient.Json);

        Assert.Equal(user.Id, me!.Id);
        Assert.Equal(["Sahayak"], me.Roles);
        Assert.Equal("Shivapur", Assert.Single(me.Villages).NameEn);
        Assert.Equal(8, me.Permissions.Count);
        Assert.Equal(["dashboard", "villagers", "eligibility", "applications", "my-reports"], me.Menu.Select(m => m.Key));
    }

    [Fact]
    public async Task Permissions_AsSahayak_Returns403_AsAdmin_Returns200()
    {
        var sahayak = await TestUsers.CreateAsync(fixture, IdentitySeed.SahayakRoleId);
        var admin = await TestUsers.CreateAsync(fixture, IdentitySeed.AdminRoleId);
        var client = Client;

        var sahayakToken = await client.LoginForAccessTokenAsync(sahayak.Mobile, TestUsers.Password);
        var adminToken = await client.LoginForAccessTokenAsync(admin.Mobile, TestUsers.Password);

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetWithTokenAsync("/api/permissions", sahayakToken)).StatusCode);

        var adminResponse = await client.GetWithTokenAsync("/api/permissions", adminToken);
        Assert.Equal(HttpStatusCode.OK, adminResponse.StatusCode);
        Assert.Equal(15, (await adminResponse.Content.ReadFromJsonAsync<List<PermissionDto>>())!.Count);
    }

    [Fact]
    public async Task Me_WithTamperedToken_Returns401()
    {
        var user = await TestUsers.CreateAsync(fixture, IdentitySeed.SahayakRoleId);
        var client = Client;
        var token = await client.LoginForAccessTokenAsync(user.Mobile, TestUsers.Password);

        var tampered = token[..^4] + (token.EndsWith("AAAA") ? "BBBB" : "AAAA");

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetWithTokenAsync("/api/auth/me", tampered)).StatusCode);
    }

    [Fact]
    public async Task Refresh_WorksOnce_ReuseRevokesAllSessions()
    {
        var user = await TestUsers.CreateAsync(fixture, IdentitySeed.SahayakRoleId);
        var client = Client;
        var tokenA = (await client.LoginAsync(user.Mobile, TestUsers.Password)).GetRefreshToken();

        var first = await client.PostWithRefreshCookieAsync("/api/auth/refresh", tokenA);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var tokenB = first.GetRefreshToken();
        Assert.NotEqual(tokenA, tokenB);

        // Old token again: treated as stolen.
        var reuse = await client.PostWithRefreshCookieAsync("/api/auth/refresh", tokenA);
        Assert.Equal(HttpStatusCode.Unauthorized, reuse.StatusCode);

        // ...so the newer token was revoked too.
        var afterReuse = await client.PostWithRefreshCookieAsync("/api/auth/refresh", tokenB);
        Assert.Equal(HttpStatusCode.Unauthorized, afterReuse.StatusCode);
    }

    [Fact]
    public async Task Refresh_WithoutCookie_Returns401()
    {
        var response = await Client.PostWithRefreshCookieAsync("/api/auth/refresh", null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_RevokesRefreshToken_AndClearsCookie()
    {
        var user = await TestUsers.CreateAsync(fixture, IdentitySeed.SahayakRoleId);
        var client = Client;
        var refreshToken = (await client.LoginAsync(user.Mobile, TestUsers.Password)).GetRefreshToken();

        var logout = await client.PostWithRefreshCookieAsync("/api/auth/logout", refreshToken);
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Contains("expires=thu, 01 jan 1970", logout.GetRefreshSetCookie().ToLowerInvariant());

        var refresh = await client.PostWithRefreshCookieAsync("/api/auth/refresh", refreshToken);
        Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
    }

    public void Dispose() => _factory.Dispose();
}
