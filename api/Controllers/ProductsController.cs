namespace api.Controllers;

using api.Data;
using api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ShopContext _db;
    public ProductsController(ShopContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<PaginatedResult<ProductListDto>>> GetProducts(
        [FromQuery] string? category,
        [FromQuery] string? search,
        [FromQuery] string? tag,
        [FromQuery] string? sort,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        var query = _db.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrEmpty(category))
            query = query.Where(p => p.Category.Slug == category);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(p =>
                p.Name.Contains(search) || p.Description.Contains(search));

        if (!string.IsNullOrEmpty(tag))
            query = query.Where(p => p.Tags.Contains(tag));

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        query = sort switch
        {
            "price-asc" => query.OrderBy(p => p.Price),
            "price-desc" => query.OrderByDescending(p => p.Price),
            "rating" => query.OrderByDescending(p => p.Rating),
            "newest" => query.OrderByDescending(p => p.CreatedAt),
            "popular" => query.OrderByDescending(p => p.ReviewCount),
            _ => query.OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.Rating)
        };

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var products = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductListDto(
                p.Id, p.Name, p.Slug, p.Description,
                p.Price, p.CompareAtPrice, p.ImageUrl,
                p.IsFeatured, p.InStock, p.Rating, p.ReviewCount,
                p.Category.Name, p.Category.Slug, p.Tags))
            .ToListAsync();

        return Ok(new PaginatedResult<ProductListDto>(products, totalCount, page, pageSize, totalPages));
    }

    [HttpGet("featured")]
    public async Task<ActionResult<List<ProductListDto>>> GetFeatured()
    {
        var products = await _db.Products
            .Include(p => p.Category)
            .Where(p => p.IsFeatured)
            .OrderByDescending(p => p.Rating)
            .Take(6)
            .Select(p => new ProductListDto(
                p.Id, p.Name, p.Slug, p.Description,
                p.Price, p.CompareAtPrice, p.ImageUrl,
                p.IsFeatured, p.InStock, p.Rating, p.ReviewCount,
                p.Category.Name, p.Category.Slug, p.Tags))
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<ProductDetailDto>> GetProduct(string slug)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .Include(p => p.Reviews)
            .FirstOrDefaultAsync(p => p.Slug == slug);

        if (product is null) return NotFound();

        var dto = new ProductDetailDto(
            product.Id, product.Name, product.Slug, product.Description,
            product.Price, product.CompareAtPrice, product.ImageUrl, product.ImageAlt,
            product.IsFeatured, product.InStock, product.StockCount,
            product.Rating, product.ReviewCount,
            product.Category.Name, product.Category.Slug, product.Tags,
            product.Reviews.OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReviewDto(r.Id, r.Author, r.Content, r.Rating, r.CreatedAt))
                .ToList());

        return Ok(dto);
    }
}
