namespace HardwareEcommerce.Domain.Entities;

public class SessionRefreshToken
{
    public Guid Id { get; private set; }
    public Guid SessionId { get; private set; }
    public UserSession? Session { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? RotatedAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public Guid? ReplacedByTokenId { get; private set; }
    public SessionRefreshToken? ReplacedByToken { get; private set; }

    public static SessionRefreshToken Issue(
        Guid sessionId,
        string tokenHash,
        DateTimeOffset now,
        DateTimeOffset expiresAt,
        Guid? id = null)
    {
        return new SessionRefreshToken
        {
            Id = id ?? Guid.NewGuid(),
            SessionId = sessionId,
            TokenHash = tokenHash,
            CreatedAt = now,
            ExpiresAt = expiresAt
        };
    }

    public bool IsCurrent(DateTimeOffset now) =>
        RotatedAt is null && RevokedAt is null && ExpiresAt > now;

    public void MarkRotated(DateTimeOffset now)
    {
        if (RotatedAt is null && RevokedAt is null)
        {
            RotatedAt = now;
        }
    }

    public void MarkRevoked(DateTimeOffset now)
    {
        if (RevokedAt is null)
        {
            RevokedAt = now;
        }
    }

    public void LinkReplacement(Guid replacementId)
    {
        ReplacedByTokenId = replacementId;
    }
}
