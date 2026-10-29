using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using YojanaMitra.Application.Auth;
using YojanaMitra.Application.Common.Behaviors;

namespace YojanaMitra.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, string? mediatRLicenseKey)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg =>
        {
            // Free Community license key (luckypennysoftware.com), kept in user-secrets / env vars.
            cfg.LicenseKey = mediatRLicenseKey;
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<TokenIssuer>();

        return services;
    }
}
