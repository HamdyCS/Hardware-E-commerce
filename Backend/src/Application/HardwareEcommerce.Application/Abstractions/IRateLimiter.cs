namespace HardwareEcommerce.Application.Abstractions;

public sealed record RateLimitResult(bool Allowed, int Count, int Limit, int Remaining, TimeSpan RetryAfter);

public interface IRateLimiter
{
    Task<RateLimitResult> GetAsync(string key, int limit, TimeSpan window, CancellationToken cancellationToken = default);
    Task<RateLimitResult> IncrementAsync(string key, int limit, TimeSpan window, CancellationToken cancellationToken = default);
    Task ResetAsync(string key, CancellationToken cancellationToken = default);
}
