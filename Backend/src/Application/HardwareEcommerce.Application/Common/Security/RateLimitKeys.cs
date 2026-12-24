using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Application.Common.Security;

public static class RateLimitKeys
{
    public static string Token(OtpType type, string normalizedEmail) =>
        $"rl:token:{type}:{Hashing.EmailHash(normalizedEmail)}";

    public static string SignInEmail(string normalizedEmail) =>
        $"rl:signin:email:{Hashing.EmailHash(normalizedEmail)}";

    public static string SignInIp(string? ipAddress) =>
        $"rl:signin:ip:{(string.IsNullOrWhiteSpace(ipAddress) ? "unknown" : ipAddress)}";
}
