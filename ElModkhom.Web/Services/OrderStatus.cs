namespace ElModkhom.Web.Services;

/// <summary>Order lifecycle. The database stores these as plain strings (Orders.Status).</summary>
public static class OrderStatus
{
    public const string AwaitingShippingQuote = "AwaitingShippingQuote";
    public const string AwaitingCustomerConfirmation = "AwaitingCustomerConfirmation";
    public const string AwaitingPayment = "AwaitingPayment";
    public const string Processing = "Processing";
    public const string Shipped = "Shipped";
    public const string Delivered = "Delivered";
    public const string Cancelled = "Cancelled";

    public static readonly string[] Steps =
    {
        AwaitingShippingQuote, AwaitingCustomerConfirmation, AwaitingPayment, Processing, Shipped, Delivered
    };

    public static readonly string[] All =
    {
        AwaitingShippingQuote, AwaitingCustomerConfirmation, AwaitingPayment, Processing, Shipped, Delivered, Cancelled
    };

    public static int StepIndex(string status) => Array.IndexOf(Steps, status);

    /// <summary>The customer may cancel until the order is paid.</summary>
    public static bool CustomerCanCancel(string status) =>
        status is AwaitingShippingQuote or AwaitingCustomerConfirmation or AwaitingPayment;

    /// <summary>The admin may cancel until the parcel has left.</summary>
    public static bool AdminCanCancel(string status) =>
        CustomerCanCancel(status) || status == Processing;

    public static string Label(string status, string lang) => status switch
    {
        AwaitingShippingQuote => L.T(lang, "Shipping quote pending", "Devis de livraison en attente"),
        AwaitingCustomerConfirmation => L.T(lang, "Confirm your total", "Confirmez votre total"),
        AwaitingPayment => L.T(lang, "Awaiting payment", "En attente de paiement"),
        Processing => L.T(lang, "Being prepared", "En préparation"),
        Shipped => L.T(lang, "Shipped", "Expédiée"),
        Delivered => L.T(lang, "Delivered", "Livrée"),
        Cancelled => L.T(lang, "Cancelled", "Annulée"),
        _ => status
    };
}

public static class PaymentMethods
{
    public const string Card = "Card";
    public const string CashOnDelivery = "CashOnDelivery";

    public static string Label(string method, string lang) => method switch
    {
        Card => L.T(lang, "Card (simulation)", "Carte bancaire (simulation)"),
        CashOnDelivery => L.T(lang, "Cash on delivery", "Paiement à la livraison"),
        _ => method
    };
}
