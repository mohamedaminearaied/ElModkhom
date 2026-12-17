
namespace ElModkhom.Web.Models.Entities;

public class ProductTranslation
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string LanguageCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Product Product { get; set; } = null!;
}
