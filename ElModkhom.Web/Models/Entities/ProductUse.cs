
namespace ElModkhom.Web.Models.Entities;

public class ProductUse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<ProductUseLink> ProductUseLinks { get; set; }
        = new List<ProductUseLink>();
}
