using ErrorOr;
using FluentValidation;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Errors;
using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Application.Common.Options;
using HardwareEcommerce.Application.Common.Security;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace HardwareEcommerce.Application.Features.Authentication.Commands.SignInEmailStep1;

public sealed record SignInEmailStep1Command(string Email, string Password) : IRequest<ErrorOr<SignInEmailStep1Response>>;

public sealed record SignInEmailStep1Response(string Status, int ExpiresInSeconds);

public sealed class SignInEmailStep1Validator : AbstractValidator<SignInEmailStep1Command>
{
    public SignInEmailStep1Validator()
    {
        RuleFor(x => x.Email).Must(email => NormalizedEmail.TryParse(email, out _))
            .WithErrorCode("validation_failed").WithMessage("Enter a valid email address.").OverridePropertyName("email");
        RuleFor(x => x.Password).NotEmpty()
            .WithErrorCode("validation_failed").WithMessage("Enter your password.").OverridePropertyName("password");
    }
}

public sealed class SignInEmailStep1Handler(
    UserManager<User> userManager,
    IUnitOfWork unitOfWork,
    OtpService otpService,
    AuthEmailHelper emailHelper,
    IRateLimiter rateLimiter,
    IRequestContext requestContext,
    IAuthenticationAuditService auditService,
    IOptions<AuthSecurityOptions> options) : IRequestHandler<SignInEmailStep1Command, ErrorOr<SignInEmailStep1Response>>
{
    private readonly AuthSecurityOptions _options = options.Value;

    public async Task<ErrorOr<SignInEmailStep1Response>> Handle(
        SignInEmailStep1Command request,
        CancellationToken cancellationToken)
    {
        NormalizedEmail.TryParse(request.Email, out var parsed);
        var email = parsed.Value;
        var emailHash = Hashing.EmailHash(email);
        var emailKey = RateLimitKeys.SignInEmail(email);
        var ipKey = RateLimitKeys.SignInIp(requestContext.IpAddress);
        var window = TimeSpan.FromMinutes(_options.SignInFailureWindowMinutes);
        var limit = _options.SignInFailureLimit;

        RateLimitResult emailStatus;
        RateLimitResult ipStatus;
        try
        {
            emailStatus = await rateLimiter.GetAsync(emailKey, limit, window, cancellationToken);
            ipStatus = await rateLimiter.GetAsync(ipKey, limit, window, cancellationToken);
        }
        catch (Exception)
        {
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.SignInStep1RateLimited,
                AuthenticationOutcome.Blocked,
                Email: email,
                ReasonCode: "rate_limit_unavailable"), cancellationToken);
            return AuthErrors.RateLimited(_options.SignInFailureWindowMinutes * 60);
        }

        if (emailStatus.Count >= limit || ipStatus.Count >= limit)
        {
            var retryAfter = Math.Max(
                emailStatus.Count >= limit ? emailStatus.RetryAfter.TotalSeconds : 0,
                ipStatus.Count >= limit ? ipStatus.RetryAfter.TotalSeconds : 0);
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.SignInStep1RateLimited,
                AuthenticationOutcome.Blocked,
                Email: email,
                ReasonCode: "rate_limited"), cancellationToken);
            return AuthErrors.RateLimited((int)Math.Ceiling(retryAfter > 0 ? retryAfter : window.TotalSeconds));
        }

        var user = await userManager.FindByEmailAsync(email);
        var credentialsValid = user is not null &&
                              user.Role == UserRole.Customer &&
                              user.EmailConfirmed &&
                              !string.IsNullOrEmpty(user.PasswordHash) &&
                              await userManager.CheckPasswordAsync(user, request.Password);

        if (!credentialsValid)
        {
            await IncrementFailureAsync(emailKey, ipKey, limit, window, cancellationToken);
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.SignInStep1Failed,
                AuthenticationOutcome.Failure,
                user?.Id,
                email,
                "invalid_credentials"), cancellationToken);
            return AuthErrors.InvalidCredentials();
        }

        await rateLimiter.ResetAsync(emailKey, cancellationToken);
        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var (otp, code) = await otpService.IssueAsync(user!, OtpType.EmailSignIn, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            try
            {
                await emailHelper.SendOtpAsync(user!, OtpType.EmailSignIn, code, _options.CodeExpiryMinutes, cancellationToken);
            }
            catch (Exception)
            {
                otp.Void(DateTimeOffset.UtcNow);
                unitOfWork.Otps.Update(otp);
                await unitOfWork.SaveChangesAsync(cancellationToken);
                await otpService.RemoveCacheAsync(OtpType.EmailSignIn, email, cancellationToken);
                await unitOfWork.CommitTransactionAsync(cancellationToken);
                await auditService.RecordAsync(new AuthenticationAuditRecord(
                    AuthenticationEventType.EmailDeliveryFailed,
                    AuthenticationOutcome.Failure,
                    user!.Id,
                    email,
                    "email_delivery_failed"), cancellationToken);
                return AuthErrors.EmailDeliveryFailed();
            }

            await unitOfWork.CommitTransactionAsync(cancellationToken);
            await otpService.CacheIssuedAsync(otp, email, cancellationToken);
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.SignInStep1Succeeded,
                AuthenticationOutcome.Success,
                user!.Id,
                email), cancellationToken);
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.SignInTokenIssued,
                AuthenticationOutcome.Success,
                user.Id,
                email,
                "email_sign_in"), cancellationToken);
            return new SignInEmailStep1Response("token_sent", _options.CodeExpiryMinutes * 60);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    private async Task IncrementFailureAsync(
        string emailKey,
        string ipKey,
        int limit,
        TimeSpan window,
        CancellationToken cancellationToken)
    {
        try
        {
            await rateLimiter.IncrementAsync(emailKey, limit, window, cancellationToken);
            await rateLimiter.IncrementAsync(ipKey, limit, window, cancellationToken);
        }
        catch
        {
            // Rate limiter failures are handled fail-closed at the pre-check; the failed attempt remains an error.
        }
    }
}
