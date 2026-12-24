using ErrorOr;
using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Application.Abstractions;

public sealed record AuthenticationAuditRecord(
    AuthenticationEventType EventType,
    AuthenticationOutcome Outcome,
    Guid? UserId = null,
    string? Email = null,
    string? ReasonCode = null);

public interface IAuthenticationAuditService
{
    Task RecordAsync(AuthenticationAuditRecord record, CancellationToken cancellationToken = default);
}

public interface ICheckoutEligibilityGuard
{
    Task<ErrorOr<Success>> EnsureCanCheckoutAsync(Guid customerId, CancellationToken cancellationToken = default);
}
