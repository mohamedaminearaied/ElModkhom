using System.Globalization;
using ElModkhom.Web.Models.Entities;

namespace ElModkhom.Web.Services;

/// <summary>
/// Timeline events are stored language-neutral (EventType + a small "a|b" payload) and rendered here
/// in English, French or Arabic, so the same order history reads correctly in every language.
/// </summary>
public static class OrderTexts
{
    private static string Money(string[] parts, int i) =>
        parts.Length > i && decimal.TryParse(parts[i], NumberStyles.Number, CultureInfo.InvariantCulture, out var v) ? v.Tnd() : "";

    public static (string Title, string? Description) Render(OrderTimelineEvent e, string lang)
    {
        string T(string en, string fr) => L.T(lang, en, fr);
        var p = (e.Description ?? "").Split('|');
        switch (e.EventType)
        {
            case "OrderPlaced":
                return (T("Order placed", "Commande enregistrée"),
                    T("We received your order. The shop will now calculate your shipping cost.", "Nous avons reçu votre commande. La boutique calcule maintenant vos frais de livraison."));
            case "ShippingQuoted":
                return (T("Shipping quote ready", "Devis de livraison prêt"),
                    L.F(lang, "Shipping: {0}. Order total: {1}. Please confirm it to continue.", "Livraison : {0}. Total de la commande : {1}. Merci de le confirmer pour continuer.", Money(p, 0), Money(p, 1)));
            case "TotalConfirmed":
                return (T("Total confirmed", "Total confirmé"), L.F(lang, "You confirmed {0}.", "Vous avez confirmé {0}.", Money(p, 0)));
            case "PaymentFailed":
                return (T("Payment failed", "Paiement refusé"), T("The simulated payment was declined. You can try again.", "Le paiement simulé a été refusé. Vous pouvez réessayer."));
            case "PaymentReceived":
                return (T("Payment received", "Paiement reçu"), L.F(lang, "{0} received.", "{0} reçu.", Money(p, 0)));
            case "PayOnDelivery":
                return (T("Cash on delivery chosen", "Paiement à la livraison choisi"), L.F(lang, "You will pay {0} when the parcel arrives.", "Vous paierez {0} à la réception du colis.", Money(p, 0)));
            case "Processing":
                return (T("Being prepared", "En préparation"), T("The artisan is preparing your order.", "L'artisan prépare votre commande."));
            case "Shipped":
                return (T("Shipped", "Expédiée"), T("Your parcel is on its way.", "Votre colis est en route."));
            case "Delivered":
                return (T("Delivered", "Livrée"), T("Your parcel was delivered. Enjoy your pieces!", "Votre colis a été livré. Profitez de vos pièces !"));
            case "Cancelled":
                return (T("Order cancelled", "Commande annulée"),
                    p[0] == "admin"
                        ? T("The shop cancelled this order. The reserved pieces were returned to stock.", "La boutique a annulé cette commande. Les pièces réservées sont revenues en stock.")
                        : T("You cancelled this order. The reserved pieces were returned to stock.", "Vous avez annulé cette commande. Les pièces réservées sont revenues en stock."));
            case "Note":
                return (e.IsVisibleToCustomer ? T("Message from the shop", "Message de la boutique") : T("Internal note", "Note interne"), e.Description);
            default:
                return (e.Title, e.Description);
        }
    }
}
