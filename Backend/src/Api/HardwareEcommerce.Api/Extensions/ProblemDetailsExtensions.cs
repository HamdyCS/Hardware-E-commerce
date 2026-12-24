using System.Globalization;
using ErrorOr;
using Microsoft.AspNetCore.Mvc;

namespace HardwareEcommerce.Api.Extensions;

public static class ProblemDetailsExtensions
{
    private static readonly Dictionary<string, (int Status, string Title, string Type)> Map = new(StringComparer.OrdinalIgnoreCase)
    {
        ["validation_failed"] = (400, "Validation failed", "validation-failed"),
        ["code_invalid"] = (400, "Invalid verification code", "code-invalid"),
        ["code_expired"] = (400, "Verification code expired", "code-expired"),
        ["code_locked"] = (400, "Verification code locked", "code-locked"),
        ["invalid_credentials"] = (401, "Invalid email or password", "invalid-credentials"),
        ["session_invalid"] = (401, "Authentication required", "session-invalid"),
        ["unauthenticated"] = (401, "Authentication required", "unauthenticated"),
        ["google_unverified_email"] = (401, "Google email not verified", "google-unverified-email"),
        ["google_failed"] = (401, "Google sign-in failed", "google-failed"),
        ["forbidden"] = (403, "Forbidden", "forbidden"),
        ["phone_required"] = (403, "Phone number required", "phone-required"),
        ["account_inactive"] = (403, "Account inactive", "account-inactive"),
        ["csrf_origin_mismatch"] = (403, "Origin not allowed", "csrf-origin-mismatch"),
        ["email_in_use"] = (409, "Email already registered", "email-in-use"),
        ["rate_limited"] = (429, "Too many requests", "rate-limited"),
        ["email_delivery_failed"] = (500, "Email delivery failed", "email-delivery-failed")
    };

    public static IActionResult ToProblemDetailsResult(this Error error, HttpContext? context = null)
    {
        return ToProblemDetailsResult([error], context);
    }

    public static IActionResult ToProblemDetailsResult(this List<Error> errors, HttpContext? context = null)
    {
        var first = errors.Count > 0
            ? errors[0]
            : Error.Failure("unexpected_error", "An unexpected error occurred.");
        var code = string.IsNullOrWhiteSpace(first.Code) ? "unexpected_error" : first.Code;
        var (status, title, typeSlug) = Map.TryGetValue(code, out var mapped)
            ? mapped
            : (500, "Unexpected error", "unexpected-error");

        var problem = new ProblemDetails
        {
            Type = $"https://hardwareeg.local/problems/{typeSlug}",
            Title = title,
            Status = status,
            Detail = code == "unexpected_error" ? "An unexpected error occurred." : first.Description,
            Instance = context?.Request.Path.Value
        };
        problem.Extensions["code"] = code;

        if (status == 429)
        {
            var seconds = 60;
            if (first.Metadata is not null &&
                first.Metadata.TryGetValue("retryAfterSeconds", out var raw) &&
                int.TryParse(Convert.ToString(raw, CultureInfo.InvariantCulture), out var parsed) &&
                parsed > 0)
            {
                seconds = parsed;
            }

            if (context is not null)
            {
                context.Response.Headers["Retry-After"] = seconds.ToString(CultureInfo.InvariantCulture);
            }
        }

        if (code == "validation_failed")
        {
            var fieldErrors = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            var flattened = new List<Error>();
            foreach (var error in errors)
            {
                if (error.Metadata is not null &&
                    error.Metadata.TryGetValue("errors", out var nested) &&
                    nested is IEnumerable<Error> nestedErrors)
                {
                    flattened.AddRange(nestedErrors);
                }
                else
                {
                    flattened.Add(error);
                }
            }

            foreach (var error in flattened)
            {
                var field = "form";
                if (error.Metadata is not null &&
                    error.Metadata.TryGetValue("field", out var rawField) &&
                    rawField is not null)
                {
                    field = rawField.ToString() ?? "form";
                }

                if (!fieldErrors.TryGetValue(field, out var messages))
                {
                    messages = [];
                    fieldErrors[field] = messages;
                }

                if (!messages.Contains(error.Description))
                {
                    messages.Add(error.Description);
                }
            }

            problem.Extensions["errors"] = fieldErrors;
        }

        return new ObjectResult(problem)
        {
            StatusCode = status,
            ContentTypes = { "application/problem+json" }
        };
    }
}
