using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class OtpCacheTests
{
    [Fact]
    public async Task Issue_Should_NotWriteCacheUntilHandlerCachesAfterCommit_AndStoreMetadataOnly()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer("customer@example.com");
        harness.Users.SeedUser(user);

        var (otp, code) = await harness.OtpService.IssueAsync(user, OtpType.VerifyEmail);
        var key = OtpService.CacheKey(OtpType.VerifyEmail, "customer@example.com");
        Assert.False(harness.Cache.ContainsKey(key));

        await harness.OtpService.CacheIssuedAsync(otp, user.Email);

        Assert.True(harness.Cache.ContainsKey(key));
        var entry = Assert.IsType<OtpCacheEntry>(harness.Cache.Peek(key));
        Assert.Equal(otp.Id, entry.OtpId);
        Assert.Equal(user.Id, entry.UserId);
        Assert.Equal(OtpType.VerifyEmail, entry.Type);
        Assert.Equal(otp.CodeHash, entry.CodeHash);
        Assert.Equal(OtpStatus.Pending, entry.Status);
        Assert.Equal(0, entry.FailedAttempts);

        var serialized = System.Text.Json.JsonSerializer.Serialize(entry);
        TestUtils.AssertContainsNoSecret([serialized], code, "Password1!");
        Assert.DoesNotContain(typeof(OtpCacheEntry).GetProperties(), p => p.Name.Contains("Code", StringComparison.Ordinal) && p.Name != nameof(OtpCacheEntry.CodeHash));
    }

    [Fact]
    public async Task CacheEntry_Should_ExpireWithRemainingOtpLifetime()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer("customer@example.com");
        harness.Users.SeedUser(user);
        var (otp, _) = await harness.OtpService.IssueAsync(user, OtpType.VerifyEmail);

        harness.Clock.Advance(TimeSpan.FromMinutes(4));
        await harness.OtpService.CacheIssuedAsync(otp, user.Email);
        var key = OtpService.CacheKey(OtpType.VerifyEmail, "customer@example.com");

        Assert.NotNull(await harness.Cache.GetAsync<OtpCacheEntry>(key));
        harness.Clock.Advance(TimeSpan.FromMinutes(6).Add(TimeSpan.FromSeconds(1)));
        Assert.Null(await harness.Cache.GetAsync<OtpCacheEntry>(key));
    }

    [Fact]
    public async Task Verify_Should_ReadCacheFirstAndRemoveEntryOnSuccess()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer("customer@example.com");
        harness.Users.SeedUser(user);
        var (otp, code) = await harness.OtpService.IssueAsync(user, OtpType.VerifyEmail);
        await harness.OtpService.CacheIssuedAsync(otp, user.Email);
        var key = OtpService.CacheKey(OtpType.VerifyEmail, "customer@example.com");
        harness.Cache.ReadKeys.Clear();

        var result = await harness.OtpService.VerifyAsync(user, OtpType.VerifyEmail, code);

        Assert.False(result.IsError);
        Assert.Contains(key, harness.Cache.ReadKeys);
        Assert.False(harness.Cache.ContainsKey(key));
    }

    [Fact]
    public async Task Verify_Should_FallBackToSqlAndRecacheOnWrongAttempt_When_CacheMisses()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer("customer@example.com");
        harness.Users.SeedUser(user);
        var (otp, code) = await harness.OtpService.IssueAsync(user, OtpType.VerifyEmail);
        var key = OtpService.CacheKey(OtpType.VerifyEmail, "customer@example.com");
        Assert.False(harness.Cache.ContainsKey(key));

        var wrong = code == "000000" ? "111111" : "000000";
        var result = await harness.OtpService.VerifyAsync(user, OtpType.VerifyEmail, wrong);

        Assert.Equal("code_invalid", result.FirstError.Code);
        Assert.Equal(1, otp.FailedAttempts);
        var cached = Assert.IsType<OtpCacheEntry>(harness.Cache.Peek(key));
        Assert.Equal(1, cached.FailedAttempts);
        Assert.Equal(otp.Id, cached.OtpId);
    }

    [Fact]
    public async Task Verify_Should_FallBackToSql_When_CacheThrows()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer("customer@example.com");
        harness.Users.SeedUser(user);
        var (otp, code) = await harness.OtpService.IssueAsync(user, OtpType.VerifyEmail);
        harness.Cache.FailReads = true;

        var result = await harness.OtpService.VerifyAsync(user, OtpType.VerifyEmail, code);

        Assert.False(result.IsError);
        Assert.Equal(OtpStatus.Used, otp.Status);
    }

    [Fact]
    public async Task CacheIssued_Should_NotFailIssuance_When_CacheThrows()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer("customer@example.com");
        harness.Users.SeedUser(user);
        harness.Cache.FailWrites = true;

        var (otp, code) = await harness.OtpService.IssueAsync(user, OtpType.VerifyEmail);
        var exception = await Record.ExceptionAsync(() => harness.OtpService.CacheIssuedAsync(otp, user.Email));

        Assert.Null(exception);
        Assert.Matches(@"^[0-9]{6}$", code);
    }

    [Fact]
    public async Task Verify_Should_UpdateCachedFailedAttempts_AndRemoveOnLock()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer("customer@example.com");
        harness.Users.SeedUser(user);
        var (otp, code) = await harness.OtpService.IssueAsync(user, OtpType.VerifyEmail);
        await harness.OtpService.CacheIssuedAsync(otp, user.Email);
        var key = OtpService.CacheKey(OtpType.VerifyEmail, "customer@example.com");
        var wrong = code == "000000" ? "111111" : "000000";

        for (var i = 1; i <= 4; i++)
        {
            var failed = await harness.OtpService.VerifyAsync(user, OtpType.VerifyEmail, wrong);
            Assert.Equal("code_invalid", failed.FirstError.Code);
            var cached = Assert.IsType<OtpCacheEntry>(harness.Cache.Peek(key));
            Assert.Equal(i, cached.FailedAttempts);
        }

        var locked = await harness.OtpService.VerifyAsync(user, OtpType.VerifyEmail, wrong);
        Assert.Equal("code_locked", locked.FirstError.Code);
        Assert.Equal(OtpStatus.Locked, otp.Status);
        Assert.False(harness.Cache.ContainsKey(key));
    }

    [Fact]
    public async Task Issue_Should_InvalidatePreviousCacheKey_When_SupersedingOlderCode()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer("customer@example.com");
        harness.Users.SeedUser(user);
        var (first, _) = await harness.OtpService.IssueAsync(user, OtpType.VerifyEmail);
        await harness.OtpService.CacheIssuedAsync(first, user.Email);
        var key = OtpService.CacheKey(OtpType.VerifyEmail, "customer@example.com");
        Assert.True(harness.Cache.ContainsKey(key));
        harness.Cache.RemovedKeys.Clear();

        var (second, _) = await harness.OtpService.IssueAsync(user, OtpType.VerifyEmail);
        await harness.OtpService.CacheIssuedAsync(second, user.Email);

        Assert.Equal(OtpStatus.Superseded, first.Status);
        Assert.Contains(key, harness.Cache.RemovedKeys);
        var cached = Assert.IsType<OtpCacheEntry>(harness.Cache.Peek(key));
        Assert.Equal(second.Id, cached.OtpId);
    }

    [Fact]
    public async Task Verify_Should_RemoveCacheEntry_OnExpiryLockVoidAndWrongType()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer("customer@example.com");
        harness.Users.SeedUser(user);
        var (otp, _) = await harness.OtpService.IssueAsync(user, OtpType.VerifyEmail);
        await harness.OtpService.CacheIssuedAsync(otp, user.Email);
        var key = OtpService.CacheKey(OtpType.VerifyEmail, "customer@example.com");

        await harness.OtpService.VoidAsync(otp, user.Email);
        Assert.False(harness.Cache.ContainsKey(key));
        Assert.Equal(OtpStatus.Superseded, otp.Status);

        var (otp2, _) = await harness.OtpService.IssueAsync(user, OtpType.VerifyEmail);
        await harness.OtpService.CacheIssuedAsync(otp2, user.Email);
        await otp2.RegisterFailedAttemptAsyncForTest(harness, user, 5);
        Assert.False(harness.Cache.ContainsKey(key));

        var (otp3, _) = await harness.OtpService.IssueAsync(user, OtpType.EmailSignIn);
        await harness.OtpService.CacheIssuedAsync(otp3, user.Email);
        var signInKey = OtpService.CacheKey(OtpType.EmailSignIn, "customer@example.com");
        harness.Clock.Advance(TimeSpan.FromMinutes(10));
        var expired = await harness.OtpService.VerifyAsync(user, OtpType.EmailSignIn, "123456");
        Assert.Equal("code_expired", expired.FirstError.Code);
        Assert.False(harness.Cache.ContainsKey(signInKey));
    }
}

internal static class OtpCacheTestExtensions
{
    public static async Task RegisterFailedAttemptAsyncForTest(
        this Domain.Entities.Otp otp,
        AuthTestHarness harness,
        Domain.Entities.User user,
        int times)
    {
        var key = OtpService.CacheKey(otp.Type, user.Email!);
        for (var i = 0; i < times; i++)
        {
            await harness.OtpService.VerifyAsync(user, otp.Type, "000000");
        }

        Assert.Equal(Domain.Enums.OtpStatus.Locked, otp.Status);
        Assert.False(harness.Cache.ContainsKey(key));
    }
}
