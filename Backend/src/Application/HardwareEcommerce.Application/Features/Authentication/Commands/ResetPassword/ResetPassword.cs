using ErrorOr;
using FluentValidation;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Errors;
using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Application.Common.Options;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace HardwareEcommerce.Application.Features.Authentication.Commands.ResetPassword;

public sealed record ResetPasswordCommand(string Email, string Code, string NewPassword) : IRequest<ErrorOr<ResetPasswordResponse>>;

public sealed record ResetPasswordResponse(string Status);

public sealed class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordValidator(IOptions<AuthSecurityOptions> options)
    {
        var auth = options.Value;
        RuleFor(x => x.Email).Must(email => NormalizedEmail.TryParse(email, out _))
            .WithErrorCode("validation_failed").WithMessage("Enter a valid email address.").OverridePropertyName("email");
        RuleFor(x => x.Code)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithErrorCode("validation_failed").WithMessage("The code must be 6 digits.")
            .Matches(@"^[0-9]{6}$").WithErrorCode("validation_failed").WithMessage("The code must be 6 digits.")
            .OverridePropertyName("code");
        RuleFor(x => x.NewPassword)
            .Must(p => !string.IsNullOrEmpty(p) && p.Length >= auth.PasswordMinLength && p.Length <= auth.PasswordMaxLength)
            .WithErrorCode("validation_failed")
            .WithMessage($"Password must be between {auth.PasswordMinLength} and {auth.PasswordMaxLength} characters.")
            .OverridePropertyName("newPassword");
    }
}

public sealed class ResetPasswordHandler(
    UserManager<User> userManager,
    IUnitOfWork unitOfWork,
    OtpService otpService,
    IAuthenticationAuditService auditService,
    IClock clock) : IRequestHandler<ResetPasswordCommand, ErrorOr<ResetPasswordResponse>>
{
    public async Task<ErrorOr<ResetPasswordResponse>> Handle(
        ResetPasswordCommand request,
        CancellationToken cancellationToken)
    {
        NormalizedEmail.TryParse(request.Email, out var parsed);
        var email = parsed.Value;
        var user = await userManager.FindByEmailAsync(email);
        if (user is null || user.Role != UserRole.Customer || !user.EmailConfirmed || string.IsNullOrEmpty(user.PasswordHash))
        {
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.PasswordResetFailed,
                AuthenticationOutcome.Failure,
                user?.Id,
                email,
                "code_invalid"), cancellationToken);
            return AuthErrors.CodeInvalid();
        }

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var verified = await otpService.VerifyAsync(user, OtpType.ResetPassword, request.Code, cancellationToken);
            if (verified.IsError)
            {
                await unitOfWork.CommitTransactionAsync(cancellationToken);
                await auditService.RecordAsync(new AuthenticationAuditRecord(
                    AuthenticationEventType.PasswordResetFailed,
                    AuthenticationOutcome.Failure,
                    user.Id,
                    email,
                    verified.FirstError.Code), cancellationToken);
                return verified.Errors;
            }

            var remove = await userManager.RemovePasswordAsync(user);
            if (!remove.Succeeded)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                await auditService.RecordAsync(new AuthenticationAuditRecord(
                    AuthenticationEventType.PasswordResetFailed,
                    AuthenticationOutcome.Failure,
                    user.Id,
                    email,
                    "password_update_failed"), cancellationToken);
                return MapPasswordErrors(remove.Errors);
            }

            var add = await userManager.AddPasswordAsync(user, request.NewPassword);
            if (!add.Succeeded)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                await auditService.RecordAsync(new AuthenticationAuditRecord(
                    AuthenticationEventType.PasswordResetFailed,
                    AuthenticationOutcome.Failure,
                    user.Id,
                    email,
                    "password_policy_failed"), cancellationToken);
                return MapPasswordErrors(add.Errors);
            }

            var now = clock.UtcNow;
            await otpService.SupersedeAllForUserAsync(user, null, cancellationToken);

            var activeSessions = await unitOfWork.UserSessions.GetActiveByUserIdAsync(user.Id, now, cancellationToken);
            foreach (var session in activeSessions)
            {
                session.Revoke(now, "PasswordReset");
                unitOfWork.UserSessions.Update(session);
                var tokens = await unitOfWork.SessionRefreshTokens.GetBySessionIdAsync(session.Id, cancellationToken);
                foreach (var token in tokens.Where(t => t.RevokedAt is null))
                {
                    token.MarkRevoked(now);
                    unitOfWork.SessionRefreshTokens.Update(token);
                }

                await auditService.RecordAsync(new AuthenticationAuditRecord(
                    AuthenticationEventType.SessionRevoked,
                    AuthenticationOutcome.Success,
                    user.Id,
                    email,
                    "password_reset"), cancellationToken);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);
            await unitOfWork.CommitTransactionAsync(cancellationToken);
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.PasswordResetCompleted,
                AuthenticationOutcome.Success,
                user.Id,
                email), cancellationToken);
            return new ResetPasswordResponse("password_reset");
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    private static Error MapPasswordErrors(IEnumerable<IdentityError> errors)
    {
        var list = errors.Select(e => Error.Validation(
            "validation_failed",
            e.Description,
            new Dictionary<string, object> { ["field"] = "newPassword" })).ToList();
        return list.Count == 1 ? list[0] : Error.Validation(
            "validation_failed",
            "Password does not meet requirements.",
            new Dictionary<string, object> { ["errors"] = list });
    }
}
