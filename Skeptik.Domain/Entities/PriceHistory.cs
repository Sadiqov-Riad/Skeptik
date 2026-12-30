namespace Skeptik.Domain.Entities;


public class PriceHistory
{
    public int Id { get; set; }
    public decimal Price { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    public int OfferId { get; set; }
    public Offer Offer { get; set; } = null!;
}
