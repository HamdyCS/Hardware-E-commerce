using HardwareEcommerce.Application.Features.Authentication.Commands.VerifyEmailSignInToken;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class VerifyEmailSignInTokenTests
{
    private static async Task<(AuthTestHarness Harness, User User, Otp Otp, string Code)> ArrangeActiveSignIn(
        string email = "customer@example.com")
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer(email, "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        var (otp, code) = await harness.OtpService.IssueAsync(user, OtpType.EmailSignIn);
        await harness.Uow.SaveChangesAsync();
        await harness.OtpService.CacheIssuedAsync(otp, user.Email);
        return (harness, user, otp, code);
    }

    [Fact]
    public async Task Handle_Should_GrantSessionAndConsumeOtp_When_CodeIsValid()
    {
        var (harness, user, otp, code) = await ArrangeActiveSignIn();
        var handler = harness.CreateVerifySignInHandler();

        var result = await handler.Handle(
            new VerifyEmailSignInTokenCommand(" Customer@Example.com ", code),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(OtpStatus.Used, otp.Status);
        Assert.NotNull(otp.UsedAt);
        Assert.Equal(user.Id, result.Value.User.Id);
        Assert.Equal("customer@example.com", result.Value.User.Email);
        Assert.Equal("Customer", result.Value.User.Role);
        Assert.Equal(["email"], result.Value.User.AuthMethods);
        Assert.Null(result.Value.User.PhoneNumber);
        Assert.False(result.Value.User.HasPhoneNumber);

        Assert.NotNull(result.Value.Session.AccessToken);
        Assert.NotEmpty(result.Value.Session.RefreshToken);
        var session = Assert.Single(harness.Uow.SessionsList);
        Assert.Equal(user.Id, session.UserId);
        Assert.Equal(AuthenticationMethod.Email, session.AuthenticationMethod);
        Assert.Equal(session.Id, result.Value.Session.SessionId);
        Assert.Single(harness.Uow.RefreshTokensList);
        Assert.Equal(harness.Clock.UtcNow, user.LastSignInAt);
        Assert.False(harness.Cache.ContainsKey(OtpService.CacheKey(OtpType.EmailSignIn, "customer@example.com")));

        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignInStep2Succeeded &&
            r.Outcome == AuthenticationOutcome.Success);
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.SessionCreated);
        TestUtils.AssertContainsNoSecret(
            harness.Audit.Records.Select(r => $"{r.EventType}|{r.ReasonCode}|{r.Email}"),
            code,
            result.Value.Session.RefreshToken,
            result.Value.Session.AccessToken);
    }

    [Fact]
    public async Task Handle_Should_IncrementFailedAttemptsAndUpdateCache_When_CodeIsWrong()
    {
        var (harness, user, otp, code) = await ArrangeActiveSignIn();
        var wrong = code == "000000" ? "111111" : "000000";
        var handler = harness.CreateVerifySignInHandler();

        var result = await handler.Handle(
            new VerifyEmailSignInTokenCommand("customer@example.com", wrong),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("code_invalid", result.FirstError.Code);
        Assert.Equal(1, otp.FailedAttempts);
        Assert.Equal(OtpStatus.Pending, otp.Status);
        Assert.Null(user.LastSignInAt);
        Assert.Empty(harness.Uow.SessionsList);
        var cached = Assert.IsType<OtpCacheEntry>(harness.Cache.Peek(OtpService.CacheKey(OtpType.EmailSignIn, "customer@example.com")));
        Assert.Equal(1, cached.FailedAttempts);
        Assert.Equal(OtpStatus.Pending, cached.Status);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignInStep2Failed &&
            r.Outcome == AuthenticationOutcome.Failure &&
            r.ReasonCode == "code_invalid");
    }

    [Fact]
    public async Task Handle_Should_LockAndRejectCode_When_FiveWrongAttemptsOccur()
    {
        var (harness, user, otp, code) = await ArrangeActiveSignIn();
        var wrong = code == "000000" ? "111111" : "000000";
        var handler = harness.CreateVerifySignInHandler();

        for (var i = 0; i < 4; i++)
        {
            var failed = await handler.Handle(new VerifyEmailSignInTokenCommand("customer@example.com", wrong), CancellationToken.None);
            Assert.Equal("code_invalid", failed.FirstError.Code);
        }

        var locked = await handler.Handle(new VerifyEmailSignInTokenCommand("customer@example.com", wrong), CancellationToken.None);
        Assert.Equal("code_locked", locked.FirstError.Code);
        Assert.Equal(OtpStatus.Locked, otp.Status);
        Assert.Equal(5, otp.FailedAttempts);
        Assert.False(harness.Cache.ContainsKey(OtpService.CacheKey(OtpType.EmailSignIn, "customer@example.com")));

        var afterLock = await handler.Handle(new VerifyEmailSignInTokenCommand("customer@example.com", code), CancellationToken.None);
        Assert.Equal("code_locked", afterLock.FirstError.Code);
        Assert.False(user.EmailConfirmed == false);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Null(user.LastSignInAt);
    }

    [Fact]
    public async Task Handle_Should_ReturnCodeExpired_When_OtpIsPastExpiry()
    {
        var (harness, user, otp, code) = await ArrangeActiveSignIn();
        harness.Clock.Advance(TimeSpan.FromMinutes(10));
        var handler = harness.CreateVerifySignInHandler();

        var result = await handler.Handle(
            new VerifyEmailSignInTokenCommand("customer@example.com", code),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("code_expired", result.FirstError.Code);
        Assert.Equal(OtpStatus.Expired, otp.Status);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Null(user.LastSignInAt);
        Assert.False(harness.Cache.ContainsKey(OtpService.CacheKey(OtpType.EmailSignIn, "customer@example.com")));
    }

    [Fact]
    public async Task Handle_Should_RejectTamperedCodeAndIncrementAttempts()
    {
        var (harness, user, otp, code) = await ArrangeActiveSignIn();
        var tampered = code == "999999" ? "999998" : "999999";
        var handler = harness.CreateVerifySignInHandler();

        var result = await handler.Handle(
            new VerifyEmailSignInTokenCommand("customer@example.com", tampered),
            CancellationToken.None);

        Assert.Equal("code_invalid", result.FirstError.Code);
        Assert.Equal(1, otp.FailedAttempts);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Null(user.LastSignInAt);
    }

    [Fact]
    public async Task Handle_Should_RejectReusedCodeAfterSuccessfulSignIn()
    {
        var (harness, _, otp, code) = await ArrangeActiveSignIn();
        var handler = harness.CreateVerifySignInHandler();
        var first = await handler.Handle(new VerifyEmailSignInTokenCommand("customer@example.com", code), CancellationToken.None);
        Assert.False(first.IsError);

        var reused = await handler.Handle(new VerifyEmailSignInTokenCommand("customer@example.com", code), CancellationToken.None);

        Assert.Equal("code_invalid", reused.FirstError.Code);
        Assert.Equal(OtpStatus.Used, otp.Status);
        Assert.Single(harness.Uow.SessionsList);
    }

    [Fact]
    public async Task Handle_Should_RejectSupersededCode()
    {
        var (harness, user, oldOtp, oldCode) = await ArrangeActiveSignIn();
        await harness.OtpService.IssueAsync(user, OtpType.EmailSignIn);
        var handler = harness.CreateVerifySignInHandler();

        var result = await handler.Handle(new VerifyEmailSignInTokenCommand("customer@example.com", oldCode), CancellationToken.None);

        Assert.Equal("code_invalid", result.FirstError.Code);
        Assert.Equal(OtpStatus.Superseded, oldOtp.Status);
        Assert.Empty(harness.Uow.SessionsList);
    }

    [Fact]
    public async Task Handle_Should_RejectCodeOfDifferentOtpType()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        var (verifyOtp, verifyCode) = await harness.OtpService.IssueAsync(user, OtpType.VerifyEmail);
        await harness.OtpService.CacheIssuedAsync(verifyOtp, user.Email);
        var handler = harness.CreateVerifySignInHandler();

        var result = await handler.Handle(new VerifyEmailSignInTokenCommand("customer@example.com", verifyCode), CancellationToken.None);

        Assert.Equal("code_invalid", result.FirstError.Code);
        Assert.Equal(OtpStatus.Pending, verifyOtp.Status);
        Assert.Empty(harness.Uow.SessionsList);
    }

    [Fact]
    public async Task Handle_Should_RejectCodeBelongingToAnotherAccount()
    {
        var (harness, _, _, code) = await ArrangeActiveSignIn("owner@example.com");
        var other = AuthenticationTestData.ActiveCustomer("other@example.com", "Other Customer", "Password1!");
        harness.Users.SeedUser(other, "Password1!");
        var handler = harness.CreateVerifySignInHandler();

        var result = await handler.Handle(new VerifyEmailSignInTokenCommand("other@example.com", code), CancellationToken.None);

        Assert.Equal("code_invalid", result.FirstError.Code);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Null(other.LastSignInAt);
    }

    [Theory]
    [InlineData("unknown@example.com")]
    [InlineData("pending@example.com")]
    public async Task Handle_Should_RejectIneligibleOrUnknownAccount_WithCodeInvalid(string email)
    {
        var harness = new AuthTestHarness();
        if (email.StartsWith("pending", StringComparison.Ordinal))
        {
            harness.Users.SeedUser(AuthenticationTestData.PendingCustomer(email));
        }
        var handler = harness.CreateVerifySignInHandler();

        var result = await handler.Handle(new VerifyEmailSignInTokenCommand(email, "123456"), CancellationToken.None);

        Assert.Equal("code_invalid", result.FirstError.Code);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignInStep2Failed &&
            r.ReasonCode == "code_invalid");
    }
}
