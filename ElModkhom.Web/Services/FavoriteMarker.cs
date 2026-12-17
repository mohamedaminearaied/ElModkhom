using ElModkhom.Web.Data;
using ElModkhom.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Services;

public static class FavoriteMarker
{
    public static async Task MarkFavoritesAsync(this ApplicationDbContext db, IEnumerable<ProductCardViewModel> cards, string? userId)
    {
        if (string.IsNullOrEmpty(userId)) return;
        var list = cards.ToList();
        if (list.Count == 0) return;
        var ids = list.Select(c => c.Id).ToList();
        var favorites = await db.WishlistItems.Where(w => w.Wishlist.UserId == userId && ids.Contains(w.ProductId))
            .Select(w => w.ProductId).ToListAsync();
        var set = new HashSet<int>(favorites);
        foreach (var c in list) c.IsFavorite = set.Contains(c.Id);
    }
}
