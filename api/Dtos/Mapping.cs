namespace api.Dtos;

using System.Linq.Expressions;
using api.Models;

public static class Mapping
{
    // An expression, so EF can translate it to SQL.
    public static readonly Expression<Func<Product, ProductListDto>> ToListDto = p => new ProductListDto(
        p.Id, p.Name, p.Slug, p.Description,
        p.Price, p.CompareAtPrice, p.ImageUrl,
        p.IsFeatured, p.InStock, p.StockCount, p.Rating, p.ReviewCount,
        p.Category.Name, p.Category.Slug, p.Tags);

    public static readonly Expression<Func<Category, CategoryDto>> ToCategoryDto = c => new CategoryDto(
        c.Id, c.Name, c.Slug, c.Description, c.Icon, c.Products.Count);

    // Needs Category and Reviews to be loaded.
    public static ProductDetailDto ToDetailDto(this Product p) => new(
        p.Id, p.Name, p.Slug, p.Description,
        p.Price, p.CompareAtPrice, p.ImageUrl, p.ImageAlt,
        p.IsFeatured, p.InStock, p.StockCount, p.Rating, p.ReviewCount,
        p.Category.Name, p.Category.Slug, p.Tags,
        p.Reviews.OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto(r.Id, r.Author, r.Content, r.Rating, r.CreatedAt))
            .ToList());
}
