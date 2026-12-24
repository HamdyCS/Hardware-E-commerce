using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Application.Common.Options;
using HardwareEcommerce.Infrastructure.Auditing;
using HardwareEcommerce.Infrastructure.Authentication;
using HardwareEcommerce.Infrastructure.Caching;
using HardwareEcommerce.Infrastructure.Common;
using HardwareEcommerce.Infrastructure.Email;
using HardwareEcommerce.Infrastructure.Identity;
using HardwareEcommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace HardwareEcommerce.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AuthSecurityOptions>(configuration.GetSection(AuthSecurityOptions.SectionName));
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<EmailOptions>(configuration.GetSection(EmailOptions.SectionName));
        services.Configure<GoogleAuthOptions>(configuration.GetSection(GoogleAuthOptions.SectionName));

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=HardwareEcommerce;Trusted_Connection=True;TrustServerCertificate=True";
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddInfrastructureIdentity(configuration);

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<SessionStatusValidator>();
        services.AddScoped<AuthCookieWriter>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<ICodeHasher, HmacCodeHasher>();

        var redisConnectionString = configuration["Redis:ConnectionString"] ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(_ =>
        {
            var options = ConfigurationOptions.Parse(redisConnectionString);
            options.AbortOnConnectFail = false;
            return ConnectionMultiplexer.Connect(options);
        });
        services.AddScoped<ICacheService, RedisCacheService>();
        services.AddScoped<IRateLimiter, RedisRateLimiter>();

        services.AddSingleton<IEmailTemplateRenderer, EmailTemplateRenderer>();
        services.AddScoped<DevMailboxEmailSender>();
        services.AddScoped<SmtpEmailSender>();
        var useDevMailbox = configuration.GetValue<bool>("Email:UseDevMailbox");
        services.AddScoped<IEmailSender>(sp => useDevMailbox
            ? sp.GetRequiredService<DevMailboxEmailSender>()
            : sp.GetRequiredService<SmtpEmailSender>());

        services.AddScoped<IAuthenticationAuditService, AuthenticationAuditService>();

        return services;
    }
}
