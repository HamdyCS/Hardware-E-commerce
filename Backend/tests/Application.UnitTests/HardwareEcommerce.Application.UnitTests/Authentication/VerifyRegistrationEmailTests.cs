using HardwareEcommerce.Application.Features.Authentication.Commands.VerifyRegistrationEmail;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class VerifyRegistrationEmailTests
{
    private static async Task<(AuthTestHarness Harness, User User, Otp Otp, string Code)> ArrangePendingAccount(
        string email = "customer@example.com")
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer(email);
        harness.Users.SeedUser(user, "Password1!");
        var (otp, code) = await harness.OtpService.IssueAsync(user, OtpType.VerifyEmail);
        await harness.Uow.SaveChangesAsync();
        await harness.OtpService.CacheIssuedAsync(otp, user.Email);
        return (harness, user, otp, code);
    }

    [Fact]
    public async Task Handle_Should_ActivateAccountAndIssueSession_When_CodeIsValid()
    {
        var (harness, user, otp, code) = await ArrangePendingAccount();
        var handler = harness.CreateVerifyRegistrationHandler();

        var result = await handler.Handle(new VerifyRegistrationEmailCommand(" Customer@Example.com ", code), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.True(user.EmailConfirmed);
        Assert.Equal(OtpStatus.Used, otp.Status);
        Assert.NotNull(user.LastSignInAt);
        Assert.Equal(user.Id, result.Value.User.Id);
        Assert.Equal("Customer", result.Value.User.Role);
        Assert.Equal("customer@example.com", result.Value.User.Email);
        Assert.Contains("email", result.Value.User.AuthMethods);
        Assert.False(result.Value.User.HasPhoneNumber);
        Assert.Null(result.Value.User.PhoneNumber);

        Assert.NotNull(result.Value.Session.AccessToken);
        Assert.NotEmpty(result.Value.Session.RefreshToken);
        Assert.Single(harness.Uow.SessionsList);
        Assert.Single(harness.Uow.RefreshTokensList);
        var session = harness.Uow.SessionsList.Single();
        Assert.Equal(user.Id, session.UserId);
        Assert.Equal(AuthenticationMethod.Email, session.AuthenticationMethod);

        var cacheKey = OtpService.CacheKey(OtpType.VerifyEmail, "customer@example.com");
        Assert.False(harness.Cache.ContainsKey(cacheKey));
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.RegistrationVerified);
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.SessionCreated);
        TestUtils.AssertContainsNoSecret(
            harness.Audit.Records.Select(r => $"{r.EventType}|{r.ReasonCode}|{r.Email}"),
            code);
    }

    [Fact]
    public async Task Handle_Should_RejectWrongCodeAndIncrementAttempts_When_CodeDoesNotMatch()
    {
        var (harness, user, otp, code) = await ArrangePendingAccount();
        var wrong = code == "000000" ? "111111" : "000000";
        var handler = harness.CreateVerifyRegistrationHandler();

        var result = await handler.Handle(new VerifyRegistrationEmailCommand("customer@example.com", wrong), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("code_invalid", result.FirstError.Code);
        Assert.False(user.EmailConfirmed);
        Assert.Equal(1, otp.FailedAttempts);
        Assert.Equal(OtpStatus.Pending, otp.Status);
        Assert.Empty(harness.Uow.SessionsList);
        var cached = Assert.IsType<OtpCacheEntry>(harness.Cache.Peek(OtpService.CacheKey(OtpType.VerifyEmail, "customer@example.com")));
        Assert.Equal(1, cached.FailedAttempts);
        Assert.Equal(OtpStatus.Pending, cached.Status);
    }

    [Fact]
    public async Task Handle_Should_LockCodeAfterFiveWrongAttempts_AndRejectCorrectCode()
    {
        var (harness, user, otp, code) = await ArrangePendingAccount();
        var wrong = code == "000000" ? "111111" : "000000";
        var handler = harness.CreateVerifyRegistrationHandler();

        for (var i = 0; i < 4; i++)
        {
            var failed = await handler.Handle(new VerifyRegistrationEmailCommand("customer@example.com", wrong), CancellationToken.None);
            Assert.Equal("code_invalid", failed.FirstError.Code);
        }

        var locked = await handler.Handle(new VerifyRegistrationEmailCommand("customer@example.com", wrong), CancellationToken.None);
        Assert.Equal("code_locked", locked.FirstError.Code);
        Assert.Equal(OtpStatus.Locked, otp.Status);
        Assert.Equal(5, otp.FailedAttempts);

        var afterLock = await handler.Handle(new VerifyRegistrationEmailCommand("customer@example.com", code), CancellationToken.None);
        Assert.Equal("code_locked", afterLock.FirstError.Code);
        Assert.False(user.EmailConfirmed);
        Assert.Empty(harness.Uow.SessionsList);
    }

    [Fact]
    public async Task Handle_Should_ReturnCodeExpired_When_OtpPastTenMinutes()
    {
        var (harness, user, otp, code) = await ArrangePendingAccount();
        harness.Clock.Advance(TimeSpan.FromMinutes(10));
        var handler = harness.CreateVerifyRegistrationHandler();

        var result = await handler.Handle(new VerifyRegistrationEmailCommand("customer@example.com", code), CancellationToken.None);

        Assert.Equal("code_expired", result.FirstError.Code);
        Assert.Equal(OtpStatus.Expired, otp.Status);
        Assert.False(user.EmailConfirmed);
        Assert.Empty(harness.Uow.SessionsList);
    }

    [Fact]
    public async Task Handle_Should_RejectCode_When_EmailUnknown()
    {
        var harness = new AuthTestHarness();
        var handler = harness.CreateVerifyRegistrationHandler();

        var result = await handler.Handle(new VerifyRegistrationEmailCommand("nobody@example.com", "123456"), CancellationToken.None);

        Assert.Equal("code_invalid", result.FirstError.Code);
        Assert.Empty(harness.Uow.SessionsList);
    }

    [Fact]
    public async Task Handle_Should_RejectCode_When_EmailDoesNotOwnTheOtp()
    {
        var (harness, _, _, code) = await ArrangePendingAccount("owner@example.com");
        var other = AuthenticationTestData.PendingCustomer("other@example.com");
        harness.Users.SeedUser(other);
        var handler = harness.CreateVerifyRegistrationHandler();

        var result = await handler.Handle(new VerifyRegistrationEmailCommand("other@example.com", code), CancellationToken.None);

        Assert.Equal("code_invalid", result.FirstError.Code);
        Assert.False(other.EmailConfirmed);
        Assert.Empty(harness.Uow.SessionsList);
    }

    [Fact]
    public async Task Handle_Should_RejectCode_When_OtpIsDifferentType()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.PendingCustomer("customer@example.com");
        user.Activate(harness.Clock.UtcNow);
        user.PasswordHash = "hashed:Password1!";
        harness.Users.SeedUser(user, "Password1!");
        var (signInOtp, code) = await harness.OtpService.IssueAsync(user, OtpType.EmailSignIn);
        await harness.OtpService.CacheIssuedAsync(signInOtp, user.Email);
        var registrationOnly = AuthenticationTestData.PendingCustomer("pending@example.com");
        harness.Users.SeedUser(registrationOnly);
        var handler = harness.CreateVerifyRegistrationHandler();

        // The pending account has no VerifyEmail token; the code only exists as an EmailSignIn OTP.
        var result = await handler.Handle(new VerifyRegistrationEmailCommand("pending@example.com", code), CancellationToken.None);

        Assert.Equal("code_invalid", result.FirstError.Code);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Equal(OtpStatus.Pending, signInOtp.Status);
    }

    [Fact]
    public async Task Handle_Should_RejectReusedAndSupersededCodes()
    {
        var (harness, user, firstOtp, firstCode) = await ArrangePendingAccount();
        var handler = harness.CreateVerifyRegistrationHandler();
        var verified = await handler.Handle(new VerifyRegistrationEmailCommand("customer@example.com", firstCode), CancellationToken.None);
        Assert.False(verified.IsError);

        var reused = await handler.Handle(new VerifyRegistrationEmailCommand("customer@example.com", firstCode), CancellationToken.None);
        Assert.Equal("code_invalid", reused.FirstError.Code);
        Assert.Equal(OtpStatus.Used, firstOtp.Status);

        // Superseded path verified directly on OtpService for a fresh pending account.
        var (harness2, user2, oldOtp, oldCode) = await ArrangePendingAccount("second@example.com");
        await harness2.OtpService.IssueAsync(user2, OtpType.VerifyEmail);
        var superseded = await harness2.CreateVerifyRegistrationHandler()
            .Handle(new VerifyRegistrationEmailCommand("second@example.com", oldCode), CancellationToken.None);
        Assert.Equal("code_invalid", superseded.FirstError.Code);
        Assert.Equal(OtpStatus.Superseded, oldOtp.Status);
    }

    [Fact]
    public async Task Handle_Should_RejectTamperedCode()
    {
        var (harness, user, _, code) = await ArrangePendingAccount();
        var tampered = code == "999999" ? "999998" : "999999";
        var handler = harness.CreateVerifyRegistrationHandler();

        var result = await handler.Handle(new VerifyRegistrationEmailCommand("customer@example.com", tampered), CancellationToken.None);

        Assert.Equal("code_invalid", result.FirstError.Code);
        Assert.False(user.EmailConfirmed);
        Assert.Empty(harness.Uow.SessionsList);
    }
}
