namespace Skeptik.Domain.Entities;


public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Brand { get; set; } = "";
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public Verdict? Verdict { get; set; }

    public List<ProductSpec> Specs { get; set; } = [];
    public List<Review> Reviews { get; set; } = [];
    public List<Offer> Offers { get; set; } = [];
    public List<PriceAlert> PriceAlerts { get; set; } = [];
    public List<WishlistItem> WishlistItems { get; set; } = [];
}
