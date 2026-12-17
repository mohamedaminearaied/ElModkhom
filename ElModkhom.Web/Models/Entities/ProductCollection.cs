
namespace ElModkhom.Web.Models.Entities;

public class ProductCollection
{
    public int ProductId { get; set; }

    public int CollectionId { get; set; }

    public Product Product { get; set; } = null!;

    public Collection Collection { get; set; } = null!;
}
