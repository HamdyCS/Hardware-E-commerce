using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.OAuth.Claims;
using HardwareEcommerce.Application.Common.Options;
using HardwareEcommerce.Infrastructure.Authentication;
using Microsoft.Extensions.Options;

namespace HardwareEcommerce.Api.Extensions;

public static class GoogleAuthenticationExtensions
{
    public const string ExternalScheme = "External";

    public static IServiceCollection AddGoogleAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var google = configuration.GetSection(GoogleAuthOptions.SectionName).Get<GoogleAuthOptions>() ?? new GoogleAuthOptions();
        var hasGoogleCredentials = !string.IsNullOrWhiteSpace(google.ClientId) && !string.IsNullOrWhiteSpace(google.ClientSecret);
        if (!environment.IsDevelopment() && !hasGoogleCredentials)
        {
            throw new InvalidOperationException("Google authentication requires ClientId and ClientSecret outside Development.");
        }

        var authenticationBuilder = services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
                options.DefaultForbidScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
                options.MapInboundClaims = false;
                options.TokenValidationParameters = JwtValidationParametersFactory.Create(jwt);
                options.Events = CookieAuthEvents.Create();
            })
            .AddCookie(ExternalScheme, options =>
            {
                options.Cookie.Name = "heg_external";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.ExpireTimeSpan = TimeSpan.FromMinutes(10);
                options.SlidingExpiration = false;
            });

        // Development may run without Google OAuth credentials (the SPA shows a localized
        // google_failed redirect when the button is used); production requires credentials above.
        if (hasGoogleCredentials)
        {
            authenticationBuilder.AddGoogle(options =>
            {
                options.ClientId = google.ClientId;
                options.ClientSecret = google.ClientSecret;
                options.CallbackPath = "/api/v1/auth/google/signin-google";
                options.SignInScheme = ExternalScheme;
                options.SaveTokens = false;
                options.UsePkce = true;
                options.Scope.Add("email");
                options.Scope.Add("profile");
                options.Events.OnCreatingTicket = context =>
                {
                    var identity = context.Identity;
                    if (identity is not null)
                    {
                        if (context.User.TryGetProperty("email_verified", out var verified))
                        {
                            identity.AddClaim(new System.Security.Claims.Claim(
                                "email_verified",
                                verified.ValueKind == System.Text.Json.JsonValueKind.True ? "true" : "false"));
                        }

                        if (context.User.TryGetProperty("email", out var email) && email.GetString() is { Length: > 0 } emailValue)
                        {
                            identity.AddClaim(new System.Security.Claims.Claim("email", emailValue));
                        }

                        if (context.User.TryGetProperty("sub", out var sub) && sub.GetString() is { Length: > 0 } subValue)
                        {
                            identity.AddClaim(new System.Security.Claims.Claim("sub", subValue));
                        }
                    }

                    return Task.CompletedTask;
                };
                options.Events.OnRemoteFailure = context =>
                {
                    context.Response.Redirect($"{FrontendBase(context.HttpContext)}/sign-in?authError=google_cancelled");
                    context.HandleResponse();
                    return Task.CompletedTask;
                };
                options.Events.OnAccessDenied = context =>
                {
                    context.Response.Redirect($"{FrontendBase(context.HttpContext)}/sign-in?authError=google_cancelled");
                    context.HandleResponse();
                    return Task.CompletedTask;
                };
            });
        }

        services.AddAuthorization(options =>
        {
            options.AddPolicy("CustomerOnly", policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.RequireClaim("typ", "access");
                policy.AddRequirements(new Polices.CustomerOnlyRequirement());
            });
        });
        services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, Polices.CustomerOnlyHandler>();

        return services;
    }

    private static string FrontendBase(HttpContext context)
    {
        var configured = context.RequestServices
            .GetRequiredService<IOptions<AuthSecurityOptions>>().Value.FrontendBaseUrl;
        return string.IsNullOrWhiteSpace(configured) ? "http://localhost:5173" : configured.TrimEnd('/');
    }
}
