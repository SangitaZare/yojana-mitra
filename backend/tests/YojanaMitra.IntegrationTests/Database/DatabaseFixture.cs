using Microsoft.EntityFrameworkCore;
using YojanaMitra.Infrastructure.Persistence;
using YojanaMitra.Infrastructure.Persistence.Interceptors;

namespace YojanaMitra.IntegrationTests.Database;

/// <summary>
/// Creates a fresh test database from our migrations once per test run.
/// Uses LocalDB by default; set the YM_TEST_DB environment variable to use another server (e.g. in CI).
/// </summary>
public sealed class DatabaseFixture : IAsyncLifetime
{
    private const string LocalDbConnection =
        @"Server=(localdb)\MSSQLLocalDB;Database=YojanaMitra_Tests;Trusted_Connection=True;TrustServerCertificate=True";

    public string ConnectionString { get; } = Environment.GetEnvironmentVariable("YM_TEST_DB") ?? LocalDbConnection;

    public YojanaMitraDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<YojanaMitraDbContext>()
            .UseSqlServer(ConnectionString)
            .AddInterceptors(new AuditableEntityInterceptor(TimeProvider.System))
            .Options);

    public async Task InitializeAsync()
    {
        await using var db = CreateContext();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;
}

[CollectionDefinition(Name)]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    public const string Name = "Database";
}
