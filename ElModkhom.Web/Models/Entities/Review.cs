
namespace ElModkhom.Web.Models.Entities;

public class Review
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public int OrderItemId { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    public bool IsApproved { get; set; }

    public DateTime CreatedAt { get; set; }

    public Product Product { get; set; } = null!;

    public OrderItem OrderItem { get; set; } = null!;
}
