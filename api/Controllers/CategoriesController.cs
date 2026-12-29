namespace api.Controllers;

using api.Data;
using api.Dtos;
using api.Services;
using Microsoft.AspNetCore.Authorization;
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
            .Select(Mapping.ToCategoryDto)
            .ToListAsync();

        return Ok(categories);
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<CategoryDto>> GetCategory(string slug)
    {
        var category = await _db.Categories
            .Where(c => c.Slug == slug)
            .Select(Mapping.ToCategoryDto)
            .FirstOrDefaultAsync();

        if (category is null) return NotFound();
        return Ok(category);
    }

    [Authorize(Roles = AdminSeed.Role)]
    [HttpPost]
    public async Task<ActionResult<CategoryDto>> CreateCategory([FromBody] CreateCategoryRequest request)
    {
        var slug = Slug.From(request.Slug ?? request.Name);
        if (slug.Length == 0) return BadRequest(new { error = "Slug needs at least one letter or digit" });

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

        return Created($"/api/categories/{Uri.EscapeDataString(category.Slug)}",
            new CategoryDto(category.Id, category.Name, category.Slug,
                category.Description, category.Icon, 0));
    }

    [Authorize(Roles = AdminSeed.Role)]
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

    [Authorize(Roles = AdminSeed.Role)]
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
