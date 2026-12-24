using HardwareEcommerce.Application.Abstractions;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace HardwareEcommerce.Infrastructure.Caching;

public sealed class RedisRateLimiter(IConnectionMultiplexer connection, ILogger<RedisRateLimiter> logger) : IRateLimiter
{
    private const string IncrementScript = """
        local count = redis.call('INCR', KEYS[1])
        if count == 1 then
            redis.call('PEXPIRE', KEYS[1], ARGV[1])
        end
        local ttl = redis.call('PTTL', KEYS[1])
        return { count, ttl }
        """;

    private readonly IDatabase _database = connection.GetDatabase();

    public async Task<RateLimitResult> GetAsync(string key, int limit, TimeSpan window, CancellationToken cancellationToken = default)
    {
        try
        {
            var value = await _database.StringGetAsync(key);
            if (!value.HasValue)
            {
                return new RateLimitResult(true, 0, limit, limit, window);
            }

            var count = int.TryParse(value.ToString(), out var parsed) ? parsed : 0;
            var pttl = await _database.KeyTimeToLiveAsync(key);
            var retryAfter = pttl.HasValue && pttl.Value > TimeSpan.Zero ? pttl.Value : window;
            return new RateLimitResult(count < limit, count, limit, Math.Max(0, limit - count), retryAfter);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Rate limiter read failed");
            throw new InvalidOperationException("rate_limiter_unavailable", ex);
        }
    }

    public async Task<RateLimitResult> IncrementAsync(string key, int limit, TimeSpan window, CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _database.ScriptEvaluateAsync(
                IncrementScript,
                [key],
                [(long)Math.Max(1, window.TotalMilliseconds)]);
            var values = (RedisResult[])result!;
            var count = (int)(long)values[0];
            var ttlMs = (long)values[1];
            var retryAfter = ttlMs > 0 ? TimeSpan.FromMilliseconds(ttlMs) : window;
            return new RateLimitResult(count <= limit, count, limit, Math.Max(0, limit - count), retryAfter);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Rate limiter increment failed");
            throw new InvalidOperationException("rate_limiter_unavailable", ex);
        }
    }

    public async Task ResetAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await _database.KeyDeleteAsync(key);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Rate limiter reset failed");
        }
    }
}
