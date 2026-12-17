using ElModkhom.Web.Data;
using ElModkhom.Web.Models.Entities;
using ElModkhom.Web.Models.ViewModels;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Controllers;

public class ProductsController(ApplicationDbContext db, SearchService search, ILogger<ProductsController> logger) : Controller
{
    private const int PageSize = 12;

    // ------------------------------------------------------------ shop with filters
    public async Task<IActionResult> Index([FromQuery] ShopFilter filter)
    {
        var lang = LanguageHelper.Current(Request);
        filter.Page = Math.Max(1, filter.Page);
        if (filter.Sort is not ("newest" or "price_asc" or "price_desc" or "name")) filter.Sort = "newest";

        IQueryable<Product> query = db.Products.AsNoTracking().Where(p => p.IsActive);
        string? searchNote = null;

        if (!string.IsNullOrWhiteSpace(filter.Q))
        {
            filter.Q = filter.Q.Trim();
            if (filter.Q.Length > 100) filter.Q = filter.Q[..100];
            var terms = await search.ExpandAsync(filter.Q);
            var ids = await search.MatchingProductIdsAsync(terms);
            query = query.Where(p => ids.Contains(p.Id));
            if (terms.Count > 1)
                searchNote = L.T(lang, "Search also covers: ", "Recherche élargie à : ") + string.Join(", ", terms.Skip(1));
        }
        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            var slug = filter.Category;
            query = query.Where(p => p.Category.Slug == slug);
        }
        if (!string.IsNullOrWhiteSpace(filter.Collection))
        {
            var col = filter.Collection;
            query = query.Where(p => p.ProductCollections.Any(x => x.Collection.Slug == col));
        }
        if (filter.Material.Count > 0) { var m = filter.Material; query = query.Where(p => p.ProductMaterials.Any(x => m.Contains(x.MaterialId))); }
        if (filter.Color.Count > 0) { var c = filter.Color; query = query.Where(p => p.ProductColors.Any(x => c.Contains(x.ColorId))); }
        if (filter.Style.Count > 0) { var s = filter.Style; query = query.Where(p => p.ProductStyles.Any(x => s.Contains(x.StyleId))); }
        if (filter.Use.Count > 0) { var u = filter.Use; query = query.Where(p => p.ProductUses.Any(x => u.Contains(x.ProductUseId))); }
        if (filter.MinPrice.HasValue) { var min = filter.MinPrice.Value; query = query.Where(p => p.Price >= min); }
        if (filter.MaxPrice.HasValue) { var max = filter.MaxPrice.Value; query = query.Where(p => p.Price <= max); }
        if (filter.InStock) query = query.Where(p => p.StockQuantity > 0);

        query = filter.Sort switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "name" => query.OrderBy(p => p.Slug),
            _ => query.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id)
        };

        var total = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
        if (filter.Page > totalPages) filter.Page = totalPages;

        var page = await query.Skip((filter.Page - 1) * PageSize).Take(PageSize)
            .Include(p => p.Translations).Include(p => p.Images)
            .Include(p => p.Category).ThenInclude(c => c.Translations)
            .Include(p => p.Artisan).ThenInclude(a => a.Translations)
            .AsSplitQuery().ToListAsync();

        var vm = new ShopViewModel
        {
            Filter = filter,
            PageSize = PageSize,
            Total = total,
            Products = page.Select(p => p.ToCard(lang)).ToList(),
            SearchNote = searchNote
        };

        // Filter options with live counts
        var categoryCounts = (await db.Products.AsNoTracking().Where(p => p.IsActive)
            .GroupBy(p => p.CategoryId).Select(g => new { CategoryId = g.Key, Count = g.Count() }).ToListAsync())
            .ToDictionary(x => x.CategoryId, x => x.Count);
        var categories = await db.Categories.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.DisplayOrder)
            .Include(c => c.Translations).ToListAsync();
        vm.Categories = categories.Where(c => (categoryCounts.TryGetValue(c.Id, out var any) ? any : 0) > 0 || c.Slug == filter.Category).Select(c => new CategoryOption
        {
            Slug = c.Slug,
            Label = c.Translations.FirstOrDefault(tr => tr.LanguageCode == lang)?.Name ?? c.Translations.FirstOrDefault()?.Name ?? c.Slug,
            Count = categoryCounts.TryGetValue(c.Id, out var cnt) ? cnt : 0
        }).ToList();

        vm.Materials = (await db.Materials.AsNoTracking().OrderBy(x => x.Name)
            .Select(x => new { x.Id, x.Name, Count = x.ProductMaterials.Count(pm => pm.Product.IsActive) }).ToListAsync())
            .Select(x => new FilterOption { Id = x.Id, Label = AttributeLabels.Translate(x.Name, lang), Count = x.Count, Selected = filter.Material.Contains(x.Id) }).ToList();
        vm.Colors = (await db.Colors.AsNoTracking().OrderBy(x => x.Name)
            .Select(x => new { x.Id, x.Name, x.HexCode, Count = x.ProductColors.Count(pc => pc.Product.IsActive) }).ToListAsync())
            .Select(x => new FilterOption { Id = x.Id, Label = AttributeLabels.Translate(x.Name, lang), Hex = x.HexCode, Count = x.Count, Selected = filter.Color.Contains(x.Id) }).ToList();
        vm.Styles = (await db.Styles.AsNoTracking().OrderBy(x => x.Name)
            .Select(x => new { x.Id, x.Name, Count = x.ProductStyles.Count(ps => ps.Product.IsActive) }).ToListAsync())
            .Select(x => new FilterOption { Id = x.Id, Label = AttributeLabels.Translate(x.Name, lang), Count = x.Count, Selected = filter.Style.Contains(x.Id) }).ToList();
        vm.Uses = (await db.ProductUses.AsNoTracking().OrderBy(x => x.Name)
            .Select(x => new { x.Id, x.Name, Count = x.ProductUseLinks.Count(pu => pu.Product.IsActive) }).ToListAsync())
            .Select(x => new FilterOption { Id = x.Id, Label = AttributeLabels.Translate(x.Name, lang), Count = x.Count, Selected = filter.Use.Contains(x.Id) }).ToList();

        var collectionRows = await db.Collections.AsNoTracking().Where(c => c.IsActive).Include(c => c.Translations).OrderBy(c => c.Id).ToListAsync();
        var collectionCounts = (await db.ProductCollections.AsNoTracking().Where(pc => pc.Product.IsActive)
            .Select(pc => pc.CollectionId).ToListAsync()).GroupBy(i => i).ToDictionary(g => g.Key, g => g.Count());
        vm.Collections = collectionRows.Select(c => new CategoryOption
        {
            Slug = c.Slug,
            Label = (c.Translations.FirstOrDefault(tr => tr.LanguageCode == lang) ?? c.Translations.FirstOrDefault(tr => tr.LanguageCode == "en") ?? c.Translations.FirstOrDefault())?.Name ?? c.Slug,
            Count = collectionCounts.TryGetValue(c.Id, out var cc) ? cc : 0
        }).Where(c => c.Count > 0).ToList();

        await db.MarkFavoritesAsync(vm.Products, User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);

        var prices = await db.Products.AsNoTracking().Where(p => p.IsActive).Select(p => p.Price).ToListAsync();
        vm.PriceFloor = prices.Count > 0 ? Math.Floor(prices.Min()) : 0;
        vm.PriceCeiling = prices.Count > 0 ? Math.Ceiling(prices.Max()) : 0;

        // Analytics: remember what people search for (anonymous id in a cookie, or the account id)
        if (!string.IsNullOrWhiteSpace(filter.Q) && filter.Page == 1)
        {
            try
            {
                db.SearchLogs.Add(new SearchLog
                {
                    UserId = Visitor.Key(HttpContext),
                    Query = filter.Q.Length > 150 ? filter.Q[..150] : filter.Q,
                    LanguageCode = lang,
                    ResultCount = total,
                    CreatedAt = DateTime.UtcNow
                });
                await db.SaveChangesAsync();
            }
            catch (Exception ex) { logger.LogWarning(ex, "Could not save the search log"); }
        }

        ViewBag.Language = lang;
        return View(vm);
    }

    // ------------------------------------------------------------ product page
    public async Task<IActionResult> Details(int id)
    {
        var product = await db.Products.AsNoTracking().Where(p => p.Id == id && p.IsActive)
            .Include(p => p.Translations).Include(p => p.Images)
            .Include(p => p.Category).ThenInclude(c => c.Translations)
            .Include(p => p.Artisan).ThenInclude(a => a.Translations)
            .AsSplitQuery().FirstOrDefaultAsync();
        if (product is null) return NotFound();

        var lang = LanguageHelper.Current(Request);

        var related = await db.Products.AsNoTracking()
            .Where(p => p.IsActive && p.Id != id && p.CategoryId == product.CategoryId)
            .Include(p => p.Translations).Include(p => p.Images)
            .Include(p => p.Category).ThenInclude(c => c.Translations)
            .Include(p => p.Artisan).ThenInclude(a => a.Translations)
            .AsSplitQuery().OrderBy(p => p.Id).Take(3).ToListAsync();

        await TrackViewAsync(id);

        var relatedCards = related.Select(p => p.ToCard(lang)).ToList();
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        await db.MarkFavoritesAsync(relatedCards, userId);

        var reviews = await db.Reviews.AsNoTracking().Where(r => r.ProductId == id && r.IsApproved)
            .OrderByDescending(r => r.CreatedAt).Take(20).ToListAsync();
        var canReview = false;
        var isFavorite = false;
        if (!string.IsNullOrEmpty(userId))
        {
            canReview = await db.OrderItems.AnyAsync(i => i.ProductId == id && i.Order.UserId == userId && i.Order.Status == OrderStatus.Delivered
                                                          && !db.Reviews.Any(r => r.OrderItemId == i.Id));
            isFavorite = await db.WishlistItems.AnyAsync(w => w.ProductId == id && w.Wishlist.UserId == userId);
        }

        ViewBag.Language = lang;
        ViewBag.Related = relatedCards;
        ViewBag.Reviews = reviews.Select(r => new ReviewViewModel { Rating = r.Rating, Comment = r.Comment, CreatedAt = r.CreatedAt }).ToList();
        ViewBag.CanReview = canReview;
        ViewBag.IsFavorite = isFavorite;
        return View(product);
    }

    private async Task TrackViewAsync(int productId)
    {
        try
        {
            var key = Visitor.Key(HttpContext);
            var since = DateTime.UtcNow.AddMinutes(-30);
            var recent = await db.ProductViews.AnyAsync(v => v.ProductId == productId && v.UserId == key && v.ViewedAt >= since);
            if (recent) return;
            db.ProductViews.Add(new ProductView { ProductId = productId, UserId = key, ViewedAt = DateTime.UtcNow });
            await db.SaveChangesAsync();
        }
        catch (Exception ex) { logger.LogWarning(ex, "Could not save the product view"); }
    }
}
