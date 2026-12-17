
namespace ElModkhom.Web.Models.Entities;

public class Payment
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public decimal Amount { get; set; }

    public string Method { get; set; } = string.Empty;

    public string Provider { get; set; } = "Simulated";

    public string Status { get; set; } = "Pending";

    public string? TransactionReference { get; set; }

    public string? FailureReason { get; set; }

    public DateTime? PaidAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public Order Order { get; set; } = null!;
}
