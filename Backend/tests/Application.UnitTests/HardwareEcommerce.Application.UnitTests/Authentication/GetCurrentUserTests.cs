using System.Text.Json;
using HardwareEcommerce.Application.Features.Authentication.Queries.GetCurrentUser;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class GetCurrentUserTests
{
    private static (AuthTestHarness Harness, User User, UserSession Session) ArrangeActiveSession()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer(
            "customer@example.com", "Mona Hassan", "Password1!", "01012345678");
        harness.Users.SeedUser(user, "Password1!");
        harness.Users.SeedLogin(user.Id, "Google", "google-sub-1");
        var session = UserSession.Create(user.Id, AuthenticationMethod.Email, harness.Clock.UtcNow, TimeSpan.FromDays(30));
        harness.Uow.SessionsList.Add(session);
        return (harness, user, session);
    }

    [Fact]
    public async Task Handle_Should_ReturnSharedUserDtoWithRolePhoneAndAuthMethods_When_SessionIsActive()
    {
        var (harness, user, session) = ArrangeActiveSession();
        var handler = harness.CreateGetCurrentUserHandler();

        var result = await handler.Handle(
            new GetCurrentUserQuery(user.Id, session.Id),
            CancellationToken.None);

        Assert.False(result.IsError);
        var dto = result.Value;
        Assert.Equal(user.Id, dto.Id);
        Assert.Equal("Mona Hassan", dto.FullName);
        Assert.Equal("customer@example.com", dto.Email);
        Assert.Equal("Customer", dto.Role);
        Assert.Equal("01012345678", dto.PhoneNumber);
        Assert.True(dto.HasPhoneNumber);
        Assert.Equal(["email", "google"], dto.AuthMethods);
        Assert.Equal(user.CreatedAt, dto.CreatedAt);

        var json = JsonSerializer.Serialize(dto);
        Assert.DoesNotContain("password", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("hashed:", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(session.Id.ToString(), json, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, harness.Uow.SaveCount);
        Assert.Equal(0, harness.Uow.BeginCount);
    }

    [Fact]
    public async Task Handle_Should_ReportHasPhoneNumberFalseForInvalidPhone_WhileReturningStoredValue()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!", "12345");
        harness.Users.SeedUser(user, "Password1!");
        var session = UserSession.Create(user.Id, AuthenticationMethod.Google, harness.Clock.UtcNow, TimeSpan.FromDays(30));
        harness.Uow.SessionsList.Add(session);
        var handler = harness.CreateGetCurrentUserHandler();

        var result = await handler.Handle(new GetCurrentUserQuery(user.Id, session.Id), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal("12345", result.Value.PhoneNumber);
        Assert.False(result.Value.HasPhoneNumber);
        Assert.Equal(["email"], result.Value.AuthMethods);
    }

    [Fact]
    public async Task Handle_Should_ReturnSessionInvalid_When_SessionMissing()
    {
        var (harness, user, _) = ArrangeActiveSession();
        var handler = harness.CreateGetCurrentUserHandler();

        var result = await handler.Handle(new GetCurrentUserQuery(user.Id, Guid.NewGuid()), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("session_invalid", result.FirstError.Code);
    }

    [Fact]
    public async Task Handle_Should_ReturnSessionInvalid_When_SessionBelongsToAnotherUser()
    {
        var (harness, user, session) = ArrangeActiveSession();
        var handler = harness.CreateGetCurrentUserHandler();

        var result = await handler.Handle(new GetCurrentUserQuery(Guid.NewGuid(), session.Id), CancellationToken.None);

        Assert.Equal("session_invalid", result.FirstError.Code);
    }

    [Fact]
    public async Task Handle_Should_ReturnSessionInvalid_When_SessionRevoked()
    {
        var (harness, user, session) = ArrangeActiveSession();
        session.Revoke(harness.Clock.UtcNow, "SignOut");
        var handler = harness.CreateGetCurrentUserHandler();

        var result = await handler.Handle(new GetCurrentUserQuery(user.Id, session.Id), CancellationToken.None);

        Assert.Equal("session_invalid", result.FirstError.Code);
    }

    [Fact]
    public async Task Handle_Should_ReturnSessionInvalid_When_SessionExpiredOrAtExactExpiry()
    {
        var (harness, user, session) = ArrangeActiveSession();
        harness.Clock.Advance(TimeSpan.FromDays(30));
        Assert.Equal(session.ExpiresAt, harness.Clock.UtcNow);
        var handler = harness.CreateGetCurrentUserHandler();

        var result = await handler.Handle(new GetCurrentUserQuery(user.Id, session.Id), CancellationToken.None);

        Assert.Equal("session_invalid", result.FirstError.Code);
    }

    [Theory]
    [InlineData("pending")]
    [InlineData("missing")]
    public async Task Handle_Should_ReturnSessionInvalid_When_UserUnconfirmedOrMissing(string userState)
    {
        var harness = new AuthTestHarness();
        User user;
        if (userState == "pending")
        {
            user = AuthenticationTestData.PendingCustomer("pending@example.com");
            harness.Users.SeedUser(user, "Password1!");
        }
        else
        {
            user = AuthenticationTestData.ActiveCustomer("missing@example.com");
        }

        var session = UserSession.Create(user.Id, AuthenticationMethod.Email, harness.Clock.UtcNow, TimeSpan.FromDays(30));
        harness.Uow.SessionsList.Add(session);
        var handler = harness.CreateGetCurrentUserHandler();

        var result = await handler.Handle(new GetCurrentUserQuery(user.Id, session.Id), CancellationToken.None);

        Assert.Equal("session_invalid", result.FirstError.Code);
    }
}
