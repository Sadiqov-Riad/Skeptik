using Skeptik.Domain.Enums;

namespace Skeptik.Domain.Entities;

public class Verdict
{
    public int Id { get; set; }
    public VerdictType Type { get; set; }
    public string Summary { get; set; } = "";
    public List<string> Pros { get; set; } = []; // что хвалят
    public List<string> Cons { get; set; } = []; // что ругают
    public decimal? FairPrice { get; set; }      // справедливая цена
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    // Отзывы, на которые опирался AI
    public List<Review> SourceReviews { get; set; } = [];
}
