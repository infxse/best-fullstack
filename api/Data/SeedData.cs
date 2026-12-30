namespace api.Data;

using api.Models;
using Microsoft.EntityFrameworkCore;

// ─────────────────────────────────────────────────────────────
// SAMPLE SEED DATA — Replace with your own products & categories
//
// This file runs once when the database is first created.
// After editing, delete api/shop.db and restart the API.
//
// You can also manage products at runtime via:
//   POST   /api/products       — create
//   PUT    /api/products/{slug} — update
//   DELETE /api/products/{slug} — delete
//   POST   /api/categories     — create
//   ...etc
// ─────────────────────────────────────────────────────────────

public static class SeedData
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        // ── CATEGORIES ──────────────────────────────────
        // Icon values map to SVG icons in web/src/lib/icons.ts:
        //   cpu, shirt, home, dumbbell, headphones, book, music,
        //   coffee, camera, heart, star, gift, truck, zap, leaf,
        //   utensils, monitor, smartphone, package
        var categories = new[]
        {
            new Category { Id = 1, Name = "Category A", Slug = "category-a", Description = "First product category", Icon = "package" },
            new Category { Id = 2, Name = "Category B", Slug = "category-b", Description = "Second product category", Icon = "package" },
            new Category { Id = 3, Name = "Category C", Slug = "category-c", Description = "Third product category", Icon = "package" },
        };
        modelBuilder.Entity<Category>().HasData(categories);

        // ── PRODUCTS ────────────────────────────────────
        // ImageUrl: drop a file at web/public/images/products/{slug}.jpg
        //           or set via API: PUT /api/images/products/{id}/url
        // Tags: comma-separated — new, bestseller, sale, trending, premium
        var products = new[]
        {
            new Product { Id = 1, Name = "Sample Product One", Slug = "sample-product-one", Description = "This is a sample product description. Replace it with your own.", Price = 29.99m, ImageUrl = "/images/products/sample-product-one.jpg", IsFeatured = true, Rating = 4.5, ReviewCount = 12, CategoryId = 1, Tags = "new" },
            new Product { Id = 2, Name = "Sample Product Two", Slug = "sample-product-two", Description = "Another sample product. Add your real description here.", Price = 49.99m, CompareAtPrice = 59.99m, ImageUrl = "/images/products/sample-product-two.jpg", IsFeatured = true, Rating = 4.8, ReviewCount = 34, CategoryId = 1, Tags = "bestseller" },
            new Product { Id = 3, Name = "Sample Product Three", Slug = "sample-product-three", Description = "A third sample product to show how the grid looks with multiple items.", Price = 19.99m, ImageUrl = "/images/products/sample-product-three.jpg", IsFeatured = true, Rating = 4.2, ReviewCount = 8, CategoryId = 2, Tags = "sale" },
            new Product { Id = 4, Name = "Sample Product Four", Slug = "sample-product-four", Description = "Yet another placeholder. Each product needs a name, price, and category at minimum.", Price = 99.99m, ImageUrl = "/images/products/sample-product-four.jpg", IsFeatured = true, Rating = 4.7, ReviewCount = 56, CategoryId = 2, Tags = "trending" },
            new Product { Id = 5, Name = "Sample Product Five", Slug = "sample-product-five", Description = "Products are shown as cards with image, name, price, rating, and category.", Price = 149.99m, CompareAtPrice = 179.99m, ImageUrl = "/images/products/sample-product-five.jpg", IsFeatured = true, Rating = 4.9, ReviewCount = 102, CategoryId = 3, Tags = "premium,new" },
            new Product { Id = 6, Name = "Sample Product Six", Slug = "sample-product-six", Description = "The last sample product. Add as many as you need — the grid adapts.", Price = 39.99m, ImageUrl = "/images/products/sample-product-six.jpg", IsFeatured = true, Rating = 4.4, ReviewCount = 21, CategoryId = 3, Tags = "bestseller" },
        };
        modelBuilder.Entity<Product>().HasData(products);

        // ── REVIEWS ─────────────────────────────────────
        var reviews = new[]
        {
            new Review { Id = 1, Author = "Jane D.", Content = "Great product, exactly what I was looking for!", Rating = 5, ProductId = 1, CreatedAt = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 2, Author = "John S.", Content = "Good quality for the price. Would recommend.", Rating = 4, ProductId = 2, CreatedAt = new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 3, Author = "Alex R.", Content = "Fast shipping and the product looks even better in person.", Rating = 5, ProductId = 4, CreatedAt = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc) },
        };
        modelBuilder.Entity<Review>().HasData(reviews);
    }
}
