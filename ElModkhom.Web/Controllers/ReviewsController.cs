using ElModkhom.Web.Data;
using ElModkhom.Web.Models.Entities;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Controllers;

/// <summary>Verified reviews: only a customer whose order containing the piece was delivered can review it (one review per order line).</summary>
[Authorize]
public class ReviewsController(ApplicationDbContext db, UserManager<IdentityUser> userManager) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Create(int productId, int rating, string? comment)
    {
        var lang = LanguageHelper.Current(Request);
        var userId = userManager.GetUserId(User)!;
        if (rating is < 1 or > 5) rating = 5;
        comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
        if (comment is { Length: > 1000 }) comment = comment[..1000];

        var line = await db.OrderItems.Where(i => i.ProductId == productId && i.Order.UserId == userId && i.Order.Status == OrderStatus.Delivered
                                                  && !db.Reviews.Any(r => r.OrderItemId == i.Id))
            .OrderBy(i => i.Id).FirstOrDefaultAsync();
        if (line is null)
        {
            TempData["ReviewMessage"] = L.T(lang, "Only customers who received this piece can review it.", "Seuls les clients ayant reçu cette pièce peuvent la noter.");
            return RedirectToAction("Details", "Products", new { id = productId });
        }

        db.Reviews.Add(new Review { ProductId = productId, UserId = userId, OrderItemId = line.Id, Rating = rating, Comment = comment, IsApproved = false, CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();
        TempData["ReviewMessage"] = L.T(lang, "Thank you! Your review will appear once the shop has approved it.", "Merci ! Votre avis apparaîtra après validation par la boutique.");
        return RedirectToAction("Details", "Products", new { id = productId });
    }
}
