# Phase 1: .NET Web API Fundamentals

## How a Request Becomes a Response

When someone sends `GET /api/products`, here's exactly what happens:

```
1. HTTP request arrives at port 5000
2. ASP.NET Core middleware pipeline runs (CORS, routing)
3. Router matches /api/products → ProductsController.GetProducts()
4. Controller method runs, queries the database
5. Result is serialized to JSON
6. HTTP response sent back
```

## Program.cs — The Entry Point

Open `api/Program.cs`. This is where **everything starts**:

```csharp
var builder = WebApplication.CreateBuilder(args);
```

This creates a "builder" — think of it as a shopping cart for your app's services.

```csharp
builder.Services.AddControllers();
```

"I want to use Controllers" — registers MVC controller support.

```csharp
builder.Services.AddDbContext<ShopContext>(options =>
    options.UseSqlite("Data Source=shop.db"));
```

"I want a database" — registers the EF Core database context. Every time a controller needs `ShopContext`, the framework creates one and passes it in. This is **Dependency Injection (DI)**.

```csharp
var app = builder.Build();
```

Done shopping — build the app.

```csharp
app.UseCors();
app.MapControllers();
app.Run();
```

Configure the pipeline and start listening.

## Controllers — Handling Requests

A controller is a class that handles HTTP requests. Open `api/Controllers/ProductsController.cs`:

```csharp
[ApiController]                    // "This is an API controller"
[Route("api/[controller]")]        // Base URL: /api/products
public class ProductsController : ControllerBase
{
    private readonly ShopContext _db;

    // Constructor injection — the framework passes in the DbContext
    public ProductsController(ShopContext db) => _db = db;

    [HttpGet]                      // GET /api/products
    public async Task<ActionResult<...>> GetProducts(
        [FromQuery] string? category,  // ?category=electronics
        [FromQuery] string? search,    // ?search=laptop
        ...
    )
```

### Key Attributes

| Attribute | Meaning |
|-----------|---------|
| `[ApiController]` | Enables API conventions (auto 400 for bad input, JSON by default) |
| `[Route("api/[controller]")]` | URL pattern. `[controller]` = class name minus "Controller" |
| `[HttpGet]` | Responds to GET requests |
| `[HttpPost]` | Responds to POST requests |
| `[HttpPut("{productId}")]` | Responds to PUT with a URL parameter |
| `[HttpDelete("{productId}")]` | Responds to DELETE |
| `[FromQuery]` | Bind parameter from query string (?key=value) |
| `[FromBody]` | Bind parameter from request body (JSON) |

### Return Types

```csharp
return Ok(data);           // 200 + JSON body
return NotFound();         // 404
return BadRequest(msg);    // 400
```

## Models vs DTOs

**Model** = what's in the database (all fields, relationships, internal data)
**DTO** = what you send to the client (only what they need, flattened)

```csharp
// Model — has navigation properties, internal fields
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int CategoryId { get; set; }         // FK
    public Category Category { get; set; }       // Navigation
    public List<Review> Reviews { get; set; }    // Navigation
}

// DTO — flat, only what the API consumer needs
public record ProductListDto(
    int Id,
    string Name,
    string CategoryName,    // Flattened from Category.Name
    string CategorySlug     // Flattened from Category.Slug
);
```

**Why?**
1. Don't expose internal structure (security)
2. Avoid circular references in JSON (Product → Category → Products → ...)
3. Control exactly what data is sent (performance)
4. DTOs are your API contract — models can change independently

## Dependency Injection (DI)

The most important .NET pattern. Instead of creating things yourself:

```csharp
// BAD — tightly coupled
public class ProductsController
{
    private readonly ShopContext _db = new ShopContext(...);
}

// GOOD — the framework gives you what you need
public class ProductsController
{
    private readonly ShopContext _db;
    public ProductsController(ShopContext db) => _db = db;
}
```

**Register** in `Program.cs`:
```csharp
builder.Services.AddDbContext<ShopContext>(...);
```

**Inject** in a constructor:
```csharp
public ProductsController(ShopContext db) => _db = db;
```

The framework handles creation, lifetime, and disposal.

## CORS (Cross-Origin Resource Sharing)

Browsers block requests from one origin to another by default. Our frontend (port 4321) calling the API (port 5000) is cross-origin.

```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4321")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
```

This tells the API: "It's OK for `localhost:4321` to call me."

## Testing Your Understanding

Open a terminal and try these:

```bash
# Health check
curl http://localhost:5000/api/health

# All products
curl http://localhost:5000/api/products

# Filter by category
curl "http://localhost:5000/api/products?category=electronics"

# Search
curl "http://localhost:5000/api/products?search=laptop"

# Single product
curl http://localhost:5000/api/products/nebula-pro-laptop

# Categories
curl http://localhost:5000/api/categories
```

Watch the JSON responses. Compare them to the DTOs in `api/Dtos/ProductDto.cs`.

## Continue

→ [Phase 2: Entity Framework Core & Data](02-ef-core.md)
