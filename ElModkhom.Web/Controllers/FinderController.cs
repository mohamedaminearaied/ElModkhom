using ElModkhom.Web.Data;
using ElModkhom.Web.Models.ViewModels;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Controllers;

/// <summary>The Finder (guided questions) and Gift Mode (recipient + occasion + budget), both scored by FinderService.</summary>
public class FinderController(ApplicationDbContext db, FinderService finder, SetService sets) : Controller
{
    public async Task<IActionResult> Index([FromQuery] FinderInput input, bool go = false)
    {
        var lang = LanguageHelper.Current(Request);
        var vm = await BuildAsync(input, lang, isGift: false);
        if (go)
        {
            var matches = await finder.MatchAsync(input, lang);
            vm.Searched = true;
            vm.Matches = matches.Select(m => ToCard(m, lang)).ToList();
            await db.MarkFavoritesAsync(vm.Matches, User.Identity?.IsAuthenticated == true ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value : null);
            await finder.SaveSessionAsync(Visitor.Key(HttpContext), "finder", input);
        }
        ViewBag.Language = lang;
        return View(vm);
    }

    public async Task<IActionResult> Gift(string? recipient, string? occasion, decimal? max, bool go = false)
    {
        var lang = LanguageHelper.Current(Request);
        var input = await finder.GiftInputAsync(recipient, occasion, max);
        var vm = await BuildAsync(input, lang, isGift: true);
        if (go)
        {
            var matches = await finder.MatchAsync(input, lang, take: 9);
            vm.Searched = true;
            vm.Matches = matches.Take(6).Select(m => ToCard(m, lang)).ToList();

            // A ready-made gift set: the best match of up to three different categories, with the set discount.
            var picked = new List<FinderMatch>();
            foreach (var m in matches)
            {
                if (picked.Any(x => x.Product.CategoryId == m.Product.CategoryId)) continue;
                picked.Add(m);
                if (picked.Count == 3) break;
            }
            if (picked.Count < 3) foreach (var m in matches.Where(x => picked.All(p => p.Product.Id != x.Product.Id))) { picked.Add(m); if (picked.Count == 3) break; }
            if (picked.Count >= SetPricing.MinPieces)
            {
                vm.SuggestedSet = picked.Select(m => ToCard(m, lang)).ToList();
                vm.SetSum = picked.Sum(m => m.Product.Price);
                vm.SetDiscount = SetPricing.Discount(vm.SetSum, picked.Count);
            }
            await finder.SaveSessionAsync(Visitor.Key(HttpContext), "gift", input);
        }
        ViewBag.Language = lang;
        ViewBag.Recipient = recipient; ViewBag.Occasion = occasion; ViewBag.Max = max;
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> AddGiftSet(int[] ids, string? source)
    {
        var lang = LanguageHelper.Current(Request);
        if (User.Identity?.IsAuthenticated != true)
            return Redirect("/Identity/Account/Login?returnUrl=" + Uri.EscapeDataString("/Finder/Gift"));

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;
        var name = L.T(lang, "Gift set", "Coffret cadeau");
        var (ok, error) = await sets.CreateAsync(userId, name, ids);
        TempData["CartMessage"] = ok ? L.T(lang, "Your gift set was added to the cart with the set discount.", "Votre coffret cadeau a été ajouté au panier avec la remise.")
                                      : L.T(lang, error ?? "The set could not be created.", error ?? "Le coffret n'a pas pu être créé.");
        if (ok && source == "gift") TempData["GiftMode"] = true;
        return RedirectToAction("Index", "Cart");
    }

    private async Task<FinderViewModel> BuildAsync(FinderInput input, string lang, bool isGift)
    {
        var vm = new FinderViewModel { Input = input, IsGift = isGift };
        vm.Uses = (await db.ProductUses.AsNoTracking().OrderBy(x => x.Id).ToListAsync())
            .Select(x => new FilterOption { Id = x.Id, Label = AttributeLabels.Translate(x.Name, lang), Selected = input.Use.Contains(x.Id) }).ToList();
        vm.Styles = (await db.Styles.AsNoTracking().OrderBy(x => x.Id).ToListAsync())
            .Select(x => new FilterOption { Id = x.Id, Label = AttributeLabels.Translate(x.Name, lang), Selected = input.Style.Contains(x.Id) }).ToList();
        vm.Colors = (await db.Colors.AsNoTracking().OrderBy(x => x.Id).ToListAsync())
            .Select(x => new FilterOption { Id = x.Id, Label = AttributeLabels.Translate(x.Name, lang), Hex = x.HexCode, Selected = input.Color.Contains(x.Id) }).ToList();
        return vm;
    }

    private static ProductCardViewModel ToCard(FinderMatch m, string lang)
    {
        var card = m.Product.ToCard(lang);
        card.Percent = m.Percent;
        card.Why = string.Join(" · ", m.Reasons.Distinct());
        return card;
    }
}
