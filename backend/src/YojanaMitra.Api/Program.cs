using Serilog;
using YojanaMitra.Api;
using YojanaMitra.Infrastructure;

// Bootstrap logger: catches errors that happen before the host is fully built.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Serilog replaces the default logger; settings come from the "Serilog" section of appsettings.
    builder.Services.AddSerilog((services, loggerConfig) => loggerConfig
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddControllers();
    builder.Services.AddOpenApi();
    builder.Services.AddHealthChecks();

    // Only the Angular origins listed in config may call the API from a browser.
    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    builder.Services.AddCors(options =>
    {
        options.AddPolicy(CorsPolicies.Web, policy => policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod());
    });

    var app = builder.Build();

    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        // API docs, development only: /openapi/v1.json (the description) and /swagger (the page).
        app.MapOpenApi();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Yojana Mitra API v1"));
        app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

        await app.Services.SeedDevelopmentDataAsync();
    }
    else
    {
        app.UseHttpsRedirection();
    }

    app.UseCors(CorsPolicies.Web);
    app.UseAuthorization();

    app.MapHealthChecks("/health");
    app.MapControllers();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "API stopped unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Lets WebApplicationFactory<Program> in the integration tests find this class.
public partial class Program;
