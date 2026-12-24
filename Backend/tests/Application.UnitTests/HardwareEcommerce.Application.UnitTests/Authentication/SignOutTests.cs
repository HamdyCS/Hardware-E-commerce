using System.Security.Claims;
using ErrorOr;
using HardwareEcommerce.Api.Controllers.v1;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Features.Authentication.Commands.SignOut;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Infrastructure.Authentication;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Moq;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class SignOutTests
{
    private static async Task<(AuthTestHarness Harness, User User, SessionIssueResult Current, SessionIssueResult Other)>
        ArrangeTwoSessions()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");
        var current = await harness.SessionIssuer.IssueAsync(user, AuthenticationMethod.Email);
        harness.Clock.Advance(TimeSpan.FromMinutes(2));
        var other = await harness.SessionIssuer.IssueAsync(user, AuthenticationMethod.Google);
        return (harness, user, current, other);
    }

    [Fact]
    public async Task Handle_Should_RevokeOnlyCurrentSessionAndItsTokens_When_SessionIdProvided()
    {
        var (harness, user, current, other) = await ArrangeTwoSessions();
        harness.Audit.Records.Clear();
        var handler = harness.CreateSignOutHandler();
        var now = harness.Clock.UtcNow;

        var result = await handler.Handle(
            new SignOutCommand(current.SessionId, current.RefreshToken),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.True(result.Value.SessionRevoked);
        var revokedSession = harness.Uow.SessionsList.Single(s => s.Id == current.SessionId);
        var otherSession = harness.Uow.SessionsList.Single(s => s.Id == other.SessionId);
        Assert.Equal(now, revokedSession.RevokedAt);
        Assert.Equal("SignOut", revokedSession.RevocationReason);
        Assert.False(revokedSession.IsActive(now));
        Assert.Null(otherSession.RevokedAt);
        Assert.True(otherSession.IsActive(now));

        var currentTokens = harness.Uow.RefreshTokensList.Where(t => t.SessionId == current.SessionId).ToList();
        var otherTokens = harness.Uow.RefreshTokensList.Where(t => t.SessionId == other.SessionId).ToList();
        Assert.NotEmpty(currentTokens);
        Assert.All(currentTokens, t => Assert.Equal(now, t.RevokedAt));
        Assert.NotEmpty(otherTokens);
        Assert.All(otherTokens, t => Assert.Null(t.RevokedAt));
        Assert.All(otherTokens, t => Assert.True(t.IsCurrent(now)));

        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SessionRevoked &&
            r.Outcome == AuthenticationOutcome.Success &&
            r.UserId == user.Id &&
            r.ReasonCode == "sign_out");
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignedOut &&
            r.Outcome == AuthenticationOutcome.Success &&
            r.UserId == user.Id);
        Assert.Equal(1, harness.Uow.CommitCount);
        Assert.Equal(1, harness.Uow.SaveCount);
    }

    [Fact]
    public async Task Handle_Should_IdentifySessionFromRefreshToken_When_SessionIdMissing()
    {
        var (harness, _, current, other) = await ArrangeTwoSessions();
        var handler = harness.CreateSignOutHandler();

        var result = await handler.Handle(
            new SignOutCommand(null, other.RefreshToken),
            CancellationToken.None);

        Assert.False(result.IsError);
        Assert.True(result.Value.SessionRevoked);
        Assert.Null(harness.Uow.SessionsList.Single(s => s.Id == current.SessionId).RevokedAt);
        var revoked = harness.Uow.SessionsList.Single(s => s.Id == other.SessionId);
        Assert.NotNull(revoked.RevokedAt);
        Assert.Equal("SignOut", revoked.RevocationReason);
        Assert.All(
            harness.Uow.RefreshTokensList.Where(t => t.SessionId == other.SessionId),
            t => Assert.NotNull(t.RevokedAt));
        Assert.All(
            harness.Uow.RefreshTokensList.Where(t => t.SessionId == current.SessionId),
            t => Assert.Null(t.RevokedAt));
    }

    [Fact]
    public async Task Handle_Should_BeIdempotentWithoutNewAudit_When_SessionAlreadyRevoked()
    {
        var (harness, _, current, _) = await ArrangeTwoSessions();
        var handler = harness.CreateSignOutHandler();
        var first = await handler.Handle(new SignOutCommand(current.SessionId, null), CancellationToken.None);
        Assert.True(first.Value.SessionRevoked);
        var auditCount = harness.Audit.Records.Count;

        var second = await handler.Handle(
            new SignOutCommand(current.SessionId, current.RefreshToken),
            CancellationToken.None);

        Assert.False(second.IsError);
        Assert.False(second.Value.SessionRevoked);
        Assert.Equal(auditCount, harness.Audit.Records.Count);
        Assert.Equal(1, harness.Uow.CommitCount);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public async Task Handle_Should_ReturnNotRevokedWithoutTransaction_When_SessionCannotBeResolved(
        bool unknownSessionId, bool unknownRefreshToken)
    {
        var (harness, _, _, _) = await ArrangeTwoSessions();
        var auditCount = harness.Audit.Records.Count;
        var handler = harness.CreateSignOutHandler();
        var command = new SignOutCommand(
            unknownSessionId ? Guid.NewGuid() : null,
            unknownRefreshToken ? "unknown-refresh-token" : null);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsError);
        Assert.False(result.Value.SessionRevoked);
        Assert.Equal(0, harness.Uow.BeginCount);
        Assert.Equal(0, harness.Uow.CommitCount);
        Assert.Equal(auditCount, harness.Audit.Records.Count);
        Assert.All(harness.Uow.SessionsList, s => Assert.Null(s.RevokedAt));
    }

    [Fact]
    public async Task Handle_Should_ResolveSessionFromRotatedRefreshToken_When_SessionIdMissing()
    {
        var (harness, _, current, _) = await ArrangeTwoSessions();
        var stored = harness.Uow.RefreshTokensList.Single(t => t.SessionId == current.SessionId);
        stored.MarkRotated(harness.Clock.UtcNow);
        var handler = harness.CreateSignOutHandler();

        var result = await handler.Handle(new SignOutCommand(null, current.RefreshToken), CancellationToken.None);

        Assert.True(result.Value.SessionRevoked);
        Assert.NotNull(harness.Uow.SessionsList.Single(s => s.Id == current.SessionId).RevokedAt);
    }

    [Fact]
    public async Task SignOutEndpoint_Should_ClearBothAuthCookiesAndReturn204_When_CalledAnonymously()
    {
        var harness = new AuthTestHarness();
        SignOutCommand? captured = null;
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<SignOutCommand>(), It.IsAny<CancellationToken>()))
            .Callback((IRequest<ErrorOr<SignOutResponse>> request, CancellationToken _) => captured = (SignOutCommand)request)
            .ReturnsAsync((ErrorOr<SignOutResponse>)new SignOutResponse(false));
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Cookie = "heg_refresh=refresh-value";
        var controller = CreateController(mediator.Object, harness, httpContext);

        var result = await controller.SignOut(CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        Assert.NotNull(captured);
        Assert.Null(captured!.SessionId);
        Assert.Equal("refresh-value", captured.RefreshToken);
        var cookies = httpContext.Response.Headers.SetCookie.ToString();
        Assert.Contains("heg_access=;", cookies);
        Assert.Contains("heg_refresh=;", cookies);
        Assert.Contains("heg_access=", cookies);
        Assert.Contains("path=/;", cookies, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/api/v1/auth;", cookies, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", cookies, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookies, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task SignOutEndpoint_Should_PassSidClaimAndRefreshCookie_When_Authenticated()
    {
        var harness = new AuthTestHarness();
        var sessionId = Guid.NewGuid();
        SignOutCommand? captured = null;
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<SignOutCommand>(), It.IsAny<CancellationToken>()))
            .Callback((IRequest<ErrorOr<SignOutResponse>> request, CancellationToken _) => captured = (SignOutCommand)request)
            .ReturnsAsync((ErrorOr<SignOutResponse>)new SignOutResponse(true));
        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim("sid", sessionId.ToString())],
                authenticationType: "Test"))
        };
        httpContext.Request.Headers.Cookie = "heg_refresh=refresh-value";
        var controller = CreateController(mediator.Object, harness, httpContext);

        var result = await controller.SignOut(CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        Assert.NotNull(captured);
        Assert.Equal(sessionId, captured!.SessionId);
        Assert.Equal("refresh-value", captured.RefreshToken);
    }

    [Fact]
    public async Task SignOutEndpoint_Should_StillClearCookiesAndReturn204_When_HandlerThrows()
    {
        var harness = new AuthTestHarness();
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<SignOutCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("database unavailable"));
        var httpContext = new DefaultHttpContext();
        var controller = CreateController(mediator.Object, harness, httpContext);

        await Assert.ThrowsAsync<InvalidOperationException>(() => controller.SignOut(CancellationToken.None));

        var cookies = httpContext.Response.Headers.SetCookie.ToString();
        Assert.Contains("heg_access=;", cookies);
        Assert.Contains("heg_refresh=;", cookies);
    }

    private static AuthController CreateController(
        IMediator mediator,
        AuthTestHarness harness,
        HttpContext httpContext)
    {
        return new AuthController(
            mediator,
            new AuthCookieWriter(),
            harness.Audit,
            harness.Clock,
            Options.Create(harness.AuthOptions),
            Options.Create(new HardwareEcommerce.Application.Common.Options.GoogleAuthOptions()))
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };
    }
}
