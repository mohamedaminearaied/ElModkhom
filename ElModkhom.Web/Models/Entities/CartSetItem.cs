
namespace ElModkhom.Web.Models.Entities;

public class CartSetItem
{
    public int Id { get; set; }

    public int CartSetId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public CartSet CartSet { get; set; } = null!;

    public Product Product { get; set; } = null!;
}
