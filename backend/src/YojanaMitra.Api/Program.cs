using System.Text.Json.Serialization;
using Serilog;
using YojanaMitra.Api;
using YojanaMitra.Api.Auth;
using YojanaMitra.Api.Errors;
using YojanaMitra.Api.OpenApi;
using YojanaMitra.Api.RateLimiting;
using YojanaMitra.Application;
using YojanaMitra.Application.Auth;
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

    builder.Services.Configure<AuthSettings>(builder.Configuration.GetSection(AuthSettings.SectionName));
    // One free Lucky Penny Community key covers MediatR and AutoMapper ("MediatR:LicenseKey" still works).
    builder.Services.AddApplication(builder.Configuration["LuckyPenny:LicenseKey"] ?? builder.Configuration["MediatR:LicenseKey"]);
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddAppAuthentication(builder.Configuration);
    builder.Services.AddAppRateLimiting(builder.Configuration);

    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

    builder.Services.AddControllers()
        .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    builder.Services.AddOpenApi(o => o.AddDocumentTransformer<SecuritySchemesTransformer>());
    builder.Services.AddHealthChecks();

    // Only the Angular origins listed in config may call the API from a browser.
    // AllowCredentials lets the browser send the refresh-token cookie.
    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    builder.Services.AddCors(options =>
    {
        options.AddPolicy(CorsPolicies.Web, policy => policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
    });

    var app = builder.Build();

    // Middleware order matters: errors first, then logging, CORS, who-are-you, what-may-you-do, rate limits.
    app.UseExceptionHandler();
    app.UseStatusCodePages();
    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        // API docs, development only: /openapi/v1.json (the description) and /swagger (the page).
        app.MapOpenApi().AllowAnonymous();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Yojana Mitra API v1"));
        app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription().AllowAnonymous();

        await app.Services.SeedDevelopmentDataAsync();
    }
    else
    {
        app.UseHttpsRedirection();
    }

    app.UseCors(CorsPolicies.Web);
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseRateLimiter();

    app.MapHealthChecks("/health").AllowAnonymous();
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
