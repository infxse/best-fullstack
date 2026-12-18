# Phase 2: Entity Framework Core & Data

## What is an ORM?

An ORM (Object-Relational Mapper) lets you work with database tables using C# classes instead of writing raw SQL.

```
C# Class          ←→     Database Table
─────────────────         ─────────────────
Product.cs                Products
  .Id                       Id (INTEGER PK)
  .Name                     Name (TEXT)
  .Price                    Price (DECIMAL)
  .CategoryId               CategoryId (INTEGER FK)
```

You write `_db.Products.Where(p => p.Price > 100)` and EF Core generates `SELECT * FROM Products WHERE Price > 100`.

## The DbContext — Your Database Gateway

Open `api/Data/ShopContext.cs`:

```csharp
public class ShopContext : DbContext
{
    // Constructor — receives connection config via DI
    public ShopContext(DbContextOptions<ShopContext> options) : base(options) { }

    // DbSets = tables you can query
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Review> Reviews => Set<Review>();
}
```

Each `DbSet<T>` is a queryable collection that maps to a database table.

## Models → Tables

EF Core reads your C# classes and creates matching tables:

```csharp
public class Product
{
    public int Id { get; set; }           // → INTEGER PRIMARY KEY AUTOINCREMENT
    public string Name { get; set; }       // → TEXT NOT NULL
    public decimal Price { get; set; }     // → DECIMAL
    public int CategoryId { get; set; }    // → INTEGER (foreign key)
    public Category Category { get; set; } // → FK relationship (not a column)
}
```

**Convention over configuration:**
- Property named `Id` → primary key
- Property named `CategoryId` + navigation `Category` → foreign key
- `string` → TEXT NOT NULL
- `string?` → TEXT NULL
- `int` → INTEGER
- `decimal` → DECIMAL
- `List<Review>` → one-to-many relationship

## OnModelCreating — Fine-Tuning

When conventions aren't enough, override `OnModelCreating`:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Explicit column type
    modelBuilder.Entity<Product>()
        .Property(p => p.Price)
        .HasColumnType("decimal(18,2)");

    // Unique index
    modelBuilder.Entity<Product>()
        .HasIndex(p => p.Slug)
        .IsUnique();

    // Seed data
    SeedData.Seed(modelBuilder);
}
```

## LINQ — Querying Data

LINQ (Language Integrated Query) lets you query data with C# methods:

```csharp
// Simple filter
var electronics = await _db.Products
    .Where(p => p.Category.Slug == "electronics")
    .ToListAsync();

// Chained operations
var results = await _db.Products
    .Include(p => p.Category)         // JOIN with Category table
    .Where(p => p.Price >= 100)       // WHERE
    .OrderByDescending(p => p.Rating) // ORDER BY
    .Skip(12)                         // OFFSET (for pagination)
    .Take(12)                         // LIMIT
    .Select(p => new ProductListDto(  // SELECT specific fields
        p.Id, p.Name, ...
    ))
    .ToListAsync();                   // Execute query
```

### Key LINQ Methods

| Method | SQL Equivalent | Example |
|--------|---------------|---------|
| `Where()` | WHERE | `.Where(p => p.Price > 100)` |
| `OrderBy()` | ORDER BY ASC | `.OrderBy(p => p.Name)` |
| `OrderByDescending()` | ORDER BY DESC | `.OrderByDescending(p => p.Rating)` |
| `Select()` | SELECT columns | `.Select(p => new { p.Id, p.Name })` |
| `Include()` | JOIN | `.Include(p => p.Category)` |
| `Skip()` | OFFSET | `.Skip(20)` |
| `Take()` | LIMIT | `.Take(10)` |
| `FirstOrDefaultAsync()` | LIMIT 1 | `.FirstOrDefaultAsync(p => p.Slug == slug)` |
| `CountAsync()` | COUNT(*) | `.CountAsync()` |

## Important: Deferred Execution

LINQ queries are **not executed** until you call a terminal method:

```csharp
// This builds a query — NO database call yet
var query = _db.Products.Where(p => p.Price > 100);

// You can keep adding to it
if (!string.IsNullOrEmpty(search))
    query = query.Where(p => p.Name.Contains(search));

// THIS executes the query against the database
var products = await query.ToListAsync();
```

Terminal methods: `ToListAsync()`, `FirstOrDefaultAsync()`, `CountAsync()`, `AnyAsync()`

## Seed Data

Open `api/Data/SeedData.cs` — this populates the database on first run:

```csharp
modelBuilder.Entity<Category>().HasData(new Category
{
    Id = 1,     // Must specify Id for seed data
    Name = "Electronics",
    Slug = "electronics",
    ...
});
```

`HasData` tells EF Core: "If the table is empty, insert these rows."

## EnsureCreated vs Migrations

We use `EnsureCreated` for simplicity:

```csharp
// Program.cs
db.Database.EnsureCreated();  // Creates DB + tables if they don't exist
```

**For real projects, use Migrations:**

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Migrations track schema changes over time — essential when you need to modify tables without losing data.

## SQLite

We use SQLite — a file-based database (no server needed):

```csharp
options.UseSqlite("Data Source=shop.db")
```

This creates `api/shop.db`. You can inspect it with any SQLite browser.

**SQLite is great for:**
- Development and learning
- Small applications
- Prototyping

**For production, consider:**
- PostgreSQL (what the docker-compose.yml has)
- SQL Server

The beauty of EF Core: switching databases = changing one line in `Program.cs`.

## Continue

→ [Phase 3: Astro Frontend Fundamentals](03-astro-frontend.md)
