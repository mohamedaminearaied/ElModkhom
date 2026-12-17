
namespace ElModkhom.Web.Models.Entities;

public class SearchSynonym
{
    public int Id { get; set; }

    public string LanguageCode { get; set; } = string.Empty;

    public string Term { get; set; } = string.Empty;

    public string NormalizedTerm { get; set; } = string.Empty;
}
