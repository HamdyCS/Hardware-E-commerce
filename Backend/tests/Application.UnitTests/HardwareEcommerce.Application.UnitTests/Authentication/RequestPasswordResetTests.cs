using HardwareEcommerce.Application.Common.Security;
using HardwareEcommerce.Application.Features.Authentication.Commands.RequestPasswordReset;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class RequestPasswordResetTests
{
    [Fact]
    public async Task Handle_Should_IssueResetPasswordOtpAndCacheMetadata_When_EmailCapableCustomerExists()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        var handler = harness.CreateForgotPasswordHandler();

        var result = await handler.Handle(
            new RequestPasswordResetCommand(" Customer@Example.com "),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("reset_requested", result.Value.Status);
        var otp = Assert.Single(harness.Uow.OtpsList);
        Assert.Equal(OtpType.ResetPassword, otp.Type);
        Assert.Equal(OtpStatus.Pending, otp.Status);
        Assert.Equal(user.Id, otp.UserId);

        var message = Assert.Single(harness.EmailSender.Messages);
        Assert.Equal("customer@example.com", message.To);
        var code = TestUtils.ExtractCode(message.TextBody);
        Assert.Contains(code, message.HtmlBody);
        Assert.True(harness.CodeHasher.Verify(OtpType.ResetPassword, user.Id, code, otp.CodeHash));

        var cacheKey = OtpService.CacheKey(OtpType.ResetPassword, "customer@example.com");
        Assert.True(harness.Cache.ContainsKey(cacheKey));
        var cached = Assert.IsType<OtpCacheEntry>(harness.Cache.Peek(cacheKey));
        Assert.Equal(otp.Id, cached.OtpId);
        Assert.Equal(OtpType.ResetPassword, cached.Type);
        Assert.Equal(otp.CodeHash, cached.CodeHash);

        Assert.Equal(1, harness.RateLimiter.Count(RateLimitKeys.Token(OtpType.ResetPassword, "customer@example.com")));
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.PasswordResetRequested &&
            r.Outcome == AuthenticationOutcome.Success &&
            r.ReasonCode == "password_reset_code_issued");
        TestUtils.AssertContainsNoSecret(
            harness.Audit.Records.Select(r => $"{r.EventType}|{r.ReasonCode}|{r.Email}"),
            code,
            "Password1!");
    }

    [Fact]
    public async Task Handle_Should_SupersedeEarlierResetOtpAndInvalidateItsCache_When_RequestedAgain()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        var (oldOtp, oldCode) = await harness.OtpService.IssueAsync(user, OtpType.ResetPassword);
        await harness.OtpService.CacheIssuedAsync(oldOtp, user.Email);
        var cacheKey = OtpService.CacheKey(OtpType.ResetPassword, "customer@example.com");
        harness.Cache.RemovedKeys.Clear();
        var handler = harness.CreateForgotPasswordHandler();

        var result = await handler.Handle(new RequestPasswordResetCommand("customer@example.com"), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(OtpStatus.Superseded, oldOtp.Status);
        var newOtp = harness.Uow.OtpsList.Single(o => o.Id != oldOtp.Id);
        var newCode = TestUtils.ExtractCode(Assert.Single(harness.EmailSender.Messages).TextBody);
        Assert.NotEqual(oldCode, newCode);
        Assert.Equal(OtpStatus.Pending, newOtp.Status);
        Assert.Contains(cacheKey, harness.Cache.RemovedKeys);
        var cached = Assert.IsType<OtpCacheEntry>(harness.Cache.Peek(cacheKey));
        Assert.Equal(newOtp.Id, cached.OtpId);
    }

    [Theory]
    [InlineData("unknown@example.com")]
    [InlineData("pending@example.com")]
    public async Task Handle_Should_ReturnGenericAcceptedWithoutEmailOrOtp_When_AccountUnknownOrUnconfirmed(string email)
    {
        var harness = new AuthTestHarness();
        if (email.StartsWith("pending", StringComparison.Ordinal))
        {
            harness.Users.SeedUser(AuthenticationTestData.PendingCustomer(email), "Password1!");
        }
        var handler = harness.CreateForgotPasswordHandler();

        var result = await handler.Handle(new RequestPasswordResetCommand($"  {email.ToUpperInvariant()}  "), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("reset_requested", result.Value.Status);
        Assert.Empty(harness.EmailSender.Messages);
        Assert.Empty(harness.Uow.OtpsList);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.PasswordResetRequested &&
            r.Outcome == AuthenticationOutcome.Success &&
            r.ReasonCode == "generic_accepted");
    }

    [Fact]
    public async Task Handle_Should_SendGoogleOnlyNoticeWithoutResetOtp_When_AccountHasNoPassword()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("googleonly@example.com", "Google Only", password: null);
        harness.Users.SeedUser(user);
        harness.Users.SeedLogin(user.Id, "Google", "google-sub-1");
        var handler = harness.CreateForgotPasswordHandler();

        var result = await handler.Handle(new RequestPasswordResetCommand("googleonly@example.com"), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("reset_requested", result.Value.Status);
        Assert.Empty(harness.Uow.OtpsList);
        var message = Assert.Single(harness.EmailSender.Messages);
        Assert.Equal("googleonly@example.com", message.To);
        Assert.Contains("GoogleOnlyNotice", message.Subject);
        Assert.DoesNotContain("123456", message.TextBody);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.PasswordResetRequested &&
            r.ReasonCode == "google_only_notice");
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.GoogleLoginLinked || r.ReasonCode == "google_only_notice");
    }

    [Fact]
    public async Task Handle_Should_ReturnGenericAcceptedAndAuditDeliveryFailure_When_GoogleOnlyNoticeDeliveryFails()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("googleonly@example.com", "Google Only", password: null);
        harness.Users.SeedUser(user);
        harness.EmailSender.ShouldFail = true;
        var handler = harness.CreateForgotPasswordHandler();

        var result = await handler.Handle(new RequestPasswordResetCommand("googleonly@example.com"), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("reset_requested", result.Value.Status);
        Assert.Empty(harness.Uow.OtpsList);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.EmailDeliveryFailed &&
            r.Outcome == AuthenticationOutcome.Failure &&
            r.ReasonCode == "email_delivery_failed");
        Assert.Contains(harness.Audit.Records, r => r.ReasonCode == "google_only_notice");
    }

    [Fact]
    public async Task Handle_Should_ReturnRateLimited_When_ResetIssuanceLimitExceeded()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        var key = RateLimitKeys.Token(OtpType.ResetPassword, "customer@example.com");
        harness.RateLimiter.Seed(key, 3, TimeSpan.FromMinutes(9));
        var handler = harness.CreateForgotPasswordHandler();

        var result = await handler.Handle(new RequestPasswordResetCommand("Customer@Example.com"), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("rate_limited", result.FirstError.Code);
        Assert.Equal(540, Assert.IsType<int>(result.FirstError.Metadata!["retryAfterSeconds"]));
        Assert.Empty(harness.EmailSender.Messages);
        Assert.Empty(harness.Uow.OtpsList);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.PasswordResetRequested &&
            r.Outcome == AuthenticationOutcome.Blocked &&
            r.ReasonCode == "rate_limited");
    }

    [Fact]
    public async Task Handle_Should_ReturnRateLimited_When_RateLimiterUnavailable()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        harness.RateLimiter.Fail = true;
        var handler = harness.CreateForgotPasswordHandler();

        var result = await handler.Handle(new RequestPasswordResetCommand("customer@example.com"), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("rate_limited", result.FirstError.Code);
        Assert.Empty(harness.EmailSender.Messages);
        Assert.Empty(harness.Uow.OtpsList);
    }

    [Fact]
    public async Task Handle_Should_VoidOtpAndStillReturnGenericAccepted_When_ResetEmailDeliveryFails()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        harness.EmailSender.ShouldFail = true;
        var handler = harness.CreateForgotPasswordHandler();

        var result = await handler.Handle(new RequestPasswordResetCommand("customer@example.com"), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("reset_requested", result.Value.Status);
        var otp = Assert.Single(harness.Uow.OtpsList);
        Assert.Equal(OtpStatus.Superseded, otp.Status);
        Assert.False(harness.Cache.ContainsKey(OtpService.CacheKey(OtpType.ResetPassword, "customer@example.com")));
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.EmailDeliveryFailed &&
            r.Outcome == AuthenticationOutcome.Failure &&
            r.ReasonCode == "email_delivery_failed");
        Assert.DoesNotContain(harness.Audit.Records, r => r.ReasonCode == "password_reset_code_issued");
    }
}
