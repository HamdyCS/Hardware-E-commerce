using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Domain.Entities;

public class Otp
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public User? User { get; private set; }
    public OtpType Type { get; private set; }
    public string CodeHash { get; private set; } = string.Empty;
    public DateTimeOffset IssuedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public int FailedAttempts { get; private set; }
    public OtpStatus Status { get; private set; } = OtpStatus.Pending;
    public DateTimeOffset? UsedAt { get; private set; }
    public DateTimeOffset? SupersededAt { get; private set; }
    public DateTimeOffset? LockedAt { get; private set; }

    public static Otp Issue(Guid userId, OtpType type, string codeHash, DateTimeOffset now, DateTimeOffset expiresAt, Guid? id = null)
    {
        return new Otp
        {
            Id = id ?? Guid.NewGuid(),
            UserId = userId,
            Type = type,
            CodeHash = codeHash,
            IssuedAt = now,
            ExpiresAt = expiresAt,
            FailedAttempts = 0,
            Status = OtpStatus.Pending
        };
    }

    public bool IsUsable(DateTimeOffset now) => Status == OtpStatus.Pending && ExpiresAt > now;

    public void Supersede(DateTimeOffset now)
    {
        if (Status != OtpStatus.Pending)
        {
            return;
        }

        Status = OtpStatus.Superseded;
        SupersededAt = now;
    }

    public void Void(DateTimeOffset now)
    {
        if (Status != OtpStatus.Pending)
        {
            return;
        }

        Status = OtpStatus.Superseded;
        SupersededAt = now;
    }

    public void MarkUsed(DateTimeOffset now)
    {
        if (Status != OtpStatus.Pending)
        {
            return;
        }

        Status = OtpStatus.Used;
        UsedAt = now;
    }

    public void Expire(DateTimeOffset now)
    {
        if (Status != OtpStatus.Pending)
        {
            return;
        }

        Status = OtpStatus.Expired;
        UsedAt = null;
    }

    public bool RegisterFailedAttempt(DateTimeOffset now, int maxAttempts)
    {
        if (Status != OtpStatus.Pending)
        {
            return Status == OtpStatus.Locked;
        }

        FailedAttempts++;
        if (FailedAttempts >= maxAttempts)
        {
            Status = OtpStatus.Locked;
            LockedAt = now;
            return true;
        }

        return false;
    }
}
