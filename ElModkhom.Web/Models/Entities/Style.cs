
namespace ElModkhom.Web.Models.Entities;

public class Style
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<ProductStyle> ProductStyles { get; set; }
        = new List<ProductStyle>();
}
