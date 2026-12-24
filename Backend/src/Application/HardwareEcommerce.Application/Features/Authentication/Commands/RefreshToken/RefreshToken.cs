using ErrorOr;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Errors;
using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Application.Common.Options;
using HardwareEcommerce.Application.Common.Security;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace HardwareEcommerce.Application.Features.Authentication.Commands.RefreshToken;

public sealed record RefreshTokenCommand(string? RefreshToken) : IRequest<ErrorOr<RefreshTokenResponse>>;

public sealed record RefreshTokenResponse(UserDto User, SessionIssueResult Session);

public sealed class RefreshTokenHandler(
    UserManager<User> userManager,
    IUnitOfWork unitOfWork,
    IJwtTokenService jwtTokenService,
    IAuthenticationAuditService auditService,
    IClock clock,
    IOptions<AuthSecurityOptions> options) : IRequestHandler<RefreshTokenCommand, ErrorOr<RefreshTokenResponse>>
{
    private readonly AuthSecurityOptions _options = options.Value;

    public async Task<ErrorOr<RefreshTokenResponse>> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return AuthErrors.SessionInvalid();
        }

        var tokenHash = Hashing.Sha256Hex(request.RefreshToken);
        var token = await unitOfWork.SessionRefreshTokens.GetByHashAsync(tokenHash, cancellationToken);
        if (token is null)
        {
            return AuthErrors.SessionInvalid();
        }

        var session = token.Session ?? await unitOfWork.UserSessions.GetByIdAsync(token.SessionId, cancellationToken);
        if (session is null)
        {
            return AuthErrors.SessionInvalid();
        }

        var now = clock.UtcNow;
        if (token.RotatedAt is not null || token.RevokedAt is not null)
        {
            await unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                if (session.RevokedAt is null)
                {
                    session.Revoke(now, "RefreshReuse");
                    unitOfWork.UserSessions.Update(session);
                }

                var chain = await unitOfWork.SessionRefreshTokens.GetBySessionIdAsync(session.Id, cancellationToken);
                foreach (var item in chain.Where(t => t.RotatedAt is null && t.RevokedAt is null || t.RotatedAt is not null && t.RevokedAt is null))
                {
                    item.MarkRevoked(now);
                    unitOfWork.SessionRefreshTokens.Update(item);
                }

                await unitOfWork.SaveChangesAsync(cancellationToken);
                await unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            catch
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
            }

            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.RefreshTokenReuseDetected,
                AuthenticationOutcome.Blocked,
                session.UserId,
                ReasonCode: "refresh_token_reuse"), cancellationToken);
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.SessionRevoked,
                AuthenticationOutcome.Success,
                session.UserId,
                ReasonCode: "refresh_reuse"), cancellationToken);
            return AuthErrors.SessionInvalid();
        }

        if (token.ExpiresAt <= now || !session.IsActive(now))
        {
            return AuthErrors.SessionInvalid();
        }

        var user = await userManager.FindByIdAsync(session.UserId.ToString());
        if (user is null || !user.EmailConfirmed || user.Role != UserRole.Customer)
        {
            return AuthErrors.SessionInvalid();
        }

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var rollingWindow = TimeSpan.FromDays(_options.RefreshWindowDays);
            token.MarkRotated(now);
            var newRawToken = Hashing.RandomToken(32);
            var newToken = SessionRefreshToken.Issue(
                session.Id,
                Hashing.Sha256Hex(newRawToken),
                now,
                now.Add(rollingWindow));
            token.LinkReplacement(newToken.Id);
            unitOfWork.SessionRefreshTokens.Update(token);
            await unitOfWork.SessionRefreshTokens.AddAsync(newToken, cancellationToken);

            session.Rotate(now, rollingWindow);
            unitOfWork.UserSessions.Update(session);
            user.RecordSignIn(now);
            unitOfWork.Users.Update(user);

            var access = jwtTokenService.CreateAccessToken(user.Id, session.Id, session.AuthenticationMethod, now);
            var logins = await userManager.GetLoginsAsync(user) ?? [];

            await unitOfWork.SaveChangesAsync(cancellationToken);
            await unitOfWork.CommitTransactionAsync(cancellationToken);

            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.TokenRefreshed,
                AuthenticationOutcome.Success,
                user.Id,
                user.Email), cancellationToken);

            var sessionResult = new SessionIssueResult(
                session.Id,
                access.Token,
                access.ExpiresAt,
                newRawToken,
                session.ExpiresAt);
            return new RefreshTokenResponse(UserDtoMapper.ToDto(user, logins), sessionResult);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            return AuthErrors.SessionInvalid();
        }
    }
}
