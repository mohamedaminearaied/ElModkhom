using ElModkhom.Web.Data;
using ElModkhom.Web.Models.Entities;
using ElModkhom.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ElModkhom.Web.Services;

/// <summary>
/// All order rules in one place: placing an order (with atomic stock reservation),
/// shipping quote, customer confirmation, simulated payment, shipping, cancellation.
/// Every step writes an OrderTimelineEvent, which is what the customer sees as "tracking".
/// </summary>
public class OrderService(ApplicationDbContext db, SetService sets, ILogger<OrderService> logger)
{
    public static readonly Dictionary<string, decimal> Packaging = new()
    {
        ["none"] = 0m,
        ["gift-box"] = 8m,
        ["premium-box"] = 15m
    };

    public record Result(bool Ok, string? Message = null, string? MessageFr = null)
    {
        public string? Text(string lang) => Message is null ? null : L.T(lang, Message, MessageFr ?? Message);
    }

    // ------------------------------------------------------------------ place
    public async Task<(Order? Order, string? Error)> PlaceAsync(string userId, CheckoutViewModel input, string lang)
    {
        var cart = await db.Carts.Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p.Translations)
            .AsSplitQuery().FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart is null || cart.Items.Count == 0)
            return (null, L.T(lang, "Your cart is empty.", "Votre panier est vide."));

        foreach (var item in cart.Items)
        {
            if (!item.Product.IsActive || item.Product.StockQuantity < item.Quantity)
                return (null, L.T(lang, "A piece in your cart is no longer available in that quantity. Please update your cart.",
                    "Une pièce de votre panier n'est plus disponible en quantité suffisante. Mettez à jour votre panier."));
        }

        var cartSets = await sets.RevalidateAsync(cart);
        var discount = cartSets.Sum(x => x.DiscountAmount);
        var packagingKey = Packaging.ContainsKey(input.GiftPackaging ?? "") ? input.GiftPackaging! : "none";
        var packagingCost = input.IsGift ? Packaging[packagingKey] : 0m;
        var now = DateTime.UtcNow;

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            // Reserve stock atomically: the UPDATE only succeeds while enough stock remains,
            // so two customers can never buy the last piece at the same time.
            foreach (var item in cart.Items)
            {
                var qty = item.Quantity;
                var productId = item.ProductId;
                var affected = await db.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE Products SET StockQuantity = StockQuantity - {qty}, UpdatedAt = {now} WHERE Id = {productId} AND StockQuantity >= {qty}");
                if (affected == 0)
                {
                    await tx.RollbackAsync();
                    return (null, L.T(lang, "A piece was just sold while you were checking out. Please update your cart.",
                        "Une pièce vient d'être vendue pendant votre commande. Mettez à jour votre panier."));
                }
            }

            var subtotal = cart.Items.Sum(i => i.Product.Price * i.Quantity);
            var order = new Order
            {
                OrderNumber = await NextOrderNumberAsync(now),
                UserId = userId,
                Status = OrderStatus.AwaitingShippingQuote,
                PaymentStatus = "Unpaid",
                ShippingQuoteStatus = "PendingQuote",
                Subtotal = subtotal,
                ShippingCost = 0m,
                DiscountAmount = discount,
                GiftPackagingCost = packagingCost,
                TotalAmount = subtotal - discount + packagingCost,
                ShippingFullName = input.FullName.Trim(),
                ShippingPhone = input.Phone.Trim(),
                ShippingAddress = input.Address.Trim(),
                ShippingCity = input.City.Trim(),
                ShippingPostalCode = string.IsNullOrWhiteSpace(input.PostalCode) ? null : input.PostalCode.Trim(),
                IsGift = input.IsGift,
                GiftMessage = input.IsGift && !string.IsNullOrWhiteSpace(input.GiftMessage) ? input.GiftMessage.Trim() : null,
                GiftPackagingType = input.IsGift ? packagingKey : null,
                CreatedAt = now,
                UpdatedAt = now,
                Items = new List<OrderItem>(),
                Payments = new List<Payment>(),
                TimelineEvents = new List<OrderTimelineEvent>(),
                OrderSets = new List<OrderSet>()
            };

            string NameOf(CartItem item) => (item.Product.Translations.FirstOrDefault(t => t.LanguageCode == lang)
                                             ?? item.Product.Translations.FirstOrDefault(t => t.LanguageCode == "en")
                                             ?? item.Product.Translations.FirstOrDefault())?.Name ?? item.Product.Slug;

            // Pieces that belong to a set are stored with the set; the rest are plain lines.
            var consumed = new Dictionary<int, int>();
            foreach (var set in cartSets)
            {
                var orderSet = new OrderSet { Name = set.Name, DiscountAmount = set.DiscountAmount };
                order.OrderSets.Add(orderSet);
                foreach (var setItem in set.Items)
                {
                    var line = cart.Items.First(i => i.ProductId == setItem.ProductId);
                    order.Items.Add(new OrderItem
                    {
                        ProductId = line.ProductId,
                        ProductNameSnapshot = NameOf(line),
                        UnitPrice = line.Product.Price,
                        Quantity = setItem.Quantity,
                        LineTotal = line.Product.Price * setItem.Quantity,
                        OrderSet = orderSet
                    });
                    consumed[line.ProductId] = consumed.GetValueOrDefault(line.ProductId) + setItem.Quantity;
                }
            }
            foreach (var item in cart.Items)
            {
                var remaining = item.Quantity - consumed.GetValueOrDefault(item.ProductId);
                if (remaining <= 0) continue;
                order.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductNameSnapshot = NameOf(item),
                    UnitPrice = item.Product.Price,
                    Quantity = remaining,
                    LineTotal = item.Product.Price * remaining
                });
            }

            order.TimelineEvents.Add(new OrderTimelineEvent
            {
                EventType = "OrderPlaced",
                Title = "Order placed",
                Description = null,
                CreatedByUserId = userId,
                IsVisibleToCustomer = true,
                CreatedAt = now
            });

            db.Orders.Add(order);
            db.CartItems.RemoveRange(cart.Items.ToList());
            cart.UpdatedAt = now;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            logger.LogInformation("Order {Number} placed by {User}", order.OrderNumber, userId);
            return (order, null);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            logger.LogError(ex, "Placing the order failed for {User}", userId);
            return (null, L.T(lang, "The order could not be saved. Please try again.", "La commande n'a pas pu être enregistrée. Réessayez."));
        }
    }

    private async Task<string> NextOrderNumberAsync(DateTime now)
    {
        for (var attempt = 0; attempt < 10; attempt++)
        {
            var number = $"EM-{now:yyyyMMdd}-{Random.Shared.Next(1000, 10000)}";
            if (!await db.Orders.AnyAsync(o => o.OrderNumber == number)) return number;
        }
        return $"EM-{now:yyyyMMddHHmmss}";
    }

    // ------------------------------------------------------------------ steps
    /// <summary>Workshops (artisan towns) the pieces of an order come from; used by the delivery journey.</summary>
    public async Task<List<string>> OriginsAsync(Order order)
    {
        var ids = order.Items.Select(i => i.ProductId).Distinct().ToList();
        var places = await db.Products.Where(p => ids.Contains(p.Id)).Select(p => p.Artisan.Locality).Distinct().ToListAsync();
        return places.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!).ToList();
    }

    public async Task<Result> SetShippingQuoteAsync(Order order, decimal cost, string adminId)
    {
        if (order.Status != OrderStatus.AwaitingShippingQuote && order.Status != OrderStatus.AwaitingCustomerConfirmation)
            return new Result(false, "The shipping cost can only be set before the customer confirms the total.");
        if (cost < 0 || cost > 1000) return new Result(false, "Shipping cost must be between 0 and 1000 TND.");

        var now = DateTime.UtcNow;
        order.ShippingCost = cost;
        order.ShippingCostSetAt = now;
        order.ShippingCostSetByAdminId = adminId;
        order.ShippingQuoteStatus = "Quoted";
        order.TotalAmount = order.Subtotal + cost + order.GiftPackagingCost - order.DiscountAmount;
        order.Status = OrderStatus.AwaitingCustomerConfirmation;
        order.UpdatedAt = now;
        AddEvent(order.Id, "ShippingQuoted", "Shipping quote ready", Pack(cost, order.TotalAmount), adminId, true);
        await db.SaveChangesAsync();
        logger.LogInformation("Admin {Admin} quoted shipping {Cost} on {Number}", adminId, cost, order.OrderNumber);
        return new Result(true);
    }

    public async Task<Result> ConfirmTotalAsync(Order order, string userId)
    {
        if (order.Status != OrderStatus.AwaitingCustomerConfirmation)
            return new Result(false, "There is nothing to confirm on this order right now.", "Il n'y a rien à confirmer sur cette commande pour le moment.");
        var now = DateTime.UtcNow;
        order.CustomerConfirmedTotalAt = now;
        order.ShippingQuoteStatus = "Confirmed";
        order.Status = OrderStatus.AwaitingPayment;
        order.UpdatedAt = now;
        AddEvent(order.Id, "TotalConfirmed", "Total confirmed", Pack(order.TotalAmount), userId, true);
        await db.SaveChangesAsync();
        return new Result(true);
    }

    /// <summary>
    /// Simulated payment gateway. No card data is requested or stored.
    /// A real gateway (for example Konnect, Flouci or Paymee in Tunisia) would replace the body of this method.
    /// </summary>
    public async Task<Result> PayAsync(Order order, string method, bool simulateFailure, string userId)
    {
        if (order.Status != OrderStatus.AwaitingPayment)
            return new Result(false, "This order is not waiting for payment.", "Cette commande n'attend pas de paiement.");
        if (method != PaymentMethods.Card && method != PaymentMethods.CashOnDelivery)
            return new Result(false, "Unknown payment method.", "Mode de paiement inconnu.");

        var now = DateTime.UtcNow;
        var payment = new Payment
        {
            OrderId = order.Id,
            Amount = order.TotalAmount,
            Method = method,
            Provider = "Simulated",
            TransactionReference = "SIM-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(),
            CreatedAt = now
        };

        if (method == PaymentMethods.Card && simulateFailure)
        {
            payment.Status = "Failed";
            payment.FailureReason = "Simulated card decline";
            db.Payments.Add(payment);
            AddEvent(order.Id, "PaymentFailed", "Payment failed", null, userId, true);
            await db.SaveChangesAsync();
            return new Result(false, "The payment was declined (simulation). You can try again.", "Le paiement a été refusé (simulation). Vous pouvez réessayer.");
        }

        if (method == PaymentMethods.Card)
        {
            payment.Status = "Paid";
            payment.PaidAt = now;
            order.PaymentStatus = "Paid";
            AddEvent(order.Id, "PaymentReceived", "Payment received", Pack(order.TotalAmount), userId, true);
        }
        else
        {
            payment.Status = "Pending";
            order.PaymentStatus = "PayOnDelivery";
            AddEvent(order.Id, "PayOnDelivery", "Cash on delivery chosen", Pack(order.TotalAmount), userId, true);
        }

        db.Payments.Add(payment);
        order.Status = OrderStatus.Processing;
        order.UpdatedAt = now;
        AddEvent(order.Id, "Processing", "Being prepared", null, null, true);
        await db.SaveChangesAsync();
        return new Result(true);
    }

    public async Task<Result> AdvanceAsync(Order order, string newStatus, string adminId)
    {
        var allowed = (order.Status == OrderStatus.Processing && newStatus == OrderStatus.Shipped)
                      || (order.Status == OrderStatus.Shipped && newStatus == OrderStatus.Delivered);
        if (!allowed) return new Result(false, "That status change is not allowed from the current status.");

        var now = DateTime.UtcNow;
        order.Status = newStatus;
        order.UpdatedAt = now;

        if (newStatus == OrderStatus.Shipped)
            AddEvent(order.Id, "Shipped", "Shipped", null, adminId, true);
        else
        {
            AddEvent(order.Id, "Delivered", "Delivered", null, adminId, true);
            if (order.PaymentStatus == "PayOnDelivery")
            {
                order.PaymentStatus = "Paid";
                var pending = await db.Payments.Where(p => p.OrderId == order.Id && p.Status == "Pending").ToListAsync();
                foreach (var p in pending) { p.Status = "Paid"; p.PaidAt = now; }
                AddEvent(order.Id, "PaymentReceived", "Cash payment collected", Pack(order.TotalAmount), adminId, true);
            }
        }
        await db.SaveChangesAsync();
        logger.LogInformation("Admin {Admin} set {Number} to {Status}", adminId, order.OrderNumber, newStatus);
        return new Result(true);
    }

    public async Task<Result> CancelAsync(Order order, string actorId, bool byAdmin)
    {
        var allowed = byAdmin ? OrderStatus.AdminCanCancel(order.Status) : OrderStatus.CustomerCanCancel(order.Status);
        if (!allowed) return new Result(false, "This order can no longer be cancelled.", "Cette commande ne peut plus être annulée.");

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var items = await db.OrderItems.Where(i => i.OrderId == order.Id).ToListAsync();
            foreach (var item in items)
            {
                var qty = item.Quantity;
                var productId = item.ProductId;
                await db.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE Products SET StockQuantity = StockQuantity + {qty}, UpdatedAt = {now} WHERE Id = {productId}");
            }
            if (order.PaymentStatus == "Paid") order.PaymentStatus = "RefundPending";
            order.Status = OrderStatus.Cancelled;
            order.UpdatedAt = now;
            AddEvent(order.Id, "Cancelled", "Order cancelled", byAdmin ? "admin" : "customer", actorId, true);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return new Result(true);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            logger.LogError(ex, "Cancelling order {Number} failed", order.OrderNumber);
            return new Result(false, "The order could not be cancelled. Please try again.", "La commande n'a pas pu être annulée. Réessayez.");
        }
    }

    public async Task AddNoteAsync(Order order, string text, bool visible, string adminId)
    {
        AddEvent(order.Id, "Note", visible ? "Message from the shop" : "Internal note", text.Trim(), adminId, visible);
        order.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    private static string Pack(params decimal[] values) =>
        string.Join("|", values.Select(v => v.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)));

    private void AddEvent(int orderId, string type, string title, string? description, string? userId, bool visible) =>
        db.OrderTimelineEvents.Add(new OrderTimelineEvent
        {
            OrderId = orderId,
            EventType = type,
            Title = title,
            Description = description,
            CreatedByUserId = userId,
            IsVisibleToCustomer = visible,
            CreatedAt = DateTime.UtcNow
        });
}
