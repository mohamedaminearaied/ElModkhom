
namespace ElModkhom.Web.Models.Entities;

public class FinderSession
{
    public long Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string SessionType { get; set; } = "CeramicFinder";

    public string? Occasion { get; set; }

    public string? RecipientType { get; set; }

    public decimal? BudgetMin { get; set; }

    public decimal? BudgetMax { get; set; }

    public string PreferencesJson { get; set; } = "{}";

    public DateTime CreatedAt { get; set; }
}
