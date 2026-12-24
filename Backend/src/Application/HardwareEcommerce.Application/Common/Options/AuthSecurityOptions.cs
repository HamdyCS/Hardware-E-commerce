namespace HardwareEcommerce.Application.Common.Options;

public sealed class AuthSecurityOptions
{
    public const string SectionName = "Auth";

    public int CodeExpiryMinutes { get; set; } = 10;
    public int MaxCodeAttempts { get; set; } = 5;
    public int IssuanceLimit { get; set; } = 3;
    public int IssuanceWindowMinutes { get; set; } = 15;
    public int SignInFailureLimit { get; set; } = 5;
    public int SignInFailureWindowMinutes { get; set; } = 15;
    public int PasswordMinLength { get; set; } = 8;
    public int PasswordMaxLength { get; set; } = 128;
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshWindowDays { get; set; } = 30;
    public string FrontendBaseUrl { get; set; } = "http://localhost:5173";
    public string[] AllowedOrigins { get; set; } = ["http://localhost:5173"];
    public string CodePepper { get; set; } = string.Empty;
}
