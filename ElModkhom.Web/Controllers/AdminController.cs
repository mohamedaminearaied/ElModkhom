using ElModkhom.Web.Data;
using ElModkhom.Web.Models.Entities;
using ElModkhom.Web.Models.ViewModels;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Controllers;

/// <summary>Back office: dashboard with charts, orders (quote, status, notes), products (stock, price, texts, photos), customers, reviews, analytics. Admin role only.</summary>
[Authorize(Roles = "Admin")]
public class AdminController(ApplicationDbContext db, OrderService orders, UserManager<IdentityUser> userManager,
    IWebHostEnvironment env, ILogger<AdminController> logger) : Controller
{
    private const long MaxImageBytes = 4 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

    // ------------------------------------------------------------ dashboard
    public async Task<IActionResult> Index()
    {
        var vm = new AdminDashboardViewModel();
        try { vm.DatabaseUp = await db.Database.CanConnectAsync(); } catch { vm.DatabaseUp = false; }
        if (vm.DatabaseUp)
        {
            vm.LastMigration = (await db.Database.GetAppliedMigrationsAsync()).LastOrDefault();
            vm.PendingMigrations = (await db.Database.GetPendingMigrationsAsync()).Count();
        }

        vm.OrdersTotal = await db.Orders.CountAsync();
        var byStatus = await db.Orders.GroupBy(o => o.Status).Select(g => new { Status = g.Key, Count = g.Count() }).ToListAsync();
        vm.OrdersByStatus = byStatus.ToDictionary(x => x.Status, x => x.Count);
        vm.QueueQuote = vm.OrdersByStatus.GetValueOrDefault(OrderStatus.AwaitingShippingQuote);
        vm.QueuePrepare = vm.OrdersByStatus.GetValueOrDefault(OrderStatus.Processing);
        vm.QueueShipped = vm.OrdersByStatus.GetValueOrDefault(OrderStatus.Shipped);
        vm.Revenue = await db.Payments.Where(p => p.Status == "Paid").SumAsync(p => (decimal?)p.Amount) ?? 0m;
        var paidOrders = await db.Payments.CountAsync(p => p.Status == "Paid");
        vm.AverageOrder = paidOrders > 0 ? vm.Revenue / paidOrders : 0m;
        vm.ProductsActive = await db.Products.CountAsync(p => p.IsActive);
        vm.OutOfStock = await db.Products.CountAsync(p => p.IsActive && p.StockQuantity == 0);
        vm.Customers = await db.Users.CountAsync();
        vm.PendingReviews = await db.Reviews.CountAsync(r => !r.IsApproved);

        var since = DateTime.UtcNow.AddDays(-7);
        vm.Views7 = await db.ProductViews.CountAsync(v => v.ViewedAt >= since);
        vm.Searches7 = await db.SearchLogs.CountAsync(s => s.CreatedAt >= since);

        // 14-day charts
        var from = DateTime.UtcNow.Date.AddDays(-13);
        var paid = await db.Payments.Where(p => p.Status == "Paid" && p.PaidAt != null && p.PaidAt >= from).Select(p => new { p.PaidAt, p.Amount }).ToListAsync();
        var placed = await db.Orders.Where(o => o.CreatedAt >= from).Select(o => o.CreatedAt).ToListAsync();
        for (var d = 0; d < 14; d++)
        {
            var day = from.AddDays(d);
            var label = day.ToString("dd/MM");
            vm.RevenueByDay.Add((label, paid.Where(x => x.PaidAt!.Value.Date == day).Sum(x => x.Amount)));
            vm.OrdersByDay.Add((label, placed.Count(x => x.Date == day)));
        }

        var sold = await db.OrderItems.Where(i => i.Order.Status != OrderStatus.Cancelled).Select(i => new { i.ProductNameSnapshot, i.Quantity }).ToListAsync();
        vm.TopSold = sold.GroupBy(x => x.ProductNameSnapshot).Select(g => new KeyCount { Label = g.Key, Count = g.Sum(x => x.Quantity) })
            .OrderByDescending(k => k.Count).Take(5).ToList();

        var low = await db.Products.AsNoTracking().Where(p => p.IsActive && p.StockQuantity <= 3)
            .Include(p => p.Translations).OrderBy(p => p.StockQuantity).Take(8).ToListAsync();
        vm.LowStock = low.Select(p => new LowStockItem
        {
            Id = p.Id, Stock = p.StockQuantity,
            Name = p.Translations.FirstOrDefault(t => t.LanguageCode == "en")?.Name ?? p.Slug
        }).ToList();

        vm.RecentOrders = await db.Orders.AsNoTracking().OrderByDescending(o => o.CreatedAt).Take(6).ToListAsync();

        var events = await db.OrderTimelineEvents.AsNoTracking().Include(e => e.Order).OrderByDescending(e => e.CreatedAt).Take(10).ToListAsync();
        vm.Activity = events.Select(e =>
        {
            var (title, desc) = OrderTexts.Render(e, "en");
            return new ActivityItem { At = e.CreatedAt, OrderId = e.OrderId, OrderNumber = e.Order.OrderNumber, Text = title };
        }).ToList();
        return View(vm);
    }

    // ------------------------------------------------------------ orders
    public async Task<IActionResult> Orders(string? status)
    {
        IQueryable<Order> query = db.Orders.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(status) && OrderStatus.All.Contains(status)) query = query.Where(o => o.Status == status);
        ViewBag.Status = status;
        return View(await query.OrderByDescending(o => o.CreatedAt).Take(200).ToListAsync());
    }

    public async Task<IActionResult> OrderDetails(int id)
    {
        var order = await LoadOrderAsync(id, tracking: false);
        return order is null ? NotFound() : View(order);
    }

    [HttpPost]
    public async Task<IActionResult> SetShipping(int id, decimal cost)
    {
        var order = await LoadOrderAsync(id, tracking: true);
        if (order is null) return NotFound();
        Flash(await orders.SetShippingQuoteAsync(order, cost, userManager.GetUserId(User)!));
        return RedirectToAction(nameof(OrderDetails), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Advance(int id, string status)
    {
        var order = await LoadOrderAsync(id, tracking: true);
        if (order is null) return NotFound();
        Flash(await orders.AdvanceAsync(order, status, userManager.GetUserId(User)!));
        return RedirectToAction(nameof(OrderDetails), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var order = await LoadOrderAsync(id, tracking: true);
        if (order is null) return NotFound();
        Flash(await orders.CancelAsync(order, userManager.GetUserId(User)!, byAdmin: true));
        return RedirectToAction(nameof(OrderDetails), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> AddNote(int id, string text, bool visible)
    {
        var order = await LoadOrderAsync(id, tracking: true);
        if (order is null) return NotFound();
        if (string.IsNullOrWhiteSpace(text) || text.Length > 500)
            TempData["AdminError"] = "The note must be between 1 and 500 characters.";
        else
            await orders.AddNoteAsync(order, text, visible, userManager.GetUserId(User)!);
        return RedirectToAction(nameof(OrderDetails), new { id });
    }

    // ------------------------------------------------------------ products
    public async Task<IActionResult> Products()
    {
        var list = await db.Products.AsNoTracking()
            .Include(p => p.Translations).Include(p => p.Images).Include(p => p.Category).ThenInclude(c => c.Translations)
            .AsSplitQuery().OrderBy(p => p.Id).ToListAsync();
        var rows = list.Select(p => new AdminProductRow
        {
            Id = p.Id,
            Name = p.Translations.FirstOrDefault(t => t.LanguageCode == "en")?.Name ?? p.Slug,
            Image = p.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault(),
            Category = p.Category.Translations.FirstOrDefault(t => t.LanguageCode == "en")?.Name ?? "",
            Price = p.Price, Stock = p.StockQuantity, Active = p.IsActive
        }).ToList();
        return View(rows);
    }

    [HttpGet]
    public async Task<IActionResult> CreateProduct()
    {
        await LoadProductFormOptionsAsync();
        return View(new ProductEditViewModel { IsActive = true, StockQuantity = 0 });
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct(ProductEditViewModel input)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == input.CategoryId && c.IsActive))
            ModelState.AddModelError(nameof(input.CategoryId), "Choose an active category.");
        if (!await db.Artisans.AnyAsync(a => a.Id == input.ArtisanId && a.IsActive))
            ModelState.AddModelError(nameof(input.ArtisanId), "Choose an active artisan.");

        if (!ModelState.IsValid)
        {
            await LoadProductFormOptionsAsync(input.CategoryId, input.ArtisanId);
            return View(input);
        }

        string? imageUrl = null;
        if (input.Image is { Length: > 0 })
        {
            var (url, error) = await SaveImageAsync(input.Image);
            if (error is not null)
            {
                ModelState.AddModelError(nameof(input.Image), error);
                await LoadProductFormOptionsAsync(input.CategoryId, input.ArtisanId);
                return View(input);
            }
            imageUrl = url;
        }

        var baseSlug = MakeSlug(input.NameEn);
        var slug = baseSlug;
        var suffix = 2;
        while (await db.Products.AnyAsync(p => p.Slug == slug))
            slug = $"{baseSlug}-{suffix++}";

        var product = new Product
        {
            CategoryId = input.CategoryId,
            ArtisanId = input.ArtisanId,
            Slug = slug,
            Price = input.Price,
            StockQuantity = input.StockQuantity,
            LengthCm = input.LengthCm,
            WidthCm = input.WidthCm,
            HeightCm = input.HeightCm,
            CapacityMl = input.CapacityMl,
            IsHandmade = input.IsHandmade,
            IsCustomizable = input.IsCustomizable,
            IsActive = input.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        SetTranslation(product, "en", input.NameEn, input.DescriptionEn);
        SetTranslation(product, "fr", input.NameFr, input.DescriptionFr);
        if (!string.IsNullOrWhiteSpace(input.NameAr))
            SetTranslation(product, "ar", input.NameAr!, input.DescriptionAr);
        if (imageUrl is not null)
            product.Images.Add(new ProductImage { ImageUrl = imageUrl, IsPrimary = true, DisplayOrder = 1 });

        db.Products.Add(product);
        await db.SaveChangesAsync();
        logger.LogInformation("Admin {Admin} created product {ProductId} ({Slug})", userManager.GetUserId(User), product.Id, product.Slug);
        TempData["AdminMessage"] = "Product created and saved to the database.";
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null) return NotFound();

        // Keep products that are referenced by order history or reviews, so historical records stay valid.
        var hasHistory = await db.OrderItems.AnyAsync(i => i.ProductId == id)
                         || await db.Reviews.AnyAsync(r => r.ProductId == id);
        if (hasHistory)
        {
            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            logger.LogInformation("Admin {Admin} archived product {ProductId} because it has order/review history", userManager.GetUserId(User), id);
            TempData["AdminMessage"] = "This product has order or review history, so it was archived and hidden from the shop instead of being permanently deleted.";
            return RedirectToAction(nameof(Products));
        }

        // Remove restricted cart references first. Product-owned translations, images, attributes and views
        // are configured to cascade when the product row is deleted.
        db.CartItems.RemoveRange(await db.CartItems.Where(i => i.ProductId == id).ToListAsync());
        db.WishlistItems.RemoveRange(await db.WishlistItems.Where(i => i.ProductId == id).ToListAsync());
        db.CartSetItems.RemoveRange(await db.CartSetItems.Where(i => i.ProductId == id).ToListAsync());
        db.Products.Remove(product);
        await db.SaveChangesAsync();
        logger.LogInformation("Admin {Admin} permanently deleted product {ProductId}", userManager.GetUserId(User), id);
        TempData["AdminMessage"] = "Product permanently deleted from the database.";
        return RedirectToAction(nameof(Products));
    }

    [HttpGet]
    public async Task<IActionResult> EditProduct(int id)
    {
        var p = await db.Products.AsNoTracking().Include(x => x.Translations).Include(x => x.Images).AsSplitQuery().FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound();
        var model = ToEditModel(p);
        await LoadProductFormOptionsAsync(model.CategoryId, model.ArtisanId);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> EditProduct(ProductEditViewModel input)
    {
        var p = await db.Products.Include(x => x.Translations).Include(x => x.Images).AsSplitQuery().FirstOrDefaultAsync(x => x.Id == input.Id);
        if (p is null) return NotFound();
        input.Slug = p.Slug;
        input.CurrentImage = p.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault();
        if (!await db.Categories.AnyAsync(c => c.Id == input.CategoryId && c.IsActive))
            ModelState.AddModelError(nameof(input.CategoryId), "Choose an active category.");
        if (!await db.Artisans.AnyAsync(a => a.Id == input.ArtisanId && a.IsActive))
            ModelState.AddModelError(nameof(input.ArtisanId), "Choose an active artisan.");

        string? newImageUrl = null;
        if (input.Image is { Length: > 0 })
        {
            var (url, error) = await SaveImageAsync(input.Image);
            if (error is not null) ModelState.AddModelError(nameof(input.Image), error);
            newImageUrl = url;
        }
        if (!ModelState.IsValid)
        {
            await LoadProductFormOptionsAsync(input.CategoryId, input.ArtisanId);
            return View(input);
        }

        logger.LogInformation("Admin {Admin} edited product {Id}: price {OldPrice}->{NewPrice}, stock {OldStock}->{NewStock}, active {OldActive}->{NewActive}",
            userManager.GetUserId(User), p.Id, p.Price, input.Price, p.StockQuantity, input.StockQuantity, p.IsActive, input.IsActive);

        p.CategoryId = input.CategoryId;
        p.ArtisanId = input.ArtisanId;
        p.Price = input.Price;
        p.StockQuantity = input.StockQuantity;
        p.LengthCm = input.LengthCm;
        p.WidthCm = input.WidthCm;
        p.HeightCm = input.HeightCm;
        p.CapacityMl = input.CapacityMl;
        p.IsHandmade = input.IsHandmade;
        p.IsCustomizable = input.IsCustomizable;
        p.IsActive = input.IsActive;
        p.UpdatedAt = DateTime.UtcNow;
        SetTranslation(p, "en", input.NameEn, input.DescriptionEn);
        SetTranslation(p, "fr", input.NameFr, input.DescriptionFr);
        SetOptionalTranslation(p, "ar", input.NameAr, input.DescriptionAr);

        if (newImageUrl is not null)
        {
            foreach (var img in p.Images) img.IsPrimary = false;
            var nextOrder = p.Images.Count == 0 ? 1 : p.Images.Max(i => i.DisplayOrder) + 1;
            p.Images.Add(new ProductImage { ImageUrl = newImageUrl, IsPrimary = true, DisplayOrder = nextOrder });
        }
        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Product saved.";
        return RedirectToAction(nameof(Products));
    }

    // ------------------------------------------------------------ customers
    public async Task<IActionResult> Customers()
    {
        var users = await db.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync();
        var admins = (await userManager.GetUsersInRoleAsync("Admin")).Select(u => u.Id).ToHashSet();
        var orderRows = await db.Orders.AsNoTracking().Where(o => o.Status != OrderStatus.Cancelled).Select(o => new { o.UserId, o.TotalAmount }).ToListAsync();
        var rows = users.Select(u => new CustomerRow
        {
            Email = u.Email ?? u.UserName ?? "",
            IsAdmin = admins.Contains(u.Id),
            Locked = u.LockoutEnd.HasValue && u.LockoutEnd > DateTimeOffset.UtcNow,
            Orders = orderRows.Count(o => o.UserId == u.Id),
            Spent = orderRows.Where(o => o.UserId == u.Id).Sum(o => o.TotalAmount)
        }).ToList();
        return View(rows);
    }

    // ------------------------------------------------------------ reviews
    public async Task<IActionResult> Reviews()
    {
        var reviews = await db.Reviews.AsNoTracking().Include(r => r.Product).ThenInclude(p => p.Translations)
            .OrderBy(r => r.IsApproved).ThenByDescending(r => r.CreatedAt).Take(200).ToListAsync();
        return View(reviews.Select(r => new ReviewRow
        {
            Id = r.Id,
            Product = r.Product.Translations.FirstOrDefault(t => t.LanguageCode == "en")?.Name ?? r.Product.Slug,
            Rating = r.Rating, Comment = r.Comment, Approved = r.IsApproved, CreatedAt = r.CreatedAt
        }).ToList());
    }

    [HttpPost]
    public async Task<IActionResult> SetReview(int id, bool approve, bool delete)
    {
        var review = await db.Reviews.FirstOrDefaultAsync(r => r.Id == id);
        if (review is null) return NotFound();
        if (delete) db.Reviews.Remove(review); else review.IsApproved = approve;
        await db.SaveChangesAsync();
        logger.LogInformation("Admin {Admin} moderated review {Id} (approve={Approve}, delete={Delete})", userManager.GetUserId(User), id, approve, delete);
        return RedirectToAction(nameof(Reviews));
    }

    // ------------------------------------------------------------ analytics
    public async Task<IActionResult> Analytics()
    {
        var since = DateTime.UtcNow.AddDays(-30);
        var vm = new AnalyticsViewModel
        {
            Views30 = await db.ProductViews.CountAsync(v => v.ViewedAt >= since),
            Searches30 = await db.SearchLogs.CountAsync(s => s.CreatedAt >= since),
            Orders30 = await db.Orders.CountAsync(o => o.CreatedAt >= since),
            FinderRuns = await db.FinderSessions.CountAsync(f => f.CreatedAt >= since && f.SessionType == "finder"),
            GiftRuns = await db.FinderSessions.CountAsync(f => f.CreatedAt >= since && f.SessionType == "gift")
        };
        var searches = await db.SearchLogs.Where(s => s.CreatedAt >= since).Select(s => new { s.Query, s.ResultCount }).ToListAsync();
        vm.TopSearches = searches.GroupBy(s => s.Query.ToLowerInvariant()).OrderByDescending(g => g.Count()).Take(10)
            .Select(g => new KeyCount { Label = g.Key, Count = g.Count() }).ToList();
        vm.ZeroResults = searches.Where(s => s.ResultCount == 0).GroupBy(s => s.Query.ToLowerInvariant()).OrderByDescending(g => g.Count()).Take(10)
            .Select(g => new KeyCount { Label = g.Key, Count = g.Count() }).ToList();

        var viewedIds = await db.ProductViews.Where(v => v.ViewedAt >= since).Select(v => v.ProductId).ToListAsync();
        var top = viewedIds.GroupBy(i => i).OrderByDescending(g => g.Count()).Take(10).ToList();
        if (top.Count > 0)
        {
            var idList = top.Select(g => g.Key).ToList();
            var names = await db.ProductTranslations.Where(t => idList.Contains(t.ProductId) && t.LanguageCode == "en").ToDictionaryAsync(t => t.ProductId, t => t.Name);
            vm.TopViewed = top.Select(g => new KeyCount { Label = names.TryGetValue(g.Key, out var nm) ? nm : "#" + g.Key, Count = g.Count() }).ToList();
        }
        return View(vm);
    }

    // ------------------------------------------------------------ helpers
    private void Flash(OrderService.Result result)
    {
        if (result.Ok) TempData["AdminMessage"] = "Done.";
        else TempData["AdminError"] = result.Message;
    }

    private async Task<Order?> LoadOrderAsync(int id, bool tracking)
    {
        IQueryable<Order> query = db.Orders;
        if (!tracking) query = query.AsNoTracking();
        return await query.Include(o => o.Items).Include(o => o.Payments).Include(o => o.TimelineEvents).Include(o => o.OrderSets)
            .AsSplitQuery().FirstOrDefaultAsync(o => o.Id == id);
    }

    private async Task LoadProductFormOptionsAsync(int selectedCategoryId = 0, int selectedArtisanId = 0)
    {
        var categories = await db.Categories.AsNoTracking()
            .Where(c => c.IsActive || c.Id == selectedCategoryId)
            .Include(c => c.Translations).OrderBy(c => c.DisplayOrder).ToListAsync();
        ViewBag.CategoryOptions = categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Translations.FirstOrDefault(t => t.LanguageCode == "en")?.Name
                   ?? c.Translations.FirstOrDefault()?.Name ?? c.Slug,
            Selected = c.Id == selectedCategoryId
        }).ToList();

        var artisans = await db.Artisans.AsNoTracking()
            .Where(a => a.IsActive || a.Id == selectedArtisanId)
            .Include(a => a.Translations).OrderBy(a => a.Id).ToListAsync();
        ViewBag.ArtisanOptions = artisans.Select(a => new SelectListItem
        {
            Value = a.Id.ToString(),
            Text = a.Translations.FirstOrDefault(t => t.LanguageCode == "en")?.Name
                   ?? a.Translations.FirstOrDefault()?.Name ?? $"Artisan #{a.Id}",
            Selected = a.Id == selectedArtisanId
        }).ToList();
    }

    private static string MakeSlug(string value)
    {
        var normalized = new string(value.Trim().ToLowerInvariant()
            .Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray());
        var slug = Regex.Replace(normalized, "-+", "-").Trim('-');
        return string.IsNullOrWhiteSpace(slug) ? "product" : slug;
    }

    private static ProductEditViewModel ToEditModel(Product p) => new()
    {
        Id = p.Id,
        Slug = p.Slug,
        CategoryId = p.CategoryId,
        ArtisanId = p.ArtisanId,
        Price = p.Price,
        StockQuantity = p.StockQuantity,
        LengthCm = p.LengthCm,
        WidthCm = p.WidthCm,
        HeightCm = p.HeightCm,
        CapacityMl = p.CapacityMl,
        IsHandmade = p.IsHandmade,
        IsCustomizable = p.IsCustomizable,
        IsActive = p.IsActive,
        NameEn = p.Translations.FirstOrDefault(t => t.LanguageCode == "en")?.Name ?? "",
        NameFr = p.Translations.FirstOrDefault(t => t.LanguageCode == "fr")?.Name ?? "",
        NameAr = p.Translations.FirstOrDefault(t => t.LanguageCode == "ar")?.Name,
        DescriptionEn = p.Translations.FirstOrDefault(t => t.LanguageCode == "en")?.Description,
        DescriptionFr = p.Translations.FirstOrDefault(t => t.LanguageCode == "fr")?.Description,
        DescriptionAr = p.Translations.FirstOrDefault(t => t.LanguageCode == "ar")?.Description,
        CurrentImage = p.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault()
    };

    private static void SetTranslation(Product p, string lang, string name, string? description)
    {
        var t = p.Translations.FirstOrDefault(x => x.LanguageCode == lang);
        if (t is null)
        {
            p.Translations.Add(new ProductTranslation { LanguageCode = lang, Name = name.Trim(), Description = description?.Trim() });
            return;
        }
        t.Name = name.Trim();
        t.Description = description?.Trim();
    }

    private static void SetOptionalTranslation(Product p, string lang, string? name, string? description)
    {
        var existing = p.Translations.FirstOrDefault(x => x.LanguageCode == lang);
        if (string.IsNullOrWhiteSpace(name))
        {
            if (existing is not null) p.Translations.Remove(existing);
            return;
        }
        SetTranslation(p, lang, name, description);
    }

    /// <summary>Validates size, extension and the real file signature (not just the name) before saving under wwwroot/uploads/products.</summary>
    private async Task<(string? Url, string? Error)> SaveImageAsync(IFormFile file)
    {
        if (file.Length > MaxImageBytes) return (null, "The image must be 4 MB or smaller.");
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext)) return (null, "Allowed image types: JPG, PNG or WEBP.");

        var header = new byte[12];
        await using (var peek = file.OpenReadStream())
        {
            var read = await peek.ReadAsync(header.AsMemory(0, header.Length));
            if (read < 12) return (null, "That file is not a valid image.");
        }
        var isJpeg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        var isPng = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
        var isWebp = header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46
                     && header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50;
        if (!(isJpeg || isPng || isWebp)) return (null, "That file is not a valid JPG, PNG or WEBP image.");

        var folder = Path.Combine(env.WebRootPath, "uploads", "products");
        Directory.CreateDirectory(folder);
        var fileName = Guid.NewGuid().ToString("N") + (isJpeg ? ".jpg" : isPng ? ".png" : ".webp");
        await using (var stream = System.IO.File.Create(Path.Combine(folder, fileName)))
            await file.CopyToAsync(stream);
        return ("/uploads/products/" + fileName, null);
    }
}
