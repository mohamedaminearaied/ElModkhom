
namespace ElModkhom.Web.Models.Entities;

public class ProductUseLink
{
    public int ProductId { get; set; }

    public int ProductUseId { get; set; }

    public Product Product { get; set; } = null!;

    public ProductUse ProductUse { get; set; } = null!;
}
