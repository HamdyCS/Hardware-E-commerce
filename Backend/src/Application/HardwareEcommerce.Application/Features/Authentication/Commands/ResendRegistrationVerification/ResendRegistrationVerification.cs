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

namespace HardwareEcommerce.Application.Features.Authentication.Commands.ResendRegistrationVerification;

public sealed record ResendRegistrationVerificationCommand(string Email) : IRequest<ErrorOr<ResendRegistrationVerificationResponse>>;

public sealed record ResendRegistrationVerificationResponse(string Status, int ExpiresInSeconds);

public sealed class ResendRegistrationVerificationValidator : AbstractValidator<ResendRegistrationVerificationCommand>
{
    public ResendRegistrationVerificationValidator()
    {
        RuleFor(x => x.Email)
            .Must(email => NormalizedEmail.TryParse(email, out _))
            .WithErrorCode("validation_failed")
            .WithMessage("Enter a valid email address.")
            .OverridePropertyName("email");
    }
}

public sealed class ResendRegistrationVerificationHandler(
    UserManager<User> userManager,
    IUnitOfWork unitOfWork,
    OtpService otpService,
    AuthEmailHelper emailHelper,
    IRateLimiter rateLimiter,
    IAuthenticationAuditService auditService,
    IOptions<AuthSecurityOptions> options) : IRequestHandler<ResendRegistrationVerificationCommand, ErrorOr<ResendRegistrationVerificationResponse>>
{
    private readonly AuthSecurityOptions _options = options.Value;

    public async Task<ErrorOr<ResendRegistrationVerificationResponse>> Handle(
        ResendRegistrationVerificationCommand request,
        CancellationToken cancellationToken)
    {
        NormalizedEmail.TryParse(request.Email, out var parsed);
        var email = parsed.Value;
        var expirySeconds = _options.CodeExpiryMinutes * 60;
        var limitKey = RateLimitKeys.Token(OtpType.VerifyEmail, email);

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
                    AuthenticationEventType.VerificationCodeIssued,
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
        if (user is null || user.Role != UserRole.Customer || user.EmailConfirmed)
        {
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.VerificationCodeIssued,
                AuthenticationOutcome.Success,
                user?.Id,
                email,
                "generic_accepted"), cancellationToken);
            return new ResendRegistrationVerificationResponse("verification_sent", expirySeconds);
        }

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var (otp, code) = await otpService.IssueAsync(user, OtpType.VerifyEmail, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            try
            {
                await emailHelper.SendOtpAsync(user, OtpType.VerifyEmail, code, _options.CodeExpiryMinutes, cancellationToken);
            }
            catch (Exception)
            {
                otp.Void(DateTimeOffset.UtcNow);
                unitOfWork.Otps.Update(otp);
                await unitOfWork.SaveChangesAsync(cancellationToken);
                await otpService.RemoveCacheAsync(OtpType.VerifyEmail, email, cancellationToken);
                await unitOfWork.CommitTransactionAsync(cancellationToken);
                await auditService.RecordAsync(new AuthenticationAuditRecord(
                    AuthenticationEventType.EmailDeliveryFailed,
                    AuthenticationOutcome.Failure,
                    user.Id,
                    email,
                    "email_delivery_failed"), cancellationToken);
                return AuthErrors.EmailDeliveryFailed();
            }

            await unitOfWork.CommitTransactionAsync(cancellationToken);
            await otpService.CacheIssuedAsync(otp, email, cancellationToken);
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.VerificationCodeIssued,
                AuthenticationOutcome.Success,
                user.Id,
                email,
                "registration_verification"), cancellationToken);
            return new ResendRegistrationVerificationResponse("verification_sent", expirySeconds);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
