using System.Security.Cryptography;
using System.Text;

namespace HardwareEcommerce.Application.Common.Security;

public static class Hashing
{
    public static string Sha256Hex(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public static string EmailHash(string normalizedEmail) => Sha256Hex(normalizedEmail);

    public static string RandomToken(int bytes = 32)
    {
        var data = RandomNumberGenerator.GetBytes(bytes);
        return Convert.ToBase64String(data).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }
}
