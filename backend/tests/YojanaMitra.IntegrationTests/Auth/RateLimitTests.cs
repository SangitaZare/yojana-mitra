using System.Net;
using YojanaMitra.IntegrationTests.Database;

namespace YojanaMitra.IntegrationTests.Auth;

[Collection(DatabaseCollection.Name)]
public sealed class RateLimitTests(DatabaseFixture fixture) : IDisposable
{
    // Small limits so the tests are quick; production uses 10 and 60 (appsettings.json).
    private readonly ApiFactory _factory = new(fixture.ConnectionString, authPermitLimit: 3, refreshPermitLimit: 5);

    [Fact]
    public async Task Login_MoreThanLimitPerMinute_Returns429WithRetryAfter()
    {
        var client = _factory.CreateClient();
        var mobile = TestUsers.NewMobile(); // unknown user: no account gets locked by this test

        for (var i = 0; i < 3; i++)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.LoginAsync(mobile, "x")).StatusCode);
        }

        var limited = await client.LoginAsync(mobile, "x");

        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
        Assert.True(limited.Headers.RetryAfter is not null);
    }

    [Fact]
    public async Task Refresh_HasItsOwnLimit_AndDoesNotUseUpTheLoginLimit()
    {
        var client = _factory.CreateClient();

        // Page loads call refresh; without a cookie each answers 401, but they must not block sign-in.
        for (var i = 0; i < 5; i++)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostWithRefreshCookieAsync("/api/auth/refresh", null)).StatusCode);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, (await client.PostWithRefreshCookieAsync("/api/auth/refresh", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.LoginAsync(TestUsers.NewMobile(), "x")).StatusCode);
    }

    public void Dispose() => _factory.Dispose();
}
