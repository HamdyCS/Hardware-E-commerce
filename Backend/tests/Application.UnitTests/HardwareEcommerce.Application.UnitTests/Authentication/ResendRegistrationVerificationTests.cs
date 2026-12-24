using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Security;
using HardwareEcommerce.Application.Features.Authentication.Commands.ResendRegistrationVerification;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;
using Moq;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class ResendRegistrationVerificationTests
{
    [Fact]
    public async Task Handle_Should_IssueFreshCodeAndSupersedeEarlier_When_PendingAccountExists()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer("customer@example.com");
        harness.Users.SeedUser(user);
        var (oldOtp, _) = await harness.OtpService.IssueAsync(user, OtpType.VerifyEmail);
        await harness.OtpService.CacheIssuedAsync(oldOtp, user.Email);
        var handler = harness.CreateResendHandler();

        var result = await handler.Handle(new ResendRegistrationVerificationCommand(" Customer@Example.com "), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("verification_sent", result.Value.Status);
        Assert.Equal(600, result.Value.ExpiresInSeconds);
        Assert.Equal(OtpStatus.Superseded, oldOtp.Status);
        var newOtp = harness.Uow.OtpsList.Single(o => o.Id != oldOtp.Id);
        Assert.Equal(OtpStatus.Pending, newOtp.Status);
        Assert.Equal(OtpType.VerifyEmail, newOtp.Type);

        var message = Assert.Single(harness.EmailSender.Messages);
        var code = TestUtils.ExtractCode(message.TextBody);
        Assert.True(harness.CodeHasher.Verify(OtpType.VerifyEmail, user.Id, code, newOtp.CodeHash));
        var cache = Assert.IsType<OtpCacheEntry>(harness.Cache.Peek(OtpService.CacheKey(OtpType.VerifyEmail, "customer@example.com")));
        Assert.Equal(newOtp.Id, cache.OtpId);

        var key = RateLimitKeys.Token(OtpType.VerifyEmail, "customer@example.com");
        Assert.Equal(1, harness.RateLimiter.Count(key));
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.VerificationCodeIssued && r.Outcome == AuthenticationOutcome.Success);
        TestUtils.AssertContainsNoSecret(harness.Audit.Records.Select(r => r.ReasonCode ?? string.Empty), code);
    }

    [Fact]
    public async Task Handle_Should_ReturnGenericAcceptedAndSendNoEmail_When_EmailUnknown()
    {
        var harness = new AuthTestHarness();
        var handler = harness.CreateResendHandler();

        var result = await handler.Handle(new ResendRegistrationVerificationCommand("unknown@example.com"), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("verification_sent", result.Value.Status);
        Assert.Empty(harness.EmailSender.Messages);
        Assert.Empty(harness.Uow.OtpsList);
        Assert.Contains(harness.Audit.Records, r => r.ReasonCode == "generic_accepted");
    }

    [Fact]
    public async Task Handle_Should_ReturnGenericAcceptedAndSendNoEmail_When_AccountAlreadyVerified()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("active@example.com");
        harness.Users.SeedUser(user, "Password1!");
        var handler = harness.CreateResendHandler();

        var result = await handler.Handle(new ResendRegistrationVerificationCommand("active@example.com"), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Empty(harness.EmailSender.Messages);
        Assert.Empty(harness.Uow.OtpsList);
    }

    [Fact]
    public async Task Handle_Should_ReturnRateLimited_When_IssuanceLimitExceeded()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer("customer@example.com");
        harness.Users.SeedUser(user);
        harness.RateLimiter.Seed(RateLimitKeys.Token(OtpType.VerifyEmail, "customer@example.com"), 3);
        var handler = harness.CreateResendHandler();

        var result = await handler.Handle(new ResendRegistrationVerificationCommand("customer@example.com"), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("rate_limited", result.FirstError.Code);
        Assert.True(result.FirstError.Metadata!.ContainsKey("retryAfterSeconds"));
        Assert.Empty(harness.EmailSender.Messages);
        Assert.Empty(harness.Uow.OtpsList);
    }

    [Fact]
    public async Task Handle_Should_VoidTokenAndReturnEmailDeliveryFailed_When_EmailFails()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer("customer@example.com");
        harness.Users.SeedUser(user);
        harness.EmailSender.ShouldFail = true;
        var handler = harness.CreateResendHandler();

        var result = await handler.Handle(new ResendRegistrationVerificationCommand("customer@example.com"), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("email_delivery_failed", result.FirstError.Code);
        var otp = Assert.Single(harness.Uow.OtpsList);
        Assert.Equal(OtpStatus.Superseded, otp.Status);
        Assert.False(harness.Cache.ContainsKey(OtpService.CacheKey(OtpType.VerifyEmail, "customer@example.com")));
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.EmailDeliveryFailed);
    }

    [Fact]
    public async Task Handle_Should_RecordAuditWithoutCode_When_CodeIssued()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer("customer@example.com");
        harness.Users.SeedUser(user);
        var handler = harness.CreateResendHandler();

        await handler.Handle(new ResendRegistrationVerificationCommand("customer@example.com"), CancellationToken.None);

        var code = TestUtils.ExtractCode(harness.EmailSender.Messages.Single().TextBody);
        TestUtils.AssertContainsNoSecret(
            harness.Audit.Records.Select(r => $"{r.EventType}|{r.Outcome}|{r.ReasonCode}|{r.Email}"),
            code);
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.VerificationCodeIssued);
    }
}
