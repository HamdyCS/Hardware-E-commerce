using System.Net.Mail;

namespace HardwareEcommerce.Domain.ValueObjects;

public readonly record struct NormalizedEmail
{
    public const int MaxLength = 320;

    public NormalizedEmail(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static bool TryParse(string? input, out NormalizedEmail email)
    {
        email = default;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var normalized = input.Trim().ToLowerInvariant();
        if (normalized.Length > MaxLength || normalized.Any(char.IsWhiteSpace))
        {
            return false;
        }

        try
        {
            var address = new MailAddress(normalized);
            if (!string.Equals(address.Address, normalized, StringComparison.Ordinal) ||
                !normalized.Contains('@') ||
                normalized.StartsWith('@') ||
                normalized.EndsWith('@') ||
                !normalized[(normalized.LastIndexOf('@') + 1)..].Contains('.'))
            {
                return false;
            }
        }
        catch (FormatException)
        {
            return false;
        }

        email = new NormalizedEmail(normalized);
        return true;
    }

    public static NormalizedEmail Parse(string input)
    {
        if (!TryParse(input, out var email))
        {
            throw new ArgumentException("Invalid email address.", nameof(input));
        }

        return email;
    }

    public override string ToString() => Value;
}
