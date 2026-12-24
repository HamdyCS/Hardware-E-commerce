using HardwareEcommerce.Application.Common.Security;
using HardwareEcommerce.Application.Features.Authentication.Commands.RegisterCustomer;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class RegisterCustomerTests
{
    [Fact]
    public async Task Handle_Should_CreatePendingCustomerAndSendVerificationCode_When_EmailIsNew()
    {
        var harness = new AuthTestHarness();
        var handler = harness.CreateRegisterHandler();

        var result = await handler.Handle(
            new RegisterCustomerCommand("  Mona Hassan  ", "  Mona@Example.COM ", "Password1!"),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("verification_sent", result.Value.Status);
        Assert.Equal("mona@example.com", result.Value.Email);
        Assert.Equal(600, result.Value.ExpiresInSeconds);

        var user = Assert.Single(harness.Users.Users);
        Assert.Equal("Mona Hassan", user.FullName);
        Assert.Equal("mona@example.com", user.Email);
        Assert.Equal(UserRole.Customer, user.Role);
        Assert.False(user.EmailConfirmed);
        Assert.Null(user.PhoneNumber);

        var otp = Assert.Single(harness.Uow.OtpsList);
        Assert.Equal(OtpType.VerifyEmail, otp.Type);
        Assert.Equal(OtpStatus.Pending, otp.Status);
        Assert.Equal(user.Id, otp.UserId);

        var message = Assert.Single(harness.EmailSender.Messages);
        Assert.Equal("mona@example.com", message.To);
        var code = TestUtils.ExtractCode(message.TextBody);
        Assert.Contains(code, message.HtmlBody);
        Assert.True(harness.CodeHasher.Verify(OtpType.VerifyEmail, user.Id, code, otp.CodeHash));

        var cacheKey = OtpService.CacheKey(OtpType.VerifyEmail, "mona@example.com");
        Assert.True(harness.Cache.ContainsKey(cacheKey));
        var cached = Assert.IsType<OtpCacheEntry>(harness.Cache.Peek(cacheKey));
        Assert.Equal(otp.Id, cached.OtpId);
        Assert.Equal(user.Id, cached.UserId);
        Assert.Equal(OtpType.VerifyEmail, cached.Type);

        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.RegistrationSubmitted && r.Outcome == AuthenticationOutcome.Success);
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.VerificationCodeIssued);
        TestUtils.AssertContainsNoSecret(
            harness.Audit.Records.Select(r => $"{r.UserId}|{r.Email}|{r.ReasonCode}"),
            code,
            "Password1!");
    }

    [Fact]
    public async Task Handle_Should_UpdatePendingRegistrationAndSupersedeOldCode_When_PendingEmailExists()
    {
        var harness = new AuthTestHarness();
        var existing = AuthenticationTestData.PendingCustomer("customer@example.com", "Old Name");
        harness.Users.SeedUser(existing);
        var now = harness.Clock.UtcNow;
        var oldOtp = Domain.Entities.Otp.Issue(
            existing.Id,
            OtpType.VerifyEmail,
            harness.CodeHasher.Hash(OtpType.VerifyEmail, existing.Id, "111111"),
            now.AddMinutes(-2),
            now.AddMinutes(8));
        harness.Uow.OtpsList.Add(oldOtp);
        harness.Cache.RemovedKeys.Clear();

        var handler = harness.CreateRegisterHandler();
        var result = await handler.Handle(
            new RegisterCustomerCommand("New Name", "CUSTOMER@example.com", "NewPassword2!"),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(OtpStatus.Superseded, oldOtp.Status);
        Assert.Equal("New Name", existing.FullName);
        Assert.True(await harness.Users.Manager.Object.CheckPasswordAsync(existing, "NewPassword2!"));

        Assert.Equal(2, harness.Uow.OtpsList.Count);
        var newOtp = harness.Uow.OtpsList.Single(o => o.Id != oldOtp.Id);
        Assert.Equal(OtpStatus.Pending, newOtp.Status);
        Assert.Single(harness.Users.Users);

        var message = Assert.Single(harness.EmailSender.Messages);
        var code = TestUtils.ExtractCode(message.TextBody);
        Assert.NotEqual("111111", code);
        Assert.True(harness.CodeHasher.Verify(OtpType.VerifyEmail, existing.Id, code, newOtp.CodeHash));

        Assert.Contains(harness.Cache.RemovedKeys, k => k == OtpService.CacheKey(OtpType.VerifyEmail, "customer@example.com"));
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.RegistrationUpdated);
    }

    [Fact]
    public async Task Handle_Should_ReturnEmailInUseWithoutModification_When_ActiveCustomerEmailExists()
    {
        var harness = new AuthTestHarness();
        var active = AuthenticationTestData.ActiveCustomer("customer@example.com", "Original Name", "OriginalPass1!");
        harness.Users.SeedUser(active, "OriginalPass1!");
        var handler = harness.CreateRegisterHandler();

        var result = await handler.Handle(
            new RegisterCustomerCommand("Attacker", "customer@example.com", "OtherPass1!"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("email_in_use", result.FirstError.Code);
        Assert.Equal("Original Name", active.FullName);
        Assert.Empty(harness.Uow.OtpsList);
        Assert.Empty(harness.EmailSender.Messages);
        Assert.True(await harness.Users.Manager.Object.CheckPasswordAsync(active, "OriginalPass1!"));
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.RegistrationSubmitted &&
            r.Outcome == AuthenticationOutcome.Failure &&
            r.ReasonCode == "email_in_use");
    }

    [Fact]
    public async Task Handle_Should_MapConcurrentUniqueConflictToEmailInUse_When_CreateFailsWithDuplicate()
    {
        var harness = new AuthTestHarness();
        harness.Users.ThrowDuplicateEmailOnCreate = true;
        var handler = harness.CreateRegisterHandler();

        var result = await handler.Handle(
            new RegisterCustomerCommand("Mona Hassan", "race@example.com", "Password1!"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("email_in_use", result.FirstError.Code);
        Assert.Empty(harness.Uow.OtpsList);
        Assert.Empty(harness.EmailSender.Messages);
        Assert.True(harness.Uow.RollbackCount >= 1);
    }

    [Fact]
    public async Task Handle_Should_VoidTokenAndLeavePending_When_EmailDeliveryFails()
    {
        var harness = new AuthTestHarness();
        harness.EmailSender.ShouldFail = true;
        var handler = harness.CreateRegisterHandler();

        var result = await handler.Handle(
            new RegisterCustomerCommand("Mona Hassan", "customer@example.com", "Password1!"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("email_delivery_failed", result.FirstError.Code);
        var user = Assert.Single(harness.Users.Users);
        Assert.False(user.EmailConfirmed);
        var otp = Assert.Single(harness.Uow.OtpsList);
        Assert.Equal(OtpStatus.Superseded, otp.Status);
        Assert.False(harness.Cache.ContainsKey(OtpService.CacheKey(OtpType.VerifyEmail, "customer@example.com")));
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.EmailDeliveryFailed);
    }

    [Fact]
    public async Task Handle_Should_ReturnRateLimited_When_IssuanceLimitExceeded()
    {
        var harness = new AuthTestHarness();
        var key = RateLimitKeys.Token(OtpType.VerifyEmail, "customer@example.com");
        harness.RateLimiter.Seed(key, 3);
        var handler = harness.CreateRegisterHandler();

        var result = await handler.Handle(
            new RegisterCustomerCommand("Mona Hassan", "Customer@Example.com", "Password1!"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("rate_limited", result.FirstError.Code);
        Assert.True(result.FirstError.Metadata!.ContainsKey("retryAfterSeconds"));
        Assert.Empty(harness.Users.Users);
        Assert.Empty(harness.Uow.OtpsList);
        Assert.Empty(harness.EmailSender.Messages);
        Assert.Contains(harness.Audit.Records, r => r.Outcome == AuthenticationOutcome.Blocked && r.ReasonCode == "rate_limited");
    }

    [Fact]
    public async Task Handle_Should_UseNormalizedEmailForRateLimitKey()
    {
        var harness = new AuthTestHarness();
        var handler = harness.CreateRegisterHandler();

        await handler.Handle(
            new RegisterCustomerCommand("Mona Hassan", "  Mixed.Case@Example.COM ", "Password1!"),
            CancellationToken.None);

        var expectedKey = RateLimitKeys.Token(OtpType.VerifyEmail, "mixed.case@example.com");
        Assert.Contains(expectedKey, harness.RateLimiter.IncrementedKeys);
        Assert.DoesNotContain(harness.RateLimiter.IncrementedKeys, k => k.Contains("Mixed", StringComparison.Ordinal));
    }

    [Fact]
    public void RegisterCustomerCommand_Should_Not_AcceptRoleOrPhone()
    {
        var propertyNames = typeof(RegisterCustomerCommand).GetProperties().Select(p => p.Name).ToList();
        Assert.Equal(3, propertyNames.Count);
        Assert.DoesNotContain(propertyNames, n => n.Contains("Role", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(propertyNames, n => n.Contains("Phone", StringComparison.OrdinalIgnoreCase));
    }
}
