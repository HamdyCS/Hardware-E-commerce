using ErrorOr;
using FluentValidation;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Errors;
using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Application.Common.Security;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace HardwareEcommerce.Application.Features.Authentication.Commands.VerifyRegistrationEmail;

public sealed record VerifyRegistrationEmailCommand(string Email, string Code) : IRequest<ErrorOr<VerifyRegistrationEmailResponse>>;

public sealed record VerifyRegistrationEmailResponse(UserDto User, SessionIssueResult Session);

public sealed class VerifyRegistrationEmailValidator : AbstractValidator<VerifyRegistrationEmailCommand>
{
    public VerifyRegistrationEmailValidator()
    {
        RuleFor(x => x.Email)
            .Must(email => NormalizedEmail.TryParse(email, out _))
            .WithErrorCode("validation_failed").WithMessage("Enter a valid email address.").OverridePropertyName("email");
        RuleFor(x => x.Code)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithErrorCode("validation_failed").WithMessage("The code must be 6 digits.")
            .Matches(@"^[0-9]{6}$").WithErrorCode("validation_failed").WithMessage("The code must be 6 digits.")
            .OverridePropertyName("code");
    }
}

public sealed class VerifyRegistrationEmailHandler(
    UserManager<User> userManager,
    IUnitOfWork unitOfWork,
    OtpService otpService,
    ISessionIssuer sessionIssuer,
    IAuthenticationAuditService auditService,
    IClock clock) : IRequestHandler<VerifyRegistrationEmailCommand, ErrorOr<VerifyRegistrationEmailResponse>>
{
    public async Task<ErrorOr<VerifyRegistrationEmailResponse>> Handle(
        VerifyRegistrationEmailCommand request,
        CancellationToken cancellationToken)
    {
        NormalizedEmail.TryParse(request.Email, out var parsed);
        var email = parsed.Value;
        var user = await userManager.FindByEmailAsync(email);
        if (user is null || user.Role != UserRole.Customer || user.EmailConfirmed)
        {
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.RegistrationVerificationFailed,
                AuthenticationOutcome.Failure,
                user?.Id,
                email,
                "code_invalid"), cancellationToken);
            return AuthErrors.CodeInvalid();
        }

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var verified = await otpService.VerifyAsync(user, OtpType.VerifyEmail, request.Code, cancellationToken);
            if (verified.IsError)
            {
                await unitOfWork.CommitTransactionAsync(cancellationToken);
                await auditService.RecordAsync(new AuthenticationAuditRecord(
                    AuthenticationEventType.RegistrationVerificationFailed,
                    AuthenticationOutcome.Failure,
                    user.Id,
                    email,
                    verified.FirstError.Code), cancellationToken);
                return verified.Errors;
            }

            user.Activate(clock.UtcNow);
            var update = await userManager.UpdateAsync(user);
            if (!update.Succeeded)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                return AuthErrors.CodeInvalid();
            }

            var session = await sessionIssuer.IssueAsync(user, AuthenticationMethod.Email, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await unitOfWork.CommitTransactionAsync(cancellationToken);
            await otpService.RemoveCacheAsync(OtpType.VerifyEmail, email, cancellationToken);

            var logins = await userManager.GetLoginsAsync(user) ?? [];
            var dto = UserDtoMapper.ToDto(user, logins);
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.RegistrationVerified,
                AuthenticationOutcome.Success,
                user.Id,
                email), cancellationToken);

            return new VerifyRegistrationEmailResponse(dto, session);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
