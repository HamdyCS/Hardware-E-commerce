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

namespace HardwareEcommerce.Application.Features.Authentication.Commands.SignInWithGoogle;

public sealed record SignInWithGoogleCommand(
    string Provider,
    string ProviderKey,
    string? Email,
    bool EmailVerified,
    string? FullName = null) : IRequest<ErrorOr<SignInWithGoogleResponse>>;

public sealed record SignInWithGoogleResponse(UserDto User, SessionIssueResult Session);

public sealed class SignInWithGoogleValidator : AbstractValidator<SignInWithGoogleCommand>
{
    public SignInWithGoogleValidator()
    {
        RuleFor(x => x.Provider).NotEmpty();
        RuleFor(x => x.ProviderKey).NotEmpty();
    }
}

public sealed class SignInWithGoogleHandler(
    UserManager<User> userManager,
    IUnitOfWork unitOfWork,
    ISessionIssuer sessionIssuer,
    IAuthenticationAuditService auditService,
    IClock clock) : IRequestHandler<SignInWithGoogleCommand, ErrorOr<SignInWithGoogleResponse>>
{
    public async Task<ErrorOr<SignInWithGoogleResponse>> Handle(
        SignInWithGoogleCommand request,
        CancellationToken cancellationToken)
    {
        if (!request.EmailVerified || string.IsNullOrWhiteSpace(request.Email) ||
            !NormalizedEmail.TryParse(request.Email, out var parsedEmail))
        {
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.SignInWithGoogleFailed,
                AuthenticationOutcome.Failure,
                ReasonCode: "google_unverified_email"), cancellationToken);
            return AuthErrors.GoogleUnverified();
        }

        var email = parsedEmail.Value;
        var now = clock.UtcNow;
        await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var user = await userManager.FindByLoginAsync(request.Provider, request.ProviderKey);
            if (user is not null)
            {
                if (user.Role != UserRole.Customer || !user.EmailConfirmed)
                {
                    await unitOfWork.RollbackTransactionAsync(cancellationToken);
                    await auditService.RecordAsync(new AuthenticationAuditRecord(
                        AuthenticationEventType.SignInWithGoogleFailed,
                        AuthenticationOutcome.Blocked,
                        user.Id,
                        email,
                        "google_account_ineligible"), cancellationToken);
                    return AuthErrors.GoogleFailed();
                }
            }
            else
            {
                user = await userManager.FindByEmailAsync(email);
                if (user is not null)
                {
                    if (user.Role != UserRole.Customer)
                    {
                        await unitOfWork.RollbackTransactionAsync(cancellationToken);
                        await auditService.RecordAsync(new AuthenticationAuditRecord(
                            AuthenticationEventType.SignInWithGoogleFailed,
                            AuthenticationOutcome.Blocked,
                            user.Id,
                            email,
                            "google_account_ineligible"), cancellationToken);
                        return AuthErrors.GoogleFailed();
                    }

                    var logins = (await userManager.GetLoginsAsync(user) ?? []).ToList();
                    if (logins.Any(l => !string.Equals(l.LoginProvider, request.Provider, StringComparison.OrdinalIgnoreCase) ||
                                        !string.Equals(l.ProviderKey, request.ProviderKey, StringComparison.Ordinal)))
                    {
                        await unitOfWork.RollbackTransactionAsync(cancellationToken);
                        await auditService.RecordAsync(new AuthenticationAuditRecord(
                            AuthenticationEventType.SignInWithGoogleFailed,
                            AuthenticationOutcome.Failure,
                            user.Id,
                            email,
                            "google_login_conflict"), cancellationToken);
                        return AuthErrors.GoogleFailed();
                    }

                    var loginInfo = new UserLoginInfo(request.Provider, request.ProviderKey, "Google");
                    var addLogin = await userManager.AddLoginAsync(user, loginInfo);
                    if (!addLogin.Succeeded)
                    {
                        await unitOfWork.RollbackTransactionAsync(cancellationToken);
                        await auditService.RecordAsync(new AuthenticationAuditRecord(
                            AuthenticationEventType.SignInWithGoogleFailed,
                            AuthenticationOutcome.Failure,
                            user.Id,
                            email,
                            "google_login_link_failed"), cancellationToken);
                        return AuthErrors.GoogleFailed();
                    }

                    if (!user.EmailConfirmed)
                    {
                        user.Activate(now);
                        var activate = await userManager.UpdateAsync(user);
                        if (!activate.Succeeded)
                        {
                            await unitOfWork.RollbackTransactionAsync(cancellationToken);
                            return AuthErrors.GoogleFailed();
                        }
                        await auditService.RecordAsync(new AuthenticationAuditRecord(
                            AuthenticationEventType.GoogleAccountActivated,
                            AuthenticationOutcome.Success,
                            user.Id,
                            email), cancellationToken);
                    }

                    await auditService.RecordAsync(new AuthenticationAuditRecord(
                        AuthenticationEventType.GoogleLoginLinked,
                        AuthenticationOutcome.Success,
                        user.Id,
                        email), cancellationToken);
                }
                else
                {
                    var fullName = string.IsNullOrWhiteSpace(request.FullName)
                        ? email.Split('@')[0]
                        : request.FullName.Trim();
                    user = User.CreateCustomer(fullName, email, now);
                    user.Activate(now);
                    var create = await userManager.CreateAsync(user);
                    if (!create.Succeeded)
                    {
                        await unitOfWork.RollbackTransactionAsync(cancellationToken);
                        await auditService.RecordAsync(new AuthenticationAuditRecord(
                            AuthenticationEventType.SignInWithGoogleFailed,
                            AuthenticationOutcome.Failure,
                            Email: email,
                            ReasonCode: "google_account_create_failed"), cancellationToken);
                        return AuthErrors.GoogleFailed();
                    }

                    var addLogin = await userManager.AddLoginAsync(
                        user,
                        new UserLoginInfo(request.Provider, request.ProviderKey, "Google"));
                    if (!addLogin.Succeeded)
                    {
                        await unitOfWork.RollbackTransactionAsync(cancellationToken);
                        await auditService.RecordAsync(new AuthenticationAuditRecord(
                            AuthenticationEventType.SignInWithGoogleFailed,
                            AuthenticationOutcome.Failure,
                            user.Id,
                            email,
                            "google_login_link_failed"), cancellationToken);
                        return AuthErrors.GoogleFailed();
                    }

                    await auditService.RecordAsync(new AuthenticationAuditRecord(
                        AuthenticationEventType.GoogleLoginLinked,
                        AuthenticationOutcome.Success,
                        user.Id,
                        email), cancellationToken);
                }
            }

            var session = await sessionIssuer.IssueAsync(user, AuthenticationMethod.Google, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await unitOfWork.CommitTransactionAsync(cancellationToken);

            var finalLogins = await userManager.GetLoginsAsync(user) ?? [];
            await auditService.RecordAsync(new AuthenticationAuditRecord(
                AuthenticationEventType.SignInWithGoogleSucceeded,
                AuthenticationOutcome.Success,
                user.Id,
                email), cancellationToken);

            return new SignInWithGoogleResponse(UserDtoMapper.ToDto(user, finalLogins), session);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
