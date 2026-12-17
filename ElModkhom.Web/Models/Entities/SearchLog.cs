
namespace ElModkhom.Web.Models.Entities;

public class SearchLog
{
    public int Id { get; set; }

    public string? UserId { get; set; }

    public string Query { get; set; } = string.Empty;

    public string LanguageCode { get; set; } = string.Empty;

    public int ResultCount { get; set; }

    public DateTime CreatedAt { get; set; }
}
