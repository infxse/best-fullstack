namespace api.Controllers;

using api.Data;
using api.Dtos;
using api.Services;
using Microsoft.AspNetCore.Authorization;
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
        [FromQuery] string? ids,
        [FromQuery] string? sort,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        page = Math.Clamp(page, 1, 100_000);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.Products.AsQueryable();

        if (!string.IsNullOrEmpty(category))
            query = query.Where(p => p.Category.Slug == category);

        if (!string.IsNullOrEmpty(search))
        {
            // shortcut: SQLite LIKE ignores case for ASCII only; use full-text search if the catalog needs more.
            var pattern = $"%{search.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
            query = query.Where(p =>
                EF.Functions.Like(p.Name, pattern, "\\") || EF.Functions.Like(p.Description, pattern, "\\"));
        }

        if (!string.IsNullOrEmpty(tag))
            query = query.Where(p => ("," + p.Tags.Replace(" ", "") + ",").Contains("," + tag.Replace(" ", "") + ","));

        if (!string.IsNullOrEmpty(ids))
        {
            var idList = ids.Split(',')
                .Select(v => int.TryParse(v, out var id) ? id : (int?)null)
                .OfType<int>()
                .Distinct()
                .Take(100)
                .ToList();
            query = query.Where(p => idList.Contains(p.Id));
        }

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
            .Select(Mapping.ToListDto)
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
            .Select(Mapping.ToListDto)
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

        return Ok(product.ToDetailDto());
    }

    [Authorize(Roles = AdminSeed.Role)]
    [HttpPost]
    public async Task<ActionResult<ProductDetailDto>> CreateProduct([FromBody] CreateProductRequest request)
    {
        var category = await _db.Categories.FindAsync(request.CategoryId);
        if (category is null) return BadRequest(new { error = "Category not found" });

        var slug = Slug.From(request.Slug ?? request.Name);
        if (slug.Length == 0) return BadRequest(new { error = "Slug needs at least one letter or digit" });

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
            StockCount = request.StockCount,
            CreatedAt = DateTime.UtcNow,
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        product.Category = category;
        return Created($"/api/products/{Uri.EscapeDataString(product.Slug)}", product.ToDetailDto());
    }

    [Authorize(Roles = AdminSeed.Role)]
    [HttpPut("{slug}")]
    public async Task<IActionResult> UpdateProduct(string slug, [FromBody] UpdateProductRequest request)
    {
        var product = await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Slug == slug);
        if (product is null) return NotFound();

        if (request.Name is not null) product.Name = request.Name;
        if (request.Description is not null) product.Description = request.Description;
        if (request.Price.HasValue) product.Price = request.Price.Value;
        // 0 removes the sale price, null leaves it as it is.
        if (request.CompareAtPrice.HasValue)
            product.CompareAtPrice = request.CompareAtPrice.Value == 0 ? null : request.CompareAtPrice.Value;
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

    [Authorize(Roles = AdminSeed.Role)]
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
