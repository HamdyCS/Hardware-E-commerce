using HardwareEcommerce.Application.Common.Security;
using HardwareEcommerce.Application.Features.Authentication.Commands.SignInEmailStep1;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class SignInEmailStep1Tests
{
    [Fact]
    public async Task Handle_Should_IssueEmailSignInOtpAndResetEmailFailures_When_CredentialsAreValid()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        var handler = harness.CreateSignInStep1Handler();
        harness.RateLimiter.Seed(RateLimitKeys.SignInEmail("customer@example.com"), 3);

        var result = await handler.Handle(
            new SignInEmailStep1Command(" Customer@Example.com ", "Password1!"),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("token_sent", result.Value.Status);
        Assert.Equal(600, result.Value.ExpiresInSeconds);

        var otp = Assert.Single(harness.Uow.OtpsList);
        Assert.Equal(user.Id, otp.UserId);
        Assert.Equal(OtpType.EmailSignIn, otp.Type);
        Assert.Equal(OtpStatus.Pending, otp.Status);

        var message = Assert.Single(harness.EmailSender.Messages);
        Assert.Equal("customer@example.com", message.To);
        var code = TestUtils.ExtractCode(message.TextBody);
        Assert.Contains(code, message.HtmlBody);
        Assert.True(harness.CodeHasher.Verify(OtpType.EmailSignIn, user.Id, code, otp.CodeHash));

        var cacheKey = OtpService.CacheKey(OtpType.EmailSignIn, "customer@example.com");
        Assert.True(harness.Cache.ContainsKey(cacheKey));
        var cached = Assert.IsType<OtpCacheEntry>(harness.Cache.Peek(cacheKey));
        Assert.Equal(otp.Id, cached.OtpId);
        Assert.Equal(user.Id, cached.UserId);
        Assert.Equal(OtpType.EmailSignIn, cached.Type);
        Assert.Equal(otp.CodeHash, cached.CodeHash);

        Assert.Contains(RateLimitKeys.SignInEmail("customer@example.com"), harness.RateLimiter.ResetKeys);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignInStep1Succeeded &&
            r.Outcome == AuthenticationOutcome.Success &&
            r.UserId == user.Id);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignInTokenIssued &&
            r.ReasonCode == "email_sign_in");
        TestUtils.AssertContainsNoSecret(
            harness.Audit.Records.Select(r => $"{r.EventType}|{r.ReasonCode}|{r.Email}"),
            code,
            "Password1!");
        Assert.Empty(harness.Uow.SessionsList);
    }

    [Fact]
    public async Task Handle_Should_SupersedeEarlierEmailSignInOtpAndInvalidateItsCache_When_Reissued()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        var (oldOtp, oldCode) = await harness.OtpService.IssueAsync(user, OtpType.EmailSignIn);
        await harness.OtpService.CacheIssuedAsync(oldOtp, user.Email);
        Assert.True(harness.Cache.ContainsKey(OtpService.CacheKey(OtpType.EmailSignIn, "customer@example.com")));
        harness.Cache.RemovedKeys.Clear();
        var handler = harness.CreateSignInStep1Handler();

        var result = await handler.Handle(
            new SignInEmailStep1Command("customer@example.com", "Password1!"),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(OtpStatus.Superseded, oldOtp.Status);
        Assert.Equal(2, harness.Uow.OtpsList.Count);
        var newOtp = harness.Uow.OtpsList.Single(o => o.Id != oldOtp.Id);
        Assert.Equal(OtpStatus.Pending, newOtp.Status);
        var code = TestUtils.ExtractCode(Assert.Single(harness.EmailSender.Messages).TextBody);
        Assert.NotEqual(oldCode, code);
        Assert.True(harness.CodeHasher.Verify(OtpType.EmailSignIn, user.Id, code, newOtp.CodeHash));
        Assert.Contains(OtpService.CacheKey(OtpType.EmailSignIn, "customer@example.com"), harness.Cache.RemovedKeys);
        var cached = Assert.IsType<OtpCacheEntry>(harness.Cache.Peek(OtpService.CacheKey(OtpType.EmailSignIn, "customer@example.com")));
        Assert.Equal(newOtp.Id, cached.OtpId);
    }

    [Theory]
    [InlineData("unknown@example.com", "Password1!")]
    [InlineData("customer@example.com", "WrongPassword1!")]
    [InlineData("pending@example.com", "Password1!")]
    [InlineData("googleonly@example.com", "Password1!")]
    public async Task Handle_Should_ReturnGenericInvalidCredentialsAndIncrementFailures_When_CredentialsInvalidOrIneligible(
        string email, string password)
    {
        var harness = new AuthTestHarness();
        var active = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(active, "Password1!");
        var pending = AuthenticationTestData.PendingCustomer("pending@example.com");
        harness.Users.SeedUser(pending, "Password1!");
        var googleOnly = AuthenticationTestData.ActiveCustomer("googleonly@example.com", "Google Only", password: null);
        harness.Users.SeedUser(googleOnly);
        var handler = harness.CreateSignInStep1Handler();

        var result = await handler.Handle(new SignInEmailStep1Command(email, password), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("invalid_credentials", result.FirstError.Code);
        Assert.Equal("The email or password is incorrect.", result.FirstError.Description);
        Assert.Empty(harness.EmailSender.Messages);
        Assert.Empty(harness.Uow.OtpsList);
        Assert.Empty(harness.Uow.SessionsList);

        var emailKey = RateLimitKeys.SignInEmail(email);
        var ipKey = RateLimitKeys.SignInIp(harness.Request.IpAddress);
        Assert.Equal(1, harness.RateLimiter.Count(emailKey));
        Assert.Equal(1, harness.RateLimiter.Count(ipKey));
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignInStep1Failed &&
            r.Outcome == AuthenticationOutcome.Failure &&
            r.ReasonCode == "invalid_credentials");
    }

    [Fact]
    public async Task Handle_Should_UseNormalizedEmailAndRequestIpForRateLimitKeys()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("mixed.case@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        harness.Request.IpAddress = "198.51.100.7";
        var handler = harness.CreateSignInStep1Handler();

        await handler.Handle(
            new SignInEmailStep1Command("  Mixed.Case@Example.COM ", "WrongPass1!"),
            CancellationToken.None);

        Assert.Equal(1, harness.RateLimiter.Count(RateLimitKeys.SignInEmail("mixed.case@example.com")));
        Assert.Equal(1, harness.RateLimiter.Count(RateLimitKeys.SignInIp("198.51.100.7")));
        Assert.DoesNotContain(harness.RateLimiter.IncrementedKeys, k => k.Contains("Mixed", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("email")]
    [InlineData("ip")]
    public async Task Handle_Should_ReturnRateLimitedWithRetryAfter_When_FailureWindowExhausted(string exhaustedKey)
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        var key = exhaustedKey == "email"
            ? RateLimitKeys.SignInEmail("customer@example.com")
            : RateLimitKeys.SignInIp(harness.Request.IpAddress);
        harness.RateLimiter.Seed(key, 5, TimeSpan.FromMinutes(7));
        var handler = harness.CreateSignInStep1Handler();

        var result = await handler.Handle(
            new SignInEmailStep1Command("customer@example.com", "Password1!"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("rate_limited", result.FirstError.Code);
        var retry = Assert.IsType<int>(result.FirstError.Metadata!["retryAfterSeconds"]);
        Assert.InRange(retry, 400, 420);
        Assert.Empty(harness.EmailSender.Messages);
        Assert.Empty(harness.Uow.OtpsList);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignInStep1RateLimited &&
            r.Outcome == AuthenticationOutcome.Blocked &&
            r.ReasonCode == "rate_limited");
    }

    [Fact]
    public async Task Handle_Should_ReturnRateLimitedAndAudit_When_RateLimiterUnavailable()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        harness.RateLimiter.Fail = true;
        var handler = harness.CreateSignInStep1Handler();

        var result = await handler.Handle(
            new SignInEmailStep1Command("customer@example.com", "Password1!"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("rate_limited", result.FirstError.Code);
        Assert.Empty(harness.EmailSender.Messages);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignInStep1RateLimited &&
            r.ReasonCode == "rate_limit_unavailable");
    }

    [Fact]
    public async Task Handle_Should_VoidOtpAndReturnEmailDeliveryFailed_When_EmailSendingFails()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        harness.EmailSender.ShouldFail = true;
        var handler = harness.CreateSignInStep1Handler();

        var result = await handler.Handle(
            new SignInEmailStep1Command("customer@example.com", "Password1!"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("email_delivery_failed", result.FirstError.Code);
        var otp = Assert.Single(harness.Uow.OtpsList);
        Assert.Equal(OtpStatus.Superseded, otp.Status);
        Assert.Equal(user.Id, otp.UserId);
        Assert.False(harness.Cache.ContainsKey(OtpService.CacheKey(OtpType.EmailSignIn, "customer@example.com")));
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.EmailDeliveryFailed &&
            r.Outcome == AuthenticationOutcome.Failure &&
            r.ReasonCode == "email_delivery_failed");
        Assert.DoesNotContain(harness.Audit.Records, r => r.EventType == AuthenticationEventType.SignInStep1Succeeded);
        Assert.Empty(harness.Uow.SessionsList);
    }
}
