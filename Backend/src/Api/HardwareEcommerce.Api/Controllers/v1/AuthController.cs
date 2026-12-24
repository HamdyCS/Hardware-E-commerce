using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Asp.Versioning;
using HardwareEcommerce.Api.Extensions;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Errors;
using HardwareEcommerce.Application.Features.Authentication.Commands.RefreshToken;
using HardwareEcommerce.Application.Features.Authentication.Commands.RegisterCustomer;
using HardwareEcommerce.Application.Features.Authentication.Commands.RequestPasswordReset;
using HardwareEcommerce.Application.Features.Authentication.Commands.ResendRegistrationVerification;
using HardwareEcommerce.Application.Features.Authentication.Commands.ResetPassword;
using HardwareEcommerce.Application.Features.Authentication.Commands.SignInEmailStep1;
using HardwareEcommerce.Application.Features.Authentication.Commands.SignInWithGoogle;
using HardwareEcommerce.Application.Features.Authentication.Commands.SignOut;
using HardwareEcommerce.Application.Features.Authentication.Commands.VerifyEmailSignInToken;
using HardwareEcommerce.Application.Features.Authentication.Commands.VerifyRegistrationEmail;
using HardwareEcommerce.Application.Features.Authentication.Queries.GetCheckoutEligibility;
using HardwareEcommerce.Application.Features.Authentication.Queries.GetCurrentUser;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Infrastructure.Authentication;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace HardwareEcommerce.Api.Controllers.v1;

public sealed record RegisterRequest(string FullName, string Email, string Password);
public sealed record VerifyRequest(string Email, string Code);
public sealed record ResendRequest(string Email);
public sealed record SignInEmailRequest(string Email, string Password);
public sealed record ForgotPasswordRequest(string Email);
public sealed record ResetPasswordRequest(string Email, string Code, string NewPassword);

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[EnableRateLimiting(RateLimitingExtensions.AuthIpPolicy)]
public sealed class AuthController(
    IMediator mediator,
    AuthCookieWriter cookieWriter,
    IAuthenticationAuditService auditService,
    IClock clock,
    IOptions<Application.Common.Options.AuthSecurityOptions> authOptions,
    IOptions<Application.Common.Options.GoogleAuthOptions> googleOptions) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new RegisterCustomerCommand(request.FullName, request.Email, request.Password),
            cancellationToken);
        return result.IsError
            ? result.Errors.ToProblemDetailsResult(HttpContext)
            : StatusCode(StatusCodes.Status202Accepted, result.Value);
    }

    [HttpPost("register/verify")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyRegistration(VerifyRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new VerifyRegistrationEmailCommand(request.Email, request.Code),
            cancellationToken);
        if (result.IsError)
        {
            return result.Errors.ToProblemDetailsResult(HttpContext);
        }

        WriteSessionCookies(result.Value.Session);
        return Ok(new { user = result.Value.User });
    }

    [HttpPost("register/resend")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendRegistration(ResendRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ResendRegistrationVerificationCommand(request.Email),
            cancellationToken);
        return result.IsError
            ? result.Errors.ToProblemDetailsResult(HttpContext)
            : StatusCode(StatusCodes.Status202Accepted, result.Value);
    }

    [HttpPost("sign-in/email")]
    [AllowAnonymous]
    public async Task<IActionResult> SignInEmail(SignInEmailRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new SignInEmailStep1Command(request.Email, request.Password),
            cancellationToken);
        return result.IsError
            ? result.Errors.ToProblemDetailsResult(HttpContext)
            : StatusCode(StatusCodes.Status202Accepted, result.Value);
    }

    [HttpPost("sign-in/email/verify")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyEmailSignIn(VerifyRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new VerifyEmailSignInTokenCommand(request.Email, request.Code),
            cancellationToken);
        if (result.IsError)
        {
            return result.Errors.ToProblemDetailsResult(HttpContext);
        }

        WriteSessionCookies(result.Value.Session);
        return Ok(new { user = result.Value.User });
    }

    [HttpPost("password/forgot")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new RequestPasswordResetCommand(request.Email),
            cancellationToken);
        return result.IsError
            ? result.Errors.ToProblemDetailsResult(HttpContext)
            : StatusCode(StatusCodes.Status202Accepted, result.Value);
    }

    [HttpPost("password/reset")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ResetPasswordCommand(request.Email, request.Code, request.NewPassword),
            cancellationToken);
        return result.IsError
            ? result.Errors.ToProblemDetailsResult(HttpContext)
            : Ok(result.Value);
    }

    [HttpGet("google/start")]
    [AllowAnonymous]
    public async Task<IActionResult> GoogleStart([FromQuery] string? returnUrl, CancellationToken cancellationToken)
    {
        var google = googleOptions.Value;
        if (string.IsNullOrWhiteSpace(google.ClientId) || string.IsNullOrWhiteSpace(google.ClientSecret))
        {
            return Redirect($"{FrontendBaseUrl()}/sign-in?authError=google_failed");
        }

        var safeReturnUrl = ReturnUrlSanitizer.Sanitize(returnUrl, "/");

        cookieWriter.WriteGoogleReturnCookie(Response, safeReturnUrl);
        await auditService.RecordAsync(new AuthenticationAuditRecord(
            AuthenticationEventType.GoogleSignInStarted,
            AuthenticationOutcome.Success,
            ReasonCode: returnUrl is null ? "default_return" : "explicit_return"), cancellationToken);

        var redirectUri = $"{Request.Scheme}://{Request.Host}/api/v1/auth/google/signin-callback";
        return Challenge(new AuthenticationProperties { RedirectUri = redirectUri }, GoogleDefaults.AuthenticationScheme);
    }

    [HttpGet("google/signin-callback")]
    [AllowAnonymous]
    public async Task<IActionResult> GoogleCallback(CancellationToken cancellationToken)
    {
        var frontend = FrontendBaseUrl();
        var authenticate = await HttpContext.AuthenticateAsync(GoogleAuthenticationExtensions.ExternalScheme);
        await HttpContext.SignOutAsync(GoogleAuthenticationExtensions.ExternalScheme);
        if (!authenticate.Succeeded || authenticate.Principal is null)
        {
            return Redirect($"{frontend}/sign-in?authError=google_failed");
        }

        var principal = authenticate.Principal;
        var sub = principal.FindFirstValue("sub")
                  ?? principal.FindFirstValue("nameidentifier")
                  ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);

        var email = principal.FindFirstValue("email")
                    ?? principal.FindFirstValue("emailaddress")
                    ?? principal.FindFirstValue(ClaimTypes.Email);

        var verified = principal.FindFirstValue("email_verified");
        var isVerified = string.Equals(verified, "true", StringComparison.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(sub))
        {
            return Redirect($"{frontend}/sign-in?authError=google_failed");
        }

        if (!isVerified || string.IsNullOrWhiteSpace(email))
        {
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.SignInWithGoogleFailed,
                AuthenticationOutcome.Failure,
                Email: email,
                ReasonCode: "google_unverified_email"), cancellationToken);
            return Redirect($"{frontend}/sign-in?authError=google_unverified_email");
        }

        var fullName = principal.FindFirstValue("name") ?? principal.FindFirstValue(ClaimTypes.Name);
        var result = await mediator.Send(
            new SignInWithGoogleCommand("Google", sub, email, true, fullName),
            cancellationToken);
        if (result.IsError)
        {
            const string authError = "google_failed";
            return Redirect($"{frontend}/sign-in?authError={authError}");
        }

        var storedReturn = cookieWriter.ReadGoogleReturnCookie(Request);
        cookieWriter.ClearGoogleReturnCookie(Response);

        var target = ReturnUrlSanitizer.Sanitize(storedReturn, "/account");
        WriteSessionCookies(result.Value.Session);
        return Redirect($"{frontend}{target}");
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies[AuthCookieWriter.RefreshCookie];
        var result = await mediator.Send(new RefreshTokenCommand(refreshToken), cancellationToken);
        if (result.IsError)
        {
            cookieWriter.ClearAuthCookies(Response);
            return result.Errors.ToProblemDetailsResult(HttpContext);
        }

        WriteSessionCookies(result.Value.Session);
        return Ok(new { user = result.Value.User });
    }

    [HttpPost("sign-out")]
    [AllowAnonymous]
    public async Task<IActionResult> SignOut(CancellationToken cancellationToken)
    {
        Guid? sessionId = null;
        if (User.Identity?.IsAuthenticated == true &&
            Guid.TryParse(User.FindFirstValue("sid"), out var sid))
        {
            sessionId = sid;
        }

        var refreshToken = Request.Cookies[AuthCookieWriter.RefreshCookie];
        try
        {
            await mediator.Send(new SignOutCommand(sessionId, refreshToken), cancellationToken);
        }
        finally
        {
            cookieWriter.ClearAuthCookies(Response);
        }

        return NoContent();
    }

    [HttpGet("me")]
    [Authorize(Policy = "CustomerOnly")]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        if (!TryGetPrincipalIds(out var userId, out var sessionId))
        {
            return AuthErrors.SessionInvalid().ToProblemDetailsResult(HttpContext);
        }

        var result = await mediator.Send(new GetCurrentUserQuery(userId, sessionId), cancellationToken);
        return result.IsError
            ? result.Errors.ToProblemDetailsResult(HttpContext)
            : Ok(result.Value);
    }

    [HttpGet("checkout-eligibility")]
    [Authorize(Policy = "CustomerOnly")]
    public async Task<IActionResult> CheckoutEligibility(CancellationToken cancellationToken)
    {
        if (!TryGetPrincipalIds(out var userId, out _))
        {
            return AuthErrors.SessionInvalid().ToProblemDetailsResult(HttpContext);
        }

        var result = await mediator.Send(new GetCheckoutEligibilityQuery(userId), cancellationToken);
        return result.IsError
            ? result.Errors.ToProblemDetailsResult(HttpContext)
            : Ok(result.Value);
    }

    private void WriteSessionCookies(Application.Features.Authentication.Common.SessionIssueResult session)
    {
        cookieWriter.WriteAuthCookies(
            Response,
            session.AccessToken,
            session.AccessTokenExpiresAt,
            session.RefreshToken,
            session.RefreshTokenExpiresAt,
            clock.UtcNow);
    }

    private bool TryGetPrincipalIds(out Guid userId, out Guid sessionId)
    {
        userId = Guid.Empty;
        sessionId = Guid.Empty;
        return Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out userId) &&
               Guid.TryParse(User.FindFirstValue("sid"), out sessionId);
    }

    private string FrontendBaseUrl()
    {
        var configured = authOptions.Value.FrontendBaseUrl;
        return string.IsNullOrWhiteSpace(configured) ? "http://localhost:5173" : configured.TrimEnd('/');
    }
}

public static class ReturnUrlSanitizer
{
    public static string Sanitize(string? value, string fallback)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return fallback;
        }

        var trimmed = value.Trim();
        if (!trimmed.StartsWith('/') ||
            trimmed.StartsWith("//", StringComparison.Ordinal) ||
            trimmed.Contains('\\') ||
            trimmed.Any(char.IsControl))
        {
            return fallback;
        }

        return trimmed;
    }
}
