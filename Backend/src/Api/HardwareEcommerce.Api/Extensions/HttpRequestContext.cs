using System.Text.Json;
using HardwareEcommerce.Application.Abstractions;

namespace HardwareEcommerce.Api.Http;

public sealed class HttpRequestContext(IHttpContextAccessor accessor) : IRequestContext
{
    private HttpContext? Context => accessor.HttpContext;

    public string? IpAddress => Context?.Connection.RemoteIpAddress?.ToString();

    public string? UserAgent
    {
        get
        {
            var value = Context?.Request.Headers.UserAgent.ToString();
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return value.Length <= 512 ? value : value[..512];
        }
    }

    public string AcceptLanguage => Context?.Request.Headers.AcceptLanguage.ToString() ?? string.Empty;

    public string? Origin => Context?.Request.Headers.Origin.ToString();

    public string Locale =>
        AcceptLanguage.TrimStart().StartsWith("ar", StringComparison.OrdinalIgnoreCase) ? "ar" : "en";
}

public sealed class OriginValidationMiddleware(RequestDelegate next)
{
    private const string AllowedMethods = "POST,PUT,PATCH,DELETE";

    public async Task InvokeAsync(HttpContext context, IConfiguration configuration)
    {
        if (HttpMethods.IsPost(context.Request.Method) ||
            HttpMethods.IsPut(context.Request.Method) ||
            HttpMethods.IsPatch(context.Request.Method) ||
            HttpMethods.IsDelete(context.Request.Method))
        {
            var origin = context.Request.Headers.Origin.ToString();
            if (!string.IsNullOrWhiteSpace(origin))
            {
                var allowed = configuration.GetSection("Auth:AllowedOrigins").Get<string[]>() ?? [];
                if (!allowed.Any(o => string.Equals(o.TrimEnd('/'), origin.TrimEnd('/'), StringComparison.OrdinalIgnoreCase)))
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        type = "https://hardwareeg.local/problems/csrf-origin-mismatch",
                        title = "Origin not allowed",
                        status = 403,
                        detail = "The request origin is not allowed.",
                        instance = context.Request.Path.Value,
                        code = "csrf_origin_mismatch"
                    }, new JsonSerializerOptions(JsonSerializerDefaults.Web), "application/problem+json");
                    return;
                }
            }
        }

        await next(context);
    }
}
