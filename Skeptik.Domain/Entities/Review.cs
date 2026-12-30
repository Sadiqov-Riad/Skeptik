namespace Skeptik.Domain.Entities;


public class Review
{
    public int Id { get; set; }
    public int Rating { get; set; } // от 1 до 5
    public string Text { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // Вердикты, которые опираются на этот отзыв
    public List<Verdict> Verdicts { get; set; } = [];
}
