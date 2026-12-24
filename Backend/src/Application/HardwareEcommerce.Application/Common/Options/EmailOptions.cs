namespace HardwareEcommerce.Application.Common.Options;

public sealed class EmailOptions
{
    public const string SectionName = "Email";

    public bool UseDevMailbox { get; set; }
    public string DevMailboxPath { get; set; } = "dev-mailbox";
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = 587;
    public bool UseStartTls { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromAddress { get; set; } = "no-reply@hardwareeg.local";
    public string FromName { get; set; } = "HardwareEG";
}
