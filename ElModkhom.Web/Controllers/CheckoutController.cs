using ElModkhom.Web.Data;
using ElModkhom.Web.Models.ViewModels;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Controllers;

[Authorize]
public class CheckoutController(ApplicationDbContext db, OrderService orders, SetService sets, UserManager<IdentityUser> userManager) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User)!;
        var vm = new CheckoutViewModel();
        var last = await db.Orders.AsNoTracking().Where(o => o.UserId == userId).OrderByDescending(o => o.CreatedAt).FirstOrDefaultAsync();
        if (last is not null)
        {
            vm.FullName = last.ShippingFullName; vm.Phone = last.ShippingPhone; vm.Address = last.ShippingAddress;
            vm.City = last.ShippingCity; vm.PostalCode = last.ShippingPostalCode;
        }
        // Coming from Gift Mode: the gift box is pre-selected
        if (TempData["GiftMode"] is true) { vm.IsGift = true; vm.GiftPackaging = "gift-box"; }
        if (!await FillAsync(vm, userId)) return RedirectToAction("Index", "Cart");
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel input)
    {
        var userId = userManager.GetUserId(User)!;
        var lang = LanguageHelper.Current(Request);
        if (!await FillAsync(input, userId)) return RedirectToAction("Index", "Cart");
        if (!ModelState.IsValid) return View(input);

        var (order, error) = await orders.PlaceAsync(userId, input, lang);
        if (order is null)
        {
            ModelState.AddModelError(string.Empty, error ?? "Could not place the order.");
            return View(input);
        }
        return RedirectToAction("Confirmation", "Orders", new { id = order.Id });
    }

    private async Task<bool> FillAsync(CheckoutViewModel vm, string userId)
    {
        var lang = LanguageHelper.Current(Request);
        var cart = await db.Carts.Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p.Translations)
            .Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p.Images)
            .AsSplitQuery().FirstOrDefaultAsync(c => c.UserId == userId);
        vm.Lines = new List<CheckoutLine>();
        if (cart is null || cart.Items.Count == 0) return false;
        foreach (var item in cart.Items)
        {
            vm.Lines.Add(new CheckoutLine
            {
                Name = (item.Product.Translations.FirstOrDefault(t => t.LanguageCode == lang) ?? item.Product.Translations.FirstOrDefault(t => t.LanguageCode == "en") ?? item.Product.Translations.FirstOrDefault())?.Name ?? item.Product.Slug,
                ImageUrl = item.Product.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault(),
                Quantity = item.Quantity,
                UnitPrice = item.Product.Price
            });
        }
        var cartSets = await sets.RevalidateAsync(cart);
        vm.SetDiscount = cartSets.Sum(s => s.DiscountAmount);
        vm.SetNames = cartSets.Select(s => s.Name).ToList();
        return true;
    }
}
