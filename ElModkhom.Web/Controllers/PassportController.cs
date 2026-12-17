using ElModkhom.Web.Data;
using ElModkhom.Web.Models.ViewModels;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Controllers;

/// <summary>The "Piece Passport": a public identity card for each piece (maker, origin, technique, materials, care) with a QR code.</summary>
public class PassportController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(int id)
    {
        var lang = LanguageHelper.Current(Request);
        var p = await db.Products.AsNoTracking().Where(x => x.Id == id && x.IsActive)
            .Include(x => x.Translations).Include(x => x.Images)
            .Include(x => x.Category).ThenInclude(c => c.Translations)
            .Include(x => x.Artisan).ThenInclude(a => a.Translations)
            .Include(x => x.ProductMaterials).ThenInclude(m => m.Material)
            .Include(x => x.ProductColors).ThenInclude(m => m.Color)
            .Include(x => x.ProductStyles).ThenInclude(m => m.Style)
            .AsSplitQuery().FirstOrDefaultAsync();
        if (p is null) return NotFound();

        var tr = p.Translations.FirstOrDefault(t => t.LanguageCode == lang) ?? p.Translations.FirstOrDefault(t => t.LanguageCode == "en") ?? p.Translations.FirstOrDefault();
        var at = p.Artisan.Translations.FirstOrDefault(t => t.LanguageCode == lang) ?? p.Artisan.Translations.FirstOrDefault(t => t.LanguageCode == "en") ?? p.Artisan.Translations.FirstOrDefault();
        var cat = p.Category.Translations.FirstOrDefault(t => t.LanguageCode == lang) ?? p.Category.Translations.FirstOrDefault(t => t.LanguageCode == "en") ?? p.Category.Translations.FirstOrDefault();
        var materials = p.ProductMaterials.Select(m => m.Material.Name).ToList();

        var vm = new PassportViewModel
        {
            Product = p,
            Code = "EM-P" + p.Id.ToString("D4"),
            Name = tr?.Name ?? p.Slug,
            Description = tr?.Description ?? "",
            Category = cat?.Name ?? "",
            ArtisanName = at?.Name ?? "",
            ArtisanId = p.ArtisanId,
            Techniques = at?.Techniques,
            Origin = string.Join(", ", new[] { p.Artisan.Locality, p.Artisan.Region, "Tunisia" }.Where(x => !string.IsNullOrWhiteSpace(x))),
            Materials = materials.Select(m => AttributeLabels.Translate(m, lang)).ToList(),
            Colors = p.ProductColors.Select(c => AttributeLabels.Translate(c.Color.Name, lang)).ToList(),
            Styles = p.ProductStyles.Select(s => AttributeLabels.Translate(s.Style.Name, lang)).ToList(),
            Care = CareFor(materials, lang),
            Image = p.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault()
        };
        ViewBag.Language = lang;
        return View(vm);
    }

    // General guidance by material; the workshop's own instructions always come first.
    private static string CareFor(List<string> materials, string lang)
    {
        if (materials.Contains("Terracotta"))
            return L.T(lang, "Wash by hand with lukewarm water and a soft sponge. Avoid sudden temperature changes and let it dry completely before storing.",
                "Lavez à la main à l'eau tiède avec une éponge douce. Évitez les chocs thermiques et laissez sécher complètement avant de ranger.");
        if (materials.Contains("Glazed earthenware"))
            return L.T(lang, "Hand washing is recommended to protect the painted glaze. Avoid sudden temperature changes and abrasive sponges.",
                "Le lavage à la main est recommandé pour protéger l'émail peint. Évitez les chocs thermiques et les éponges abrasives.");
        return L.T(lang, "Wipe with a damp cloth and keep away from harsh cleaners. Handle with care: each piece is made by hand.",
            "Essuyez avec un chiffon humide, sans produits agressifs. Manipulez avec soin : chaque pièce est faite à la main.");
    }
}
