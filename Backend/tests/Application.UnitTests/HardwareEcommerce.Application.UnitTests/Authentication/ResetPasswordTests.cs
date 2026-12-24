using HardwareEcommerce.Application.Features.Authentication.Commands.ResetPassword;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class ResetPasswordTests
{
    private static async Task<(AuthTestHarness Harness, User User, Otp Otp, string Code)> ArrangeReset(
        string email = "customer@example.com")
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer(email, "Mona Hassan", "OldPassword1!");
        harness.Users.SeedUser(user, "OldPassword1!");
        var (otp, code) = await harness.OtpService.IssueAsync(user, OtpType.ResetPassword);
        await harness.Uow.SaveChangesAsync();
        await harness.OtpService.CacheIssuedAsync(otp, user.Email);
        return (harness, user, otp, code);
    }

    [Fact]
    public async Task Handle_Should_ResetPasswordConsumeOtpInvalidateOthersAndRevokeAllSessions_When_CodeIsValid()
    {
        var (harness, user, resetOtp, code) = await ArrangeReset();
        var (pendingEmailOtp, _) = await harness.OtpService.IssueAsync(user, OtpType.EmailSignIn);
        await harness.OtpService.CacheIssuedAsync(pendingEmailOtp, user.Email);
        var firstSession = await harness.SessionIssuer.IssueAsync(user, AuthenticationMethod.Email);
        var secondSession = await harness.SessionIssuer.IssueAsync(user, AuthenticationMethod.Google);
        var now = harness.Clock.UtcNow;
        var handler = harness.CreateResetPasswordHandler();

        var result = await handler.Handle(
            new ResetPasswordCommand(" Customer@Example.com ", code, "NewPassword2!"),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("password_reset", result.Value.Status);
        Assert.Equal(OtpStatus.Used, resetOtp.Status);
        Assert.NotNull(resetOtp.UsedAt);
        Assert.False(harness.Cache.ContainsKey(OtpService.CacheKey(OtpType.ResetPassword, "customer@example.com")));
        Assert.False(await harness.Users.Manager.Object.CheckPasswordAsync(user, "OldPassword1!"));
        Assert.True(await harness.Users.Manager.Object.CheckPasswordAsync(user, "NewPassword2!"));

        Assert.Equal(OtpStatus.Superseded, pendingEmailOtp.Status);
        Assert.False(harness.Cache.ContainsKey(OtpService.CacheKey(OtpType.EmailSignIn, "customer@example.com")));
        Assert.Equal(2, harness.Uow.SessionsList.Count);
        Assert.All(harness.Uow.SessionsList, session =>
        {
            Assert.Equal(now, session.RevokedAt);
            Assert.Equal("PasswordReset", session.RevocationReason);
        });
        Assert.Equal(2, harness.Uow.RefreshTokensList.Count);
        Assert.All(harness.Uow.RefreshTokensList, token => Assert.Equal(now, token.RevokedAt));
        Assert.Contains(harness.Uow.SessionsList, s => s.Id == firstSession.SessionId);
        Assert.Contains(harness.Uow.SessionsList, s => s.Id == secondSession.SessionId);

        Assert.Equal(2, harness.Audit.Records.Count(r =>
            r.EventType == AuthenticationEventType.SessionRevoked &&
            r.ReasonCode == "password_reset"));
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.PasswordResetCompleted &&
            r.Outcome == AuthenticationOutcome.Success);
        TestUtils.AssertContainsNoSecret(
            harness.Audit.Records.Select(r => $"{r.EventType}|{r.ReasonCode}|{r.Email}"),
            code,
            "OldPassword1!",
            "NewPassword2!",
            firstSession.RefreshToken,
            secondSession.RefreshToken);
        Assert.Empty(harness.EmailSender.Messages);
    }

    [Fact]
    public async Task Handle_Should_RejectWrongCodeAndPersistFailedAttempt_WithoutChangingPasswordOrSessions()
    {
        var (harness, user, otp, code) = await ArrangeReset();
        await harness.SessionIssuer.IssueAsync(user, AuthenticationMethod.Email);
        var session = harness.Uow.SessionsList.Single();
        var wrong = code == "000000" ? "111111" : "000000";
        var handler = harness.CreateResetPasswordHandler();

        var result = await handler.Handle(
            new ResetPasswordCommand("customer@example.com", wrong, "NewPassword2!"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("code_invalid", result.FirstError.Code);
        Assert.Equal(1, otp.FailedAttempts);
        Assert.Equal(OtpStatus.Pending, otp.Status);
        Assert.True(await harness.Users.Manager.Object.CheckPasswordAsync(user, "OldPassword1!"));
        Assert.Null(session.RevokedAt);
        var cached = Assert.IsType<OtpCacheEntry>(harness.Cache.Peek(OtpService.CacheKey(OtpType.ResetPassword, "customer@example.com")));
        Assert.Equal(1, cached.FailedAttempts);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.PasswordResetFailed &&
            r.Outcome == AuthenticationOutcome.Failure &&
            r.ReasonCode == "code_invalid");
    }

    [Fact]
    public async Task Handle_Should_ReturnCodeExpired_When_ResetOtpExpired()
    {
        var (harness, user, otp, code) = await ArrangeReset();
        harness.Clock.Advance(TimeSpan.FromMinutes(10));
        var handler = harness.CreateResetPasswordHandler();

        var result = await handler.Handle(
            new ResetPasswordCommand("customer@example.com", code, "NewPassword2!"),
            CancellationToken.None);

        Assert.Equal("code_expired", result.FirstError.Code);
        Assert.Equal(OtpStatus.Expired, otp.Status);
        Assert.True(await harness.Users.Manager.Object.CheckPasswordAsync(user, "OldPassword1!"));
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.PasswordResetFailed &&
            r.ReasonCode == "code_expired");
    }

    [Fact]
    public async Task Handle_Should_ReturnCodeLockedAfterFiveWrongAttempts_AndRejectCorrectCode()
    {
        var (harness, user, otp, code) = await ArrangeReset();
        var wrong = code == "000000" ? "111111" : "000000";
        var handler = harness.CreateResetPasswordHandler();

        for (var i = 0; i < 4; i++)
        {
            var failed = await handler.Handle(new ResetPasswordCommand("customer@example.com", wrong, "NewPassword2!"), CancellationToken.None);
            Assert.Equal("code_invalid", failed.FirstError.Code);
        }

        var locked = await handler.Handle(new ResetPasswordCommand("customer@example.com", wrong, "NewPassword2!"), CancellationToken.None);
        Assert.Equal("code_locked", locked.FirstError.Code);
        Assert.Equal(OtpStatus.Locked, otp.Status);
        Assert.Equal(5, otp.FailedAttempts);

        var afterLock = await handler.Handle(new ResetPasswordCommand("customer@example.com", code, "NewPassword2!"), CancellationToken.None);
        Assert.Equal("code_locked", afterLock.FirstError.Code);
        Assert.True(await harness.Users.Manager.Object.CheckPasswordAsync(user, "OldPassword1!"));
    }

    [Fact]
    public async Task Handle_Should_RejectReusedResetCode()
    {
        var (harness, user, otp, code) = await ArrangeReset();
        var handler = harness.CreateResetPasswordHandler();
        var first = await handler.Handle(new ResetPasswordCommand("customer@example.com", code, "NewPassword2!"), CancellationToken.None);
        Assert.False(first.IsError);

        var second = await handler.Handle(new ResetPasswordCommand("customer@example.com", code, "AnotherPassword3!"), CancellationToken.None);

        Assert.Equal("code_invalid", second.FirstError.Code);
        Assert.Equal(OtpStatus.Used, otp.Status);
        Assert.True(await harness.Users.Manager.Object.CheckPasswordAsync(user, "NewPassword2!"));
        Assert.False(await harness.Users.Manager.Object.CheckPasswordAsync(user, "AnotherPassword3!"));
    }

    [Theory]
    [InlineData("unknown@example.com")]
    [InlineData("pending@example.com")]
    [InlineData("googleonly@example.com")]
    public async Task Handle_Should_RejectIneligibleOrUnknownAccount_WithCodeInvalid(string email)
    {
        var harness = new AuthTestHarness();
        if (email.StartsWith("pending", StringComparison.Ordinal))
        {
            harness.Users.SeedUser(AuthenticationTestData.PendingCustomer(email), "Password1!");
        }
        else if (email.StartsWith("googleonly", StringComparison.Ordinal))
        {
            var googleOnly = AuthenticationTestData.ActiveCustomer(email, "Google Only", password: null);
            harness.Users.SeedUser(googleOnly);
            harness.Users.SeedLogin(googleOnly.Id, "Google", "google-sub-1");
        }

        var result = await harness.CreateResetPasswordHandler()
            .Handle(new ResetPasswordCommand(email, "123456", "NewPassword2!"), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("code_invalid", result.FirstError.Code);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.PasswordResetFailed &&
            r.ReasonCode == "code_invalid");
        Assert.Empty(harness.Uow.SessionsList);
    }

    [Fact]
    public async Task Handle_Should_ReturnPasswordValidationErrorAndAudit_When_NewPasswordFailsIdentityPolicy()
    {
        var (harness, _, _, code) = await ArrangeReset();
        var handler = harness.CreateResetPasswordHandler();

        var result = await handler.Handle(
            new ResetPasswordCommand("customer@example.com", code, "short"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("validation_failed", result.FirstError.Code);
        Assert.Equal("newPassword", result.FirstError.Metadata!["field"]);
        Assert.True(harness.Uow.RollbackCount >= 1);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.PasswordResetFailed &&
            r.ReasonCode == "password_policy_failed");
        Assert.DoesNotContain(harness.Audit.Records, r => r.EventType == AuthenticationEventType.PasswordResetCompleted);
    }

    [Fact]
    public async Task Handle_Should_NotCreateNewSessionOrSendEmail_When_ResetSucceeds()
    {
        var (harness, _, _, code) = await ArrangeReset();
        var handler = harness.CreateResetPasswordHandler();

        var result = await handler.Handle(
            new ResetPasswordCommand("customer@example.com", code, "NewPassword2!"),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Empty(harness.Uow.RefreshTokensList);
        Assert.Empty(harness.EmailSender.Messages);
        Assert.DoesNotContain(harness.Audit.Records, r => r.EventType is AuthenticationEventType.SessionCreated or AuthenticationEventType.SignedOut);
    }
}
