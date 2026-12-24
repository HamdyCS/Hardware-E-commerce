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

namespace HardwareEcommerce.Application.Features.Authentication.Commands.RequestPasswordReset;

public sealed record RequestPasswordResetCommand(string Email) : IRequest<ErrorOr<RequestPasswordResetResponse>>;

public sealed record RequestPasswordResetResponse(string Status);

public sealed class RequestPasswordResetValidator : AbstractValidator<RequestPasswordResetCommand>
{
    public RequestPasswordResetValidator()
    {
        RuleFor(x => x.Email).Must(email => NormalizedEmail.TryParse(email, out _))
            .WithErrorCode("validation_failed").WithMessage("Enter a valid email address.").OverridePropertyName("email");
    }
}

public sealed class RequestPasswordResetHandler(
    UserManager<User> userManager,
    IUnitOfWork unitOfWork,
    OtpService otpService,
    AuthEmailHelper emailHelper,
    IRateLimiter rateLimiter,
    IAuthenticationAuditService auditService,
    IOptions<AuthSecurityOptions> options) : IRequestHandler<RequestPasswordResetCommand, ErrorOr<RequestPasswordResetResponse>>
{
    private readonly AuthSecurityOptions _options = options.Value;

    public async Task<ErrorOr<RequestPasswordResetResponse>> Handle(
        RequestPasswordResetCommand request,
        CancellationToken cancellationToken)
    {
        NormalizedEmail.TryParse(request.Email, out var parsed);
        var email = parsed.Value;
        var generic = new RequestPasswordResetResponse("reset_requested");
        var limitKey = RateLimitKeys.Token(OtpType.ResetPassword, email);

        try
        {
            var limit = await rateLimiter.IncrementAsync(
                limitKey,
                _options.IssuanceLimit,
                TimeSpan.FromMinutes(_options.IssuanceWindowMinutes),
                cancellationToken);
            if (!limit.Allowed)
            {
                await auditService.RecordAsync(new AuthenticationAuditRecord(
                    AuthenticationEventType.PasswordResetRequested,
                    AuthenticationOutcome.Blocked,
                    Email: email,
                    ReasonCode: "rate_limited"), cancellationToken);
                return AuthErrors.RateLimited((int)Math.Ceiling(Math.Max(1, limit.RetryAfter.TotalSeconds)));
            }
        }
        catch (Exception)
        {
            return AuthErrors.RateLimited(_options.IssuanceWindowMinutes * 60);
        }

        var user = await userManager.FindByEmailAsync(email);
        if (user is null || user.Role != UserRole.Customer || !user.EmailConfirmed)
        {
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.PasswordResetRequested,
                AuthenticationOutcome.Success,
                user?.Id,
                email,
                "generic_accepted"), cancellationToken);
            return generic;
        }

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            if (!await userManager.HasPasswordAsync(user))
            {
                try
                {
                    await emailHelper.SendGoogleOnlyNoticeAsync(user, cancellationToken);
                }
                catch (Exception)
                {
                    await auditService.RecordAsync(new AuthenticationAuditRecord(
                        AuthenticationEventType.EmailDeliveryFailed,
                        AuthenticationOutcome.Failure,
                        user.Id,
                        email,
                        "email_delivery_failed"), cancellationToken);
                }

                await unitOfWork.CommitTransactionAsync(cancellationToken);
                await auditService.RecordAsync(new AuthenticationAuditRecord(
                    AuthenticationEventType.PasswordResetRequested,
                    AuthenticationOutcome.Success,
                    user.Id,
                    email,
                    "google_only_notice"), cancellationToken);
                return generic;
            }

            var (otp, code) = await otpService.IssueAsync(user, OtpType.ResetPassword, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            try
            {
                await emailHelper.SendOtpAsync(user, OtpType.ResetPassword, code, _options.CodeExpiryMinutes, cancellationToken);
            }
            catch (Exception)
            {
                otp.Void(DateTimeOffset.UtcNow);
                unitOfWork.Otps.Update(otp);
                await unitOfWork.SaveChangesAsync(cancellationToken);
                await otpService.RemoveCacheAsync(OtpType.ResetPassword, email, cancellationToken);
                await unitOfWork.CommitTransactionAsync(cancellationToken);
                await auditService.RecordAsync(new AuthenticationAuditRecord(
                    AuthenticationEventType.EmailDeliveryFailed,
                    AuthenticationOutcome.Failure,
                    user.Id,
                    email,
                    "email_delivery_failed"), cancellationToken);
                return generic;
            }

            await unitOfWork.CommitTransactionAsync(cancellationToken);
            await otpService.CacheIssuedAsync(otp, email, cancellationToken);
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.PasswordResetRequested,
                AuthenticationOutcome.Success,
                user.Id,
                email,
                "password_reset_code_issued"), cancellationToken);
            return generic;
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
