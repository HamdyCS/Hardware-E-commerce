using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace HardwareEcommerce.Api.Extensions;

public static class RateLimitingExtensions
{
    public const string AuthIpPolicy = "auth-ip";

    public static IServiceCollection AddAuthRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(AuthIpPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 120,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));
            options.OnRejected = async (rejected, cancellationToken) =>
            {
                var response = rejected.HttpContext.Response;
                if (response.HasStarted)
                {
                    return;
                }

                var retryAfter = rejected.Lease.TryGetMetadata(MetadataName.RetryAfter, out var value)
                    ? Math.Max(1, (int)Math.Ceiling(value.TotalSeconds))
                    : 60;
                response.StatusCode = StatusCodes.Status429TooManyRequests;
                response.Headers["Retry-After"] = retryAfter.ToString();
                await response.WriteAsJsonAsync(new
                {
                    type = "https://hardwareeg.local/problems/rate-limited",
                    title = "Too many requests",
                    status = 429,
                    detail = "Too many requests. Please wait before trying again.",
                    instance = rejected.HttpContext.Request.Path.Value,
                    code = "rate_limited"
                }, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web), "application/problem+json", cancellationToken);
            };
        });

        return services;
    }
}
