using System.Security.Cryptography;

namespace HardwareEcommerce.Domain.Rules;

public static class OtpRules
{
    public const int CodeLength = 6;
    public const int ExpiryMinutes = 10;
    public const int MaxFailedAttempts = 5;

    public static bool IsValidCodeFormat(string? code) =>
        code is not null && code.Length == CodeLength && code.All(char.IsAsciiDigit);

    public static string GenerateCode() =>
        RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

    public static DateTimeOffset CalculateExpiry(DateTimeOffset issuedAt, TimeSpan lifetime) =>
        issuedAt.Add(lifetime);
}
