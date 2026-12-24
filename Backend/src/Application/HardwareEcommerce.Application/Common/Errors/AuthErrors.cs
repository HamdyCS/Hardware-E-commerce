using ErrorOr;

namespace HardwareEcommerce.Application.Common.Errors;

public static class AuthErrors
{
    public static Error Validation(IEnumerable<(string Field, string Message)> errors)
    {
        var list = errors.Select(e => Error.Validation(
            "validation_failed",
            e.Message,
            new Dictionary<string, object> { ["field"] = e.Field })).ToList();
        return list.Count == 1 ? list[0] : Error.Validation(
            "validation_failed",
            "One or more validation errors occurred.",
            new Dictionary<string, object> { ["errors"] = list });
    }

    public static Error InvalidCredentials() => Error.Unauthorized(
        "invalid_credentials", "The email or password is incorrect.");

    public static Error EmailInUse() => Error.Conflict(
        "email_in_use", "An account with this email already exists.");

    public static Error RateLimited(int retryAfterSeconds) => Error.Failure(
        "rate_limited",
        "Too many requests. Please wait before trying again.",
        new Dictionary<string, object> { ["retryAfterSeconds"] = Math.Max(1, retryAfterSeconds) });

    public static Error EmailDeliveryFailed() => Error.Failure(
        "email_delivery_failed", "We couldn't send the email. Please try again.");

    public static Error CodeInvalid() => Error.Validation(
        "code_invalid", "The code is invalid. Request a new code and try again.");

    public static Error CodeExpired() => Error.Validation(
        "code_expired", "The code has expired. Request a new code and try again.");

    public static Error CodeLocked() => Error.Validation(
        "code_locked", "Too many wrong attempts. Request a new code and try again.");

    public static Error SessionInvalid() => Error.Unauthorized(
        "session_invalid", "Your session is invalid or has expired.");

    public static Error GoogleUnverified() => Error.Unauthorized(
        "google_unverified_email", "Google did not confirm a verified email address.");

    public static Error GoogleFailed() => Error.Unauthorized(
        "google_failed", "Google sign-in could not be completed.");

    public static Error Forbidden(string code = "forbidden") => Error.Forbidden(
        code, "You do not have permission to perform this action.");

    public static Error PhoneRequired() => Error.Forbidden(
        "phone_required", "Add a valid Egyptian mobile phone number before ordering.");

    public static Error AccountInactive() => Error.Forbidden(
        "account_inactive", "This account is not active.");
}
