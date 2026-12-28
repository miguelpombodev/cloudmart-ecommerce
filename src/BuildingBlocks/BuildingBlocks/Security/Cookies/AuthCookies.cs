using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Security.Cookies;

public static class AuthCookies
{
  public const string AccessToken = "access_token";

  private const string RefreshToken = "refresh_token";

  public static void SetAccessToken(HttpResponse response, string jwtToken, DateTimeOffset expiresAt)
  {
    response.Cookies.Append(
      AccessToken,
      jwtToken,
      new CookieOptions
      {
        HttpOnly = true,
        Secure = response.HttpContext.Request.IsHttps,
        SameSite = SameSiteMode.Lax,
        Expires = expiresAt,
        Path = "/",
        IsEssential = true,
      });
  }

  public static void SetRefreshToken(HttpResponse response, string token, DateTimeOffset expiresAt)
  {
    response.Cookies.Append(
      RefreshToken,
      token,
      new CookieOptions
      {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Expires = expiresAt,
        IsEssential = true
      });
  }

  public static string? RetrieveAcessTokenFromCookie(HttpRequest request)
  {
    string? accessToken = request.Cookies[AccessToken];

    return string.IsNullOrWhiteSpace(accessToken) ? null : accessToken;
  }
}
