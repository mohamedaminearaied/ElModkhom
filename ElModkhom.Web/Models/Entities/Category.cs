
namespace ElModkhom.Web.Models.Entities;

public class Category
{
    public int Id { get; set; }

    public string Slug { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<CategoryTranslation> Translations { get; set; }
        = new List<CategoryTranslation>();
}
