namespace ElModkhom.Web.Models.ViewModels;

public class ProductCardViewModel
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? ImageUrl { get; set; }
    public string CategoryName { get; set; } = "";
    public string ArtisanName { get; set; } = "";
    public bool IsFavorite { get; set; }
    public int Percent { get; set; }
    public string? Why { get; set; }
}
