using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace HardwareEcommerce.Infrastructure.Authentication;

public static class CookieAuthEvents
{
    public static JwtBearerEvents Create()
    {
        return new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Cookies.TryGetValue(AuthCookieWriter.AccessCookie, out var token) &&
                    !string.IsNullOrWhiteSpace(token))
                {
                    context.Token = token;
                }
                return Task.CompletedTask;
            },
            OnTokenValidated = async context =>
            {
                var principal = context.Principal;
                var typ = principal?.FindFirstValue("typ");
                if (typ != "access" ||
                    !Guid.TryParse(principal?.FindFirstValue(JwtRegisteredClaimNames.Sub), out var userId) ||
                    !Guid.TryParse(principal?.FindFirstValue("sid"), out var sessionId))
                {
                    context.Fail("session_invalid");
                    return;
                }

                var validator = context.HttpContext.RequestServices.GetRequiredService<SessionStatusValidator>();
                var user = await validator.ValidateAsync(userId, sessionId, context.HttpContext.RequestAborted);
                if (user is null)
                {
                    context.Fail("session_invalid");
                }
            },
            OnChallenge = async context =>
            {
                context.HandleResponse();
                if (context.Response.HasStarted)
                {
                    return;
                }

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new
                {
                    type = "https://hardwareeg.local/problems/session-invalid",
                    title = "Authentication required",
                    status = 401,
                    detail = "Your session is invalid or has expired.",
                    instance = context.Request.Path.Value,
                    code = "session_invalid"
                }, options: null, contentType: "application/problem+json");
            },
            OnForbidden = async context =>
            {
                if (context.Response.HasStarted)
                {
                    return;
                }

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new
                {
                    type = "https://hardwareeg.local/problems/forbidden",
                    title = "Forbidden",
                    status = 403,
                    detail = "You do not have permission to perform this action.",
                    instance = context.Request.Path.Value,
                    code = "forbidden"
                }, options: null, contentType: "application/problem+json");
            }
        };
    }
}
