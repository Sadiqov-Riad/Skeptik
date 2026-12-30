namespace Skeptik.Domain.Entities;

public class Store
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? WebsiteUrl { get; set; }

    public List<Offer> Offers { get; set; } = [];
}
