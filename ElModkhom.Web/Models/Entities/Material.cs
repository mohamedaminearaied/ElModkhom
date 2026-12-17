
namespace ElModkhom.Web.Models.Entities;

public class Material
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<ProductMaterial> ProductMaterials { get; set; }
        = new List<ProductMaterial>();
}
