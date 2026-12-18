namespace api.Data;

using api.Models;
using Microsoft.EntityFrameworkCore;

public static class SeedData
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        var categories = new[]
        {
            new Category { Id = 1, Name = "Electronics", Slug = "electronics", Description = "Cutting-edge tech and gadgets", Icon = "cpu" },
            new Category { Id = 2, Name = "Fashion", Slug = "fashion", Description = "Style that speaks volumes", Icon = "shirt" },
            new Category { Id = 3, Name = "Home & Living", Slug = "home-living", Description = "Transform your space", Icon = "home" },
            new Category { Id = 4, Name = "Sports & Outdoors", Slug = "sports-outdoors", Description = "Gear up for adventure", Icon = "dumbbell" },
            new Category { Id = 5, Name = "Audio", Slug = "audio", Description = "Immersive sound experiences", Icon = "headphones" },
        };
        modelBuilder.Entity<Category>().HasData(categories);

        var products = new[]
        {
            new Product { Id = 1, Name = "Nebula Pro Laptop", Slug = "nebula-pro-laptop", Description = "16-inch Retina display, M4 Ultra chip, 64GB unified memory. The most powerful laptop ever built for creative professionals. Renders 8K video in real-time and handles the most demanding AI workloads with ease.", Price = 2499.99m, CompareAtPrice = 2799.99m, ImageUrl = "/images/laptop.jpg", IsFeatured = true, Rating = 4.8, ReviewCount = 342, CategoryId = 1, Tags = "bestseller,new" },
            new Product { Id = 2, Name = "Quantum Wireless Earbuds", Slug = "quantum-wireless-earbuds", Description = "Active noise cancellation with spatial audio. 30-hour battery life, IPX7 waterproof, and crystal-clear call quality. The perfect companion for music lovers and professionals alike.", Price = 179.99m, CompareAtPrice = 229.99m, ImageUrl = "/images/earbuds.jpg", IsFeatured = true, Rating = 4.6, ReviewCount = 1289, CategoryId = 5, Tags = "bestseller" },
            new Product { Id = 3, Name = "Arctic Runner Jacket", Slug = "arctic-runner-jacket", Description = "Lightweight, windproof, and breathable. Engineered with PrimaLoft insulation and reflective details for visibility in low light. Perfect for cold-weather running.", Price = 189.00m, ImageUrl = "/images/jacket.jpg", IsFeatured = true, Rating = 4.7, ReviewCount = 567, CategoryId = 2, Tags = "new" },
            new Product { Id = 4, Name = "Smart Home Hub Pro", Slug = "smart-home-hub-pro", Description = "Controls all your smart devices from one elegant touchscreen panel. Works with HomeKit, Alexa, Google Home, and Matter. Built-in Thread border router for ultra-fast device communication.", Price = 299.99m, ImageUrl = "/images/smarthome.jpg", IsFeatured = true, Rating = 4.5, ReviewCount = 891, CategoryId = 3, Tags = "new,trending" },
            new Product { Id = 5, Name = "Titan Fitness Watch", Slug = "titan-fitness-watch", Description = "Advanced health monitoring with ECG, SpO2, and body temperature. GPS tracking for 40+ sports modes. 14-day battery life in a sleek titanium case.", Price = 349.99m, CompareAtPrice = 399.99m, ImageUrl = "/images/watch.jpg", IsFeatured = true, Rating = 4.9, ReviewCount = 2103, CategoryId = 4, Tags = "bestseller,trending" },
            new Product { Id = 6, Name = "Studio Reference Headphones", Slug = "studio-reference-headphones", Description = "Planar magnetic drivers deliver audiophile-grade sound. Open-back design creates a wide, natural soundstage. Handcrafted walnut earcups with memory foam padding.", Price = 599.99m, ImageUrl = "/images/headphones.jpg", IsFeatured = true, Rating = 4.9, ReviewCount = 456, CategoryId = 5, Tags = "premium" },
            new Product { Id = 7, Name = "Ceramic Pour-Over Set", Slug = "ceramic-pour-over-set", Description = "Hand-thrown ceramic dripper with double-wall borosilicate glass server. Includes precision gooseneck kettle and 100 unbleached filters. Elevate your morning ritual.", Price = 89.99m, ImageUrl = "/images/coffee.jpg", Rating = 4.4, ReviewCount = 234, CategoryId = 3, Tags = "" },
            new Product { Id = 8, Name = "Carbon Trail Bike", Slug = "carbon-trail-bike", Description = "Full carbon frame at just 10.2kg. 150mm travel Fox 36 fork, SRAM GX Eagle drivetrain. Rips downhill and climbs with confidence.", Price = 4299.00m, ImageUrl = "/images/bike.jpg", Rating = 4.8, ReviewCount = 89, CategoryId = 4, Tags = "premium" },
            new Product { Id = 9, Name = "Merino Wool Sweater", Slug = "merino-wool-sweater", Description = "Ultra-fine 15.5 micron merino wool. Temperature regulating, odor resistant, and incredibly soft. Timeless crew neck design that layers perfectly.", Price = 129.00m, ImageUrl = "/images/sweater.jpg", Rating = 4.6, ReviewCount = 678, CategoryId = 2, Tags = "" },
            new Product { Id = 10, Name = "4K Webcam Pro", Slug = "4k-webcam-pro", Description = "Sony STARVIS sensor captures stunning 4K video at 60fps. AI-powered auto-framing keeps you centered. Built-in ring light with adjustable color temperature.", Price = 199.99m, CompareAtPrice = 249.99m, ImageUrl = "/images/webcam.jpg", Rating = 4.3, ReviewCount = 445, CategoryId = 1, Tags = "sale" },
            new Product { Id = 11, Name = "Scandinavian Desk Lamp", Slug = "scandinavian-desk-lamp", Description = "Minimalist oak and brass design with adjustable arm. Warm LED light with 5 brightness levels and USB-C charging port in the base. A desk essential.", Price = 149.00m, ImageUrl = "/images/lamp.jpg", Rating = 4.7, ReviewCount = 312, CategoryId = 3, Tags = "new" },
            new Product { Id = 12, Name = "Trail Running Shoes", Slug = "trail-running-shoes", Description = "Vibram Megagrip outsole for unmatched traction. Kevlar-reinforced upper protects against rocks and roots. BOA Fit System for micro-adjustable lacing on the fly.", Price = 169.99m, ImageUrl = "/images/shoes.jpg", Rating = 4.5, ReviewCount = 923, CategoryId = 4, Tags = "bestseller" },
            new Product { Id = 13, Name = "Portable DAC/Amp", Slug = "portable-dac-amp", Description = "ESS Sabre ES9038Q2M chip delivers pristine audio from any source. Dual 4.4mm balanced and 3.5mm outputs. MQA and DSD512 support. Pocket-sized audiophile power.", Price = 249.99m, ImageUrl = "/images/dac.jpg", Rating = 4.6, ReviewCount = 167, CategoryId = 5, Tags = "" },
            new Product { Id = 14, Name = "Leather Weekender Bag", Slug = "leather-weekender-bag", Description = "Full-grain vegetable-tanned leather that develops a beautiful patina. Brass hardware, cotton twill lining, and a dedicated shoe compartment. Carry-on approved.", Price = 329.00m, ImageUrl = "/images/bag.jpg", Rating = 4.8, ReviewCount = 234, CategoryId = 2, Tags = "premium" },
            new Product { Id = 15, Name = "Mechanical Keyboard", Slug = "mechanical-keyboard", Description = "CNC aluminum case with hot-swappable switches. Per-key RGB with south-facing LEDs. Gasket-mounted for a premium typing feel. QMK/VIA compatible.", Price = 219.99m, CompareAtPrice = 259.99m, ImageUrl = "/images/keyboard.jpg", Rating = 4.7, ReviewCount = 1567, CategoryId = 1, Tags = "bestseller,trending" },
            new Product { Id = 16, Name = "Yoga Mat Premium", Slug = "yoga-mat-premium", Description = "6mm natural rubber with microfiber suede top. Alignment lines guide your practice. Non-slip even when wet. Includes carrying strap and cotton bag.", Price = 79.99m, ImageUrl = "/images/yoga.jpg", Rating = 4.4, ReviewCount = 456, CategoryId = 4, Tags = "" },
            new Product { Id = 17, Name = "Smart Plant Monitor", Slug = "smart-plant-monitor", Description = "Monitors soil moisture, light, temperature, and nutrients. Sends care reminders to your phone. Identifies 6000+ plant species. Solar-powered with 6-month battery.", Price = 49.99m, ImageUrl = "/images/plant.jpg", Rating = 4.2, ReviewCount = 189, CategoryId = 3, Tags = "" },
            new Product { Id = 18, Name = "Wireless Speaker System", Slug = "wireless-speaker-system", Description = "360-degree room-filling sound from a sculptural design. Adaptive EQ adjusts to your room acoustics. Multi-room support with lossless streaming. 20-hour battery.", Price = 449.99m, CompareAtPrice = 499.99m, ImageUrl = "/images/speaker.jpg", Rating = 4.7, ReviewCount = 345, CategoryId = 5, Tags = "sale" },
            new Product { Id = 19, Name = "Linen Duvet Cover Set", Slug = "linen-duvet-cover-set", Description = "Stonewashed Belgian flax linen that gets softer with every wash. Set includes duvet cover and two pillowcases. OEKO-TEX certified. Available in 8 colors.", Price = 199.00m, ImageUrl = "/images/linen.jpg", Rating = 4.6, ReviewCount = 567, CategoryId = 3, Tags = "" },
            new Product { Id = 20, Name = "UV-C Sanitizer Box", Slug = "uv-c-sanitizer-box", Description = "Hospital-grade UV-C LEDs eliminate 99.9% of bacteria and viruses. Large enough for phones, keys, masks, and jewelry. Wireless charging pad on top.", Price = 69.99m, CompareAtPrice = 89.99m, ImageUrl = "/images/sanitizer.jpg", Rating = 4.1, ReviewCount = 234, CategoryId = 1, Tags = "sale" },
        };
        modelBuilder.Entity<Product>().HasData(products);

        var reviews = new[]
        {
            new Review { Id = 1, Author = "Alex M.", Content = "Absolutely blown away by the performance. Best laptop I've ever owned.", Rating = 5, ProductId = 1, CreatedAt = new DateTime(2026, 11, 15, 0, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 2, Author = "Sarah K.", Content = "The noise cancellation is incredible. Can't hear anything on the subway.", Rating = 5, ProductId = 2, CreatedAt = new DateTime(2026, 11, 20, 0, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 3, Author = "Mike R.", Content = "Perfect for my morning runs in winter. Lightweight but very warm.", Rating = 4, ProductId = 3, CreatedAt = new DateTime(2026, 11, 25, 0, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 4, Author = "Emma L.", Content = "Setup was a breeze. Controls everything in my house seamlessly.", Rating = 5, ProductId = 4, CreatedAt = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 5, Author = "David T.", Content = "Battery lasts forever and the health tracking is incredibly accurate.", Rating = 5, ProductId = 5, CreatedAt = new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 6, Author = "Lisa P.", Content = "The soundstage is unreal. Like being in a concert hall.", Rating = 5, ProductId = 6, CreatedAt = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 7, Author = "Tom H.", Content = "Great keyboard, the gasket mount makes typing so satisfying.", Rating = 4, ProductId = 15, CreatedAt = new DateTime(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 8, Author = "Nina W.", Content = "The leather quality is outstanding. Gets better with age.", Rating = 5, ProductId = 14, CreatedAt = new DateTime(2026, 12, 8, 0, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 9, Author = "Carlos D.", Content = "Best trail shoes I've owned. Grip is phenomenal on wet rocks.", Rating = 5, ProductId = 12, CreatedAt = new DateTime(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 10, Author = "Yuki S.", Content = "The pour-over ritual has changed my mornings. Beautiful craftsmanship.", Rating = 4, ProductId = 7, CreatedAt = new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc) },
        };
        modelBuilder.Entity<Review>().HasData(reviews);
    }
}
