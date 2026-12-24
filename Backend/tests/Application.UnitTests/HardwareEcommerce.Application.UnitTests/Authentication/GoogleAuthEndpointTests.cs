using System.Security.Claims;
using System.Text.Encodings.Web;
using ErrorOr;
using HardwareEcommerce.Api.Controllers.v1;
using HardwareEcommerce.Api.Extensions;
using HardwareEcommerce.Application.Abstractions;
using HardwareEcommerce.Application.Common.Errors;
using HardwareEcommerce.Application.Common.Options;
using HardwareEcommerce.Application.Features.Authentication.Commands.SignInWithGoogle;
using HardwareEcommerce.Application.Features.Authentication.Common;
using HardwareEcommerce.Application.UnitTests.Authentication.TestHelpers;
using HardwareEcommerce.Domain.Enums;
using HardwareEcommerce.Infrastructure.Authentication;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using Moq;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class GoogleAuthEndpointTests
{
    private const string Frontend = "http://localhost:5173";

    [Theory]
    [InlineData("/checkout", "/checkout")]
    [InlineData("/account?tab=security", "/account?tab=security")]
    [InlineData("/", "/")]
    [InlineData(" /checkout ", "/checkout")]
    [InlineData("/orders/123#details", "/orders/123#details")]
    public void ReturnUrlSanitizer_Should_KeepLocalRelativePath_When_ValueStartsSingleSlash(
        string input, string expected)
    {
        Assert.Equal(expected, ReturnUrlSanitizer.Sanitize(input, "/account"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("https://evil.example/steal")]
    [InlineData("http://localhost:5173/account")]
    [InlineData("//evil.example/account")]
    [InlineData("/\\evil.example")]
    [InlineData("\\\\evil.example")]
    [InlineData("account")]
    [InlineData("javascript:alert(1)")]
    [InlineData("/account\r\nSet-Cookie: heg_access=evil")]
    [InlineData("/account\tinjected")]
    [InlineData("/account\u0000null")]
    public void ReturnUrlSanitizer_Should_ReturnFallback_When_ValueIsNotSafeLocalPath(string? input)
    {
        Assert.Equal("/account", ReturnUrlSanitizer.Sanitize(input, "/account"));
        Assert.Equal("/", ReturnUrlSanitizer.Sanitize(input, "/"));
    }

    [Fact]
    public async Task GoogleStart_Should_WriteSanitizedReturnCookieAuditAndChallengeGoogle()
    {
        var harness = new AuthTestHarness();
        var (controller, httpContext, authService, _, _) = CreateController(harness);
        httpContext.Request.Scheme = "https";
        httpContext.Request.Host = new HostString("api.hardwareeg.local");

        var result = await controller.GoogleStart("/checkout?step=2", CancellationToken.None);

        Assert.IsType<ChallengeResult>(result);
        var challenge = Assert.IsType<ChallengeResult>(result);
        Assert.Equal([GoogleDefaults.AuthenticationScheme], challenge.AuthenticationSchemes);
        Assert.Equal(
            "https://api.hardwareeg.local/api/v1/auth/google/signin-callback",
            challenge.Properties!.RedirectUri);

        var cookies = ResponseCookies(httpContext);
        Assert.True(cookies.TryGetValue(AuthCookieWriter.GoogleReturnCookie, out var returnCookie));
        Assert.Equal("/checkout?step=2", Uri.UnescapeDataString(returnCookie!.Value.Value ?? string.Empty));
        Assert.True(returnCookie.HttpOnly);
        Assert.True(returnCookie.Secure);
        Assert.Equal("Lax", returnCookie.SameSite.ToString());
        Assert.Equal("/api/v1/auth/google", returnCookie.Path.Value);
        Assert.Equal(TimeSpan.FromMinutes(10), returnCookie.MaxAge);
        Assert.Equal("heg_google_return=", httpContext.Response.Headers.SetCookie.ToString()[.."heg_google_return=".Length]);

        var audit = Assert.Single(harness.Audit.Records, r => r.EventType == AuthenticationEventType.GoogleSignInStarted);
        Assert.Equal(AuthenticationOutcome.Success, audit.Outcome);
        Assert.Equal("explicit_return", audit.ReasonCode);
    }

    [Theory]
    [InlineData(null, "/", "default_return")]
    [InlineData("https://evil.example/account", "/", "explicit_return")]
    [InlineData("//evil.example", "/", "explicit_return")]
    [InlineData("/\\evil.example", "/", "explicit_return")]
    public async Task GoogleStart_Should_FallbackToRootAndNotReflectUnsafeReturnUrl(
        string? returnUrl, string expectedCookiePath, string expectedReason)
    {
        var harness = new AuthTestHarness();
        var (controller, httpContext, _, _, _) = CreateController(harness);

        await controller.GoogleStart(returnUrl, CancellationToken.None);

        var cookies = ResponseCookies(httpContext);
        var returnCookie = cookies[AuthCookieWriter.GoogleReturnCookie];
        Assert.Equal(expectedCookiePath, Uri.UnescapeDataString(returnCookie.Value.Value ?? string.Empty));
        Assert.DoesNotContain("evil", httpContext.Response.Headers.SetCookie.ToString(), StringComparison.OrdinalIgnoreCase);
        var audit = Assert.Single(harness.Audit.Records, r => r.EventType == AuthenticationEventType.GoogleSignInStarted);
        Assert.Equal(expectedReason, audit.ReasonCode);
    }

    [Fact]
    public async Task GoogleCallback_Should_AuthenticateExternalPrincipalIssueSessionCookiesAndRedirectToReturnUrl()
    {
        var harness = new AuthTestHarness();
        var result = new SessionIssueResult(
            Guid.NewGuid(),
            "access-token-value",
            harness.Clock.UtcNow.AddMinutes(15),
            "refresh-token-value",
            harness.Clock.UtcNow.AddDays(30));
        var (controller, httpContext, authService, mediator, _) = CreateController(
            harness,
            authenticateResult: SuccessTicket(
                new Claim("sub", "google-sub-1"),
                new Claim("email", "noura@example.com"),
                new Claim("email_verified", "true"),
                new Claim("name", "Noura Adel")),
            response: new SignInWithGoogleResponse(
                new UserDto(
                    Guid.NewGuid(),
                    "Noura Adel",
                    "noura@example.com",
                    "Customer",
                    null,
                    false,
                    ["google"],
                    harness.Clock.UtcNow),
                result));
        httpContext.Request.Headers.Cookie = "heg_google_return=/checkout";

        var action = await controller.GoogleCallback(CancellationToken.None);

        var redirect = Assert.IsType<RedirectResult>(action);
        Assert.Equal($"{Frontend}/checkout", redirect.Url);
        authService.Verify(
            s => s.AuthenticateAsync(httpContext, GoogleAuthenticationExtensions.ExternalScheme),
            Times.Once);
        authService.Verify(
            s => s.SignOutAsync(httpContext, GoogleAuthenticationExtensions.ExternalScheme, It.IsAny<AuthenticationProperties?>()),
            Times.Once);
        mediator.Verify(
            m => m.Send(
                It.Is<SignInWithGoogleCommand>(c =>
                    c.Provider == "Google" &&
                    c.ProviderKey == "google-sub-1" &&
                    c.Email == "noura@example.com" &&
                    c.EmailVerified &&
                    c.FullName == "Noura Adel"),
                It.IsAny<CancellationToken>()),
            Times.Once);

        var cookies = ResponseCookies(httpContext);
        Assert.True(cookies.TryGetValue(AuthCookieWriter.AccessCookie, out var accessCookie));
        Assert.Equal("access-token-value", accessCookie!.Value.Value);
        Assert.True(accessCookie.HttpOnly);
        Assert.True(accessCookie.Secure);
        Assert.Equal("Lax", accessCookie.SameSite.ToString());
        Assert.Equal("/", accessCookie.Path.Value);
        Assert.Equal(TimeSpan.FromMinutes(15), accessCookie.MaxAge);

        Assert.True(cookies.TryGetValue(AuthCookieWriter.RefreshCookie, out var refreshCookie));
        Assert.Equal("refresh-token-value", refreshCookie!.Value.Value);
        Assert.True(refreshCookie.HttpOnly);
        Assert.True(refreshCookie.Secure);
        Assert.Equal("Strict", refreshCookie.SameSite.ToString());
        Assert.Equal("/api/v1/auth", refreshCookie.Path.Value);
        Assert.Equal(TimeSpan.FromDays(30), refreshCookie.MaxAge);

        Assert.True(cookies.TryGetValue(AuthCookieWriter.GoogleReturnCookie, out var returnCookie));
        Assert.Equal(string.Empty, returnCookie!.Value.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("https://evil.example/account")]
    [InlineData("//evil.example/account")]
    [InlineData("/\\evil.example/account")]
    public async Task GoogleCallback_Should_RedirectToAccount_When_StoredReturnUrlMissingOrUnsafe(string? storedReturn)
    {
        var harness = new AuthTestHarness();
        var session = new SessionIssueResult(
            Guid.NewGuid(),
            "access-token-value",
            harness.Clock.UtcNow.AddMinutes(15),
            "refresh-token-value",
            harness.Clock.UtcNow.AddDays(30));
        var (controller, httpContext, _, _, _) = CreateController(
            harness,
            authenticateResult: SuccessTicket(
                new Claim("sub", "google-sub-1"),
                new Claim("email", "noura@example.com"),
                new Claim("email_verified", "true"),
                new Claim("name", "Noura Adel")),
            response: new SignInWithGoogleResponse(
                new UserDto(Guid.NewGuid(), "Noura Adel", "noura@example.com", "Customer", null, false, ["google"], harness.Clock.UtcNow),
                session));
        if (storedReturn is not null)
        {
            httpContext.Request.Headers.Cookie = $"heg_google_return={Uri.EscapeDataString(storedReturn)}";
        }

        var action = await controller.GoogleCallback(CancellationToken.None);

        var redirect = Assert.IsType<RedirectResult>(action);
        Assert.Equal($"{Frontend}/account", redirect.Url);
        Assert.Contains("heg_access=access-token-value", httpContext.Response.Headers.SetCookie.ToString());
    }

    [Fact]
    public async Task GoogleCallback_Should_UseLongClaimTypesAndSanitizeReturnUrlFromCookie()
    {
        var harness = new AuthTestHarness();
        var session = new SessionIssueResult(
            Guid.NewGuid(),
            "access-token-value",
            harness.Clock.UtcNow.AddMinutes(15),
            "refresh-token-value",
            harness.Clock.UtcNow.AddDays(30));
        var (controller, httpContext, _, mediator, _) = CreateController(
            harness,
            authenticateResult: SuccessTicket(
                new Claim(ClaimTypes.NameIdentifier, "google-sub-long"),
                new Claim(ClaimTypes.Email, "long@example.com"),
                new Claim("email_verified", "true"),
                new Claim(ClaimTypes.Name, "Long Claims")),
            response: new SignInWithGoogleResponse(
                new UserDto(Guid.NewGuid(), "Long Claims", "long@example.com", "Customer", null, false, ["google"], harness.Clock.UtcNow),
                session));
        httpContext.Request.Headers.Cookie = "heg_google_return=/account?tab=security";

        var action = await controller.GoogleCallback(CancellationToken.None);

        Assert.Equal($"{Frontend}/account?tab=security", Assert.IsType<RedirectResult>(action).Url);
        mediator.Verify(
            m => m.Send(
                It.Is<SignInWithGoogleCommand>(c =>
                    c.ProviderKey == "google-sub-long" &&
                    c.Email == "long@example.com" &&
                    c.FullName == "Long Claims" &&
                    c.EmailVerified),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Theory]
    [InlineData("noresult")]
    [InlineData("failure")]
    public async Task GoogleCallback_Should_RedirectToSignInWithFailedError_When_ExternalPrincipalUnavailable(string state)
    {
        var harness = new AuthTestHarness();
        var authenticateResult = state == "noresult"
            ? AuthenticateResult.NoResult()
            : AuthenticateResult.Fail("oauth failure");
        var (controller, httpContext, authService, mediator, _) = CreateController(
            harness,
            authenticateResult: authenticateResult);
        httpContext.Request.Headers.Cookie = "heg_google_return=/checkout";

        var action = await controller.GoogleCallback(CancellationToken.None);

        Assert.Equal($"{Frontend}/sign-in?authError=google_failed", Assert.IsType<RedirectResult>(action).Url);
        authService.Verify(
            s => s.SignOutAsync(httpContext, GoogleAuthenticationExtensions.ExternalScheme, It.IsAny<AuthenticationProperties?>()),
            Times.Once);
        mediator.Verify(
            m => m.Send(It.IsAny<SignInWithGoogleCommand>(), It.IsAny<CancellationToken>()),
            Times.Never);
        Assert.DoesNotContain("heg_access=", httpContext.Response.Headers.SetCookie.ToString());
        Assert.DoesNotContain("heg_refresh=", httpContext.Response.Headers.SetCookie.ToString());
    }

    [Fact]
    public async Task GoogleCallback_Should_RedirectToFailed_When_SubjectClaimMissing()
    {
        var harness = new AuthTestHarness();
        var (controller, httpContext, _, mediator, _) = CreateController(
            harness,
            authenticateResult: SuccessTicket(
                new Claim("email", "noura@example.com"),
                new Claim("email_verified", "true")));

        var action = await controller.GoogleCallback(CancellationToken.None);

        Assert.Equal($"{Frontend}/sign-in?authError=google_failed", Assert.IsType<RedirectResult>(action).Url);
        mediator.Verify(
            m => m.Send(It.IsAny<SignInWithGoogleCommand>(), It.IsAny<CancellationToken>()),
            Times.Never);
        Assert.DoesNotContain("heg_access=", httpContext.Response.Headers.SetCookie.ToString());
    }

    [Theory]
    [InlineData(null, "true")]
    [InlineData("", "true")]
    [InlineData("noura@example.com", null)]
    [InlineData("noura@example.com", "false")]
    public async Task GoogleCallback_Should_RedirectWithUnverifiedEmailAndAudit_When_GoogleEmailNotVerified(
        string? email, string? verified)
    {
        var harness = new AuthTestHarness();
        var claims = new List<Claim> { new("sub", "google-sub-1") };
        if (email is not null)
        {
            claims.Add(new Claim("email", email));
        }

        if (verified is not null)
        {
            claims.Add(new Claim("email_verified", verified));
        }

        var (controller, httpContext, _, mediator, _) = CreateController(
            harness,
            authenticateResult: SuccessTicket([.. claims]));

        var action = await controller.GoogleCallback(CancellationToken.None);

        Assert.Equal($"{Frontend}/sign-in?authError=google_unverified_email", Assert.IsType<RedirectResult>(action).Url);
        mediator.Verify(
            m => m.Send(It.IsAny<SignInWithGoogleCommand>(), It.IsAny<CancellationToken>()),
            Times.Never);
        Assert.DoesNotContain("heg_access=", httpContext.Response.Headers.SetCookie.ToString());
        Assert.Contains(harness.Audit.Records, r =>
            r.EventType == AuthenticationEventType.SignInWithGoogleFailed &&
            r.Outcome == AuthenticationOutcome.Failure &&
            r.ReasonCode == "google_unverified_email");
    }

    [Fact]
    public async Task GoogleCallback_Should_RedirectToFailedWithoutCookies_When_SignInCommandReturnsError()
    {
        var harness = new AuthTestHarness();
        var (controller, httpContext, _, _, _) = CreateController(
            harness,
            authenticateResult: SuccessTicket(
                new Claim("sub", "google-sub-1"),
                new Claim("email", "noura@example.com"),
                new Claim("email_verified", "true")),
            error: AuthErrors.GoogleFailed());
        httpContext.Request.Headers.Cookie = "heg_google_return=/checkout";

        var action = await controller.GoogleCallback(CancellationToken.None);

        Assert.Equal($"{Frontend}/sign-in?authError=google_failed", Assert.IsType<RedirectResult>(action).Url);
        Assert.DoesNotContain("heg_access=", httpContext.Response.Headers.SetCookie.ToString());
        Assert.DoesNotContain("heg_refresh=", httpContext.Response.Headers.SetCookie.ToString());
    }

    [Fact]
    public async Task GoogleEvents_Should_RedirectToGoogleCancelled_OnRemoteFailureAndAccessDenied()
    {
        var googleOptions = ResolveGoogleOptions();
        var services = new ServiceCollection()
            .AddSingleton<IOptions<AuthSecurityOptions>>(Options.Create(new AuthSecurityOptions { FrontendBaseUrl = Frontend }))
            .BuildServiceProvider();
        var scheme = new AuthenticationScheme(GoogleDefaults.AuthenticationScheme, GoogleDefaults.DisplayName, typeof(GoogleHandler));

        var failureContext = new DefaultHttpContext { RequestServices = services };
        await googleOptions.Events.OnRemoteFailure(new RemoteFailureContext(
            failureContext, scheme, new GoogleOptions(), new Exception("cancelled")));
        Assert.Equal($"{Frontend}/sign-in?authError=google_cancelled", failureContext.Response.Headers.Location.ToString());

        var deniedContext = new DefaultHttpContext { RequestServices = services };
        await googleOptions.Events.OnAccessDenied(new AccessDeniedContext(
            deniedContext, scheme, new GoogleOptions()));
        Assert.Equal($"{Frontend}/sign-in?authError=google_cancelled", deniedContext.Response.Headers.Location.ToString());
    }

    [Fact]
    public void GoogleAuthentication_Should_ConfigureHandlerOptionsFromConfiguration()
    {
        var options = ResolveGoogleOptions(includeGoogleConfig: true);

        Assert.Equal("/api/v1/auth/google/signin-google", options.CallbackPath);
        Assert.Equal(GoogleAuthenticationExtensions.ExternalScheme, options.SignInScheme);
        Assert.False(options.SaveTokens);
        Assert.True(options.UsePkce);
        Assert.Contains("email", options.Scope);
        Assert.Contains("profile", options.Scope);
        Assert.Equal("test-client-id", options.ClientId);
        Assert.NotNull(options.Events.OnRemoteFailure);
        Assert.NotNull(options.Events.OnAccessDenied);
        Assert.NotNull(options.Events.OnCreatingTicket);
    }

    [Fact]
    public async Task GoogleStart_Should_RedirectToFailedWithoutAuditOrCookie_When_GoogleCredentialsAreMissing()
    {
        var harness = new AuthTestHarness();
        var (controller, httpContext, _, _, _) = CreateController(
            harness,
            googleOptions: new GoogleAuthOptions());

        var result = await controller.GoogleStart("/checkout", CancellationToken.None);

        var redirect = Assert.IsType<RedirectResult>(result);
        Assert.Equal($"{Frontend}/sign-in?authError=google_failed", redirect.Url);
        Assert.Empty(harness.Audit.Records);
        Assert.True(string.IsNullOrEmpty(httpContext.Response.Headers.SetCookie.ToString()));
    }

    [Fact]
    public async Task AddGoogleAuthentication_Should_RegisterJwtWithoutGoogleScheme_When_DevelopmentCredentialsMissing()
    {
        var config = BuildConfiguration(includeGoogleConfig: false);
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddGoogleAuthentication(config, new FakeHostEnvironment { EnvironmentName = Environments.Development });
        await using var provider = services.BuildServiceProvider();

        var schemes = provider.GetRequiredService<Microsoft.AspNetCore.Authentication.IAuthenticationSchemeProvider>();
        var googleScheme = await schemes.GetSchemeAsync(GoogleDefaults.AuthenticationScheme);
        var jwtScheme = await schemes.GetSchemeAsync(
            Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme);

        Assert.Null(googleScheme);
        Assert.NotNull(jwtScheme);
    }

    [Fact]
    public void AddGoogleAuthentication_Should_ThrowOutsideDevelopment_When_CredentialsMissing()
    {
        var config = BuildConfiguration(includeGoogleConfig: false);
        var services = new ServiceCollection();
        var environment = new FakeHostEnvironment { EnvironmentName = Environments.Production };

        Assert.Throws<InvalidOperationException>(() =>
            services.AddGoogleAuthentication(config, environment));
    }

    [Fact]
    public async Task GoogleCallback_Should_NotExposeTokensOrSecretsInRedirectUrlOrCookiesBeyondContract()
    {
        var harness = new AuthTestHarness();
        var session = new SessionIssueResult(
            Guid.NewGuid(),
            "access-token-value",
            harness.Clock.UtcNow.AddMinutes(15),
            "refresh-token-value",
            harness.Clock.UtcNow.AddDays(30));
        var (controller, httpContext, _, _, _) = CreateController(
            harness,
            authenticateResult: SuccessTicket(
                new Claim("sub", "google-sub-1"),
                new Claim("email", "noura@example.com"),
                new Claim("email_verified", "true")),
            response: new SignInWithGoogleResponse(
                new UserDto(Guid.NewGuid(), "Noura", "noura@example.com", "Customer", null, false, ["google"], harness.Clock.UtcNow),
                session));
        httpContext.Request.Headers.Cookie = "heg_google_return=/account";

        var action = await controller.GoogleCallback(CancellationToken.None);

        var redirect = Assert.IsType<RedirectResult>(action);
        Assert.DoesNotContain("access-token-value", redirect.Url);
        Assert.DoesNotContain("refresh-token-value", redirect.Url);
        var cookies = ResponseCookies(httpContext);
        Assert.True(cookies[AuthCookieWriter.AccessCookie].HttpOnly);
        Assert.True(cookies[AuthCookieWriter.RefreshCookie].HttpOnly);
        Assert.Contains("Secure", httpContext.Response.Headers.SetCookie.ToString(), StringComparison.OrdinalIgnoreCase);
        Assert.Equal(
            "/api/v1/auth",
            cookies[AuthCookieWriter.RefreshCookie].Path.Value);
        Assert.Equal("/", cookies[AuthCookieWriter.AccessCookie].Path.Value);
    }

    private static GoogleOptions ResolveGoogleOptions(bool includeGoogleConfig = true)
    {
        var config = BuildConfiguration(includeGoogleConfig);
        var services = new ServiceCollection();
        services.AddGoogleAuthentication(config, new FakeHostEnvironment { EnvironmentName = Environments.Development });
        using var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<IOptionsMonitor<GoogleOptions>>().Get(GoogleDefaults.AuthenticationScheme);
    }

    private static IConfiguration BuildConfiguration(bool includeGoogleConfig)
    {
        var values = new Dictionary<string, string?>
        {
            ["Jwt:Issuer"] = "HardwareEcommerce.Api",
            ["Jwt:Audience"] = "HardwareEcommerce.Frontend",
            ["Jwt:SigningKey"] = "unit-test-signing-key-at-least-thirty-two-chars",
            ["Jwt:AccessTokenMinutes"] = "15",
            ["Auth:FrontendBaseUrl"] = Frontend
        };
        if (includeGoogleConfig)
        {
            values["Google:ClientId"] = "test-client-id";
            values["Google:ClientSecret"] = "test-client-secret";
        }

        return new ConfigurationBuilder().AddInMemoryCollection(values).Build();
    }

    private static AuthenticateResult SuccessTicket(params Claim[] claims)
    {
        var identity = new ClaimsIdentity(claims, authenticationType: GoogleDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, new AuthenticationProperties(), GoogleDefaults.AuthenticationScheme);
        return AuthenticateResult.Success(ticket);
    }

    private static Dictionary<string, SetCookieHeaderValue> ResponseCookies(HttpContext context)
    {
        var values = context.Response.Headers.SetCookie
            .SelectMany(header => SetCookieHeaderValue.ParseList([header!]))
            .ToDictionary(cookie => cookie.Name.Value!, cookie => cookie, StringComparer.Ordinal);
        return values;
    }

    private static (
        AuthController Controller,
        DefaultHttpContext HttpContext,
        Mock<IAuthenticationService> AuthService,
        Mock<IMediator> Mediator,
        FakeClock Clock) CreateController(
        AuthTestHarness harness,
        AuthenticateResult? authenticateResult = null,
        SignInWithGoogleResponse? response = null,
        Error? error = null,
        GoogleAuthOptions? googleOptions = null)
    {
        var authService = new Mock<IAuthenticationService>();
        authService
            .Setup(s => s.AuthenticateAsync(It.IsAny<HttpContext>(), GoogleAuthenticationExtensions.ExternalScheme))
            .ReturnsAsync(authenticateResult ?? AuthenticateResult.NoResult());
        authService
            .Setup(s => s.SignOutAsync(It.IsAny<HttpContext>(), It.IsAny<string?>(), It.IsAny<AuthenticationProperties?>()))
            .Returns(Task.CompletedTask);
        authService
            .Setup(s => s.ChallengeAsync(It.IsAny<HttpContext>(), It.IsAny<string?>(), It.IsAny<AuthenticationProperties?>()))
            .Returns(Task.CompletedTask);

        var mediator = new Mock<IMediator>();
        var defaultResponse = response ?? new SignInWithGoogleResponse(
            new UserDto(Guid.NewGuid(), "User", "user@example.com", "Customer", null, false, ["google"], harness.Clock.UtcNow),
            new SessionIssueResult(
                Guid.NewGuid(),
                "access-token",
                harness.Clock.UtcNow.AddMinutes(15),
                "refresh-token",
                harness.Clock.UtcNow.AddDays(30)));
        if (error is not null)
        {
            mediator
                .Setup(m => m.Send(It.IsAny<SignInWithGoogleCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((ErrorOr<SignInWithGoogleResponse>)error);
        }
        else
        {
            mediator
                .Setup(m => m.Send(It.IsAny<SignInWithGoogleCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((ErrorOr<SignInWithGoogleResponse>)defaultResponse);
        }

        var serviceProvider = new ServiceCollection()
            .AddSingleton(authService.Object)
            .BuildServiceProvider();
        var httpContext = new DefaultHttpContext
        {
            RequestServices = serviceProvider
        };
        httpContext.Request.Scheme = "https";
        httpContext.Request.Host = new HostString("api.hardwareeg.local");

        var controller = new AuthController(
            mediator.Object,
            new AuthCookieWriter(),
            harness.Audit,
            harness.Clock,
            Options.Create(harness.AuthOptions),
            Options.Create(googleOptions ?? new GoogleAuthOptions
            {
                ClientId = "test-client-id",
                ClientSecret = "test-client-secret"
            }))
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };

        return (controller, httpContext, authService, mediator, harness.Clock);
    }

    private sealed class FakeHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "HardwareEcommerce.Api";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
