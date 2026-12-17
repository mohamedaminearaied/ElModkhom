
namespace ElModkhom.Web.Models.Entities;

public class OrderTimelineEvent
{
    public long Id { get; set; }

    public int OrderId { get; set; }

    public string EventType { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? CreatedByUserId { get; set; }

    public bool IsVisibleToCustomer { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public Order Order { get; set; } = null!;
}
