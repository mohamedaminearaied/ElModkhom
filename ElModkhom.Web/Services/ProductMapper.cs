using ElModkhom.Web.Models.Entities;
using ElModkhom.Web.Models.ViewModels;

namespace ElModkhom.Web.Services;

public static class ProductMapper
{
    /// <summary>Product must be loaded with Translations, Images, Category.Translations and Artisan.Translations.</summary>
    public static ProductCardViewModel ToCard(this Product p, string lang) => new()
    {
        Id = p.Id,
        Slug = p.Slug,
        Name = p.Translations.FirstOrDefault(t => t.LanguageCode == lang)?.Name ?? p.Translations.FirstOrDefault()?.Name ?? p.Slug,
        Description = p.Translations.FirstOrDefault(t => t.LanguageCode == lang)?.Description,
        Price = p.Price,
        StockQuantity = p.StockQuantity,
        ImageUrl = p.Images.OrderByDescending(i => i.IsPrimary).ThenBy(i => i.DisplayOrder).Select(i => i.ImageUrl).FirstOrDefault(),
        CategoryName = p.Category.Translations.FirstOrDefault(t => t.LanguageCode == lang)?.Name
                       ?? p.Category.Translations.FirstOrDefault()?.Name ?? "Ceramics",
        ArtisanName = p.Artisan.Translations.FirstOrDefault(t => t.LanguageCode == lang)?.Name
                      ?? p.Artisan.Translations.FirstOrDefault()?.Name ?? "Local artisan"
    };
}
