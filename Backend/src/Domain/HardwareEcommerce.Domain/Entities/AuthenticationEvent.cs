using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Domain.Entities;

public class AuthenticationEvent
{
    public long Id { get; private set; }
    public Guid? UserId { get; private set; }
    public User? User { get; private set; }
    public string? Email { get; private set; }
    public AuthenticationEventType EventType { get; private set; }
    public AuthenticationOutcome Outcome { get; private set; }
    public string? ReasonCode { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }

    public static AuthenticationEvent Create(
        AuthenticationEventType eventType,
        AuthenticationOutcome outcome,
        DateTimeOffset occurredAt,
        Guid? userId = null,
        string? email = null,
        string? reasonCode = null,
        string? ipAddress = null,
        string? userAgent = null)
    {
        return new AuthenticationEvent
        {
            UserId = userId,
            Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant(),
            EventType = eventType,
            Outcome = outcome,
            ReasonCode = Truncate(reasonCode, 100),
            OccurredAt = occurredAt,
            IpAddress = Truncate(ipAddress, 45),
            UserAgent = Truncate(userAgent, 512)
        };
    }

    private static string? Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        return value.Length <= maxLength ? value : value[..maxLength];
    }
}
