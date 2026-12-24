using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Features.Authentication.Commands.SignInEmailStep1;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Infrastructure.Caching;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using StackExchange.Redis;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class RateLimiterTests
{
    private static (RedisRateLimiter Limiter, Mock<IDatabase> Db) CreateLimiter()
    {
        var db = new Mock<IDatabase>();
        var connection = new Mock<IConnectionMultiplexer>();
        connection
            .Setup(c => c.GetDatabase(It.IsAny<int>(), It.IsAny<object?>()))
            .Returns(db.Object);
        var limiter = new RedisRateLimiter(connection.Object, NullLogger<RedisRateLimiter>.Instance);
        return (limiter, db);
    }

    private static RedisResult ScriptResult(long count, long ttlMs) =>
        RedisResult.Create(new RedisValue[] { count, ttlMs });

    [Theory]
    [InlineData(1, 5, true, 4)]
    [InlineData(3, 5, true, 2)]
    [InlineData(5, 5, true, 0)]
    public async Task IncrementAsync_Should_AllowUpToLimitAndReportRemaining_When_FixedWindowCounts(
        long count, int limit, bool expectedAllowed, int expectedRemaining)
    {
        var (limiter, db) = CreateLimiter();
        RedisKey capturedKey = default;
        RedisValue[]? capturedArgs = null;
        db.Setup(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
            .Callback((string _, RedisKey[] keys, RedisValue[] values, CommandFlags _) =>
            {
                capturedKey = keys.Single();
                capturedArgs = values;
            })
            .ReturnsAsync(ScriptResult(count, 120_000));

        var result = await limiter.IncrementAsync("rl:signin:email:abc", limit, TimeSpan.FromMinutes(2));

        Assert.Equal(expectedAllowed, result.Allowed);
        Assert.Equal((int)count, result.Count);
        Assert.Equal(limit, result.Limit);
        Assert.Equal(expectedRemaining, result.Remaining);
        Assert.Equal(TimeSpan.FromMinutes(2), result.RetryAfter);
        Assert.Equal("rl:signin:email:abc", capturedKey.ToString());
        Assert.NotNull(capturedArgs);
        Assert.Equal(120_000L, (long)capturedArgs![0]);
    }

    [Fact]
    public async Task IncrementAsync_Should_Deny_When_CountExceedsLimit()
    {
        var (limiter, db) = CreateLimiter();
        db.Setup(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
            .ReturnsAsync(ScriptResult(6, 5_000));

        var result = await limiter.IncrementAsync("rl:signin:ip:1.2.3.4", 5, TimeSpan.FromMinutes(15));

        Assert.False(result.Allowed);
        Assert.Equal(6, result.Count);
        Assert.Equal(0, result.Remaining);
        Assert.Equal(TimeSpan.FromSeconds(5), result.RetryAfter);
    }

    [Fact]
    public async Task IncrementAsync_Should_UseWindowAsRetryAfter_When_RedisTtlIsMissing()
    {
        var (limiter, db) = CreateLimiter();
        db.Setup(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
            .ReturnsAsync(ScriptResult(1, -1));

        var result = await limiter.IncrementAsync("rl:token:key", 3, TimeSpan.FromMinutes(15));

        Assert.Equal(TimeSpan.FromMinutes(15), result.RetryAfter);
    }

    [Fact]
    public async Task IncrementAsync_Should_FailClosed_When_RedisThrows()
    {
        var (limiter, db) = CreateLimiter();
        db.Setup(d => d.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
            .ThrowsAsync(new RedisConnectionException(ConnectionFailureType.UnableToConnect, "redis down"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            limiter.IncrementAsync("rl:signin:ip:1.2.3.4", 5, TimeSpan.FromMinutes(15)));

        Assert.Contains("rate_limiter_unavailable", exception.Message);
    }

    [Fact]
    public async Task GetAsync_Should_ReturnFullCapacity_When_KeyMissing()
    {
        var (limiter, db) = CreateLimiter();
        db.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ReturnsAsync(RedisValue.Null);

        var result = await limiter.GetAsync("rl:signin:email:abc", 5, TimeSpan.FromMinutes(15));

        Assert.True(result.Allowed);
        Assert.Equal(0, result.Count);
        Assert.Equal(5, result.Limit);
        Assert.Equal(5, result.Remaining);
        Assert.Equal(TimeSpan.FromMinutes(15), result.RetryAfter);
        db.Verify(
            d => d.KeyTimeToLiveAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAsync_Should_ReturnRemainingAndRetryAfter_When_KeyExists()
    {
        var (limiter, db) = CreateLimiter();
        db.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ReturnsAsync(new RedisValue("3"));
        db.Setup(d => d.KeyTimeToLiveAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ReturnsAsync((TimeSpan?)TimeSpan.FromMinutes(4));

        var result = await limiter.GetAsync("rl:signin:email:abc", 5, TimeSpan.FromMinutes(15));

        Assert.True(result.Allowed);
        Assert.Equal(3, result.Count);
        Assert.Equal(5, result.Limit);
        Assert.Equal(2, result.Remaining);
        Assert.Equal(TimeSpan.FromMinutes(4), result.RetryAfter);
    }

    [Fact]
    public async Task GetAsync_Should_Deny_When_CountAtOrAboveLimit()
    {
        var (limiter, db) = CreateLimiter();
        db.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ReturnsAsync(new RedisValue("7"));
        db.Setup(d => d.KeyTimeToLiveAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ReturnsAsync((TimeSpan?)TimeSpan.FromSeconds(30));

        var result = await limiter.GetAsync("rl:signin:email:abc", 5, TimeSpan.FromMinutes(15));

        Assert.False(result.Allowed);
        Assert.Equal(7, result.Count);
        Assert.Equal(0, result.Remaining);
        Assert.Equal(TimeSpan.FromSeconds(30), result.RetryAfter);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task GetAsync_Should_UseWindowRetryAfter_When_TtlMissingOrZero(bool missing)
    {
        var (limiter, db) = CreateLimiter();
        db.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ReturnsAsync(new RedisValue("1"));
        db.Setup(d => d.KeyTimeToLiveAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ReturnsAsync(missing ? null : TimeSpan.Zero);

        var result = await limiter.GetAsync("rl:signin:email:abc", 5, TimeSpan.FromMinutes(15));

        Assert.Equal(TimeSpan.FromMinutes(15), result.RetryAfter);
    }

    [Fact]
    public async Task GetAsync_Should_FailClosed_When_RedisThrows()
    {
        var (limiter, db) = CreateLimiter();
        db.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ThrowsAsync(new RedisConnectionException(ConnectionFailureType.UnableToConnect, "redis down"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            limiter.GetAsync("rl:signin:email:abc", 5, TimeSpan.FromMinutes(15)));

        Assert.Contains("rate_limiter_unavailable", exception.Message);
    }

    [Fact]
    public async Task ResetAsync_Should_DeleteKey()
    {
        var (limiter, db) = CreateLimiter();
        RedisKey capturedKey = default;
        db.Setup(d => d.KeyDeleteAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .Callback((RedisKey key, CommandFlags _) => capturedKey = key)
            .ReturnsAsync(true);

        await limiter.ResetAsync("rl:signin:email:abc");

        Assert.Equal("rl:signin:email:abc", capturedKey.ToString());
    }

    [Fact]
    public async Task ResetAsync_Should_SwallowRedisFailure()
    {
        var (limiter, db) = CreateLimiter();
        db.Setup(d => d.KeyDeleteAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
            .ThrowsAsync(new RedisConnectionException(ConnectionFailureType.UnableToConnect, "redis down"));

        await limiter.ResetAsync("rl:signin:email:abc");
    }

    [Fact]
    public async Task SignInStep1_Should_ResetEmailCounterOnly_After_SuccessfulCredentials()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        var limiter = new Mock<IRateLimiter>();
        limiter.Setup(l => l.GetAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string _, int limit, TimeSpan window, CancellationToken _) =>
                new RateLimitResult(true, 0, limit, limit, window));
        var handler = new SignInEmailStep1Handler(
            harness.Users.Manager.Object,
            harness.Uow,
            harness.OtpService,
            harness.EmailHelper,
            limiter.Object,
            harness.Request,
            harness.Audit,
            Options.Create(harness.AuthOptions));

        var result = await handler.Handle(
            new SignInEmailStep1Command("customer@example.com", "Password1!"),
            CancellationToken.None);

        Assert.False(result.IsError);
        limiter.Verify(
            l => l.ResetAsync(
                $"rl:signin:email:{HardwareEcommerce.Application.Common.Security.Hashing.Sha256Hex("customer@example.com")}",
                It.IsAny<CancellationToken>()),
            Times.Once);
        limiter.Verify(
            l => l.ResetAsync(
                $"rl:signin:ip:{harness.Request.IpAddress}",
                It.IsAny<CancellationToken>()),
            Times.Never);
        limiter.Verify(
            l => l.IncrementAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task SignInStep1_Should_IncrementBothEmailAndIpCounters_On_InvalidCredentials()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        var limiter = new Mock<IRateLimiter>();
        limiter.Setup(l => l.GetAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string _, int limit, TimeSpan window, CancellationToken _) =>
                new RateLimitResult(true, 0, limit, limit, window));
        limiter.Setup(l => l.IncrementAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string _, int limit, TimeSpan window, CancellationToken _) =>
                new RateLimitResult(true, 1, limit, limit - 1, window));
        var handler = new SignInEmailStep1Handler(
            harness.Users.Manager.Object,
            harness.Uow,
            harness.OtpService,
            harness.EmailHelper,
            limiter.Object,
            harness.Request,
            harness.Audit,
            Options.Create(harness.AuthOptions));

        var result = await handler.Handle(
            new SignInEmailStep1Command("customer@example.com", "WrongPassword1!"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("invalid_credentials", result.FirstError.Code);
        var emailHash = HardwareEcommerce.Application.Common.Security.Hashing.Sha256Hex("customer@example.com");
        limiter.Verify(
            l => l.IncrementAsync($"rl:signin:email:{emailHash}", harness.AuthOptions.SignInFailureLimit, TimeSpan.FromMinutes(harness.AuthOptions.SignInFailureWindowMinutes), It.IsAny<CancellationToken>()),
            Times.Once);
        limiter.Verify(
            l => l.IncrementAsync($"rl:signin:ip:{harness.Request.IpAddress}", harness.AuthOptions.SignInFailureLimit, TimeSpan.FromMinutes(harness.AuthOptions.SignInFailureWindowMinutes), It.IsAny<CancellationToken>()),
            Times.Once);
        limiter.Verify(
            l => l.ResetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task SignInStep1_Should_FailClosedAcrossBothKeys_When_LimiterUnavailable()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        var limiter = new Mock<IRateLimiter>();
        limiter.Setup(l => l.GetAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("rate_limiter_unavailable"));
        var handler = new SignInEmailStep1Handler(
            harness.Users.Manager.Object,
            harness.Uow,
            harness.OtpService,
            harness.EmailHelper,
            limiter.Object,
            harness.Request,
            harness.Audit,
            Options.Create(harness.AuthOptions));

        var result = await handler.Handle(
            new SignInEmailStep1Command("customer@example.com", "Password1!"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("rate_limited", result.FirstError.Code);
        limiter.Verify(
            l => l.IncrementAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()),
            Times.Never);
        Assert.Empty(harness.EmailSender.Messages);
    }
}
