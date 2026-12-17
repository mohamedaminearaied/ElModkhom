using System.Text.Json;
using ElModkhom.Web.Data;
using ElModkhom.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Services;

public class FinderInput
{
    public List<int> Use { get; set; } = new();
    public List<int> Style { get; set; } = new();
    public List<int> Color { get; set; } = new();
    public decimal? BudgetMax { get; set; }
    public decimal? BudgetMin { get; set; }
    public string? Recipient { get; set; }
    public string? Occasion { get; set; }
}

public class FinderMatch
{
    public Product Product { get; set; } = null!;
    public int Percent { get; set; }
    public List<string> Reasons { get; set; } = new();
}

/// <summary>
/// Scores every active piece against the visitor's answers. The score explains itself ("why this matches")
/// and each search is saved in FinderSessions (the data behind the Finder and Gift Mode).
/// </summary>
public class FinderService(ApplicationDbContext db)
{
    public async Task<List<FinderMatch>> MatchAsync(FinderInput input, string lang, int take = 6)
    {
        var products = await db.Products.AsNoTracking().Where(p => p.IsActive && p.StockQuantity > 0)
            .Include(p => p.Translations).Include(p => p.Images)
            .Include(p => p.Category).ThenInclude(c => c.Translations)
            .Include(p => p.Artisan).ThenInclude(a => a.Translations)
            .Include(p => p.ProductUses).ThenInclude(x => x.ProductUse)
            .Include(p => p.ProductStyles).ThenInclude(x => x.Style)
            .Include(p => p.ProductColors).ThenInclude(x => x.Color)
            .AsSplitQuery().ToListAsync();

        var asked = input.Use.Count * 3 + input.Style.Count * 2 + input.Color.Count * 2
                    + (input.BudgetMax.HasValue || input.BudgetMin.HasValue ? 2 : 0);
        var results = new List<FinderMatch>();

        foreach (var p in products)
        {
            var score = 0;
            var reasons = new List<string>();

            foreach (var u in p.ProductUses.Where(x => input.Use.Contains(x.ProductUseId)))
            { score += 3; reasons.Add(AttributeLabels.Translate(u.ProductUse.Name, lang)); }
            foreach (var s in p.ProductStyles.Where(x => input.Style.Contains(x.StyleId)))
            { score += 2; reasons.Add(AttributeLabels.Translate(s.Style.Name, lang)); }
            foreach (var c in p.ProductColors.Where(x => input.Color.Contains(x.ColorId)))
            { score += 2; reasons.Add(AttributeLabels.Translate(c.Color.Name, lang)); }

            if (input.BudgetMax.HasValue || input.BudgetMin.HasValue)
            {
                var inBudget = (!input.BudgetMax.HasValue || p.Price <= input.BudgetMax.Value)
                               && (!input.BudgetMin.HasValue || p.Price >= input.BudgetMin.Value);
                if (inBudget) { score += 2; reasons.Add(L.T(lang, "Within your budget", "Dans votre budget")); }
                else score -= 3;
            }

            if (asked == 0) score = 1;
            if (score <= 0) continue;
            var percent = asked == 0 ? 50 : (int)Math.Round(Math.Min(100.0, score * 100.0 / asked));
            results.Add(new FinderMatch { Product = p, Percent = Math.Max(percent, 5), Reasons = reasons });
        }

        return results.OrderByDescending(r => r.Percent).ThenBy(r => r.Product.Price).Take(take).ToList();
    }

    public async Task SaveSessionAsync(string visitorKey, string sessionType, FinderInput input)
    {
        try
        {
            db.FinderSessions.Add(new FinderSession
            {
                UserId = visitorKey,
                SessionType = sessionType,
                Occasion = input.Occasion,
                RecipientType = input.Recipient,
                BudgetMin = input.BudgetMin,
                BudgetMax = input.BudgetMax,
                PreferencesJson = JsonSerializer.Serialize(new { input.Use, input.Style, input.Color }),
                CreatedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }
        catch { /* analytics must never break the page */ }
    }

    /// <summary>Gift Mode: turns recipient + occasion into the attributes the scorer understands.</summary>
    public async Task<FinderInput> GiftInputAsync(string? recipient, string? occasion, decimal? max)
    {
        var uses = await db.ProductUses.ToListAsync();
        var styles = await db.Styles.ToListAsync();
        int U(string n) => uses.FirstOrDefault(x => x.Name == n)?.Id ?? 0;
        int S(string n) => styles.FirstOrDefault(x => x.Name == n)?.Id ?? 0;

        var input = new FinderInput { Recipient = recipient, Occasion = occasion, BudgetMax = max };
        switch (recipient)
        {
            case "parent": input.Use.AddRange(new[] { U("Drinks"), U("Decoration") }); input.Style.Add(S("Traditional")); break;
            case "couple": input.Use.AddRange(new[] { U("Serving"), U("Decoration") }); input.Style.Add(S("Mediterranean")); break;
            case "friend": input.Use.AddRange(new[] { U("Drinks"), U("Storage") }); input.Style.Add(S("Contemporary")); break;
            case "colleague": input.Use.Add(U("Drinks")); input.Style.Add(S("Contemporary")); break;
            default: input.Use.Add(U("Decoration")); break;
        }
        switch (occasion)
        {
            case "wedding": case "housewarming": input.Use.AddRange(new[] { U("Serving"), U("Decoration") }); break;
            case "birthday": input.Use.Add(U("Drinks")); break;
        }
        input.Use = input.Use.Where(i => i > 0).Distinct().ToList();
        input.Style = input.Style.Where(i => i > 0).Distinct().ToList();
        return input;
    }
}
