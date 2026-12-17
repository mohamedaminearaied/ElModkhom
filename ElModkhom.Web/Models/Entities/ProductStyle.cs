
namespace ElModkhom.Web.Models.Entities;

public class ProductStyle
{
    public int ProductId { get; set; }

    public int StyleId { get; set; }

    public Product Product { get; set; } = null!;

    public Style Style { get; set; } = null!;
}
