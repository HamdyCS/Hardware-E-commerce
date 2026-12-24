using System.Text.RegularExpressions;

namespace HardwareEcommerce.Domain.ValueObjects;

public readonly partial record struct EgyptianPhoneNumber
{
    public EgyptianPhoneNumber(string value)
    {
        Value = value;
    }

    public string Value { get; }

    [GeneratedRegex(@"^01[0125][0-9]{8}$")]
    private static partial Regex LocalRegex();

    [GeneratedRegex(@"^\+201[0125][0-9]{8}$")]
    private static partial Regex InternationalRegex();

    public static bool TryParse(string? input, out EgyptianPhoneNumber phone)
    {
        phone = default;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var trimmed = input.Trim();
        if (LocalRegex().IsMatch(trimmed))
        {
            phone = new EgyptianPhoneNumber("+20" + trimmed[1..]);
            return true;
        }

        if (InternationalRegex().IsMatch(trimmed))
        {
            phone = new EgyptianPhoneNumber(trimmed);
            return true;
        }

        return false;
    }

    public static EgyptianPhoneNumber Parse(string input)
    {
        if (!TryParse(input, out var phone))
        {
            throw new ArgumentException("Invalid Egyptian mobile phone number.", nameof(input));
        }

        return phone;
    }

    public override string ToString() => Value;
}
