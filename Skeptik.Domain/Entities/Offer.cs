using Skeptik.Domain.Enums;

namespace Skeptik.Domain.Entities;

public class Offer
{
    public int Id { get; set; }
    public decimal Price { get; set; } // в манатах
    public ProductCondition Condition { get; set; } = ProductCondition.New;
    public bool HasWarranty { get; set; }
    public string? Url { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int StoreId { get; set; }
    public Store Store { get; set; } = null!;

    public List<PriceHistory> PriceHistory { get; set; } = [];
}
