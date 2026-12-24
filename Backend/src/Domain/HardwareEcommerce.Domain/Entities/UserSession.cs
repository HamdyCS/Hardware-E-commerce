using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Domain.Entities;

public class UserSession
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public User? User { get; private set; }
    public AuthenticationMethod AuthenticationMethod { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? LastRefreshedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public string? RevocationReason { get; private set; }
    public string? InitialIp { get; private set; }
    public string? UserAgent { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static UserSession Create(
        Guid userId,
        AuthenticationMethod method,
        DateTimeOffset now,
        TimeSpan rollingWindow,
        string? ipAddress = null,
        string? userAgent = null,
        Guid? id = null)
    {
        return new UserSession
        {
            Id = id ?? Guid.NewGuid(),
            UserId = userId,
            AuthenticationMethod = method,
            CreatedAt = now,
            ExpiresAt = now.Add(rollingWindow),
            InitialIp = Truncate(ipAddress, 45),
            UserAgent = Truncate(userAgent, 512)
        };
    }

    public bool IsActive(DateTimeOffset now) => RevokedAt is null && ExpiresAt > now;

    public void Revoke(DateTimeOffset now, string reason)
    {
        if (RevokedAt is not null)
        {
            return;
        }

        RevokedAt = now;
        RevocationReason = Truncate(reason, 50);
    }

    public void Rotate(DateTimeOffset now, TimeSpan rollingWindow)
    {
        LastRefreshedAt = now;
        ExpiresAt = now.Add(rollingWindow);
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
