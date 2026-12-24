using System.Security.Claims;
using HardwareEcommerce.Api.Polices;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class CustomerOnlyHandlerTests
{
    private static (AuthTestHarness Harness, User User, UserSession Session, CustomerOnlyHandler Handler) Arrange(
        UserRole role = UserRole.Customer,
        bool confirmed = true,
        bool sessionRevoked = false,
        TimeSpan? advance = null)
    {
        var harness = new AuthTestHarness();
        var user = confirmed
            ? AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!", "01012345678")
            : AuthenticationTestData.PendingCustomer("customer@example.com", "Mona Hassan");
        TestUtils.WithRole(user, role);
        harness.Uow.UsersList.Add(user);
        var session = UserSession.Create(user.Id, AuthenticationMethod.Email, harness.Clock.UtcNow, TimeSpan.FromDays(30));
        if (sessionRevoked)
        {
            session.Revoke(harness.Clock.UtcNow, "SignOut");
        }

        harness.Uow.SessionsList.Add(session);
        if (advance.HasValue)
        {
            harness.Clock.Advance(advance.Value);
        }

        var handler = new CustomerOnlyHandler(new SessionStatusValidator(harness.Uow, harness.Clock));
        return (harness, user, session, handler);
    }

    private static ClaimsPrincipal CreatePrincipal(
        Guid? userId,
        Guid? sessionId,
        string? typ = "access",
        bool authenticated = true,
        bool useNameIdentifier = false)
    {
        var claims = new List<Claim>();
        if (userId.HasValue)
        {
            claims.Add(new Claim(useNameIdentifier ? ClaimTypes.NameIdentifier : "sub", userId.Value.ToString()));
        }

        if (sessionId.HasValue)
        {
            claims.Add(new Claim("sid", sessionId.Value.ToString()));
        }

        if (typ is not null)
        {
            claims.Add(new Claim("typ", typ));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, authenticated ? "TestAuth" : null));
    }

    private static async Task<AuthorizationHandlerContext> AuthorizeAsync(
        CustomerOnlyHandler handler,
        ClaimsPrincipal principal)
    {
        var requirements = new IAuthorizationRequirement[] { new CustomerOnlyRequirement() };
        var context = new AuthorizationHandlerContext(requirements, principal, resource: null);
        await handler.HandleAsync(context);
        return context;
    }

    [Fact]
    public async Task HandleAsync_Should_Succeed_When_ActiveConfirmedCustomerHasActiveSession()
    {
        var (_, user, session, handler) = Arrange();

        var context = await AuthorizeAsync(handler, CreatePrincipal(user.Id, session.Id));

        Assert.True(context.HasSucceeded);
        Assert.Empty(context.PendingRequirements);
    }

    [Fact]
    public async Task HandleAsync_Should_Fail_When_SubClaimUsesDifferentClaimType()
    {
        var (_, user, session, handler) = Arrange();

        var context = await AuthorizeAsync(
            handler,
            CreatePrincipal(user.Id, session.Id, useNameIdentifier: true));

        Assert.False(context.HasSucceeded);
    }

    [Fact]
    public async Task HandleAsync_Should_Fail_When_Unauthenticated()
    {
        var (_, user, session, handler) = Arrange();

        var context = await AuthorizeAsync(handler, CreatePrincipal(user.Id, session.Id, authenticated: false));

        Assert.False(context.HasSucceeded);
    }

    [Fact]
    public async Task HandleAsync_Should_Fail_When_UserIsPendingOrUnverified()
    {
        var (_, user, session, handler) = Arrange(confirmed: false);

        var context = await AuthorizeAsync(handler, CreatePrincipal(user.Id, session.Id));

        Assert.False(context.HasSucceeded);
    }

    [Theory]
    [InlineData(UserRole.Employee)]
    [InlineData(UserRole.Admin)]
    public async Task HandleAsync_Should_Fail_When_UserRoleIsNotCustomer(UserRole role)
    {
        var (_, user, session, handler) = Arrange(role: role);

        var context = await AuthorizeAsync(handler, CreatePrincipal(user.Id, session.Id));

        Assert.False(context.HasSucceeded);
    }

    [Fact]
    public async Task HandleAsync_Should_Fail_When_SessionRevoked()
    {
        var (_, user, session, handler) = Arrange(sessionRevoked: true);

        var context = await AuthorizeAsync(handler, CreatePrincipal(user.Id, session.Id));

        Assert.False(context.HasSucceeded);
    }

    [Fact]
    public async Task HandleAsync_Should_Fail_When_SessionExpired()
    {
        var (_, user, session, handler) = Arrange(advance: TimeSpan.FromDays(30));

        var context = await AuthorizeAsync(handler, CreatePrincipal(user.Id, session.Id));

        Assert.False(context.HasSucceeded);
    }

    [Fact]
    public async Task HandleAsync_Should_Fail_When_SessionMissing()
    {
        var (_, user, _, handler) = Arrange();

        var context = await AuthorizeAsync(handler, CreatePrincipal(user.Id, Guid.NewGuid()));

        Assert.False(context.HasSucceeded);
    }

    [Fact]
    public async Task HandleAsync_Should_Fail_When_SessionBelongsToAnotherUser()
    {
        var (harness, first, firstSession, handler) = Arrange();
        var second = AuthenticationTestData.ActiveCustomer("second@example.com", "Second Customer", "Password1!");
        harness.Users.SeedUser(second, "Password1!");
        var secondSession = UserSession.Create(second.Id, AuthenticationMethod.Email, harness.Clock.UtcNow, TimeSpan.FromDays(30));
        harness.Uow.SessionsList.Add(secondSession);

        var context = await AuthorizeAsync(handler, CreatePrincipal(first.Id, secondSession.Id));

        Assert.False(context.HasSucceeded);
        Assert.NotNull(firstSession);
    }

    [Fact]
    public async Task HandleAsync_Should_Fail_When_UserMissingFromStore()
    {
        var (harness, _, session, handler) = Arrange();
        harness.Uow.UsersList.Remove(harness.Uow.UsersList.Single());

        var context = await AuthorizeAsync(handler, CreatePrincipal(Guid.NewGuid(), session.Id));

        Assert.False(context.HasSucceeded);
    }

    [Theory]
    [InlineData("sub")]
    [InlineData("sid")]
    [InlineData("typ")]
    public async Task HandleAsync_Should_Fail_When_RequiredClaimMissing(string missingClaim)
    {
        var (_, user, session, handler) = Arrange();
        var userId = missingClaim == "sub" ? (Guid?)null : user.Id;
        var sessionId = missingClaim == "sid" ? (Guid?)null : session.Id;
        var typ = missingClaim == "typ" ? null : "access";

        var context = await AuthorizeAsync(handler, CreatePrincipal(userId, sessionId, typ));

        Assert.False(context.HasSucceeded);
    }

    [Fact]
    public async Task HandleAsync_Should_Fail_When_TypClaimIsNotAccess()
    {
        var (_, user, session, handler) = Arrange();

        var context = await AuthorizeAsync(handler, CreatePrincipal(user.Id, session.Id, typ: "refresh"));

        Assert.False(context.HasSucceeded);
    }

    [Theory]
    [InlineData("not-a-guid", "not-a-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000", null)]
    public async Task HandleAsync_Should_Fail_When_SubOrSidIsMalformed(string sub, string? sid)
    {
        var (_, _, _, handler) = Arrange();
        var claims = new List<Claim> { new("sub", sub), new("typ", "access") };
        if (sid is not null)
        {
            claims.Add(new Claim("sid", sid));
        }
        else
        {
            claims.Add(new Claim("sid", "not-a-guid"));
        }

        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));
        var context = await AuthorizeAsync(handler, principal);

        Assert.False(context.HasSucceeded);
    }
}
