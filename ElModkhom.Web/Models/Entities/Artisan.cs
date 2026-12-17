
namespace ElModkhom.Web.Models.Entities;

public class Artisan
{
    public int Id { get; set; }

    public string? Region { get; set; }

    public string? Locality { get; set; }

    public string? ProfileImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public ICollection<ArtisanTranslation> Translations { get; set; }
        = new List<ArtisanTranslation>();

    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}
