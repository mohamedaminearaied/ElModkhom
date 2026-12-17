using ElModkhom.Web.Data;
using ElModkhom.Web.Models.ViewModels;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Controllers;

/// <summary>Build your own set: pick 3 to 8 different pieces, get 10 to 15 % off the set.</summary>
public class SetsController(ApplicationDbContext db, SetService sets) : Controller
{
    public async Task<IActionResult> Index()
    {
        var lang = LanguageHelper.Current(Request);
        var products = await db.Products.AsNoTracking().Where(p => p.IsActive && p.StockQuantity > 0)
            .Include(p => p.Translations).Include(p => p.Images)
            .Include(p => p.Category).ThenInclude(c => c.Translations)
            .Include(p => p.Artisan).ThenInclude(a => a.Translations)
            .AsSplitQuery().OrderBy(p => p.CategoryId).ThenBy(p => p.Id).ToListAsync();

        var vm = new SetBuilderViewModel();
        foreach (var group in products.GroupBy(p => p.CategoryId))
        {
            var cards = group.Select(p => p.ToCard(lang)).ToList();
            vm.Groups.Add((cards[0].CategoryName, cards));
        }
        ViewBag.Language = lang;
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Create(string? name, int[] ids)
    {
        var lang = LanguageHelper.Current(Request);
        if (User.Identity?.IsAuthenticated != true)
            return Redirect("/Identity/Account/Login?returnUrl=" + Uri.EscapeDataString("/Sets"));

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;
        var setName = string.IsNullOrWhiteSpace(name) ? L.T(lang, "My set", "Mon coffret") : name.Trim();
        var (ok, error) = await sets.CreateAsync(userId, setName, ids);
        if (!ok)
        {
            TempData["SetError"] = L.T(lang, error ?? "The set could not be created.", error ?? "Le coffret n'a pas pu être créé.");
            return RedirectToAction(nameof(Index));
        }
        TempData["CartMessage"] = L.T(lang, "Your set was added to the cart with the set discount.", "Votre coffret a été ajouté au panier avec la remise.");
        return RedirectToAction("Index", "Cart");
    }
}
