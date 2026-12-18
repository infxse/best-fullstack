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

    [HttpPost]
    public async Task<ActionResult<ProductDetailDto>> CreateProduct([FromBody] CreateProductRequest request)
    {
        var category = await _db.Categories.FindAsync(request.CategoryId);
        if (category is null) return BadRequest(new { error = "Category not found" });

        var slug = request.Slug ?? request.Name.ToLowerInvariant()
            .Replace(" ", "-").Replace("&", "and")
            .Replace("'", "").Replace("/", "-");

        if (await _db.Products.AnyAsync(p => p.Slug == slug))
            return BadRequest(new { error = $"Slug '{slug}' already exists" });

        var product = new Models.Product
        {
            Name = request.Name,
            Slug = slug,
            Description = request.Description,
            Price = request.Price,
            CompareAtPrice = request.CompareAtPrice,
            ImageUrl = request.ImageUrl ?? $"/images/products/{slug}.jpg",
            Tags = request.Tags ?? "",
            IsFeatured = request.IsFeatured,
            CategoryId = request.CategoryId,
            CreatedAt = DateTime.UtcNow,
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return Created($"/api/products/{product.Slug}", new ProductDetailDto(
            product.Id, product.Name, product.Slug, product.Description,
            product.Price, product.CompareAtPrice, product.ImageUrl, product.ImageAlt,
            product.IsFeatured, product.InStock, product.StockCount,
            product.Rating, product.ReviewCount,
            category.Name, category.Slug, product.Tags, []));
    }

    [HttpPut("{slug}")]
    public async Task<IActionResult> UpdateProduct(string slug, [FromBody] UpdateProductRequest request)
    {
        var product = await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Slug == slug);
        if (product is null) return NotFound();

        if (request.Name is not null) product.Name = request.Name;
        if (request.Description is not null) product.Description = request.Description;
        if (request.Price.HasValue) product.Price = request.Price.Value;
        if (request.CompareAtPrice.HasValue) product.CompareAtPrice = request.CompareAtPrice.Value;
        if (request.ImageUrl is not null) product.ImageUrl = request.ImageUrl;
        if (request.Tags is not null) product.Tags = request.Tags;
        if (request.IsFeatured.HasValue) product.IsFeatured = request.IsFeatured.Value;
        if (request.InStock.HasValue) product.InStock = request.InStock.Value;
        if (request.StockCount.HasValue) product.StockCount = request.StockCount.Value;
        if (request.CategoryId.HasValue)
        {
            var category = await _db.Categories.FindAsync(request.CategoryId.Value);
            if (category is null) return BadRequest(new { error = "Category not found" });
            product.CategoryId = request.CategoryId.Value;
        }

        await _db.SaveChangesAsync();
        return Ok(new { updated = true, slug = product.Slug });
    }

    [HttpDelete("{slug}")]
    public async Task<IActionResult> DeleteProduct(string slug)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Slug == slug);
        if (product is null) return NotFound();

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
