using ElModkhom.Web.Data;
using ElModkhom.Web.Models.Entities;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Controllers;

public class CartController(ApplicationDbContext db, SetService sets, UserManager<IdentityUser> userManager) : Controller
{
    [Authorize]
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User)!;
        var cart = await db.Carts.Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p.Translations)
            .Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p.Images)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.UserId == userId);
        ViewBag.Language = LanguageHelper.Current(Request);
        ViewBag.Sets = cart is null ? new List<CartSet>() : await sets.RevalidateAsync(cart);
        return View(cart);
    }

    // Not [Authorize]: a signed-out shopper is sent to sign in and returned to the product page.
    [HttpPost]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            var back = Url.Action("Details", "Products", new { id = productId }) ?? "/";
            return Redirect("/Identity/Account/Login?returnUrl=" + Uri.EscapeDataString(back));
        }

        var lang = LanguageHelper.Current(Request);
        quantity = Math.Clamp(quantity, 1, 20);
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == productId && p.IsActive);
        if (product is null) return NotFound();
        if (product.StockQuantity < quantity)
        {
            TempData["CartMessage"] = L.T(lang, "The requested quantity is not currently available.", "La quantité demandée n'est pas disponible.");
            return RedirectToAction("Details", "Products", new { id = productId });
        }
        var userId = userManager.GetUserId(User)!;
        var cart = await db.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart is null)
        {
            cart = new Cart { UserId = userId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Items = new List<CartItem>() };
            db.Carts.Add(cart);
        }
        var line = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (line is null) cart.Items.Add(new CartItem { ProductId = productId, Quantity = quantity });
        else line.Quantity = Math.Min(line.Quantity + quantity, product.StockQuantity);
        cart.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        TempData["CartMessage"] = L.T(lang, "Added to your cart.", "Ajouté à votre panier.");
        return RedirectToAction(nameof(Index));
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Update(int id, int quantity)
    {
        var lang = LanguageHelper.Current(Request);
        var userId = userManager.GetUserId(User)!;
        var line = await db.CartItems.Include(i => i.Cart).ThenInclude(c => c.Items).Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.Id == id && i.Cart.UserId == userId);
        if (line is null) return RedirectToAction(nameof(Index));

        var cart = line.Cart;
        if (quantity <= 0) db.CartItems.Remove(line);
        else
        {
            var capped = Math.Min(quantity, Math.Min(line.Product.StockQuantity, 20));
            if (capped < quantity)
                TempData["CartMessage"] = L.F(lang, "Only {0} available for this piece.", "Seulement {0} disponible(s) pour cette pièce.", capped);
            line.Quantity = Math.Max(capped, 1);
        }
        cart.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await sets.RevalidateAsync(cart);
        return RedirectToAction(nameof(Index));
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Remove(int id)
    {
        var userId = userManager.GetUserId(User)!;
        var line = await db.CartItems.Include(i => i.Cart).ThenInclude(c => c.Items).FirstOrDefaultAsync(i => i.Id == id && i.Cart.UserId == userId);
        if (line is not null)
        {
            var cart = line.Cart;
            db.CartItems.Remove(line);
            await db.SaveChangesAsync();
            await sets.RevalidateAsync(cart);
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> RemoveSet(int id)
    {
        var userId = userManager.GetUserId(User)!;
        var set = await db.CartSets.Include(s => s.Cart).FirstOrDefaultAsync(s => s.Id == id && s.Cart.UserId == userId);
        if (set is not null) { db.CartSets.Remove(set); await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
