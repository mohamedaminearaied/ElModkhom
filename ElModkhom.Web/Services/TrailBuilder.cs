using ElModkhom.Web.Models.Entities;
using ElModkhom.Web.Models.ViewModels;

namespace ElModkhom.Web.Services;

/// <summary>Builds the "stamp trail" shown on the order page, the confirmation and the public tracking page.</summary>
public static class TrailBuilder
{
    private static readonly string[] EventTypes = { "OrderPlaced", "ShippingQuoted", "TotalConfirmed", "Processing", "Shipped", "Delivered" };

    public static TrailModel Build(Order order, IEnumerable<OrderTimelineEvent> events, IEnumerable<string> origins, string lang)
    {
        var list = events.OrderBy(e => e.CreatedAt).ToList();
        var current = Math.Max(0, OrderStatus.StepIndex(order.Status));
        var cancelled = order.Status == OrderStatus.Cancelled;
        var delivered = order.Status == OrderStatus.Delivered;

        var trail = new TrailModel
        {
            Cancelled = cancelled,
            StatusLabel = OrderStatus.Label(order.Status, lang),
            From = string.Join(" · ", origins.Where(o => !string.IsNullOrWhiteSpace(o)).Distinct()),
            To = order.ShippingCity,
            Progress = cancelled ? 0 : (int)Math.Round(current * 100.0 / 5)
        };

        string[] labels =
        {
            L.T(lang, "Order placed", "Commande reçue"),
            L.T(lang, "Shipping quoted", "Livraison chiffrée"),
            L.T(lang, "Total confirmed", "Total confirmé"),
            L.T(lang, "Being prepared", "En préparation"),
            L.T(lang, "On its way", "En route"),
            L.T(lang, "Delivered", "Livrée")
        };

        for (var i = 0; i < labels.Length; i++)
        {
            var reached = !cancelled && current >= i;
            DateTime? at = i == 0 ? order.CreatedAt : list.FirstOrDefault(e => e.EventType == EventTypes[i])?.CreatedAt;
            trail.Steps.Add(new TrailStep
            {
                Label = labels[i],
                Done = reached && (i < current || delivered),
                Current = reached && i == current && !delivered,
                Date = reached && at.HasValue ? at.Value.DayOnly() : null
            });
        }
        return trail;
    }
}
