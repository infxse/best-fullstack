# Quick Reference Cheatsheet

## Common Commands

```bash
# Start everything
just dev               # or run each separately:
just dev-api           # cd api && ASPNETCORE_URLS="http://localhost:5000" dotnet run
just dev-web           # cd web && npm run dev

# Test the API
curl http://localhost:5000/api/health
curl http://localhost:5000/api/products
curl http://localhost:5000/api/products/featured
curl http://localhost:5000/api/categories
curl "http://localhost:5000/api/products?category=electronics&sort=price-asc"

# Reset the database (delete and restart)
rm api/shop.db && cd api && dotnet run

# Install dependencies
cd api && dotnet restore
cd web && npm install

# Build for production
cd api && dotnet publish -c Release -o ./publish
cd web && npm run build
```

## Project URLs

| URL | What |
|-----|------|
| http://localhost:4321 | Landing page (Astro frontend) |
| http://localhost:4321/login | Login |
| http://localhost:4321/admin/products | Admin panel: products |
| http://localhost:4321/admin/categories | Admin panel: categories |
| http://localhost:4321/admin/images | Admin panel: product images |
| http://localhost:5000/api/health | API health check |
| http://localhost:5000/api/products | Products JSON |
| http://localhost:5000/api/categories | Categories JSON |

## C# Quick Reference

```csharp
// Controller endpoint
[HttpGet("featured")]
public async Task<IActionResult> GetFeatured()
{
    var products = await _db.Products
        .Where(p => p.IsFeatured)
        .Select(p => new ProductListDto { ... })
        .ToListAsync();
    return Ok(products);
}

// Common LINQ methods
.Where(p => p.Price > 100)        // filter
.OrderBy(p => p.Name)             // sort ascending
.OrderByDescending(p => p.Price)  // sort descending
.Select(p => new { p.Name })      // project/map
.Skip(10).Take(20)                // pagination
.FirstOrDefaultAsync()            // single item or null
.CountAsync()                     // count
.AverageAsync(p => p.Price)       // average
.Include(p => p.Category)         // eager load relation

// Return types
return Ok(data);              // 200 + JSON
return NotFound();            // 404
return BadRequest("message"); // 400
return NoContent();           // 204
return Created(...);          // 201
```

## Astro Quick Reference

```astro
---
// Frontmatter — runs on the server
import Component from '../components/Component.astro';
const data = await fetch('...').then(r => r.json());
---

<!-- Template — becomes HTML -->
<Component prop={value} />

{items.map(item => <div>{item.name}</div>)}

{condition && <p>Shown if true</p>}

{condition ? <p>Yes</p> : <p>No</p>}

<style>
  /* Scoped to this component */
  .card { color: red; }
</style>

<script>
  // Runs in the browser
  document.querySelector('.btn').addEventListener('click', () => {});
</script>
```

## CSS Tricks Used in This Project

```css
/* Glass morphism */
background: rgba(10, 10, 15, 0.8);
backdrop-filter: blur(20px) saturate(1.8);

/* Gradient text */
background: linear-gradient(135deg, #ffd21f, #ff7a1a);
-webkit-background-clip: text;
-webkit-text-fill-color: transparent;

/* Responsive grid (no media queries) */
grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));

/* Smooth hover lift */
transition: transform 0.3s, box-shadow 0.3s;
&:hover { transform: translateY(-4px); }

/* Text truncation (multi-line) */
display: -webkit-box;
-webkit-line-clamp: 2;
-webkit-box-orient: vertical;
overflow: hidden;

/* Staggered animation */
.card:nth-child(1) { animation-delay: 0.1s; }
.card:nth-child(2) { animation-delay: 0.2s; }
```

## Git Workflow

```bash
# Create a feature branch
git checkout -b feature/add-wishlist

# Work, then commit
git add -A
git commit -m "feat: add wishlist feature"

# Push and create PR
git push -u origin feature/add-wishlist
gh pr create --title "Add wishlist feature"

# Conventional commit prefixes
feat:     # New feature
fix:      # Bug fix
docs:     # Documentation
refactor: # Code restructuring
test:     # Adding tests
chore:    # Maintenance
```

## File Locations

| What | Where |
|------|-------|
| API entry point | `api/Program.cs` |
| Database models | `api/Models/` |
| API endpoints | `api/Controllers/` |
| DTOs | `api/Dtos/` |
| Database config | `api/Data/ShopContext.cs` |
| Seed data | `api/Data/SeedData.cs` |
| Frontend pages | `web/src/pages/` |
| Components | `web/src/components/` |
| Layout | `web/src/layouts/Layout.astro` |
| API client | `web/src/lib/api.ts` |
| Design system | `web/src/styles/global.css` |
| Config | `web/astro.config.mjs` |
