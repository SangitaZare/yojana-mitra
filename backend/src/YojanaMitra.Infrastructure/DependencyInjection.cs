using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Infrastructure.Auth;
using YojanaMitra.Infrastructure.Files;
using YojanaMitra.Infrastructure.Persistence;
using YojanaMitra.Infrastructure.Persistence.Interceptors;
using YojanaMitra.Infrastructure.Persistence.Seed;

namespace YojanaMitra.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "YojanaMitra";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<AuditableEntityInterceptor>();

        // The connection string comes from user-secrets (dev) or environment variables (prod), never appsettings.json.
        services.AddDbContext<YojanaMitraDbContext>((sp, options) => options
            .UseSqlServer(configuration.GetConnectionString(ConnectionStringName))
            .AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>()));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<YojanaMitraDbContext>());
        services.AddSingleton<IRefreshTokenGenerator, RefreshTokenGenerator>();
        services.AddSingleton<IPasswordHashService, PasswordHashService>();
        services.AddScoped<IYojanaPatraNumberGenerator, YojanaPatraNumberGenerator>();

        services.Configure<FileStorageOptions>(configuration.GetSection(FileStorageOptions.SectionName));
        services.AddSingleton<IFileStorage, LocalFileStorage>();

        services.AddScoped<DevDataSeeder>();

        return services;
    }

    /// <summary>Adds fictional users and families for local development. Never call this outside Development.</summary>
    public static async Task SeedDevelopmentDataAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<DevDataSeeder>>();
        try
        {
            await scope.ServiceProvider.GetRequiredService<DevDataSeeder>().SeedAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            // A missing or stopped database must not stop the API from starting in development.
            logger.LogError(ex, "Development seed data could not be added");
        }
    }
}
