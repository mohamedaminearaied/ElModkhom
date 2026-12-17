
namespace ElModkhom.Web.Models.Entities;

public class OrderSet
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal DiscountAmount { get; set; }

    public Order Order { get; set; } = null!;

    public ICollection<OrderItem> Items { get; set; }
        = new List<OrderItem>();
}
