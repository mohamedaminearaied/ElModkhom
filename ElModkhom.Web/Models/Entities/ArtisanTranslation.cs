
namespace ElModkhom.Web.Models.Entities;

public class ArtisanTranslation
{
    public int Id { get; set; }

    public int ArtisanId { get; set; }

    public string LanguageCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Biography { get; set; }

    public string? Techniques { get; set; }

    public Artisan Artisan { get; set; } = null!;
}
