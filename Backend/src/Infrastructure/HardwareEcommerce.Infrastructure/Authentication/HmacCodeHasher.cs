using System.Security.Cryptography;
using System.Text;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Options;
using HardwareEcommerce.Domain.Enums;
using Microsoft.Extensions.Options;

namespace HardwareEcommerce.Infrastructure.Authentication;

public sealed class HmacCodeHasher(IOptions<AuthSecurityOptions> options) : ICodeHasher
{
    private readonly byte[] _key = Encoding.UTF8.GetBytes(
        string.IsNullOrWhiteSpace(options.Value.CodePepper) ? "development-only-code-pepper" : options.Value.CodePepper);

    public string Hash(OtpType type, Guid userId, string code)
    {
        var payload = $"{type}:{userId}:{code}";
        using var hmac = new HMACSHA256(_key);
        return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
    }

    public bool Verify(OtpType type, Guid userId, string code, string hash)
    {
        var expected = Hash(type, userId, code);
        var a = Encoding.UTF8.GetBytes(expected);
        var b = Encoding.UTF8.GetBytes(hash);
        return a.Length == b.Length && CryptographicOperations.FixedTimeEquals(a, b);
    }
}
