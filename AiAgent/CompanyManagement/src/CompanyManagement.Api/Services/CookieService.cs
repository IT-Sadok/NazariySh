using CompanyManagement.Application.Interfaces;

namespace CompanyManagement.Api.Services;

public class CookieService(IHttpContextAccessor httpContextAccessor) : ICookieService
{
    public string? GetCookie(string key)
    {
        var cookies = httpContextAccessor.HttpContext?.Request.Cookies;

        return cookies is not null && cookies.TryGetValue(key, out var value) ? value : null;
    }

    public void SetCookie(string key, string value, DateTime expiresAt)
    {
        var options = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = expiresAt
        };

        httpContextAccessor.HttpContext?.Response.Cookies.Append(key, value, options);
    }

    public void RemoveCookie(string key)
    {
        httpContextAccessor.HttpContext?.Response.Cookies.Delete(key);
    }
}
