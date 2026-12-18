namespace api.Controllers;

using api.Data;
using api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ShopContext _db;
    public CategoriesController(ShopContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetCategories()
    {
        var categories = await _db.Categories
            .Select(c => new CategoryDto(
                c.Id, c.Name, c.Slug, c.Description, c.Icon,
                c.Products.Count))
            .ToListAsync();

        return Ok(categories);
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<CategoryDto>> GetCategory(string slug)
    {
        var category = await _db.Categories
            .Where(c => c.Slug == slug)
            .Select(c => new CategoryDto(
                c.Id, c.Name, c.Slug, c.Description, c.Icon,
                c.Products.Count))
            .FirstOrDefaultAsync();

        if (category is null) return NotFound();
        return Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> CreateCategory([FromBody] CreateCategoryRequest request)
    {
        var slug = request.Slug ?? request.Name.ToLowerInvariant()
            .Replace(" ", "-").Replace("&", "and").Replace("'", "");

        if (await _db.Categories.AnyAsync(c => c.Slug == slug))
            return BadRequest(new { error = $"Slug '{slug}' already exists" });

        var category = new Models.Category
        {
            Name = request.Name,
            Slug = slug,
            Description = request.Description ?? "",
            Icon = request.Icon ?? "package",
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        return Created($"/api/categories/{category.Slug}",
            new CategoryDto(category.Id, category.Name, category.Slug,
                category.Description, category.Icon, 0));
    }

    [HttpPut("{slug}")]
    public async Task<IActionResult> UpdateCategory(string slug, [FromBody] UpdateCategoryRequest request)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Slug == slug);
        if (category is null) return NotFound();

        if (request.Name is not null) category.Name = request.Name;
        if (request.Description is not null) category.Description = request.Description;
        if (request.Icon is not null) category.Icon = request.Icon;

        await _db.SaveChangesAsync();
        return Ok(new { updated = true, slug = category.Slug });
    }

    [HttpDelete("{slug}")]
    public async Task<IActionResult> DeleteCategory(string slug)
    {
        var category = await _db.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Slug == slug);
        if (category is null) return NotFound();
        if (category.Products.Count > 0)
            return BadRequest(new { error = "Cannot delete category with products. Remove products first." });

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public record CreateCategoryRequest(string Name, string? Slug, string? Description, string? Icon);
public record UpdateCategoryRequest(string? Name, string? Description, string? Icon);
