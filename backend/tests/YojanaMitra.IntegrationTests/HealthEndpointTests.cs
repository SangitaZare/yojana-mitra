using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace YojanaMitra.IntegrationTests;

// WebApplicationFactory starts the real API in memory (no network port), so tests run fast.
public class HealthEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Get_Health_ReturnsHealthy()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}
