using System.Text.Json;
using HardwareEcommerce.Application.Common.Security;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Infrastructure.Caching;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StackExchange.Redis;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class RedisCachingTests
{
    private static (RedisCacheService Cache, Mock<IDatabase> Db) CreateCache()
    {
        var db = new Mock<IDatabase>();
        var connection = new Mock<IConnectionMultiplexer>();
        connection
            .Setup(c => c.GetDatabase(It.IsAny<int>(), It.IsAny<object?>()))
            .Returns(db.Object);
        var cache = new RedisCacheService(connection.Object, NullLogger<RedisCacheService>.Instance);
        return (cache, db);
    }

    private static void SetupStringSet(
        Mock<IDatabase> db,
        Action<RedisKey, RedisValue, Expiration>? callback = null)
    {
        db.Setup(d => d.StringSetAsync(
                It.IsAny<RedisKey>(),
                It.IsAny<RedisValue>(),
                It.IsAny<Expiration>(),
                It.IsAny<ValueCondition>(),
                It.IsAny<CommandFlags>()))
            .Callback((RedisKey key, RedisValue value, Expiration expiry, ValueCondition _, CommandFlags _) =>
                callback?.Invoke(key, value, expiry))
            .ReturnsAsync(true);
    }

    [Fact]
    public async Task GetAsync_Should_DeserializeCamelCaseJson_When_KeyExists()
    {
        var (cache, db) = CreateCache();
        var entry = new OtpCacheEntry
        {
            OtpId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Type = OtpType.EmailSignIn,
            CodeHash = "hash-only",
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(5),
            FailedAttempts = 2,
            Status = OtpStatus.Pending
        };
        var json = JsonSerializer.Serialize(entry, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        RedisKey capturedKey = default;
        db.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .Callback((RedisKey key, CommandFlags _) => capturedKey = key)
            .ReturnsAsync(new RedisValue(json));

        var result = await cache.GetAsync<OtpCacheEntry>("cache:otp:EmailSignIn:hash");

        Assert.NotNull(result);
        Assert.Equal(entry.OtpId, result!.OtpId);
        Assert.Equal(entry.UserId, result.UserId);
        Assert.Equal(OtpType.EmailSignIn, result.Type);
        Assert.Equal("hash-only", result.CodeHash);
        Assert.Equal(2, result.FailedAttempts);
        Assert.Equal("cache:otp:EmailSignIn:hash", capturedKey.ToString());
    }

    [Fact]
    public async Task GetAsync_Should_ReturnDefault_When_KeyMissing()
    {
        var (cache, db) = CreateCache();
        db.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ReturnsAsync(RedisValue.Null);

        var result = await cache.GetAsync<OtpCacheEntry>("cache:otp:EmailSignIn:missing");

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAsync_Should_FailOpen_When_RedisThrows()
    {
        var (cache, db) = CreateCache();
        db.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ThrowsAsync(new RedisConnectionException(ConnectionFailureType.UnableToConnect, "redis down"));

        var result = await cache.GetAsync<OtpCacheEntry>("cache:otp:EmailSignIn:key");

        Assert.Null(result);
    }

    [Fact]
    public async Task SetAsync_Should_WriteCamelCaseJsonWithTtl_AndNeverPlaintextSecret()
    {
        var (cache, db) = CreateCache();
        var entry = new OtpCacheEntry
        {
            OtpId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Type = OtpType.ResetPassword,
            CodeHash = "peppered-hash",
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(10),
            FailedAttempts = 0,
            Status = OtpStatus.Pending
        };
        RedisKey capturedKey = default;
        string? capturedJson = null;
        Expiration capturedTtl = default;
        SetupStringSet(db, (key, value, expiry) =>
        {
            capturedKey = key;
            capturedJson = value.ToString();
            capturedTtl = expiry;
        });

        await cache.SetAsync("cache:otp:ResetPassword:key", entry, TimeSpan.FromMinutes(10));

        Assert.Equal("cache:otp:ResetPassword:key", capturedKey.ToString());
        Assert.Equal((Expiration)TimeSpan.FromMinutes(10), capturedTtl);
        Assert.NotNull(capturedJson);
        Assert.Contains("\"codeHash\":\"peppered-hash\"", capturedJson);
        Assert.Contains("\"otpId\":", capturedJson);
        Assert.DoesNotContain("\"CodeHash\"", capturedJson);
        Assert.DoesNotContain("123456", capturedJson);
    }

    [Fact]
    public async Task SetAsync_Should_UseExactJsonPayloadAndTtlForOtpEntry()
    {
        var (cache, db) = CreateCache();
        var otpId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var expiresAt = new DateTimeOffset(2026, 12, 23, 10, 10, 0, TimeSpan.Zero);
        var entry = new OtpCacheEntry
        {
            OtpId = otpId,
            UserId = userId,
            Type = OtpType.VerifyEmail,
            CodeHash = "abc123hash",
            ExpiresAt = expiresAt,
            FailedAttempts = 1,
            Status = OtpStatus.Pending
        };
        RedisValue capturedValue = default;
        SetupStringSet(db, (_, value, _) => capturedValue = value);

        await cache.SetAsync("cache:otp:VerifyEmail:key", entry, TimeSpan.FromMinutes(9));

        using var document = JsonDocument.Parse(capturedValue.ToString());
        var root = document.RootElement;
        Assert.Equal(otpId, root.GetProperty("otpId").GetGuid());
        Assert.Equal(userId, root.GetProperty("userId").GetGuid());
        Assert.Equal((int)OtpType.VerifyEmail, root.GetProperty("type").GetInt32());
        Assert.Equal("abc123hash", root.GetProperty("codeHash").GetString());
        Assert.Equal(expiresAt, root.GetProperty("expiresAt").GetDateTimeOffset());
        Assert.Equal(1, root.GetProperty("failedAttempts").GetInt32());
        Assert.Equal((int)OtpStatus.Pending, root.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task SetAsync_Should_SkipWrite_When_TtlNotPositive()
    {
        var (cache, db) = CreateCache();

        await cache.SetAsync("cache:otp:key", new OtpCacheEntry(), TimeSpan.Zero);
        await cache.SetAsync("cache:otp:key", new OtpCacheEntry(), TimeSpan.FromSeconds(-1));

        db.Verify(
            d => d.StringSetAsync(
                It.IsAny<RedisKey>(),
                It.IsAny<RedisValue>(),
                It.IsAny<Expiration>(),
                It.IsAny<ValueCondition>(),
                It.IsAny<CommandFlags>()),
            Times.Never);
    }

    [Fact]
    public async Task SetAsync_Should_FailOpen_When_RedisThrows()
    {
        var (cache, db) = CreateCache();
        db.Setup(d => d.StringSetAsync(
                It.IsAny<RedisKey>(),
                It.IsAny<RedisValue>(),
                It.IsAny<Expiration>(),
                It.IsAny<ValueCondition>(),
                It.IsAny<CommandFlags>()))
            .ThrowsAsync(new RedisConnectionException(ConnectionFailureType.UnableToConnect, "redis down"));

        await cache.SetAsync("cache:otp:key", new OtpCacheEntry(), TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task RemoveAsync_Should_DeleteKey()
    {
        var (cache, db) = CreateCache();
        RedisKey capturedKey = default;
        db.Setup(d => d.KeyDeleteAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .Callback((RedisKey key, CommandFlags _) => capturedKey = key)
            .ReturnsAsync(true);

        await cache.RemoveAsync("cache:otp:EmailSignIn:key");

        Assert.Equal("cache:otp:EmailSignIn:key", capturedKey.ToString());
    }

    [Fact]
    public async Task RemoveAsync_Should_FailOpen_When_RedisThrows()
    {
        var (cache, db) = CreateCache();
        db.Setup(d => d.KeyDeleteAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ThrowsAsync(new RedisConnectionException(ConnectionFailureType.UnableToConnect, "redis down"));

        await cache.RemoveAsync("cache:otp:key");
    }

    [Theory]
    [InlineData(OtpType.VerifyEmail)]
    [InlineData(OtpType.EmailSignIn)]
    [InlineData(OtpType.ResetPassword)]
    public void CacheKey_Should_UseTypeAndSha256OfNormalizedEmail(OtpType type)
    {
        const string email = "customer@example.com";

        var key = OtpService.CacheKey(type, email);

        Assert.Equal($"cache:otp:{type}:{Hashing.Sha256Hex(email)}", key);
        Assert.DoesNotContain(email, key);
        Assert.Equal(64, Hashing.Sha256Hex(email).Length);
    }

    [Fact]
    public void RateLimitKeys_Should_UseOtpTypeAndEmailHash_WithoutPlaintextEmail()
    {
        const string email = "customer@example.com";
        var hash = Hashing.Sha256Hex(email);

        Assert.Equal($"rl:token:{OtpType.ResetPassword}:{hash}", RateLimitKeys.Token(OtpType.ResetPassword, email));
        Assert.Equal($"rl:token:{OtpType.EmailSignIn}:{hash}", RateLimitKeys.Token(OtpType.EmailSignIn, email));
        Assert.Equal($"rl:token:{OtpType.VerifyEmail}:{hash}", RateLimitKeys.Token(OtpType.VerifyEmail, email));
        Assert.Equal($"rl:signin:email:{hash}", RateLimitKeys.SignInEmail(email));
        Assert.DoesNotContain(email, RateLimitKeys.Token(OtpType.ResetPassword, email));
        Assert.DoesNotContain(email, RateLimitKeys.SignInEmail(email));
    }

    [Fact]
    public void RateLimitKeys_Should_IncludeIpAndFallbackToUnknown()
    {
        Assert.Equal("rl:signin:ip:197.51.1.10", RateLimitKeys.SignInIp("197.51.1.10"));
        Assert.Equal("rl:signin:ip:unknown", RateLimitKeys.SignInIp(null));
        Assert.Equal("rl:signin:ip:unknown", RateLimitKeys.SignInIp("   "));
    }
}
