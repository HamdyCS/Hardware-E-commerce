using Microsoft.AspNetCore.Identity;

namespace HardwareEcommerce.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public User()
    {
        Id = Guid.NewGuid();
        SecurityStamp = Guid.NewGuid().ToString("N");
        LockoutEnabled = false;
        TwoFactorEnabled = false;
    }

    public string FullName { get; private set; } = string.Empty;
    public Enums.UserRole Role { get; private set; } = Enums.UserRole.Customer;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    public DateTimeOffset? LastSignInAt { get; private set; }

    public static User CreateCustomer(string fullName, string normalizedEmail, DateTimeOffset now, Guid? id = null)
    {
        return new User
        {
            Id = id ?? Guid.NewGuid(),
            FullName = fullName.Trim(),
            Email = normalizedEmail,
            UserName = normalizedEmail,
            NormalizedEmail = normalizedEmail.ToUpperInvariant(),
            NormalizedUserName = normalizedEmail.ToUpperInvariant(),
            Role = Enums.UserRole.Customer,
            EmailConfirmed = false,
            PhoneNumber = null,
            PhoneNumberConfirmed = false,
            LockoutEnabled = false,
            TwoFactorEnabled = false,
            CreatedAt = now
        };
    }

    public void Activate(DateTimeOffset now)
    {
        EmailConfirmed = true;
        UpdatedAt = now;
    }

    public void UpdatePendingRegistration(string fullName, DateTimeOffset now)
    {
        FullName = fullName.Trim();
        UpdatedAt = now;
    }

    public void RecordSignIn(DateTimeOffset now)
    {
        LastSignInAt = now;
    }

    public void SetPhoneNumber(string? phoneNumber, DateTimeOffset now)
    {
        PhoneNumber = phoneNumber;
        PhoneNumberConfirmed = false;
        UpdatedAt = now;
    }
}
