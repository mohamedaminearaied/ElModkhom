using System.Security.Claims;

namespace ElModkhom.Web.Services;

/// <summary>
/// Identifies who is browsing for analytics (ProductViews, SearchLogs, FinderSessions): the account id when
/// signed in; otherwise a random anonymous id in a HttpOnly cookie, but ONLY if the visitor accepted the
/// cookie banner (em_consent=1). Without consent, everything is recorded under one shared "anon:no-consent" key.
/// </summary>
public static class Visitor
{
    public const string CookieName = "em_vid";
    public const string ConsentCookie = "em_consent";

    public static bool HasChosen(HttpRequest request) => request.Cookies.ContainsKey(ConsentCookie);

    public static string Key(HttpContext ctx)
    {
        var userId = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userId)) return userId;
        if (ctx.Request.Cookies[ConsentCookie] != "1") return "anon:no-consent";

        string? id;
        if (!ctx.Request.Cookies.TryGetValue(CookieName, out id) || !Guid.TryParse(id, out _))
        {
            id = Guid.NewGuid().ToString("N");
            ctx.Response.Cookies.Append(CookieName, id, new CookieOptions
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Lax,
                Secure = ctx.Request.IsHttps,
                IsEssential = false,
                Expires = DateTimeOffset.UtcNow.AddYears(1)
            });
        }
        return "anon:" + id;
    }
}
