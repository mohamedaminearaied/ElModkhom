using ElModkhom.Web.Data;
using ElModkhom.Web.Models.Entities;
using ElModkhom.Web.Models.ViewModels;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Controllers;

/// <summary>The customer's side of an order: list, confirmation, tracking, receipt, confirm total, pay, cancel. Every query is filtered by the signed-in user.</summary>
[Authorize]
public class OrdersController(ApplicationDbContext db, OrderService orders, UserManager<IdentityUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User)!;
        var list = await db.Orders.AsNoTracking().Include(o => o.Items)
            .Where(o => o.UserId == userId).OrderByDescending(o => o.CreatedAt).ToListAsync();
        return View(list);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await LoadAsync(id, tracking: false);
        if (order is null) return NotFound();
        await PrepareAsync(order);
        return View(order);
    }

    /// <summary>"Thank you" page right after the order is placed: what happens next + QR code to the public tracking page.</summary>
    public async Task<IActionResult> Confirmation(int id)
    {
        var order = await LoadAsync(id, tracking: false);
        if (order is null) return NotFound();
        await PrepareAsync(order);
        return View(order);
    }

    /// <summary>Receipt / invoice (printable). Available once the order is paid or cash on delivery was chosen.</summary>
    public async Task<IActionResult> Receipt(int id)
    {
        var order = await LoadAsync(id, tracking: false);
        if (order is null) return NotFound();
        await PrepareAsync(order);
        return View(order);
    }

    [HttpGet]
    public async Task<IActionResult> Pay(int id)
    {
        var order = await LoadAsync(id, tracking: false);
        if (order is null) return NotFound();
        if (order.Status != OrderStatus.AwaitingPayment) return RedirectToAction(nameof(Details), new { id });
        await PrepareAsync(order);
        return View(order);
    }

    [HttpPost]
    public async Task<IActionResult> Pay(int id, string method, string? outcome)
    {
        var lang = LanguageHelper.Current(Request);
        var order = await LoadAsync(id, tracking: true);
        if (order is null) return NotFound();
        var result = await orders.PayAsync(order, method, outcome == "fail", userManager.GetUserId(User)!);
        if (result.Ok) return RedirectToAction(nameof(Receipt), new { id });
        TempData["OrderError"] = result.Text(lang);
        return RedirectToAction(nameof(Pay), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> ConfirmTotal(int id)
    {
        var lang = LanguageHelper.Current(Request);
        var order = await LoadAsync(id, tracking: true);
        if (order is null) return NotFound();
        var result = await orders.ConfirmTotalAsync(order, userManager.GetUserId(User)!);
        if (!result.Ok) TempData["OrderError"] = result.Text(lang);
        return result.Ok ? RedirectToAction(nameof(Pay), new { id }) : RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var lang = LanguageHelper.Current(Request);
        var order = await LoadAsync(id, tracking: true);
        if (order is null) return NotFound();
        var result = await orders.CancelAsync(order, userManager.GetUserId(User)!, byAdmin: false);
        TempData[result.Ok ? "OrderMessage" : "OrderError"] = result.Ok ? L.T(lang, "Order cancelled.", "Commande annulée.") : result.Text(lang);
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PrepareAsync(Order order)
    {
        var lang = LanguageHelper.Current(Request);
        var origins = await orders.OriginsAsync(order);
        ViewBag.Language = lang;
        ViewBag.Trail = TrailBuilder.Build(order, order.TimelineEvents.Where(e => e.IsVisibleToCustomer), origins, lang);
        ViewBag.Origins = origins;
    }

    private async Task<Order?> LoadAsync(int id, bool tracking)
    {
        var userId = userManager.GetUserId(User)!;
        IQueryable<Order> query = db.Orders;
        if (!tracking) query = query.AsNoTracking();
        return await query.Include(o => o.Items).Include(o => o.Payments).Include(o => o.TimelineEvents).Include(o => o.OrderSets)
            .AsSplitQuery().FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
    }
}
