
namespace ElModkhom.Web.Models.Entities;

public class CartSet
{
    public int Id { get; set; }

    public int CartId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal DiscountAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public Cart Cart { get; set; } = null!;

    public ICollection<CartSetItem> Items { get; set; }
        = new List<CartSetItem>();
}
