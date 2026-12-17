using System.ComponentModel.DataAnnotations;

namespace ElModkhom.Web.Models.ViewModels;

public class ShopFilter
{
    public string? Q { get; set; }
    public string? Category { get; set; }
    public string? Collection { get; set; }
    public List<int> Material { get; set; } = new();
    public List<int> Color { get; set; } = new();
    public List<int> Style { get; set; } = new();
    public List<int> Use { get; set; } = new();
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool InStock { get; set; }
    public string Sort { get; set; } = "newest";
    public int Page { get; set; } = 1;

    public bool HasAny => !string.IsNullOrWhiteSpace(Q) || !string.IsNullOrWhiteSpace(Category) || !string.IsNullOrWhiteSpace(Collection)
        || Material.Count + Color.Count + Style.Count + Use.Count > 0 || MinPrice.HasValue || MaxPrice.HasValue || InStock;
}

public class FilterOption
{
    public int Id { get; set; }
    public string Label { get; set; } = "";
    public string? Hex { get; set; }
    public int Count { get; set; }
    public bool Selected { get; set; }
}

public class CategoryOption
{
    public string Slug { get; set; } = "";
    public string Label { get; set; } = "";
    public int Count { get; set; }
}

public class ShopViewModel
{
    public ShopFilter Filter { get; set; } = new();
    public List<ProductCardViewModel> Products { get; set; } = new();
    public int Total { get; set; }
    public int PageSize { get; set; } = 12;
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize));
    public List<CategoryOption> Categories { get; set; } = new();
    public List<FilterOption> Materials { get; set; } = new();
    public List<FilterOption> Colors { get; set; } = new();
    public List<FilterOption> Styles { get; set; } = new();
    public List<FilterOption> Uses { get; set; } = new();
    public List<CategoryOption> Collections { get; set; } = new();
    public decimal PriceFloor { get; set; }
    public decimal PriceCeiling { get; set; }
    public string? SearchNote { get; set; }
}

public class CheckoutLine
{
    public string Name { get; set; } = "";
    public string? ImageUrl { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total => UnitPrice * Quantity;
}

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Please enter your full name."), StringLength(120)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Please enter a phone number."), RegularExpression(@"^\+?[0-9 ]{8,15}$", ErrorMessage = "Enter a valid phone number (8 to 15 digits).")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Please enter your address."), StringLength(250)]
    public string Address { get; set; } = "";

    [Required(ErrorMessage = "Please enter your city."), StringLength(100)]
    public string City { get; set; } = "";

    [StringLength(20)]
    public string? PostalCode { get; set; }

    public bool IsGift { get; set; }

    [StringLength(300, ErrorMessage = "The gift message is limited to 300 characters.")]
    public string? GiftMessage { get; set; }

    public string GiftPackaging { get; set; } = "none";

    // Filled by the server, never trusted from the form
    public List<CheckoutLine> Lines { get; set; } = new();
    public decimal Subtotal => Lines.Sum(l => l.Total);
    public decimal SetDiscount { get; set; }
    public List<string> SetNames { get; set; } = new();
}

public class ProductEditViewModel
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public string? CurrentImage { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a category.")]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose an artisan.")]
    public int ArtisanId { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Price must be between 0.01 and 100000.")]
    public decimal Price { get; set; }

    [Range(0, 100000, ErrorMessage = "Stock must be 0 or more.")]
    public int StockQuantity { get; set; }

    [Range(0, 100000)] public decimal? LengthCm { get; set; }
    [Range(0, 100000)] public decimal? WidthCm { get; set; }
    [Range(0, 100000)] public decimal? HeightCm { get; set; }
    [Range(0, 1000000)] public int? CapacityMl { get; set; }

    public bool IsHandmade { get; set; } = true;
    public bool IsCustomizable { get; set; }
    public bool IsActive { get; set; }

    [Required, StringLength(200)] public string NameEn { get; set; } = "";
    [Required, StringLength(200)] public string NameFr { get; set; } = "";
    [StringLength(2000)] public string? DescriptionEn { get; set; }
    [StringLength(2000)] public string? DescriptionFr { get; set; }
    [StringLength(200)] public string? NameAr { get; set; }
    [StringLength(2000)] public string? DescriptionAr { get; set; }

    public IFormFile? Image { get; set; }
}
