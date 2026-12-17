using ElModkhom.Web.Models.Entities;
using ElModkhom.Web.Services;

namespace ElModkhom.Web.Models.ViewModels;

public class FinderViewModel
{
    public FinderInput Input { get; set; } = new();
    public List<FilterOption> Uses { get; set; } = new();
    public List<FilterOption> Styles { get; set; } = new();
    public List<FilterOption> Colors { get; set; } = new();
    public List<ProductCardViewModel> Matches { get; set; } = new();
    public List<ProductCardViewModel> SuggestedSet { get; set; } = new();
    public decimal SetSum { get; set; }
    public decimal SetDiscount { get; set; }
    public bool Searched { get; set; }
    public bool IsGift { get; set; }
}

public class SetBuilderViewModel
{
    public List<(string Category, List<ProductCardViewModel> Products)> Groups { get; set; } = new();
}

public class PassportViewModel
{
    public Product Product { get; set; } = null!;
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public string ArtisanName { get; set; } = "";
    public string? Techniques { get; set; }
    public string Origin { get; set; } = "";
    public List<string> Materials { get; set; } = new();
    public List<string> Colors { get; set; } = new();
    public List<string> Styles { get; set; } = new();
    public string Care { get; set; } = "";
    public string? Image { get; set; }
    public int ArtisanId { get; set; }
}

public class ArtisanCardViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Origin { get; set; } = "";
    public string? Biography { get; set; }
    public string? Techniques { get; set; }
    public List<ProductCardViewModel> Products { get; set; } = new();
}

public class ReviewViewModel
{
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class TrailStep
{
    public string Label { get; set; } = "";
    public bool Done { get; set; }
    public bool Current { get; set; }
    public string? Date { get; set; }
}

public class TrailModel
{
    public List<TrailStep> Steps { get; set; } = new();
    public bool Cancelled { get; set; }
    public string From { get; set; } = "";
    public string To { get; set; } = "";
    public int Progress { get; set; }
    public string StatusLabel { get; set; } = "";
}

public class TrackViewModel
{
    public string? OrderNumber { get; set; }
    public string? Phone { get; set; }
    public bool Searched { get; set; }
    public Order? Order { get; set; }
    public TrailModel? Trail { get; set; }
}
