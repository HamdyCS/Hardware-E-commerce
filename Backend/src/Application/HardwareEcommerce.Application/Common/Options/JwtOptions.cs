namespace HardwareEcommerce.Application.Common.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "HardwareEcommerce.Api";
    public string Audience { get; set; } = "HardwareEcommerce.Frontend";
    public string SigningKey { get; set; } = string.Empty;
    public int AccessTokenMinutes { get; set; } = 15;
}
