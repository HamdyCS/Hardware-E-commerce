using System.Text;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace HardwareEcommerce.Infrastructure.Email;

public sealed class DevMailboxEmailSender(IOptions<EmailOptions> options, IHostEnvironment environment) : IEmailSender
{
    private readonly EmailOptions _options = options.Value;

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        var root = Path.IsPathRooted(_options.DevMailboxPath)
            ? _options.DevMailboxPath
            : Path.Combine(environment.ContentRootPath, _options.DevMailboxPath);
        Directory.CreateDirectory(root);
        var stamp = DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss");
        var id = Guid.NewGuid().ToString("N")[..8];
        var baseName = Path.Combine(root, $"{stamp}-{id}");

        var eml = new StringBuilder()
            .AppendLine($"To: {message.To}")
            .AppendLine("From: no-reply@hardwareeg.local")
            .AppendLine($"Subject: {message.Subject}")
            .AppendLine("Content-Type: text/plain; charset=utf-8")
            .AppendLine()
            .AppendLine(message.TextBody)
            .ToString();
        await File.WriteAllTextAsync(baseName + ".eml", eml, new UTF8Encoding(false), cancellationToken);
        await File.WriteAllTextAsync(baseName + ".html", message.HtmlBody, new UTF8Encoding(false), cancellationToken);
    }
}
