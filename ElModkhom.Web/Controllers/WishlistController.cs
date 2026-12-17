using ElModkhom.Web.Data;
using ElModkhom.Web.Models.Entities;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Controllers;

public class WishlistController(ApplicationDbContext db, UserManager<IdentityUser> userManager) : Controller
{
    private const string DefaultName = "Favorites";

    [Authorize]
    public async Task<IActionResult> Index()
    {
        var lang = LanguageHelper.Current(Request);
        var userId = userManager.GetUserId(User)!;
        var ids = await db.WishlistItems.AsNoTracking().Where(w => w.Wishlist.UserId == userId)
            .OrderByDescending(w => w.AddedAt).Select(w => w.ProductId).ToListAsync();
        var loaded = await db.Products.AsNoTracking().Where(p => ids.Contains(p.Id) && p.IsActive)
            .Include(p => p.Translations).Include(p => p.Images)
            .Include(p => p.Category).ThenInclude(c => c.Translations)
            .Include(p => p.Artisan).ThenInclude(a => a.Translations)
            .AsSplitQuery().ToListAsync();
        var products = ids.Select(i => loaded.FirstOrDefault(p => p.Id == i)).Where(p => p != null).Select(p => p!).ToList();
        var cards = products.Select(p => p.ToCard(lang)).ToList();
        foreach (var c in cards) c.IsFavorite = true;
        ViewBag.Language = lang;
        return View(cards);
    }

    [HttpPost]
    public async Task<IActionResult> Toggle(int productId, string? returnUrl)
    {
        var back = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : "/Products";
        if (User.Identity?.IsAuthenticated != true)
            return Redirect("/Identity/Account/Login?returnUrl=" + Uri.EscapeDataString(back));

        var userId = userManager.GetUserId(User)!;
        if (!await db.Products.AnyAsync(p => p.Id == productId && p.IsActive)) return NotFound();

        var list = await db.Wishlists.Include(w => w.Items).FirstOrDefaultAsync(w => w.UserId == userId && w.Name == DefaultName);
        if (list is null)
        {
            list = new Wishlist { UserId = userId, Name = DefaultName, CreatedAt = DateTime.UtcNow, Items = new List<WishlistItem>() };
            db.Wishlists.Add(list);
        }
        var existing = list.Items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is null) list.Items.Add(new WishlistItem { ProductId = productId, AddedAt = DateTime.UtcNow });
        else db.WishlistItems.Remove(existing);
        await db.SaveChangesAsync();
        return LocalRedirect(back);
    }
}
