using System.Net;
using YojanaMitra.IntegrationTests.Database;

namespace YojanaMitra.IntegrationTests.Auth;

[Collection(DatabaseCollection.Name)]
public sealed class RateLimitTests(DatabaseFixture fixture) : IDisposable
{
    // A limit of 3 per minute so the test is quick; production uses 10 (appsettings.json).
    private readonly ApiFactory _factory = new(fixture.ConnectionString, authPermitLimit: 3);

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

    public void Dispose() => _factory.Dispose();
}
