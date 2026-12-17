
namespace ElModkhom.Web.Models.Entities;

public class Collection
{
    public int Id { get; set; }

    public string Slug { get; set; } = string.Empty;

    public string? CoverImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public ICollection<CollectionTranslation> Translations { get; set; }
        = new List<CollectionTranslation>();

    public ICollection<ProductCollection> ProductCollections { get; set; }
        = new List<ProductCollection>();
}
