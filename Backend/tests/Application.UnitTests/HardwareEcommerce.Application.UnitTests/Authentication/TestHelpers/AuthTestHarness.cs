using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Options;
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
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Application.Features.Authentication.Queries.GetCheckoutEligibility;
using HardwareEcommerce.Application.Features.Authentication.Queries.GetCurrentUser;
using HardwareEcommerce.Infrastructure.Authentication;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;

public sealed class AuthTestHarness
{
    public FakeClock Clock { get; } = new();
    public InMemoryUnitOfWork Uow { get; } = new();
    public MockUserManagerContext Users { get; } = new();
    public InMemoryCacheService Cache { get; }
    public RecordingEmailSender EmailSender { get; } = new();
    public RecordingAuditService Audit { get; } = new();
    public FakeRateLimiter RateLimiter { get; }
    public FakeRequestContext Request { get; } = new();
    public AuthSecurityOptions AuthOptions { get; }
    public JwtOptions JwtOptions { get; }
    public ICodeHasher CodeHasher { get; }
    public OtpService OtpService { get; }
    public AuthEmailHelper EmailHelper { get; }
    public SessionIssuer SessionIssuer { get; }
    public JwtTokenService JwtTokenService { get; }

    public AuthTestHarness(AuthSecurityOptions? authOptions = null, JwtOptions? jwtOptions = null)
    {
        AuthOptions = authOptions ?? AuthenticationTestData.DefaultOptions();
        JwtOptions = jwtOptions ?? AuthenticationTestData.DefaultJwtOptions();
        Cache = new InMemoryCacheService(Clock);
        RateLimiter = new FakeRateLimiter(Clock);
        CodeHasher = new HmacCodeHasher(Options.Create(AuthOptions));
        OtpService = new OtpService(
            Uow,
            CodeHasher,
            Cache,
            Clock,
            Options.Create(AuthOptions));
        EmailHelper = new AuthEmailHelper(
            new FakeEmailTemplateRenderer(),
            EmailSender,
            Request,
            NullLogger<AuthEmailHelper>.Instance);
        JwtTokenService = new JwtTokenService(Options.Create(JwtOptions));
        SessionIssuer = new SessionIssuer(
            Uow,
            JwtTokenService,
            Clock,
            Audit,
            Options.Create(AuthOptions));
    }

    public RegisterCustomerHandler CreateRegisterHandler() => new(
        Users.Manager.Object,
        Uow,
        OtpService,
        EmailHelper,
        RateLimiter,
        Audit,
        Clock,
        Options.Create(AuthOptions));

    public ResendRegistrationVerificationHandler CreateResendHandler() => new(
        Users.Manager.Object,
        Uow,
        OtpService,
        EmailHelper,
        RateLimiter,
        Audit,
        Options.Create(AuthOptions));

    public VerifyRegistrationEmailHandler CreateVerifyRegistrationHandler() => new(
        Users.Manager.Object,
        Uow,
        OtpService,
        SessionIssuer,
        Audit,
        Clock);

    public SignInWithGoogleHandler CreateGoogleHandler() => new(
        Users.Manager.Object,
        Uow,
        SessionIssuer,
        Audit,
        Clock);

    public SignInEmailStep1Handler CreateSignInStep1Handler() => new(
        Users.Manager.Object,
        Uow,
        OtpService,
        EmailHelper,
        RateLimiter,
        Request,
        Audit,
        Options.Create(AuthOptions));

    public VerifyEmailSignInTokenHandler CreateVerifySignInHandler() => new(
        Users.Manager.Object,
        Uow,
        OtpService,
        SessionIssuer,
        Audit);

    public RequestPasswordResetHandler CreateForgotPasswordHandler() => new(
        Users.Manager.Object,
        Uow,
        OtpService,
        EmailHelper,
        RateLimiter,
        Audit,
        Options.Create(AuthOptions));

    public ResetPasswordHandler CreateResetPasswordHandler() => new(
        Users.Manager.Object,
        Uow,
        OtpService,
        Audit,
        Clock);

    public GetCurrentUserHandler CreateGetCurrentUserHandler() => new(
        Users.Manager.Object,
        Uow,
        Clock);

    public GetCheckoutEligibilityHandler CreateGetCheckoutEligibilityHandler() => new(
        new CheckoutEligibilityGuard(Uow));

    public RefreshTokenHandler CreateRefreshHandler() => new(
        Users.Manager.Object,
        Uow,
        JwtTokenService,
        Audit,
        Clock,
        Options.Create(AuthOptions));

    public SignOutHandler CreateSignOutHandler() => new(
        Uow,
        Audit,
        Clock);
}
