using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace YojanaMitra.IntegrationTests;

/// <summary>
/// Starts the API in the "Testing" environment, so Development-only things (user-secrets, the dev
/// data seeder, Swagger) never run during tests. Test-only settings are supplied here.
/// </summary>
public class ApiFactory(string? connectionString = null, int authPermitLimit = 1000, int refreshPermitLimit = 1000) : WebApplicationFactory<Program>
{
    public const string ImportUsername = "test-import";
    public const string ImportPassword = "test-import-password";

    /// <summary>A fresh folder per factory for uploaded files, removed again in Dispose.</summary>
    public string FilesRoot { get; } = Path.Combine(Path.GetTempPath(), "ym-test-files", Guid.NewGuid().ToString("N"));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.UseSetting("ConnectionStrings:YojanaMitra", connectionString ?? string.Empty);
        builder.UseSetting("Jwt:SigningKey", "integration-tests-signing-key-0123456789-abcdefghijklmnop");
        builder.UseSetting("ImportClient:Username", ImportUsername);
        builder.UseSetting("ImportClient:Password", ImportPassword);
        // High by default so normal tests never hit the limit; RateLimitTests lowers it.
        builder.UseSetting("RateLimiting:AuthPermitLimit", authPermitLimit.ToString());
        builder.UseSetting("RateLimiting:RefreshPermitLimit", refreshPermitLimit.ToString());
        builder.UseSetting("FileStorage:RootPath", FilesRoot);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && Directory.Exists(FilesRoot))
        {
            Directory.Delete(FilesRoot, recursive: true);
        }
    }
}
