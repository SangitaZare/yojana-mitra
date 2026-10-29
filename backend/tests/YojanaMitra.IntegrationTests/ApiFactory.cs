using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace YojanaMitra.IntegrationTests;

/// <summary>
/// Starts the API in the "Testing" environment, so Development-only things
/// (user-secrets, the dev data seeder) never run during tests.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
    }
}
