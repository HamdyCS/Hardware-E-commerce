using System.IdentityModel.Tokens.Jwt;
using HardwareEcommerce.Api.Controllers.v1;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Security;
using HardwareEcommerce.Application.Features.Authentication.Commands.RefreshToken;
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

public sealed class RefreshTokenTests
{
    private static async Task<(AuthTestHarness Harness, User User, SessionIssueResult Session, SessionRefreshToken StoredToken)>
        ArrangeActiveSession(
            string password = "Password1!",
            AuthenticationMethod method = AuthenticationMethod.Email)
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", password);
        harness.Users.SeedUser(user, password);
        var session = await harness.SessionIssuer.IssueAsync(user, method);
        var stored = harness.Uow.RefreshTokensList.Single(t => t.SessionId == session.SessionId);
        harness.Audit.Records.Clear();
        return (harness, user, session, stored);
    }

    [Fact]
    public async Task Handle_Should_RotateRefreshTokenAndExtendSession_When_TokenIsActive()
    {
        var (harness, user, issued, oldToken) = await ArrangeActiveSession();
        var initialExpiry = harness.Uow.SessionsList.Single().ExpiresAt;
        harness.Clock.Advance(TimeSpan.FromMinutes(5));
        var now = harness.Clock.UtcNow;
        var handler = harness.CreateRefreshHandler();

        var result = await handler.Handle(new RefreshTokenCommand(issued.RefreshToken), CancellationToken.None);

        Assert.False(result.IsError);
        Assert.Equal(oldToken.Id, harness.Uow.RefreshTokensList[0].Id);
        Assert.Equal(now, oldToken.RotatedAt);
        Assert.Null(oldToken.RevokedAt);
        Assert.NotNull(oldToken.ReplacedByTokenId);
        Assert.False(oldToken.IsCurrent(now));

        var newToken = harness.Uow.RefreshTokensList.Single(t => t.Id == oldToken.ReplacedByTokenId);
        Assert.Equal(issued.SessionId, newToken.SessionId);
        Assert.Equal(now, newToken.CreatedAt);
        Assert.Equal(now.AddDays(30), newToken.ExpiresAt);
        Assert.Equal(Hashing.Sha256Hex(result.Value.Session.RefreshToken), newToken.TokenHash);
        Assert.NotEqual(issued.RefreshToken, result.Value.Session.RefreshToken);
        Assert.NotEqual(newToken.TokenHash, result.Value.Session.RefreshToken);
        Assert.True(newToken.IsCurrent(now));
        Assert.Equal(2, harness.Uow.RefreshTokensList.Count);

        var session = harness.Uow.SessionsList.Single();
        Assert.Equal(now, session.LastRefreshedAt);
        Assert.Equal(now.AddDays(30), session.ExpiresAt);
        Assert.Equal(5, (session.ExpiresAt - initialExpiry).TotalMinutes, 0);
        Assert.Equal(issued.SessionId, result.Value.Session.SessionId);
        Assert.Equal(now.AddMinutes(15), result.Value.Session.AccessTokenExpiresAt);
        Assert.Equal(session.ExpiresAt, result.Value.Session.RefreshTokenExpiresAt);
        Assert.Equal(now, user.LastSignInAt);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(result.Value.Session.AccessToken);
        Assert.Equal(user.Id.ToString(), jwt.Claims.Single(c => c.Type == JwtRegisteredClaimNames.Sub).Value);
        Assert.Equal(issued.SessionId.ToString(), jwt.Claims.Single(c => c.Type == "sid").Value);
        Assert.Equal("access", jwt.Claims.Single(c => c.Type == "typ").Value);
        Assert.Equal("email", jwt.Claims.Single(c => c.Type == "amr").Value);
        Assert.Equal(now.AddMinutes(15).UtcDateTime, jwt.ValidTo);

        Assert.Equal(user.Id, result.Value.User.Id);
        Assert.Equal("customer@example.com", result.Value.User.Email);
        Assert.Equal("Customer", result.Value.User.Role);
        Assert.Equal(["email"], result.Value.User.AuthMethods);

        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.TokenRefreshed &&
            r.Outcome == AuthenticationOutcome.Success &&
            r.UserId == user.Id);
        Assert.Equal(1, harness.Uow.CommitCount);
        Assert.Equal(1, harness.Uow.SaveCount);
        TestUtils.AssertContainsNoSecret(
            harness.Audit.Records.Select(r => $"{r.EventType}|{r.ReasonCode}|{r.Email}"),
            issued.RefreshToken,
            result.Value.Session.RefreshToken,
            result.Value.Session.AccessToken,
            "Password1!");
    }

    [Fact]
    public async Task Handle_Should_SupportChainedRotations_WithEachNewTokenWorkingOnce()
    {
        var (harness, _, issued, oldToken) = await ArrangeActiveSession();
        var handler = harness.CreateRefreshHandler();

        var first = await handler.Handle(new RefreshTokenCommand(issued.RefreshToken), CancellationToken.None);
        harness.Clock.Advance(TimeSpan.FromMinutes(1));
        var second = await handler.Handle(new RefreshTokenCommand(first.Value.Session.RefreshToken), CancellationToken.None);
        harness.Clock.Advance(TimeSpan.FromMinutes(1));
        var third = await handler.Handle(new RefreshTokenCommand(second.Value.Session.RefreshToken), CancellationToken.None);

        Assert.False(first.IsError);
        Assert.False(second.IsError);
        Assert.False(third.IsError);
        Assert.Equal(4, harness.Uow.RefreshTokensList.Count);
        var firstReplacement = harness.Uow.RefreshTokensList.Single(t => t.Id == oldToken.ReplacedByTokenId);
        var secondReplacement = harness.Uow.RefreshTokensList.Single(t => t.Id == firstReplacement.ReplacedByTokenId);
        Assert.NotNull(firstReplacement.RotatedAt);
        Assert.NotNull(secondReplacement.RotatedAt);
        var thirdReplacement = harness.Uow.RefreshTokensList.Single(t => t.Id == secondReplacement.ReplacedByTokenId);
        Assert.Null(thirdReplacement.RotatedAt);
        Assert.Null(thirdReplacement.RevokedAt);
        Assert.True(thirdReplacement.IsCurrent(harness.Clock.UtcNow));
        Assert.Equal(Hashing.Sha256Hex(third.Value.Session.RefreshToken), thirdReplacement.TokenHash);
        Assert.Equal(3, harness.Audit.Records.Count(r => r.EventType == AuthenticationEventType.TokenRefreshed));
        Assert.Equal(harness.Clock.UtcNow.AddDays(30), harness.Uow.SessionsList.Single().ExpiresAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("unknown-token")]
    public async Task Handle_Should_ReturnSessionInvalid_When_TokenMissingOrUnknown(string? refreshToken)
    {
        var (harness, _, _, oldToken) = await ArrangeActiveSession();
        var handler = harness.CreateRefreshHandler();

        var result = await handler.Handle(new RefreshTokenCommand(refreshToken), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("session_invalid", result.FirstError.Code);
        Assert.Equal(0, harness.Uow.BeginCount);
        Assert.Null(oldToken.RotatedAt);
        Assert.Empty(harness.Audit.Records);
    }

    [Fact]
    public async Task Handle_Should_ReturnSessionInvalid_When_RefreshTokenExpired()
    {
        var (harness, _, issued, oldToken) = await ArrangeActiveSession();
        harness.Clock.Advance(TimeSpan.FromDays(30));
        var handler = harness.CreateRefreshHandler();

        var result = await handler.Handle(new RefreshTokenCommand(issued.RefreshToken), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("session_invalid", result.FirstError.Code);
        Assert.Null(oldToken.RotatedAt);
        Assert.Single(harness.Uow.RefreshTokensList);
        Assert.Equal(0, harness.Uow.BeginCount);
        Assert.Empty(harness.Audit.Records);
    }

    [Fact]
    public async Task Handle_Should_ReturnSessionInvalid_When_SessionRevoked()
    {
        var (harness, _, issued, oldToken) = await ArrangeActiveSession();
        harness.Uow.SessionsList.Single().Revoke(harness.Clock.UtcNow, "SignOut");
        var handler = harness.CreateRefreshHandler();

        var result = await handler.Handle(new RefreshTokenCommand(issued.RefreshToken), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("session_invalid", result.FirstError.Code);
        Assert.Null(oldToken.RotatedAt);
        Assert.Single(harness.Uow.RefreshTokensList);
        Assert.Empty(harness.Audit.Records);
    }

    [Theory]
    [InlineData(UserRole.Employee)]
    [InlineData(UserRole.Admin)]
    public async Task Handle_Should_ReturnSessionInvalid_When_UserIsNotCustomerRole(UserRole role)
    {
        var (harness, user, issued, oldToken) = await ArrangeActiveSession();
        TestUtils.WithRole(user, role);
        var handler = harness.CreateRefreshHandler();

        var result = await handler.Handle(new RefreshTokenCommand(issued.RefreshToken), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("session_invalid", result.FirstError.Code);
        Assert.Null(oldToken.RotatedAt);
        Assert.Single(harness.Uow.RefreshTokensList);
        Assert.Equal(0, harness.Uow.BeginCount);
        Assert.Empty(harness.Audit.Records);
    }

    [Fact]
    public async Task Handle_Should_ReturnSessionInvalid_When_UserPendingOrMissing()
    {
        var (harness, user, issued, _) = await ArrangeActiveSession();
        var pendingHarness = new AuthTestHarness();
        var pending = AuthenticationTestData.PendingCustomer("customer@example.com");
        pendingHarness.Users.SeedUser(pending, "Password1!");
        var pendingSession = await pendingHarness.SessionIssuer.IssueAsync(pending, AuthenticationMethod.Email);
        var pendingHandler = pendingHarness.CreateRefreshHandler();

        var pendingResult = await pendingHandler.Handle(new RefreshTokenCommand(pendingSession.RefreshToken), CancellationToken.None);

        Assert.Equal("session_invalid", pendingResult.FirstError.Code);
        Assert.Single(pendingHarness.Uow.RefreshTokensList);

        harness.Users.Users.Remove(user);
        var missingResult = await harness.CreateRefreshHandler()
            .Handle(new RefreshTokenCommand(issued.RefreshToken), CancellationToken.None);
        Assert.Equal("session_invalid", missingResult.FirstError.Code);
        Assert.Single(harness.Uow.RefreshTokensList);
    }

    [Fact]
    public async Task Handle_Should_RevokeWholeSessionAndAudit_When_AlreadyRotatedTokenIsReused()
    {
        var (harness, user, issued, oldToken) = await ArrangeActiveSession();
        var handler = harness.CreateRefreshHandler();
        var first = await handler.Handle(new RefreshTokenCommand(issued.RefreshToken), CancellationToken.None);
        Assert.False(first.IsError);
        var replacement = harness.Uow.RefreshTokensList.Single(t => t.Id == oldToken.ReplacedByTokenId);
        harness.Clock.Advance(TimeSpan.FromMinutes(3));
        var reuseAt = harness.Clock.UtcNow;
        harness.Audit.Records.Clear();

        var reused = await handler.Handle(new RefreshTokenCommand(issued.RefreshToken), CancellationToken.None);

        Assert.True(reused.IsError);
        Assert.Equal("session_invalid", reused.FirstError.Code);
        var session = harness.Uow.SessionsList.Single();
        Assert.Equal(reuseAt, session.RevokedAt);
        Assert.Equal("RefreshReuse", session.RevocationReason);
        Assert.All(harness.Uow.RefreshTokensList, t => Assert.Equal(reuseAt, t.RevokedAt));
        Assert.Null(replacement.RotatedAt);
        Assert.Equal(2, harness.Uow.RefreshTokensList.Count);
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.RefreshTokenReuseDetected &&
            r.Outcome == AuthenticationOutcome.Blocked &&
            r.UserId == user.Id &&
            r.ReasonCode == "refresh_token_reuse");
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SessionRevoked &&
            r.Outcome == AuthenticationOutcome.Success &&
            r.ReasonCode == "refresh_reuse");

        var afterRevoke = await handler.Handle(new RefreshTokenCommand(first.Value.Session.RefreshToken), CancellationToken.None);
        Assert.True(afterRevoke.IsError);
        Assert.Equal("session_invalid", afterRevoke.FirstError.Code);
        Assert.Equal(2, harness.Uow.RefreshTokensList.Count);
    }

    [Fact]
    public async Task Handle_Should_RevokeWholeSession_When_RevokedTokenIsPresented()
    {
        var (harness, user, issued, oldToken) = await ArrangeActiveSession();
        var revokedAt = harness.Clock.UtcNow.AddMinutes(-1);
        oldToken.MarkRevoked(revokedAt);
        harness.Clock.Advance(TimeSpan.FromMinutes(1));
        var now = harness.Clock.UtcNow;
        var handler = harness.CreateRefreshHandler();

        var result = await handler.Handle(new RefreshTokenCommand(issued.RefreshToken), CancellationToken.None);

        Assert.True(result.IsError);
        Assert.Equal("session_invalid", result.FirstError.Code);
        var session = harness.Uow.SessionsList.Single();
        Assert.Equal(now, session.RevokedAt);
        Assert.Equal("RefreshReuse", session.RevocationReason);
        Assert.Equal(revokedAt, oldToken.RevokedAt);
        Assert.Single(harness.Uow.RefreshTokensList);
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.RefreshTokenReuseDetected && r.UserId == user.Id);
    }

    [Fact]
    public async Task Handle_Should_AllowAtMostOneSuccess_When_SameTokenRefreshedConcurrently()
    {
        var (harness, _, issued, oldToken) = await ArrangeActiveSession();
        var handler = harness.CreateRefreshHandler();

        var results = await Task.WhenAll(
            handler.Handle(new RefreshTokenCommand(issued.RefreshToken), CancellationToken.None),
            handler.Handle(new RefreshTokenCommand(issued.RefreshToken), CancellationToken.None));

        Assert.Single(results, r => !r.IsError);
        Assert.Single(results, r => r.IsError && r.FirstError.Code == "session_invalid");
        Assert.Equal(2, harness.Uow.RefreshTokensList.Count);
        Assert.Equal(harness.Uow.RefreshTokensList.Count, harness.Uow.RefreshTokensList.Select(t => t.TokenHash).Distinct().Count());
        Assert.NotNull(oldToken.RotatedAt);
        Assert.NotNull(harness.Uow.SessionsList.Single().RevokedAt);
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.RefreshTokenReuseDetected);
    }

    [Fact]
    public async Task RefreshEndpoint_Should_ReadRefreshCookieSetRotatedCookiesAndReturnUser_When_Successful()
    {
        var (harness, user, issued, _) = await ArrangeActiveSession();
        harness.Clock.Advance(TimeSpan.FromMinutes(5));
        var handler = harness.CreateRefreshHandler();
        var refreshed = await handler.Handle(new RefreshTokenCommand(issued.RefreshToken), CancellationToken.None);
        Assert.False(refreshed.IsError);

        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<RefreshTokenCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(refreshed);
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Cookie = $"heg_refresh={issued.RefreshToken}";
        var controller = CreateController(mediator.Object, harness, httpContext);

        var action = await controller.Refresh(CancellationToken.None);

        Assert.IsType<OkObjectResult>(action);
        mediator.Verify(
            m => m.Send(
                It.Is<RefreshTokenCommand>(c => c.RefreshToken == issued.RefreshToken),
                It.IsAny<CancellationToken>()),
            Times.Once);
        var cookies = httpContext.Response.Headers.SetCookie.ToString();
        Assert.Contains($"heg_access={refreshed.Value.Session.AccessToken}", cookies);
        Assert.Contains($"heg_refresh={refreshed.Value.Session.RefreshToken}", cookies);
        Assert.Contains("httponly", cookies, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookies, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=lax", cookies, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookies, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/;", cookies, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/api/v1/auth;", cookies, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("max-age=900", cookies, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("max-age=2592000", cookies, StringComparison.OrdinalIgnoreCase);
        var ok = Assert.IsType<OkObjectResult>(action);
        Assert.NotNull(ok.Value);
        var userProperty = ok.Value!.GetType().GetProperty("user");
        Assert.NotNull(userProperty);
        Assert.Equal(user.Id, ((UserDto)userProperty!.GetValue(ok.Value)!).Id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("expired-or-reused-token")]
    public async Task RefreshEndpoint_Should_ClearCookiesAndReturn401ProblemDetails_When_RefreshFails(
        string? refreshToken)
    {
        var harness = new AuthTestHarness();
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<RefreshTokenCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(HardwareEcommerce.Application.Common.Errors.AuthErrors.SessionInvalid());
        var httpContext = new DefaultHttpContext();
        if (refreshToken is not null)
        {
            httpContext.Request.Headers.Cookie = $"heg_refresh={refreshToken}";
        }

        var controller = CreateController(mediator.Object, harness, httpContext);
        var action = await controller.Refresh(CancellationToken.None);

        var objectResult = Assert.IsType<ObjectResult>(action);
        Assert.Equal(StatusCodes.Status401Unauthorized, objectResult.StatusCode);
        var problem = Assert.IsType<ProblemDetails>(objectResult.Value);
        Assert.Equal("session_invalid", problem.Extensions["code"]);
        mediator.Verify(
            m => m.Send(
                It.Is<RefreshTokenCommand>(c => c.RefreshToken == refreshToken),
                It.IsAny<CancellationToken>()),
            Times.Once);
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
