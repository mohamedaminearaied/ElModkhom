using ElModkhom.Web.Data;
using ElModkhom.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Services;

/// <summary>"Build your own set": 3+ distinct pieces get a set discount, stored in CartSets and copied to OrderSets.</summary>
public static class SetPricing
{
    public const int MinPieces = 3;
    public const int MaxPieces = 8;

    public static decimal Rate(int pieces) => pieces >= 6 ? 0.15m : pieces >= 4 ? 0.12m : pieces >= 3 ? 0.10m : 0m;

    public static decimal Discount(decimal sum, int pieces) => Math.Round(sum * Rate(pieces), 2);
}

public class SetService(ApplicationDbContext db)
{
    public async Task<(bool Ok, string? Error)> CreateAsync(string userId, string name, IEnumerable<int> productIds)
    {
        var ids = productIds.Distinct().ToList();
        if (ids.Count < SetPricing.MinPieces) return (false, "Choose at least 3 different pieces.");
        if (ids.Count > SetPricing.MaxPieces) return (false, "A set can hold up to 8 pieces.");

        var products = await db.Products.Where(p => p.IsActive && ids.Contains(p.Id)).ToListAsync();
        if (products.Count != ids.Count) return (false, "One of the pieces is no longer available.");
        if (products.Any(p => p.StockQuantity < 1)) return (false, "One of the pieces is sold out.");

        var cart = await db.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart is null)
        {
            cart = new Cart { UserId = userId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Items = new List<CartItem>() };
            db.Carts.Add(cart);
        }

        foreach (var p in products)
        {
            var line = cart.Items.FirstOrDefault(i => i.ProductId == p.Id);
            if (line is null) cart.Items.Add(new CartItem { ProductId = p.Id, Quantity = 1 });
            else if (line.Quantity < p.StockQuantity) line.Quantity += 1;
            else return (false, "Not enough stock to add one more of a piece.");
        }

        var sum = products.Sum(p => p.Price);
        var set = new CartSet
        {
            Cart = cart,
            Name = name.Length > 100 ? name[..100] : name,
            DiscountAmount = SetPricing.Discount(sum, products.Count),
            CreatedAt = DateTime.UtcNow,
            Items = products.Select(p => new CartSetItem { ProductId = p.Id, Quantity = 1 }).ToList()
        };
        db.CartSets.Add(set);
        cart.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return (true, null);
    }

    /// <summary>Keeps sets consistent with the cart: drops sets whose pieces are no longer in the cart, refreshes discounts.</summary>
    public async Task<List<CartSet>> RevalidateAsync(Cart cart)
    {
        var sets = await db.CartSets.Where(s => s.CartId == cart.Id)
            .Include(s => s.Items).ThenInclude(i => i.Product).ThenInclude(p => p.Translations).AsSplitQuery().OrderBy(s => s.Id).ToListAsync();
        var remaining = cart.Items.ToDictionary(i => i.ProductId, i => i.Quantity);
        var keep = new List<CartSet>();
        var changed = false;

        foreach (var set in sets)
        {
            var valid = set.Items.Count >= SetPricing.MinPieces
                        && set.Items.All(i => i.Product.IsActive && remaining.TryGetValue(i.ProductId, out var q) && q >= i.Quantity);
            if (!valid) { db.CartSets.Remove(set); changed = true; continue; }
            foreach (var i in set.Items) remaining[i.ProductId] -= i.Quantity;
            var discount = SetPricing.Discount(set.Items.Sum(i => i.Product.Price * i.Quantity), set.Items.Sum(i => i.Quantity));
            if (discount != set.DiscountAmount) { set.DiscountAmount = discount; changed = true; }
            keep.Add(set);
        }
        if (changed) await db.SaveChangesAsync();
        return keep;
    }
}
