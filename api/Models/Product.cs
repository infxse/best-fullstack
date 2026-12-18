namespace api.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? ImageAlt { get; set; }
    public string Tags { get; set; } = string.Empty;
    public bool IsFeatured { get; set; }
    public bool InStock { get; set; } = true;
    public int StockCount { get; set; } = 100;
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public List<Review> Reviews { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
