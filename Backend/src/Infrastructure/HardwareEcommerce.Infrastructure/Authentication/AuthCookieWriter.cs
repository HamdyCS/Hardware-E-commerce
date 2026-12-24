using Microsoft.AspNetCore.Http;

namespace HardwareEcommerce.Infrastructure.Authentication;

public sealed class AuthCookieWriter
{
    public const string AccessCookie = "heg_access";
    public const string RefreshCookie = "heg_refresh";
    public const string GoogleReturnCookie = "heg_google_return";
    public const string RefreshCookiePath = "/api/v1/auth";

    public void WriteAuthCookies(
        HttpResponse response,
        string accessToken,
        DateTimeOffset accessExpiresAt,
        string refreshToken,
        DateTimeOffset refreshExpiresAt,
        DateTimeOffset now)
    {
        response.Cookies.Append(AccessCookie, accessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = accessExpiresAt,
            MaxAge = accessExpiresAt > now ? accessExpiresAt - now : TimeSpan.FromMinutes(15),
            IsEssential = true
        });

        response.Cookies.Append(RefreshCookie, refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = RefreshCookiePath,
            Expires = refreshExpiresAt,
            MaxAge = refreshExpiresAt > now ? refreshExpiresAt - now : TimeSpan.FromDays(30),
            IsEssential = true
        });
    }

    public void ClearAuthCookies(HttpResponse response)
    {
        response.Cookies.Delete(AccessCookie, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        });
        response.Cookies.Delete(RefreshCookie, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = RefreshCookiePath
        });
    }

    public void WriteGoogleReturnCookie(HttpResponse response, string returnUrl)
    {
        response.Cookies.Append(GoogleReturnCookie, returnUrl, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/api/v1/auth/google",
            MaxAge = TimeSpan.FromMinutes(10),
            IsEssential = true
        });
    }

    public string? ReadGoogleReturnCookie(HttpRequest request)
    {
        return request.Cookies.TryGetValue(GoogleReturnCookie, out var value) ? value : null;
    }

    public void ClearGoogleReturnCookie(HttpResponse response)
    {
        response.Cookies.Delete(GoogleReturnCookie, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/api/v1/auth/google"
        });
    }
}
