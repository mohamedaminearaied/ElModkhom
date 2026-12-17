using ElModkhom.Web.Data;
using ElModkhom.Web.Models;
using ElModkhom.Web.Models.ViewModels;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ElModkhom.Web.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q)
    {
        // Search lives on the shop page (filters, synonyms, paging).
        if (!string.IsNullOrWhiteSpace(q)) return RedirectToAction("Index", "Products", new { q });

        var lang = LanguageHelper.Current(Request);
        var products = await db.Products.AsNoTracking().Where(p => p.IsActive)
            .Include(p => p.Translations).Include(p => p.Images)
            .Include(p => p.Category).ThenInclude(c => c.Translations)
            .Include(p => p.Artisan).ThenInclude(a => a.Translations)
            .AsSplitQuery().OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id).ToListAsync();

        var latest = products.Take(6).Select(p => p.ToCard(lang)).ToList();
        await db.MarkFavoritesAsync(latest, User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);

        // Category tiles: name, count and the first piece's photo
        var categories = await db.Categories.AsNoTracking().Where(c => c.IsActive).Include(c => c.Translations).OrderBy(c => c.DisplayOrder).ToListAsync();
        var tiles = new List<(string Slug, string Name, int Count, string? Image)>();
        foreach (var c in categories)
        {
            var inCat = products.Where(p => p.CategoryId == c.Id).ToList();
            if (inCat.Count == 0) continue;
            var name = (c.Translations.FirstOrDefault(t => t.LanguageCode == lang) ?? c.Translations.FirstOrDefault(t => t.LanguageCode == "en") ?? c.Translations.FirstOrDefault())?.Name ?? c.Slug;
            tiles.Add((c.Slug, name, inCat.Count, inCat[0].Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault()));
        }

        var collections = await db.Collections.AsNoTracking().Where(c => c.IsActive).Include(c => c.Translations).OrderBy(c => c.Id).ToListAsync();
        var artisans = await db.Artisans.AsNoTracking().Where(a => a.IsActive).Include(a => a.Translations).OrderBy(a => a.Id).ToListAsync();

        ViewBag.Language = lang;
        ViewBag.Products = latest;
        ViewBag.Tiles = tiles;
        ViewBag.Collections = collections.Select(c => (c.Slug,
            (c.Translations.FirstOrDefault(t => t.LanguageCode == lang) ?? c.Translations.FirstOrDefault(t => t.LanguageCode == "en") ?? c.Translations.FirstOrDefault())?.Name ?? c.Slug,
            (c.Translations.FirstOrDefault(t => t.LanguageCode == lang) ?? c.Translations.FirstOrDefault(t => t.LanguageCode == "en") ?? c.Translations.FirstOrDefault())?.Description)).ToList();
        ViewBag.Artisans = artisans.Select(a => (a.Id,
            (a.Translations.FirstOrDefault(t => t.LanguageCode == lang) ?? a.Translations.FirstOrDefault(t => t.LanguageCode == "en") ?? a.Translations.FirstOrDefault())?.Name ?? "",
            string.Join(", ", new[] { a.Locality, a.Region }.Where(x => !string.IsNullOrWhiteSpace(x))))).ToList();
        return View();
    }

    public IActionResult SetLanguage(string culture, string? returnUrl)
    {
        if (culture is not ("en" or "fr" or "ar")) culture = "en";
        Response.Cookies.Append("culture", culture, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            IsEssential = true,
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps
        });
        return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl) ? "/" : returnUrl);
    }

    /// <summary>Cookie banner answer. "accept" allows the anonymous analytics cookie; anything else refuses it.</summary>
    [HttpPost]
    public IActionResult Consent(string choice, string? returnUrl)
    {
        Response.Cookies.Append(Visitor.ConsentCookie, choice == "accept" ? "1" : "0", new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            IsEssential = true,
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps
        });
        if (choice != "accept") Response.Cookies.Delete(Visitor.CookieName);
        return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl) ? "/" : returnUrl);
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
