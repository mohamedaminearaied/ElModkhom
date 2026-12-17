using ElModkhom.Web.Data;
using ElModkhom.Web.Models.ViewModels;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Controllers;

/// <summary>Public order tracking (order number + phone). Shows progress only, never the address or the items' prices.</summary>
public class TrackController(ApplicationDbContext db, OrderService orders) : Controller
{
    [HttpGet]
    public IActionResult Index(string? order) => View(new TrackViewModel { OrderNumber = order });

    [HttpPost]
    public async Task<IActionResult> Index(TrackViewModel input)
    {
        var lang = LanguageHelper.Current(Request);
        input.Searched = true;
        var number = (input.OrderNumber ?? "").Trim().ToUpperInvariant();
        var phone = Digits(input.Phone);
        if (number.Length is < 6 or > 40 || phone.Length < 8) return View(input);

        var order = await db.Orders.AsNoTracking().Include(o => o.TimelineEvents).Include(o => o.Items)
            .AsSplitQuery().FirstOrDefaultAsync(o => o.OrderNumber == number);
        // Same answer whether the number or the phone is wrong: no order enumeration.
        if (order is null || Digits(order.ShippingPhone).TakeLast(8).SequenceEqual(phone.TakeLast(8)) == false) return View(input);

        input.Order = order;
        var origins = await orders.OriginsAsync(order);
        input.Trail = TrailBuilder.Build(order, order.TimelineEvents.Where(e => e.IsVisibleToCustomer), origins, lang);
        return View(input);
    }

    private static string Digits(string? s) => new string((s ?? "").Where(char.IsDigit).ToArray());
}
