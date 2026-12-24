using System.Reflection;
using FluentValidation;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Behaviors;
using HardwareEcommerce.Application.Features.Authentication.Common;
using Mapster;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace HardwareEcommerce.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<OtpService>();
        services.AddScoped<AuthEmailHelper>();
        services.AddScoped<ISessionIssuer, SessionIssuer>();
        services.AddScoped<ICheckoutEligibilityGuard, CheckoutEligibilityGuard>();

        var config = TypeAdapterConfig.GlobalSettings;
        config.Scan(assembly);
        services.AddSingleton(config);

        return services;
    }
}
