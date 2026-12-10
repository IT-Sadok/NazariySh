namespace CompanyManagement.Application.Interfaces;

public interface ICookieService
{
    string? GetCookie(string key);

    void SetCookie(string key, string value, DateTime expiresAt);

    void RemoveCookie(string key);
}
