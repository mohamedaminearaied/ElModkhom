using ElModkhom.Web.Models.Entities;

namespace ElModkhom.Web.Models.ViewModels;

public class KeyCount
{
    public string Label { get; set; } = "";
    public int Count { get; set; }
}

public class LowStockItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Stock { get; set; }
}

public class AdminDashboardViewModel
{
    public bool DatabaseUp { get; set; }
    public string? LastMigration { get; set; }
    public int PendingMigrations { get; set; }
    public DateTime CheckedAtUtc { get; set; } = DateTime.UtcNow;
    public int OrdersTotal { get; set; }
    public Dictionary<string, int> OrdersByStatus { get; set; } = new();
    public decimal Revenue { get; set; }
    public int ProductsActive { get; set; }
    public int OutOfStock { get; set; }
    public int Customers { get; set; }
    public int Views7 { get; set; }
    public int Searches7 { get; set; }
    public List<KeyCount> TopSearches { get; set; } = new();
    public List<KeyCount> TopViewed { get; set; } = new();
    public List<LowStockItem> LowStock { get; set; } = new();
    public List<Order> RecentOrders { get; set; } = new();

    public List<(string Label, decimal Value)> RevenueByDay { get; set; } = new();
    public List<(string Label, decimal Value)> OrdersByDay { get; set; } = new();
    public List<KeyCount> TopSold { get; set; } = new();
    public decimal AverageOrder { get; set; }
    public int QueueQuote { get; set; }
    public int QueuePrepare { get; set; }
    public int QueueShipped { get; set; }
    public int PendingReviews { get; set; }
    public List<ActivityItem> Activity { get; set; } = new();
}

public class ActivityItem
{
    public DateTime At { get; set; }
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = "";
    public string Text { get; set; } = "";
}

public class CustomerRow
{
    public string Email { get; set; } = "";
    public bool IsAdmin { get; set; }
    public bool Locked { get; set; }
    public int Orders { get; set; }
    public decimal Spent { get; set; }
}

public class ReviewRow
{
    public int Id { get; set; }
    public string Product { get; set; } = "";
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public bool Approved { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AnalyticsViewModel
{
    public List<KeyCount> TopSearches { get; set; } = new();
    public List<KeyCount> ZeroResults { get; set; } = new();
    public List<KeyCount> TopViewed { get; set; } = new();
    public int FinderRuns { get; set; }
    public int GiftRuns { get; set; }
    public int Views30 { get; set; }
    public int Searches30 { get; set; }
    public int Orders30 { get; set; }
}

public class AdminProductRow
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Image { get; set; }
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool Active { get; set; }
}
