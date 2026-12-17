
namespace ElModkhom.Web.Models.Entities;

public class Wishlist
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public ICollection<WishlistItem> Items { get; set; }
        = new List<WishlistItem>();
}
