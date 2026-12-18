namespace api.Controllers;

using api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class ImagesController : ControllerBase
{
    private readonly ShopContext _db;
    private readonly IWebHostEnvironment _env;

    public ImagesController(ShopContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpPost("products/{productId}")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> UploadProductImage(int productId, IFormFile file)
    {
        var product = await _db.Products.FindAsync(productId);
        if (product is null) return NotFound();

        var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp", "image/avif" };
        if (!allowedTypes.Contains(file.ContentType))
            return BadRequest(new { error = "Only JPEG, PNG, WebP and AVIF images are allowed." });

        var ext = file.ContentType switch
        {
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            "image/webp" => ".webp",
            "image/avif" => ".avif",
            _ => ".jpg"
        };

        var fileName = $"{product.Slug}{ext}";
        var imagesDir = Path.Combine(_env.ContentRootPath, "..", "web", "public", "images", "products");
        Directory.CreateDirectory(imagesDir);
        var filePath = Path.Combine(imagesDir, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        product.ImageUrl = $"/images/products/{fileName}";
        await _db.SaveChangesAsync();

        return Ok(new { imageUrl = product.ImageUrl, fileName });
    }

    [HttpPut("products/{productId}/url")]
    public async Task<IActionResult> SetProductImageUrl(int productId, [FromBody] SetImageUrlRequest request)
    {
        var product = await _db.Products.FindAsync(productId);
        if (product is null) return NotFound();

        product.ImageUrl = request.ImageUrl;
        await _db.SaveChangesAsync();

        return Ok(new { imageUrl = product.ImageUrl });
    }

    [HttpDelete("products/{productId}")]
    public async Task<IActionResult> RemoveProductImage(int productId)
    {
        var product = await _db.Products.FindAsync(productId);
        if (product is null) return NotFound();

        if (product.ImageUrl.StartsWith("/images/products/"))
        {
            var filePath = Path.Combine(_env.ContentRootPath, "..", "web", "public", product.ImageUrl.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }

        product.ImageUrl = $"/images/{product.Slug}.jpg";
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("products")]
    public async Task<IActionResult> ListProductImages()
    {
        var products = await _db.Products
            .Select(p => new { p.Id, p.Name, p.Slug, p.ImageUrl, p.CategoryId })
            .ToListAsync();

        var imagesDir = Path.Combine(_env.ContentRootPath, "..", "web", "public", "images", "products");
        var existingFiles = Directory.Exists(imagesDir)
            ? Directory.GetFiles(imagesDir).Select(Path.GetFileName).ToList()
            : new List<string?>();

        var result = products.Select(p => new
        {
            p.Id,
            p.Name,
            p.Slug,
            p.ImageUrl,
            HasImage = existingFiles.Contains(Path.GetFileName(p.ImageUrl))
                       || (p.ImageUrl.StartsWith("http://") || p.ImageUrl.StartsWith("https://"))
        });

        return Ok(result);
    }
}

public record SetImageUrlRequest(string ImageUrl);
