using System.Net;

namespace YojanaMitra.IntegrationTests;

// WebApplicationFactory starts the real API in memory (no network port), so tests run fast.
public class HealthEndpointTests : IDisposable
{
    private readonly ApiFactory _factory = new();

    [Fact]
    public async Task Get_Health_ReturnsHealthy_WithoutSignIn()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    public void Dispose() => _factory.Dispose();
}
