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

namespace HardwareEcommerce.Application.Features.Authentication.Commands.RegisterCustomer;

public sealed record RegisterCustomerCommand(string FullName, string Email, string Password) : IRequest<ErrorOr<RegisterCustomerResponse>>;

public sealed record RegisterCustomerResponse(string Status, string Email, int ExpiresInSeconds);

public sealed class RegisterCustomerValidator : AbstractValidator<RegisterCustomerCommand>
{
    public RegisterCustomerValidator(IOptions<AuthSecurityOptions> options)
    {
        var auth = options.Value;
        RuleFor(x => x.FullName)
            .Must(name => !string.IsNullOrWhiteSpace(name) && name.Trim().Length <= 200)
            .WithErrorCode("validation_failed")
            .WithMessage("Full name is required and must be 200 characters or fewer.")
            .OverridePropertyName("fullName");
        RuleFor(x => x.Email)
            .Must(email => NormalizedEmail.TryParse(email, out _))
            .WithErrorCode("validation_failed")
            .WithMessage("Enter a valid email address.")
            .OverridePropertyName("email");
        RuleFor(x => x.Password)
            .Must(p => !string.IsNullOrEmpty(p) && p.Length >= auth.PasswordMinLength && p.Length <= auth.PasswordMaxLength)
            .WithErrorCode("validation_failed")
            .WithMessage($"Password must be between {auth.PasswordMinLength} and {auth.PasswordMaxLength} characters.")
            .OverridePropertyName("password");
    }
}

public sealed class RegisterCustomerHandler(
    UserManager<User> userManager,
    IUnitOfWork unitOfWork,
    OtpService otpService,
    AuthEmailHelper emailHelper,
    IRateLimiter rateLimiter,
    IAuthenticationAuditService auditService,
    IClock clock,
    IOptions<AuthSecurityOptions> options) : IRequestHandler<RegisterCustomerCommand, ErrorOr<RegisterCustomerResponse>>
{
    private readonly AuthSecurityOptions _options = options.Value;

    public async Task<ErrorOr<RegisterCustomerResponse>> Handle(RegisterCustomerCommand request, CancellationToken cancellationToken)
    {
        NormalizedEmail.TryParse(request.Email, out var parsed);
        var email = parsed.Value;
        var now = clock.UtcNow;
        var expirySeconds = _options.CodeExpiryMinutes * 60;
        var emailHash = Hashing.EmailHash(email);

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
                    AuthenticationEventType.RegistrationSubmitted,
                    AuthenticationOutcome.Blocked,
                    Email: email,
                    ReasonCode: "rate_limited"), cancellationToken);
                return AuthErrors.RateLimited((int)Math.Ceiling(Math.Max(1, limit.RetryAfter.TotalSeconds)));
            }
        }
        catch (Exception)
        {
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.RegistrationSubmitted,
                AuthenticationOutcome.Blocked,
                Email: email,
                ReasonCode: "rate_limit_unavailable"), cancellationToken);
            return AuthErrors.RateLimited(_options.IssuanceWindowMinutes * 60);
        }

        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null && (existing.Role != UserRole.Customer || existing.EmailConfirmed))
        {
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.RegistrationSubmitted,
                AuthenticationOutcome.Failure,
                existing.Id,
                email,
                "email_in_use"), cancellationToken);
            return AuthErrors.EmailInUse();
        }

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            User user;
            if (existing is null)
            {
                user = User.CreateCustomer(request.FullName, email, now);
                IdentityResult createResult;
                try
                {
                    createResult = await userManager.CreateAsync(user, request.Password);
                }
                catch (Exception ex) when (IsDuplicateEmailException(ex))
                {
                    await unitOfWork.RollbackTransactionAsync(cancellationToken);
                    await auditService.RecordAsync(new AuthenticationAuditRecord(
                        AuthenticationEventType.RegistrationSubmitted,
                        AuthenticationOutcome.Failure,
                        Email: email,
                        ReasonCode: "email_in_use"), cancellationToken);
                    return AuthErrors.EmailInUse();
                }

                if (!createResult.Succeeded)
                {
                    await unitOfWork.RollbackTransactionAsync(cancellationToken);
                    if (createResult.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName"))
                    {
                        await auditService.RecordAsync(new AuthenticationAuditRecord(
                            AuthenticationEventType.RegistrationSubmitted,
                            AuthenticationOutcome.Failure,
                            Email: email,
                            ReasonCode: "email_in_use"), cancellationToken);
                        return AuthErrors.EmailInUse();
                    }

                    return MapPasswordErrors(createResult.Errors);
                }

                await auditService.RecordAsync(new AuthenticationAuditRecord(
                    AuthenticationEventType.RegistrationSubmitted,
                    AuthenticationOutcome.Success,
                    user.Id,
                    email), cancellationToken);
            }
            else
            {
                user = existing;
                user.UpdatePendingRegistration(request.FullName, now);
                if (await userManager.HasPasswordAsync(user))
                {
                    var remove = await userManager.RemovePasswordAsync(user);
                    if (!remove.Succeeded)
                    {
                        await unitOfWork.RollbackTransactionAsync(cancellationToken);
                        return MapPasswordErrors(remove.Errors);
                    }
                }

                var add = await userManager.AddPasswordAsync(user, request.Password);
                if (!add.Succeeded)
                {
                    await unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return MapPasswordErrors(add.Errors);
                }

                var update = await userManager.UpdateAsync(user);
                if (!update.Succeeded)
                {
                    await unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return MapPasswordErrors(update.Errors);
                }

                await auditService.RecordAsync(new AuthenticationAuditRecord(
                    AuthenticationEventType.RegistrationUpdated,
                    AuthenticationOutcome.Success,
                    user.Id,
                    email), cancellationToken);
            }

            var (otp, code) = await otpService.IssueAsync(user, OtpType.VerifyEmail, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            try
            {
                await emailHelper.SendOtpAsync(user, OtpType.VerifyEmail, code, _options.CodeExpiryMinutes, cancellationToken);
            }
            catch (Exception)
            {
                otp.Void(clock.UtcNow);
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

            return new RegisterCustomerResponse("verification_sent", email, expirySeconds);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    private static bool IsDuplicateEmailException(Exception ex)
    {
        for (var current = ex; current is not null; current = current.InnerException)
        {
            var message = current.Message ?? string.Empty;
            if (current.GetType().Name is "DbUpdateException" or "SqlException" &&
                (message.Contains("NormalizedEmail", StringComparison.OrdinalIgnoreCase) ||
                 message.Contains("NormalizedUserName", StringComparison.OrdinalIgnoreCase) ||
                 message.Contains("duplicate", StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }
        }
        return false;
    }

    private static Error MapPasswordErrors(IEnumerable<IdentityError> errors)
    {
        var list = errors.Select(e => Error.Validation(
            "validation_failed",
            e.Description,
            new Dictionary<string, object> { ["field"] = "password" })).ToList();
        return list.Count == 1 ? list[0] : Error.Validation(
            "validation_failed",
            "Password does not meet requirements.",
            new Dictionary<string, object> { ["errors"] = list });
    }
}
