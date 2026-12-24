using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace HardwareEcommerce.Infrastructure.Auditing;

public sealed class AuthenticationAuditService(
    IUnitOfWork unitOfWork,
    IRequestContext requestContext,
    IClock clock,
    ILogger<AuthenticationAuditService> logger) : IAuthenticationAuditService
{
    public async Task RecordAsync(AuthenticationAuditRecord record, CancellationToken cancellationToken = default)
    {
        var entity = AuthenticationEvent.Create(
            record.EventType,
            record.Outcome,
            clock.UtcNow,
            record.UserId,
            record.Email,
            record.ReasonCode,
            requestContext.IpAddress,
            requestContext.UserAgent);
        await unitOfWork.AuthenticationEvents.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        logger.LogInformation(
            "Authentication event {EventType} outcome={Outcome} reason={ReasonCode} userId={UserId}",
            record.EventType,
            record.Outcome,
            record.ReasonCode,
            record.UserId);
    }
}
