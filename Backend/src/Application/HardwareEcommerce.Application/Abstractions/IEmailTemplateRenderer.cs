namespace HardwareEcommerce.Application.Abstractions;

public enum EmailTemplateKind
{
    VerifyEmail = 1,
    EmailSignIn = 2,
    ResetPassword = 3,
    GoogleOnlyNotice = 4
}

public sealed record RenderedEmail(string Subject, string HtmlBody, string TextBody);

public interface IEmailTemplateRenderer
{
    RenderedEmail Render(EmailTemplateKind kind, string locale, string? fullName, string? code, int expiryMinutes);
}
