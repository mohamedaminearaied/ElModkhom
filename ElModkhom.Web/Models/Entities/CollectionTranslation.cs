
namespace ElModkhom.Web.Models.Entities;

public class CollectionTranslation
{
    public int Id { get; set; }

    public int CollectionId { get; set; }

    public string LanguageCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Collection Collection { get; set; } = null!;
}
