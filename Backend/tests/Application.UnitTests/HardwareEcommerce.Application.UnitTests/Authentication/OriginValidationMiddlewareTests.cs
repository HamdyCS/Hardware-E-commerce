using System.Text;
using System.Text.Json;
using HardwareEcommerce.Api.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace HardwareEcommerce.Application.UnitTests.Authentication;

public sealed class OriginValidationMiddlewareTests
{
    private static IConfiguration CreateConfiguration(params string[] allowedOrigins)
    {
        var values = allowedOrigins
            .Select((origin, index) => new KeyValuePair<string, string?>($"Auth:AllowedOrigins:{index}", origin))
            .ToArray();
        return new ConfigurationBuilder().AddInMemoryCollection(values).Build();
    }

    private static DefaultHttpContext CreateContext(string method, string? origin)
    {
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        context.Request.Path = "/api/v1/auth/sign-in/email";
        if (origin is not null)
        {
            context.Request.Headers.Origin = origin;
        }

        context.Response.Body = new MemoryStream();
        return context;
    }

    [Fact]
    public async Task InvokeAsync_Should_RejectWithCsrfProblem_When_OriginIsNotAllowed()
    {
        var nextCalled = false;
        var middleware = new OriginValidationMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });
        var context = CreateContext(HttpMethods.Post, "https://evil.example");
        var configuration = CreateConfiguration("http://localhost:5173");

        await middleware.InvokeAsync(context, configuration);

        Assert.False(nextCalled);
        Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
        Assert.StartsWith("application/problem+json", context.Response.ContentType);
        context.Response.Body.Position = 0;
        using var document = await JsonDocument.ParseAsync(context.Response.Body);
        Assert.Equal("csrf_origin_mismatch", document.RootElement.GetProperty("code").GetString());
        Assert.Equal(403, document.RootElement.GetProperty("status").GetInt32());
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("HEAD")]
    [InlineData("OPTIONS")]
    public async Task InvokeAsync_Should_AllowSafeMethod_When_OriginIsNotAllowed(string method)
    {
        var nextCalled = false;
        var middleware = new OriginValidationMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });
        var context = CreateContext(method, "https://evil.example");

        await middleware.InvokeAsync(context, CreateConfiguration("http://localhost:5173"));

        Assert.True(nextCalled);
    }

    [Theory]
    [InlineData("POST")]
    [InlineData("PUT")]
    [InlineData("PATCH")]
    [InlineData("DELETE")]
    public async Task InvokeAsync_Should_AllowMutatingRequest_When_ConfiguredOriginMatchesIgnoringCaseAndTrailingSlash(string method)
    {
        var nextCalled = false;
        var middleware = new OriginValidationMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });
        var context = CreateContext(method, "HTTP://LOCALHOST:5173/");

        await middleware.InvokeAsync(context, CreateConfiguration("http://localhost:5173"));

        Assert.True(nextCalled);
        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_Should_AllowMutatingRequestWithoutOriginHeader_When_NoBrowserOrigin()
    {
        var nextCalled = false;
        var middleware = new OriginValidationMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });
        var context = CreateContext(HttpMethods.Post, origin: null);

        await middleware.InvokeAsync(context, CreateConfiguration("http://localhost:5173"));

        Assert.True(nextCalled);
    }

    [Fact]
    public async Task InvokeAsync_Should_RejectAllMutatingOrigins_When_NoOriginsConfigured()
    {
        var nextCalled = false;
        var middleware = new OriginValidationMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });
        var context = CreateContext(HttpMethods.Post, "http://localhost:5173");

        await middleware.InvokeAsync(context, CreateConfiguration());

        Assert.False(nextCalled);
        Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
        Assert.Contains("csrf_origin_mismatch", Encoding.UTF8.GetString(((MemoryStream)context.Response.Body).ToArray()));
    }
}
