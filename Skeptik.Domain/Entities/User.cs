namespace Skeptik.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Review> Reviews { get; set; } = [];
    public List<PriceAlert> PriceAlerts { get; set; } = [];
    public List<WishlistItem> WishlistItems { get; set; } = [];
}
