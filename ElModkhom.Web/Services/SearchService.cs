using ElModkhom.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Services;

/// <summary>Search with synonyms (SearchSynonyms table): "tasse", "mug", "كوب" and "cup" find the same pieces.</summary>
public class SearchService(ApplicationDbContext db)
{
    public async Task<List<string>> ExpandAsync(string query)
    {
        var q = query.Trim();
        var terms = new List<string> { q };
        var lower = q.ToLowerInvariant();

        var canonical = await db.SearchSynonyms.Where(s => s.Term == lower)
            .Select(s => s.NormalizedTerm).Distinct().ToListAsync();
        if (canonical.Count > 0)
        {
            terms.AddRange(canonical);
            var group = await db.SearchSynonyms.Where(s => canonical.Contains(s.NormalizedTerm))
                .Select(s => s.Term).ToListAsync();
            terms.AddRange(group);
        }

        return terms.Select(t => t.Trim()).Where(t => t.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase).Take(12).ToList();
    }

    public async Task<HashSet<int>> MatchingProductIdsAsync(IEnumerable<string> terms)
    {
        var ids = new HashSet<int>();
        foreach (var raw in terms)
        {
            var term = raw;
            var found = await db.Products.Where(p => p.IsActive &&
                    (p.Translations.Any(t => t.Name.Contains(term) || (t.Description != null && t.Description.Contains(term)))
                     || p.Category.Translations.Any(c => c.Name.Contains(term))
                     || p.Artisan.Translations.Any(a => a.Name.Contains(term))))
                .Select(p => p.Id).ToListAsync();
            ids.UnionWith(found);
        }
        return ids;
    }
}
