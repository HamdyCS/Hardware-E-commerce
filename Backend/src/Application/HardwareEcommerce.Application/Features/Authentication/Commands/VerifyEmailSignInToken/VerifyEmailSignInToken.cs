using ErrorOr;
using FluentValidation;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Errors;
using HardwareEcommerce.Application.Common.Interfaces;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Domain.Entities;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace HardwareEcommerce.Application.Features.Authentication.Commands.VerifyEmailSignInToken;

public sealed record VerifyEmailSignInTokenCommand(string Email, string Code) : IRequest<ErrorOr<VerifyEmailSignInTokenResponse>>;

public sealed record VerifyEmailSignInTokenResponse(UserDto User, SessionIssueResult Session);

public sealed class VerifyEmailSignInTokenValidator : AbstractValidator<VerifyEmailSignInTokenCommand>
{
    public VerifyEmailSignInTokenValidator()
    {
        RuleFor(x => x.Email).Must(email => NormalizedEmail.TryParse(email, out _))
            .WithErrorCode("validation_failed").WithMessage("Enter a valid email address.").OverridePropertyName("email");
        RuleFor(x => x.Code)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithErrorCode("validation_failed").WithMessage("The code must be 6 digits.")
            .Matches(@"^[0-9]{6}$").WithErrorCode("validation_failed").WithMessage("The code must be 6 digits.")
            .OverridePropertyName("code");
    }
}

public sealed class VerifyEmailSignInTokenHandler(
    UserManager<User> userManager,
    IUnitOfWork unitOfWork,
    OtpService otpService,
    ISessionIssuer sessionIssuer,
    IAuthenticationAuditService auditService) : IRequestHandler<VerifyEmailSignInTokenCommand, ErrorOr<VerifyEmailSignInTokenResponse>>
{
    public async Task<ErrorOr<VerifyEmailSignInTokenResponse>> Handle(
        VerifyEmailSignInTokenCommand request,
        CancellationToken cancellationToken)
    {
        NormalizedEmail.TryParse(request.Email, out var parsed);
        var email = parsed.Value;
        var user = await userManager.FindByEmailAsync(email);
        if (user is null || user.Role != UserRole.Customer || !user.EmailConfirmed)
        {
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.SignInStep2Failed,
                AuthenticationOutcome.Failure,
                user?.Id,
                email,
                "code_invalid"), cancellationToken);
            return AuthErrors.CodeInvalid();
        }

        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var verified = await otpService.VerifyAsync(user, OtpType.EmailSignIn, request.Code, cancellationToken);
            if (verified.IsError)
            {
                await unitOfWork.CommitTransactionAsync(cancellationToken);
                await auditService.RecordAsync(new AuthenticationAuditRecord(
                    AuthenticationEventType.SignInStep2Failed,
                    AuthenticationOutcome.Failure,
                    user.Id,
                    email,
                    verified.FirstError.Code), cancellationToken);
                return verified.Errors;
            }

            var session = await sessionIssuer.IssueAsync(user, AuthenticationMethod.Email, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await unitOfWork.CommitTransactionAsync(cancellationToken);
            await otpService.RemoveCacheAsync(OtpType.EmailSignIn, email, cancellationToken);

            var logins = await userManager.GetLoginsAsync(user) ?? [];
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.SignInStep2Succeeded,
                AuthenticationOutcome.Success,
                user.Id,
                email), cancellationToken);
            return new VerifyEmailSignInTokenResponse(UserDtoMapper.ToDto(user, logins), session);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
