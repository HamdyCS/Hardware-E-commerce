using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace HardwareEcommerce.Application.Features.Authentication.Common;

public sealed class AuthEmailHelper(
    IEmailTemplateRenderer renderer,
    IEmailSender sender,
    IRequestContext requestContext,
    ILogger<AuthEmailHelper> logger)
{
    public Task SendOtpAsync(User user, OtpType type, string code, int expiryMinutes, CancellationToken cancellationToken = default)
    {
        var kind = type switch
        {
            OtpType.VerifyEmail => EmailTemplateKind.VerifyEmail,
            OtpType.EmailSignIn => EmailTemplateKind.EmailSignIn,
            OtpType.ResetPassword => EmailTemplateKind.ResetPassword,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };

        var rendered = renderer.Render(kind, requestContext.Locale, user.FullName, code, expiryMinutes);
        return SendAsync(new EmailMessage(user.Email ?? string.Empty, user.FullName, rendered.Subject, rendered.HtmlBody, rendered.TextBody), cancellationToken);
    }

    public Task SendGoogleOnlyNoticeAsync(User user, CancellationToken cancellationToken = default)
    {
        var rendered = renderer.Render(EmailTemplateKind.GoogleOnlyNotice, requestContext.Locale, user.FullName, null, 0);
        return SendAsync(new EmailMessage(user.Email ?? string.Empty, user.FullName, rendered.Subject, rendered.HtmlBody, rendered.TextBody), cancellationToken);
    }

    private async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await sender.SendAsync(message, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Email delivery failed for template recipient");
            throw;
        }
    }
}
