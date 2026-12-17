
namespace ElModkhom.Web.Models.Entities;

public class Order
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;

    public string Status { get; set; } = "AwaitingShippingQuote";

    public string PaymentStatus { get; set; } = "Unpaid";

    public string ShippingQuoteStatus { get; set; } = "PendingQuote";

    public decimal Subtotal { get; set; }

    public decimal ShippingCost { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public string ShippingFullName { get; set; } = string.Empty;

    public string ShippingPhone { get; set; } = string.Empty;

    public string ShippingAddress { get; set; } = string.Empty;

    public string ShippingCity { get; set; } = string.Empty;

    public string? ShippingPostalCode { get; set; }

    public DateTime? ShippingCostSetAt { get; set; }

    public string? ShippingCostSetByAdminId { get; set; }

    public DateTime? CustomerConfirmedTotalAt { get; set; }

    public bool IsGift { get; set; }

    public string? GiftMessage { get; set; }

    public string? GiftPackagingType { get; set; }

    public decimal GiftPackagingCost { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public ICollection<OrderItem> Items { get; set; }
        = new List<OrderItem>();

    public ICollection<Payment> Payments { get; set; }
        = new List<Payment>();

    public ICollection<OrderTimelineEvent> TimelineEvents { get; set; }
        = new List<OrderTimelineEvent>();

    public ICollection<OrderSet> OrderSets { get; set; }
        = new List<OrderSet>();
}
