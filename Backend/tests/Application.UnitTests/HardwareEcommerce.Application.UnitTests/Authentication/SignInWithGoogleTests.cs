using HardwareEcommerce.Application.Features.Authentication.Commands.SignInWithGoogle;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class SignInWithGoogleTests
{
    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("   ", true)]
    [InlineData("not-an-email", true)]
    [InlineData("new@example.com", false)]
    public async Task Handle_Should_RefuseUnverifiedOrMissingEmail_When_GoogleDoesNotVouchForIt(
        string? email, bool verified)
    {
        var harness = new AuthTestHarness();
        var handler = harness.CreateGoogleHandler();

        var result = await handler.Handle(
            new SignInWithGoogleCommand("Google", "sub-1", email, verified, "Noura"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("google_unverified_email", result.FirstError.Code);
        Assert.Empty(harness.Users.Users);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Empty(harness.Uow.RefreshTokensList);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignInWithGoogleFailed &&
            r.ReasonCode == "google_unverified_email");
    }

    [Fact]
    public async Task Handle_Should_CreateActiveCustomerWithoutPasswordAndIssueSession_When_EmailIsNewAndVerified()
    {
        var harness = new AuthTestHarness();
        var handler = harness.CreateGoogleHandler();

        var result = await handler.Handle(
            new SignInWithGoogleCommand("Google", "google-sub-new", " New@Example.com ", true, "  Noura Adel  "),
            CancellationToken.None);

        Assert.False(result.IsError);
        var user = Assert.Single(harness.Users.Users);
        Assert.Equal("Noura Adel", user.FullName);
        Assert.Equal("new@example.com", user.Email);
        Assert.Equal(UserRole.Customer, user.Role);
        Assert.True(user.EmailConfirmed);
        Assert.Null(user.PasswordHash);
        Assert.NotNull(user.LastSignInAt);
        Assert.Single(harness.Users.Logins);
        Assert.Equal("Google", harness.Users.Logins[0].Login.LoginProvider);
        Assert.Equal("google-sub-new", harness.Users.Logins[0].Login.ProviderKey);

        Assert.Equal(user.Id, result.Value.User.Id);
        Assert.Equal("new@example.com", result.Value.User.Email);
        Assert.Equal("Customer", result.Value.User.Role);
        Assert.Equal(["google"], result.Value.User.AuthMethods);
        Assert.False(result.Value.User.HasPhoneNumber);
        Assert.Null(result.Value.User.PhoneNumber);

        var session = Assert.Single(harness.Uow.SessionsList);
        Assert.Equal(user.Id, session.UserId);
        Assert.Equal(AuthenticationMethod.Google, session.AuthenticationMethod);
        Assert.Equal(session.Id, result.Value.Session.SessionId);
        Assert.NotEmpty(result.Value.Session.AccessToken);
        Assert.NotEmpty(result.Value.Session.RefreshToken);
        Assert.Single(harness.Uow.RefreshTokensList);

        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.GoogleLoginLinked);
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.SignInWithGoogleSucceeded && r.Outcome == AuthenticationOutcome.Success);
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.SessionCreated);
        TestUtils.AssertContainsNoSecret(
            harness.Audit.Records.Select(r => $"{r.EventType}|{r.ReasonCode}|{r.Email}"),
            result.Value.Session.RefreshToken,
            result.Value.Session.AccessToken);
    }

    [Fact]
    public async Task Handle_Should_SignIntoExistingAccount_When_GoogleLoginIsAlreadyLinked()
    {
        var harness = new AuthTestHarness();
        var existing = AuthenticationTestData.ActiveCustomer("returning@example.com", "Returning Customer", "Password1!");
        harness.Users.SeedUser(existing, "Password1!");
        harness.Users.SeedLogin(existing.Id, "Google", "google-sub-returning");
        var handler = harness.CreateGoogleHandler();

        var result = await handler.Handle(
            new SignInWithGoogleCommand("Google", "google-sub-returning", "returning@example.com", true, "Ignored Name"),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Single(harness.Users.Users);
        Assert.Single(harness.Users.Logins);
        Assert.Equal(existing.Id, result.Value.User.Id);
        Assert.Equal("Returning Customer", existing.FullName);
        Assert.Equal(["email", "google"], result.Value.User.AuthMethods);
        Assert.Single(harness.Uow.SessionsList);
        Assert.Equal(AuthenticationMethod.Google, harness.Uow.SessionsList[0].AuthenticationMethod);
        Assert.Equal("Password1!", HarnessPassword(existing));
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.SignInWithGoogleSucceeded);
        Assert.DoesNotContain(harness.Audit.Records, r => r.EventType == AuthenticationEventType.GoogleLoginLinked);
    }

    [Fact]
    public async Task Handle_Should_LinkGoogleLoginWithoutDuplicate_When_ActiveCustomerEmailExists()
    {
        var harness = new AuthTestHarness();
        var existing = AuthenticationTestData.ActiveCustomer("existing@example.com", "Existing Customer", "Password1!");
        harness.Users.SeedUser(existing, "Password1!");
        var handler = harness.CreateGoogleHandler();

        var result = await handler.Handle(
            new SignInWithGoogleCommand("Google", "google-sub-existing", "existing@example.com", true, "New Name"),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Single(harness.Users.Users);
        var login = Assert.Single(harness.Users.Logins);
        Assert.Equal(existing.Id, login.UserId);
        Assert.Equal("Google", login.Login.LoginProvider);
        Assert.Equal("google-sub-existing", login.Login.ProviderKey);
        Assert.Equal("Existing Customer", existing.FullName);
        Assert.True(existing.EmailConfirmed);
        Assert.Equal(["email", "google"], result.Value.User.AuthMethods);
        Assert.Single(harness.Uow.SessionsList);
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.GoogleLoginLinked);
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.SignInWithGoogleSucceeded);
    }

    [Fact]
    public async Task Handle_Should_ActivatePendingCustomerAndLinkGoogle_When_PendingEmailExists()
    {
        var harness = new AuthTestHarness();
        var pending = AuthenticationTestData.PendingCustomer("pending@example.com", "Pending Customer");
        harness.Users.SeedUser(pending);
        var handler = harness.CreateGoogleHandler();

        var result = await handler.Handle(
            new SignInWithGoogleCommand("Google", "google-sub-pending", "pending@example.com", true, "Pending Customer"),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.True(pending.EmailConfirmed);
        Assert.Equal(UserRole.Customer, pending.Role);
        Assert.Null(pending.PasswordHash);
        Assert.Single(harness.Users.Users);
        var login = Assert.Single(harness.Users.Logins);
        Assert.Equal(pending.Id, login.UserId);
        Assert.Single(harness.Uow.SessionsList);
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.GoogleAccountActivated);
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.GoogleLoginLinked);
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.SignInWithGoogleSucceeded);
    }

    [Fact]
    public async Task Handle_Should_FailWithoutModifyingAccount_When_EmailIsLinkedToDifferentGoogleKey()
    {
        var harness = new AuthTestHarness();
        var existing = AuthenticationTestData.ActiveCustomer("linked@example.com", "Linked Customer", "Password1!");
        harness.Users.SeedUser(existing, "Password1!");
        harness.Users.SeedLogin(existing.Id, "Google", "google-sub-original");
        var handler = harness.CreateGoogleHandler();

        var result = await handler.Handle(
            new SignInWithGoogleCommand("Google", "google-sub-attacker", "linked@example.com", true, "Attacker"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("google_failed", result.FirstError.Code);
        Assert.Single(harness.Users.Users);
        var login = Assert.Single(harness.Users.Logins);
        Assert.Equal("google-sub-original", login.Login.ProviderKey);
        Assert.Equal("Linked Customer", existing.FullName);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignInWithGoogleFailed &&
            r.ReasonCode == "google_login_conflict");
        Assert.True(harness.Uow.RollbackCount >= 1);
    }

    [Theory]
    [InlineData(UserRole.Employee)]
    [InlineData(UserRole.Admin)]
    public async Task Handle_Should_FailWithoutLinkingOrSession_When_EmailBelongsToNonCustomerRole(UserRole role)
    {
        var harness = new AuthTestHarness();
        var staff = TestUtils.WithRole(
            AuthenticationTestData.ActiveCustomer("staff@example.com", "Staff Member", "Password1!"),
            role);
        harness.Users.SeedUser(staff, "Password1!");
        var handler = harness.CreateGoogleHandler();

        var result = await handler.Handle(
            new SignInWithGoogleCommand("Google", "google-sub-staff", "staff@example.com", true, "Staff Member"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("google_failed", result.FirstError.Code);
        Assert.Single(harness.Users.Users);
        Assert.Empty(harness.Users.Logins);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignInWithGoogleFailed &&
            r.ReasonCode == "google_account_ineligible");
        Assert.True(harness.Uow.RollbackCount >= 1);
    }

    [Theory]
    [InlineData(UserRole.Employee)]
    [InlineData(UserRole.Admin)]
    public async Task Handle_Should_FailWithoutSession_When_LinkedGoogleAccountBelongsToNonCustomerRole(UserRole role)
    {
        var harness = new AuthTestHarness();
        var staff = TestUtils.WithRole(
            AuthenticationTestData.ActiveCustomer("staff@example.com", "Staff Member", "Password1!"),
            role);
        harness.Users.SeedUser(staff, "Password1!");
        harness.Users.SeedLogin(staff.Id, "Google", "google-sub-staff");
        var handler = harness.CreateGoogleHandler();

        var result = await handler.Handle(
            new SignInWithGoogleCommand("Google", "google-sub-staff", "staff@example.com", true, "Staff Member"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("google_failed", result.FirstError.Code);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignInWithGoogleFailed &&
            r.ReasonCode == "google_account_ineligible");
    }

    [Fact]
    public async Task Handle_Should_UseEmailLocalPartAsFullName_When_GoogleNameMissing()
    {
        var harness = new AuthTestHarness();
        var handler = harness.CreateGoogleHandler();

        var result = await handler.Handle(
            new SignInWithGoogleCommand("Google", "google-sub-noname", "mona@example.com", true, null),
            CancellationToken.None);

        Assert.False(result.IsError);
        var user = Assert.Single(harness.Users.Users);
        Assert.Equal("mona", user.FullName);
        Assert.True(user.EmailConfirmed);
    }

    [Fact]
    public async Task Handle_Should_RollbackWithoutCreate_When_CreateAsyncFails()
    {
        var harness = new AuthTestHarness();
        harness.Users.FailNextCreate = true;
        var handler = harness.CreateGoogleHandler();

        var result = await handler.Handle(
            new SignInWithGoogleCommand("Google", "google-sub-fail", "fail@example.com", true, "Fail User"),
            CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("google_failed", result.FirstError.Code);
        Assert.Empty(harness.Users.Users);
        Assert.Empty(harness.Uow.SessionsList);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignInWithGoogleFailed &&
            r.ReasonCode == "google_account_create_failed");
        Assert.True(harness.Uow.RollbackCount >= 1);
    }

    private static string? HarnessPassword(User user) =>
        user.PasswordHash?.StartsWith("hashed:", StringComparison.Ordinal) == true
            ? user.PasswordHash["hashed:".Length..]
            : null;
}
