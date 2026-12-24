using System.Reflection;
using System.Text.RegularExpressions;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;

namespace HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;

public static partial class TestUtils
{
    public static User WithRole(User user, UserRole role)
    {
        typeof(User)
            .GetProperty(nameof(User.Role), BindingFlags.Public | BindingFlags.Instance)!
            .SetValue(user, role);
        return user;
    }

    public static User WithGoogleLogin(this User user, string providerKey, string provider = "Google")
    {
        _ = provider;
        _ = providerKey;
        return user;
    }

    [GeneratedRegex(@"(?<!\d)\d{6}(?!\d)")]
    private static partial Regex SixDigitRegex();

    public static string ExtractCode(string text)
    {
        var match = SixDigitRegex().Match(text);
        Assert.True(match.Success, $"Expected a 6-digit code in: {text}");
        return match.Value;
    }

    public static void AssertContainsNoSecret(IEnumerable<string> values, params string[] secrets)
    {
        foreach (var value in values)
        {
            foreach (var secret in secrets.Where(s => !string.IsNullOrWhiteSpace(s)))
            {
                Assert.DoesNotContain(secret, value, StringComparison.Ordinal);
            }
        }
    }
}
