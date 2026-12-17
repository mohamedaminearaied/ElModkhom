using ElModkhom.Web.Data;
using ElModkhom.Web.Models.ViewModels;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Controllers;

public class ArtisansController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var lang = LanguageHelper.Current(Request);
        var artisans = await db.Artisans.AsNoTracking().Where(a => a.IsActive).Include(a => a.Translations).OrderBy(a => a.Id).ToListAsync();
        ViewBag.Language = lang;
        return View(artisans.Select(a => ToCard(a, lang)).ToList());
    }

    public async Task<IActionResult> Details(int id)
    {
        var lang = LanguageHelper.Current(Request);
        var artisan = await db.Artisans.AsNoTracking().Include(a => a.Translations).FirstOrDefaultAsync(a => a.Id == id && a.IsActive);
        if (artisan is null) return NotFound();
        var products = await db.Products.AsNoTracking().Where(p => p.IsActive && p.ArtisanId == id)
            .Include(p => p.Translations).Include(p => p.Images)
            .Include(p => p.Category).ThenInclude(c => c.Translations)
            .Include(p => p.Artisan).ThenInclude(a => a.Translations)
            .AsSplitQuery().OrderBy(p => p.Id).ToListAsync();
        var card = ToCard(artisan, lang);
        card.Products = products.Select(p => p.ToCard(lang)).ToList();
        await db.MarkFavoritesAsync(card.Products, User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);
        ViewBag.Language = lang;
        return View(card);
    }

    private static ArtisanCardViewModel ToCard(Models.Entities.Artisan a, string lang)
    {
        var t = a.Translations.FirstOrDefault(x => x.LanguageCode == lang) ?? a.Translations.FirstOrDefault(x => x.LanguageCode == "en") ?? a.Translations.FirstOrDefault();
        return new ArtisanCardViewModel
        {
            Id = a.Id,
            Name = t?.Name ?? "",
            Origin = string.Join(", ", new[] { a.Locality, a.Region }.Where(x => !string.IsNullOrWhiteSpace(x))),
            Biography = t?.Biography,
            Techniques = t?.Techniques
        };
    }
}
