using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Errors;
using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Application.Common.Options;
using HardwareEcommerce.Application.Common.Security;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Application.Features.Authentication.Common;

public sealed record SessionIssueResult(
    Guid SessionId,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt);

public interface ISessionIssuer
{
    Task<SessionIssueResult> IssueAsync(User user, AuthenticationMethod method, CancellationToken cancellationToken = default);
}

public sealed class SessionIssuer(
    IUnitOfWork unitOfWork,
    IJwtTokenService jwtTokenService,
    IClock clock,
    IAuthenticationAuditService auditService,
    Microsoft.Extensions.Options.IOptions<AuthSecurityOptions> options) : ISessionIssuer
{
    public async Task<SessionIssueResult> IssueAsync(
        User user,
        AuthenticationMethod method,
        CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;
        var rollingWindow = TimeSpan.FromDays(options.Value.RefreshWindowDays);

        var session = UserSession.Create(user.Id, method, now, rollingWindow);
        var refreshToken = Hashing.RandomToken(32);
        var refreshHash = Hashing.Sha256Hex(refreshToken);
        var sessionToken = SessionRefreshToken.Issue(session.Id, refreshHash, now, session.ExpiresAt);

        await unitOfWork.UserSessions.AddAsync(session, cancellationToken);
        await unitOfWork.SessionRefreshTokens.AddAsync(sessionToken, cancellationToken);

        user.RecordSignIn(now);
        unitOfWork.Users.Update(user);

        var access = jwtTokenService.CreateAccessToken(user.Id, session.Id, method, now);
        await auditService.RecordAsync(new AuthenticationAuditRecord(
            AuthenticationEventType.SessionCreated,
            AuthenticationOutcome.Success,
            user.Id,
            user.Email,
            method == AuthenticationMethod.Google ? "google" : "email"), cancellationToken);

        return new SessionIssueResult(
            session.Id,
            access.Token,
            access.ExpiresAt,
            refreshToken,
            session.ExpiresAt);
    }
}
