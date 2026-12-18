# Exercises: Phase 2 — EF Core & Data

## Exercise 2.1: Add a New Category

Add a "Books" category with 3 books as products:

1. Open `api/Data/SeedData.cs`
2. Add category: `Id = 6, Name = "Books", Slug = "books", Icon = "book"`
3. Add 3 products in that category (Id 21-23)
4. Delete `api/shop.db` and restart the API
5. Verify: `curl http://localhost:5000/api/categories` shows 6 categories

**Note:** You must delete `shop.db` because `EnsureCreated` only runs when the DB doesn't exist.

## Exercise 2.2: Write LINQ Queries

Open a scratch file or the `dotnet` REPL. Write LINQ queries for:

1. All products under $100
2. The 5 highest-rated products
3. Products in "Audio" category, sorted by price descending
4. Count of products per category
5. Average rating across all products
6. All products with "bestseller" in their tags

**Don't run them yet** — just write the C# LINQ expressions on paper.

Then, verify by adding temporary endpoints or using the existing `/api/products` with filters.

## Exercise 2.3: Understand Include()

Look at this code from `ProductsController.cs`:

```csharp
var product = await _db.Products
    .Include(p => p.Category)
    .Include(p => p.Reviews)
    .FirstOrDefaultAsync(p => p.Slug == slug);
```

**Questions:**
1. What happens if you remove `.Include(p => p.Category)`?
2. Why isn't `Include` needed in the `GetProducts()` method's `Select()` projection?
3. What SQL query does the Include generate? (Hint: check the console logs)

**Experiment:** Remove the Include and see what happens. Add `Microsoft.Extensions.Logging` to see the SQL queries EF Core generates.

## Exercise 2.4: Add a Wishlist

Create a simple wishlist feature:

1. Create a `WishlistItem` model (Id, ProductId, CreatedAt)
2. Add `DbSet<WishlistItem>` to `ShopContext`
3. Create a `WishlistController` with:
   - `GET /api/wishlist` — list all items
   - `POST /api/wishlist` — add product
   - `DELETE /api/wishlist/{productId}` — remove
4. Use `.Include(w => w.Product)` to return product details

## Exercise 2.5: Switch to Migrations

Convert from `EnsureCreated` to proper migrations:

1. Install the EF tools: `dotnet tool install --global dotnet-ef`
2. Remove `db.Database.EnsureCreated()` from `Program.cs`
3. Run: `dotnet ef migrations add InitialCreate`
4. Examine the generated migration file in `Migrations/`
5. Run: `dotnet ef database update`
6. Add a new column (e.g., `Brand` to Product)
7. Run: `dotnet ef migrations add AddBrand`
8. Run: `dotnet ef database update`

**Compare:** What's in the migration file vs what `EnsureCreated` did?

## Exercise 2.6: Inspect the Database

1. Install a SQLite browser (DB Browser for SQLite, or the VS Code SQLite extension)
2. Open `api/shop.db`
3. Explore each table — do the columns match your models?
4. Run a raw SQL query: `SELECT * FROM Products WHERE Price > 200 ORDER BY Rating DESC`
5. Compare the SQL to the equivalent LINQ

## Go Further

- Add a `CreatedAt` / `UpdatedAt` auto-timestamp using `SaveChanges` override
- Implement soft delete (add `IsDeleted` flag, filter in queries)
- Add a full-text search index on Product name and description
- Try switching from SQLite to PostgreSQL (change one line + connection string)
