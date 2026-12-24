namespace HardwareEcommerce.Application.Abstractions;

public interface IRequestContext
{
    string? IpAddress { get; }
    string? UserAgent { get; }
    string AcceptLanguage { get; }
    string? Origin { get; }
    string Locale { get; }
}
