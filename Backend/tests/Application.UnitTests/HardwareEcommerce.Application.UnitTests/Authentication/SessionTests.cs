using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Options;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Infrastructure.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class SessionTests
{
    private static readonly DateTimeOffset Now = AuthenticationTestData.Now;
    private static readonly TimeSpan RollingWindow = TimeSpan.FromDays(30);

    [Fact]
    public void UserSession_Create_Should_SetRollingExpiryAndTruncateMetadata()
    {
        var userId = Guid.NewGuid();
        var session = UserSession.Create(
            userId,
            AuthenticationMethod.Email,
            Now,
            RollingWindow,
            new string('1', 60),
            new string('a', 600));

        Assert.NotEqual(Guid.Empty, session.Id);
        Assert.Equal(userId, session.UserId);
        Assert.Equal(AuthenticationMethod.Email, session.AuthenticationMethod);
        Assert.Equal(Now, session.CreatedAt);
        Assert.Null(session.LastRefreshedAt);
        Assert.Equal(Now.Add(RollingWindow), session.ExpiresAt);
        Assert.Null(session.RevokedAt);
        Assert.Null(session.RevocationReason);
        Assert.Equal(45, session.InitialIp!.Length);
        Assert.Equal(512, session.UserAgent!.Length);
        Assert.True(session.IsActive(Now));
    }

    [Fact]
    public void UserSession_IsActive_Should_BeFalseAtExactExpiryAndBeforeStart()
    {
        var session = UserSession.Create(Guid.NewGuid(), AuthenticationMethod.Google, Now, RollingWindow);

        Assert.True(session.IsActive(Now));
        Assert.True(session.IsActive(Now.Add(RollingWindow).AddTicks(-1)));
        Assert.False(session.IsActive(Now.Add(RollingWindow)));
        Assert.False(session.IsActive(Now.Add(RollingWindow).AddSeconds(1)));
    }

    [Fact]
    public void UserSession_Revoke_Should_SetReasonTruncateAndBeIdempotent()
    {
        var session = UserSession.Create(Guid.NewGuid(), AuthenticationMethod.Email, Now, RollingWindow);
        var reason = new string('r', 80);

        session.Revoke(Now.AddMinutes(5), reason);
        session.Revoke(Now.AddMinutes(10), "LaterReason");

        Assert.Equal(Now.AddMinutes(5), session.RevokedAt);
        Assert.Equal(50, session.RevocationReason!.Length);
        Assert.Equal(reason[..50], session.RevocationReason);
        Assert.False(session.IsActive(Now.AddMinutes(6)));
    }

    [Fact]
    public void UserSession_Rotate_Should_ExtendRollingExpiryFromRotationTime()
    {
        var session = UserSession.Create(Guid.NewGuid(), AuthenticationMethod.Email, Now, RollingWindow);
        var firstRotation = Now.AddDays(10);

        session.Rotate(firstRotation, RollingWindow);

        Assert.Equal(firstRotation, session.LastRefreshedAt);
        Assert.Equal(firstRotation.Add(RollingWindow), session.ExpiresAt);
        Assert.True(session.IsActive(Now.AddDays(39)));
        Assert.False(session.IsActive(Now.AddDays(40)));

        var secondRotation = firstRotation.AddDays(20);
        session.Rotate(secondRotation, RollingWindow);
        Assert.Equal(secondRotation, session.LastRefreshedAt);
        Assert.Equal(secondRotation.Add(RollingWindow), session.ExpiresAt);
    }

    [Fact]
    public void UserSession_MultipleSessions_Should_BeIndependentPerDevice()
    {
        var userId = Guid.NewGuid();
        var first = UserSession.Create(userId, AuthenticationMethod.Email, Now, RollingWindow);
        var second = UserSession.Create(userId, AuthenticationMethod.Google, Now.AddMinutes(1), RollingWindow);

        first.Revoke(Now.AddMinutes(2), "SignOut");

        Assert.False(first.IsActive(Now.AddMinutes(3)));
        Assert.True(second.IsActive(Now.AddMinutes(3)));
        Assert.Null(second.RevokedAt);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void SessionRefreshToken_Issue_Should_SetExpiryHashAndCurrentState()
    {
        var token = SessionRefreshToken.Issue(Guid.NewGuid(), "token-hash", Now, Now.Add(RollingWindow));

        Assert.NotEqual(Guid.Empty, token.Id);
        Assert.Equal("token-hash", token.TokenHash);
        Assert.Equal(Now, token.CreatedAt);
        Assert.Equal(Now.Add(RollingWindow), token.ExpiresAt);
        Assert.True(token.IsCurrent(Now));
        Assert.True(token.IsCurrent(Now.Add(RollingWindow).AddTicks(-1)));
        Assert.False(token.IsCurrent(Now.Add(RollingWindow)));
        Assert.False(token.IsCurrent(Now.Add(RollingWindow).AddSeconds(1)));
    }

    [Fact]
    public void SessionRefreshToken_MarkRotated_Should_OnlyApplyToCurrentTokenAndLinkReplacement()
    {
        var token = SessionRefreshToken.Issue(Guid.NewGuid(), "hash", Now, Now.Add(RollingWindow));
        var replacementId = Guid.NewGuid();
        var rotatedAt = Now.AddMinutes(5);

        token.LinkReplacement(replacementId);
        token.MarkRotated(rotatedAt);
        token.MarkRotated(rotatedAt.AddMinutes(1));
        token.MarkRevoked(rotatedAt.AddMinutes(2));

        Assert.Equal(replacementId, token.ReplacedByTokenId);
        Assert.Equal(rotatedAt, token.RotatedAt);
        Assert.Equal(rotatedAt.AddMinutes(2), token.RevokedAt);
        Assert.False(token.IsCurrent(rotatedAt));
        Assert.False(token.IsCurrent(Now));
    }

    [Fact]
    public void SessionRefreshToken_MarkRevoked_Should_BlockRotationAndBeIdempotent()
    {
        var token = SessionRefreshToken.Issue(Guid.NewGuid(), "hash", Now, Now.Add(RollingWindow));

        token.MarkRevoked(Now.AddMinutes(3));
        token.MarkRevoked(Now.AddMinutes(5));
        token.MarkRotated(Now.AddMinutes(6));

        Assert.Equal(Now.AddMinutes(3), token.RevokedAt);
        Assert.Null(token.RotatedAt);
        Assert.False(token.IsCurrent(Now.AddMinutes(4)));
    }

    [Fact]
    public async Task SessionIssuer_Should_CreateIndependentSessionsAndAuditEach()
    {
        var harness = new AuthTestHarness();
        var user = AuthenticationTestData.ActiveCustomer("customer@example.com", "Mona Hassan", "Password1!");
        harness.Users.SeedUser(user, "Password1!");

        var emailSession = await harness.SessionIssuer.IssueAsync(user, AuthenticationMethod.Email);
        harness.Clock.Advance(TimeSpan.FromMinutes(5));
        var googleSession = await harness.SessionIssuer.IssueAsync(user, AuthenticationMethod.Google);

        Assert.Equal(2, harness.Uow.SessionsList.Count);
        Assert.Equal(2, harness.Uow.RefreshTokensList.Count);
        Assert.NotEqual(emailSession.SessionId, googleSession.SessionId);
        Assert.NotEqual(emailSession.RefreshToken, googleSession.RefreshToken);
        Assert.All(harness.Uow.SessionsList, s => Assert.Equal(user.Id, s.UserId));
        Assert.Equal(TimeSpan.FromDays(30), harness.Uow.SessionsList[0].ExpiresAt - AuthenticationTestData.Now);
        Assert.Equal(TimeSpan.FromDays(30), harness.Uow.SessionsList[1].ExpiresAt - harness.Clock.UtcNow);
        Assert.Equal(
            AuthenticationTestData.Now.AddMinutes(15),
            emailSession.AccessTokenExpiresAt);
        Assert.Equal(harness.Clock.UtcNow.AddMinutes(15), googleSession.AccessTokenExpiresAt);
        Assert.Equal(harness.Clock.UtcNow, user.LastSignInAt);
        Assert.Equal(2, harness.Audit.Records.Count(r => r.EventType == AuthenticationEventType.SessionCreated));
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.SessionCreated && r.ReasonCode == "email");
        Assert.Contains(harness.Audit.Records, r => r.EventType == AuthenticationEventType.SessionCreated && r.ReasonCode == "google");

        foreach (var issued in new[] { emailSession, googleSession })
        {
            var storedToken = harness.Uow.RefreshTokensList.Single(t => t.SessionId == issued.SessionId);
            Assert.Equal(HardwareEcommerce.Application.Common.Security.Hashing.Sha256Hex(issued.RefreshToken), storedToken.TokenHash);
            Assert.DoesNotContain(issued.RefreshToken, storedToken.TokenHash);
        }
    }

    [Theory]
    [InlineData(AuthenticationMethod.Email, "email")]
    [InlineData(AuthenticationMethod.Google, "google")]
    public void JwtTokenService_CreateAccessToken_Should_Issue15MinuteAccessTokenWithClaims(
        AuthenticationMethod method, string expectedAmr)
    {
        var options = AuthenticationTestData.DefaultJwtOptions();
        var service = new JwtTokenService(Options.Create(options));
        var userId = Guid.NewGuid();
        var sessionId = Guid.NewGuid();

        var result = service.CreateAccessToken(userId, sessionId, method, Now);

        Assert.Equal(Now.AddMinutes(15), result.ExpiresAt);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(result.Token);
        Assert.Equal(options.Issuer, jwt.Issuer);
        Assert.Contains(options.Audience, jwt.Audiences);
        Assert.Equal(userId.ToString(), jwt.Claims.Single(c => c.Type == JwtRegisteredClaimNames.Sub).Value);
        Assert.Equal(sessionId.ToString(), jwt.Claims.Single(c => c.Type == "sid").Value);
        Assert.Equal("access", jwt.Claims.Single(c => c.Type == "typ").Value);
        Assert.Equal(expectedAmr, jwt.Claims.Single(c => c.Type == "amr").Value);
        Assert.False(string.IsNullOrWhiteSpace(jwt.Claims.Single(c => c.Type == JwtRegisteredClaimNames.Jti).Value));
        Assert.Equal(Now.AddMinutes(15).UtcDateTime, jwt.ValidTo);
    }

    [Theory]
    [InlineData(AuthenticationMethod.Email, "email")]
    [InlineData(AuthenticationMethod.Google, "google")]
    public void JwtTokenService_ValidateAccessToken_Should_ReturnIdentityClaims_When_TokenValid(
        AuthenticationMethod method, string expectedMethod)
    {
        var service = new JwtTokenService(Options.Create(AuthenticationTestData.DefaultJwtOptions()));
        var userId = Guid.NewGuid();
        var sessionId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var issued = service.CreateAccessToken(userId, sessionId, method, now);

        var validated = service.ValidateAccessToken(issued.Token);

        Assert.NotNull(validated);
        Assert.Equal(userId, validated!.UserId);
        Assert.Equal(sessionId, validated.SessionId);
        Assert.Equal(expectedMethod, validated.AuthenticationMethod);
        Assert.InRange(validated.ExpiresAt, now.AddMinutes(14), now.AddMinutes(16));
    }

    [Fact]
    public void JwtTokenService_ValidateAccessToken_Should_ReturnNull_When_TokenExpired()
    {
        var service = new JwtTokenService(Options.Create(AuthenticationTestData.DefaultJwtOptions()));
        var expired = service.CreateAccessToken(
            Guid.NewGuid(),
            Guid.NewGuid(),
            AuthenticationMethod.Email,
            DateTimeOffset.UtcNow.AddMinutes(-20));

        Assert.Null(service.ValidateAccessToken(expired.Token));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-a-jwt")]
    [InlineData("a.b.c")]
    public void JwtTokenService_ValidateAccessToken_Should_ReturnNull_When_TokenMalformedOrBlank(string token)
    {
        var service = new JwtTokenService(Options.Create(AuthenticationTestData.DefaultJwtOptions()));

        Assert.Null(service.ValidateAccessToken(token));
    }

    [Fact]
    public void JwtTokenService_ValidateAccessToken_Should_ReturnNull_When_TokenTamperedOrSignedWithOtherKey()
    {
        var service = new JwtTokenService(Options.Create(AuthenticationTestData.DefaultJwtOptions()));
        var created = service.CreateAccessToken(Guid.NewGuid(), Guid.NewGuid(), AuthenticationMethod.Email, DateTimeOffset.UtcNow);
        var parts = created.Token.Split('.');
        var tamperedPayload = parts[1][..^2] + (parts[1].EndsWith("AA") ? "BB" : "AA");
        var tampered = $"{parts[0]}.{tamperedPayload}.{parts[2]}";

        Assert.Null(service.ValidateAccessToken(tampered));

        var otherOptions = AuthenticationTestData.DefaultJwtOptions();
        otherOptions.SigningKey = "another-signing-key-at-least-thirty-two-characters";
        var otherService = new JwtTokenService(Options.Create(otherOptions));
        var createdWithOtherKey = otherService.CreateAccessToken(Guid.NewGuid(), Guid.NewGuid(), AuthenticationMethod.Email, DateTimeOffset.UtcNow);

        Assert.Null(service.ValidateAccessToken(createdWithOtherKey.Token));
    }

    [Fact]
    public void JwtTokenService_ValidateAccessToken_Should_RejectTokenWithWrongTypeClaimOrAlgorithm()
    {
        var options = AuthenticationTestData.DefaultJwtOptions();
        options.SigningKey = new string('k', 64);
        var service = new JwtTokenService(Options.Create(options));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey));
        var userId = Guid.NewGuid();
        var sessionId = Guid.NewGuid();

        var wrongTypeToken = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim("sid", sessionId.ToString()),
                new Claim("typ", "refresh"),
                new Claim("amr", "email")
            ],
            notBefore: DateTime.UtcNow.AddMinutes(-1),
            expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        var wrongAlgorithmToken = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim("sid", sessionId.ToString()),
                new Claim("typ", "access"),
                new Claim("amr", "email")
            ],
            notBefore: DateTime.UtcNow.AddMinutes(-1),
            expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha512));
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };

        Assert.Null(service.ValidateAccessToken(handler.WriteToken(wrongTypeToken)));
        Assert.Null(service.ValidateAccessToken(handler.WriteToken(wrongAlgorithmToken)));
    }

    [Fact]
    public void JwtTokenService_CreateAccessToken_Should_Throw_When_SigningKeyMissingOrTooShort()
    {
        var missing = AuthenticationTestData.DefaultJwtOptions();
        missing.SigningKey = string.Empty;
        var shortKey = AuthenticationTestData.DefaultJwtOptions();
        shortKey.SigningKey = "too-short";

        Assert.Throws<InvalidOperationException>(() =>
            new JwtTokenService(Options.Create(missing)).CreateAccessToken(Guid.NewGuid(), Guid.NewGuid(), AuthenticationMethod.Email, Now));
        Assert.Throws<InvalidOperationException>(() =>
            new JwtTokenService(Options.Create(shortKey)).CreateAccessToken(Guid.NewGuid(), Guid.NewGuid(), AuthenticationMethod.Email, Now));
    }

    [Fact]
    public void JwtTokenService_ValidateAccessToken_Should_ReturnNull_When_SigningKeyMissing()
    {
        var options = AuthenticationTestData.DefaultJwtOptions();
        options.SigningKey = "   ";
        var service = new JwtTokenService(Options.Create(options));

        Assert.Null(service.ValidateAccessToken("any.token.value"));
    }
}
