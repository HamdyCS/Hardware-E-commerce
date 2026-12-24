using System.Text;
using System.Text.Json;
using HardwareEcommerce.Api.Middleware;
using HardwareEcommerce.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class ErrorResponseContentTypeTests
{
    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/v1/auth/checkout-eligibility";
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static async Task<JsonDocument> ReadJsonAsync(HttpResponse response)
    {
        response.Body.Position = 0;
        return await JsonDocument.ParseAsync(response.Body);
    }

    [Fact]
    public async Task OnChallenge_Should_WriteProblemJsonSessionInvalid_WithoutLeakingSecrets()
    {
        var httpContext = CreateContext();
        var events = CookieAuthEvents.Create();
        var challengeContext = new JwtBearerChallengeContext(
            httpContext,
            new AuthenticationScheme(JwtBearerDefaults.AuthenticationScheme, JwtBearerDefaults.AuthenticationScheme, typeof(JwtBearerHandler)),
            new JwtBearerOptions(),
            new AuthenticationProperties());

        await events.OnChallenge(challengeContext);

        Assert.Equal(StatusCodes.Status401Unauthorized, httpContext.Response.StatusCode);
        Assert.StartsWith("application/problem+json", httpContext.Response.ContentType);
        using var json = await ReadJsonAsync(httpContext.Response);
        Assert.Equal("session_invalid", json.RootElement.GetProperty("code").GetString());
        var body = Encoding.UTF8.GetString(((MemoryStream)httpContext.Response.Body).ToArray());
        Assert.DoesNotContain("secret", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("token", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task OnForbidden_Should_WriteProblemJsonForbidden()
    {
        var httpContext = CreateContext();
        var events = CookieAuthEvents.Create();
        var forbiddenContext = new ForbiddenContext(
            httpContext,
            new AuthenticationScheme(JwtBearerDefaults.AuthenticationScheme, JwtBearerDefaults.AuthenticationScheme, typeof(JwtBearerHandler)),
            new JwtBearerOptions());

        await events.OnForbidden(forbiddenContext);

        Assert.Equal(StatusCodes.Status403Forbidden, httpContext.Response.StatusCode);
        Assert.StartsWith("application/problem+json", httpContext.Response.ContentType);
        using var json = await ReadJsonAsync(httpContext.Response);
        Assert.Equal("forbidden", json.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task TryHandleAsync_Should_WriteGenericProblemJsonWithoutExceptionDetail()
    {
        var httpContext = CreateContext();
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);
        const string sensitiveDetail = "Server=secret;Password=super-secret-password";

        var handled = await handler.TryHandleAsync(
            httpContext,
            new InvalidOperationException(sensitiveDetail),
            CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status500InternalServerError, httpContext.Response.StatusCode);
        Assert.StartsWith("application/problem+json", httpContext.Response.ContentType);
        using var json = await ReadJsonAsync(httpContext.Response);
        Assert.Equal("unexpected_error", json.RootElement.GetProperty("code").GetString());
        var body = Encoding.UTF8.GetString(((MemoryStream)httpContext.Response.Body).ToArray());
        Assert.DoesNotContain("super-secret-password", body);
        Assert.DoesNotContain("InvalidOperationException", body);
    }
}
