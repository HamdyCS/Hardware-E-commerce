using ErrorOr;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Application.Common.Security;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;
using MediatR;

namespace HardwareEcommerce.Application.Features.Authentication.Commands.SignOut;

public sealed record SignOutCommand(Guid? SessionId, string? RefreshToken) : IRequest<ErrorOr<SignOutResponse>>;

public sealed record SignOutResponse(bool SessionRevoked);

public sealed class SignOutHandler(
    IUnitOfWork unitOfWork,
    IAuthenticationAuditService auditService,
    IClock clock) : IRequestHandler<SignOutCommand, ErrorOr<SignOutResponse>>
{
    public async Task<ErrorOr<SignOutResponse>> Handle(SignOutCommand request, CancellationToken cancellationToken)
    {
        UserSession? session = null;
        if (request.SessionId.HasValue)
        {
            session = await unitOfWork.UserSessions.GetByIdAsync(request.SessionId.Value, cancellationToken);
        }

        if (session is null && !string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            var token = await unitOfWork.SessionRefreshTokens.GetByHashAsync(
                Hashing.Sha256Hex(request.RefreshToken), cancellationToken);
            session = token?.Session ?? (token is null
                ? null
                : await unitOfWork.UserSessions.GetByIdAsync(token.SessionId, cancellationToken));
        }

        if (session is null)
        {
            return new SignOutResponse(false);
        }

        if (session.RevokedAt is not null)
        {
            return new SignOutResponse(false);
        }

        var now = clock.UtcNow;
        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            session.Revoke(now, "SignOut");
            unitOfWork.UserSessions.Update(session);
            var tokens = await unitOfWork.SessionRefreshTokens.GetBySessionIdAsync(session.Id, cancellationToken);
            foreach (var token in tokens.Where(t => t.RevokedAt is null))
            {
                token.MarkRevoked(now);
                unitOfWork.SessionRefreshTokens.Update(token);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);
            await unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }

        await auditService.RecordAsync(new AuthenticationAuditRecord(
            AuthenticationEventType.SessionRevoked,
            AuthenticationOutcome.Success,
            session.UserId,
            ReasonCode: "sign_out"), cancellationToken);
        await auditService.RecordAsync(new AuthenticationAuditRecord(
            AuthenticationEventType.SignedOut,
            AuthenticationOutcome.Success,
            session.UserId), cancellationToken);
        return new SignOutResponse(true);
    }
}
