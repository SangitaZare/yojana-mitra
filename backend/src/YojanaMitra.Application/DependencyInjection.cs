using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using YojanaMitra.Application.Auth;
using YojanaMitra.Application.Common.Behaviors;
using YojanaMitra.Application.Common.Security;

namespace YojanaMitra.Application;

public static class DependencyInjection
{
    /// <param name="luckyPennyLicenseKey">
    /// Free Community license key for MediatR and AutoMapper (luckypennysoftware.com), from
    /// user-secrets / environment variables. Null is allowed in development (a warning is logged).
    /// </param>
    public static IServiceCollection AddApplication(this IServiceCollection services, string? luckyPennyLicenseKey)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.LicenseKey = luckyPennyLicenseKey;
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddAutoMapper(cfg => cfg.LicenseKey = luckyPennyLicenseKey, assembly);
        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<TokenIssuer>();
        services.AddScoped<VillageAccess>();

        return services;
    }
}
