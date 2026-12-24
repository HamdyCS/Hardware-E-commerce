using System.Net;
using System.Reflection;
using System.Text;
using HardwareEcommerce.Application.Abstractions;

namespace HardwareEcommerce.Infrastructure.Email;

public sealed class EmailTemplateRenderer : IEmailTemplateRenderer
{
    private static readonly IReadOnlyDictionary<string, string> Subjects = new Dictionary<string, string>
    {
        ["en:VerifyEmail"] = "Your HardwareEG verification code",
        ["ar:VerifyEmail"] = "كود تأكيد الحساب من HardwareEG",
        ["en:EmailSignIn"] = "Your HardwareEG sign-in code",
        ["ar:EmailSignIn"] = "كود تسجيل الدخول من HardwareEG",
        ["en:ResetPassword"] = "Reset your HardwareEG password",
        ["ar:ResetPassword"] = "إعادة تعيين كلمة المرور لحسابك في HardwareEG",
        ["en:GoogleOnlyNotice"] = "Continue signing in with Google",
        ["ar:GoogleOnlyNotice"] = "كمّل تسجيل الدخول باستخدام Google"
    };

    public RenderedEmail Render(EmailTemplateKind kind, string locale, string? fullName, string? code, int expiryMinutes)
    {
        var lang = string.Equals(locale, "ar", StringComparison.OrdinalIgnoreCase) ? "ar" : "en";
        var name = string.IsNullOrWhiteSpace(fullName) ? (lang == "ar" ? "عميلنا العزيز" : "there") : fullName.Trim();
        var html = LoadTemplate(lang, kind, "html")
            .Replace("{{FULL_NAME}}", WebUtility.HtmlEncode(name))
            .Replace("{{CODE}}", WebUtility.HtmlEncode(code ?? string.Empty))
            .Replace("{{EXPIRY_MINUTES}}", expiryMinutes.ToString())
            .Replace("{{DIR}}", lang == "ar" ? "rtl" : "ltr")
            .Replace("{{LANG}}", lang);
        var text = LoadTemplate(lang, kind, "txt")
            .Replace("{{FULL_NAME}}", name)
            .Replace("{{CODE}}", code ?? string.Empty)
            .Replace("{{EXPIRY_MINUTES}}", expiryMinutes.ToString());
        return new RenderedEmail(Subjects[$"{lang}:{kind}"], html, text);
    }

    private static string LoadTemplate(string lang, EmailTemplateKind kind, string extension)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var suffix = $"Email.Templates.{lang}.{kind}.{extension}";
        var resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));
        if (resourceName is null)
        {
            throw new InvalidOperationException($"Email template not found: {suffix}");
        }

        using var stream = assembly.GetManifestResourceStream(resourceName)!;
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }
}
