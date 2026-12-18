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
}
