
namespace ElModkhom.Web.Models.Entities;

public class Product
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    public int ArtisanId { get; set; }

    public string Slug { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public decimal? LengthCm { get; set; }

    public decimal? WidthCm { get; set; }

    public decimal? HeightCm { get; set; }

    public int? CapacityMl { get; set; }

    public bool IsHandmade { get; set; } = true;

    public bool IsCustomizable { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public Category Category { get; set; } = null!;

    public Artisan Artisan { get; set; } = null!;

    public ICollection<ProductTranslation> Translations { get; set; }
        = new List<ProductTranslation>();

    public ICollection<ProductImage> Images { get; set; }
        = new List<ProductImage>();

    public ICollection<ProductMaterial> ProductMaterials { get; set; }
        = new List<ProductMaterial>();

    public ICollection<ProductColor> ProductColors { get; set; }
        = new List<ProductColor>();

    public ICollection<ProductStyle> ProductStyles { get; set; }
        = new List<ProductStyle>();

    public ICollection<ProductUseLink> ProductUses { get; set; }
        = new List<ProductUseLink>();

    public ICollection<ProductCollection> ProductCollections { get; set; }
        = new List<ProductCollection>();
}
