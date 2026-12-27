namespace api.Controllers;

using api.Data;
using api.Dtos;
using api.Services;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Authorize(Roles = AdminSeed.Role)]
[Route("api/[controller]")]
public class ImagesController : ControllerBase
{
    private readonly ShopContext _db;
    private readonly string _imagesDir;

    public ImagesController(ShopContext db, IWebHostEnvironment env, IConfiguration config)
    {
        _db = db;
        _imagesDir = config["Images:Directory"]
            ?? Path.Combine(env.ContentRootPath, "..", "web", "public", "images", "products");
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

        if (!await MatchesContentType(file))
            return BadRequest(new { error = "The file content does not match its image type." });

        var ext = file.ContentType switch
        {
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            "image/webp" => ".webp",
            "image/avif" => ".avif",
            _ => ".jpg"
        };

        // GetFileName: a slug stored before slugs were cleaned must not leave the image folder.
        var fileName = Path.GetFileName($"{product.Slug}{ext}");
        Directory.CreateDirectory(_imagesDir);
        var filePath = Path.Combine(_imagesDir, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        product.ImageUrl = $"/images/products/{fileName}";
        await _db.SaveChangesAsync();
        DeleteImages(product.Slug, except: fileName);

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
            var filePath = Path.Combine(_imagesDir, Path.GetFileName(product.ImageUrl));
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }

        // The reset URL below must not bring back an older upload.
        DeleteImages(product.Slug);

        product.ImageUrl = $"/images/products/{product.Slug}.jpg";
        await _db.SaveChangesAsync();

        return NoContent();
    }

    private static async Task<bool> MatchesContentType(IFormFile file)
    {
        var head = new byte[12];
        await using var input = file.OpenReadStream();
        var read = await input.ReadAtLeastAsync(head, head.Length, throwOnEndOfStream: false);
        var bytes = head.AsSpan(0, read);

        return file.ContentType switch
        {
            "image/jpeg" => bytes.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }),
            "image/png" => bytes.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            "image/webp" => bytes.Length == 12 && bytes[..4].SequenceEqual("RIFF"u8) && bytes[8..].SequenceEqual("WEBP"u8),
            "image/avif" => bytes.Length == 12 && bytes[4..8].SequenceEqual("ftyp"u8)
                            && (bytes[8..].SequenceEqual("avif"u8) || bytes[8..].SequenceEqual("avis"u8)),
            _ => false
        };
    }

    private void DeleteImages(string slug, string? except = null)
    {
        foreach (var ext in new[] { ".jpg", ".png", ".webp", ".avif" })
        {
            var fileName = Path.GetFileName(slug + ext);
            var filePath = Path.Combine(_imagesDir, fileName);
            if (fileName != except && System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
        }
    }

    [HttpGet("products")]
    public async Task<IActionResult> ListProductImages()
    {
        var products = await _db.Products
            .Select(p => new { p.Id, p.Name, p.Slug, p.ImageUrl, p.CategoryId })
            .ToListAsync();

        var existingFiles = Directory.Exists(_imagesDir)
            ? Directory.GetFiles(_imagesDir).Select(Path.GetFileName).ToList()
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

public record SetImageUrlRequest([Required, ImageUrl] string ImageUrl);
