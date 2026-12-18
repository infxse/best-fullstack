# Phase 0: Architecture & Project Structure

## The Big Picture

This is a **fullstack web application** — it has two parts that work together:

```
┌──────────────────┐         HTTP/JSON          ┌──────────────────┐
│                  │  ◄────────────────────────► │                  │
│   Astro Frontend │       GET /api/products     │   .NET API       │
│   (port 4321)    │       POST /api/cart        │   (port 5000)    │
│                  │       ← JSON response       │                  │
│   Renders HTML   │                             │   Reads/writes   │
│   Handles UI     │                             │   database       │
└──────────────────┘                             └────────┬─────────┘
                                                          │
                                                          ▼
                                                 ┌──────────────────┐
                                                 │   SQLite DB      │
                                                 │   (shop.db)      │
                                                 └──────────────────┘
```

**The browser** talks to **Astro** (the frontend server), which renders HTML pages.
When a page needs data (products, categories), **Astro fetches it from the .NET API**.
When you click "Add to Cart", **JavaScript in the browser** calls the API directly.

## Project Structure

```
best-fullstack/
│
├── api/                          # Backend — .NET Web API
│   ├── Controllers/              # HTTP endpoints (the "routes")
│   │   ├── HealthController.cs   # GET /api/health
│   │   ├── ProductsController.cs # GET /api/products, GET /api/products/{slug}
│   │   ├── CategoriesController.cs
│   │   └── CartController.cs     # Cart CRUD operations
│   │
│   ├── Models/                   # Database entities (what gets stored)
│   │   ├── Product.cs
│   │   ├── Category.cs
│   │   ├── Review.cs
│   │   └── CartItem.cs
│   │
│   ├── Dtos/                     # Data Transfer Objects (what gets sent as JSON)
│   │   └── ProductDto.cs
│   │
│   ├── Data/                     # Database configuration
│   │   ├── ShopContext.cs        # EF Core DbContext — the database gateway
│   │   └── SeedData.cs           # Initial products/categories/reviews
│   │
│   ├── Program.cs                # App entry point — wires everything together
│   ├── api.csproj                # Project file — dependencies, .NET version
│   └── Properties/
│       └── launchSettings.json   # Dev server configuration (ports, env)
│
├── web/                          # Frontend — Astro
│   ├── src/
│   │   ├── pages/                # Routes — file = URL
│   │   │   ├── index.astro       # → localhost:4321/
│   │   │   ├── cart.astro        # → localhost:4321/cart
│   │   │   └── products/
│   │   │       ├── index.astro   # → localhost:4321/products
│   │   │       └── [slug].astro  # → localhost:4321/products/nebula-pro-laptop
│   │   │
│   │   ├── layouts/              # Page wrappers (shared HTML structure)
│   │   │   └── Layout.astro      # <html>, <head>, nav, footer, cart drawer
│   │   │
│   │   ├── components/           # Reusable UI pieces
│   │   │   ├── Navbar.astro
│   │   │   ├── Hero.astro
│   │   │   ├── ProductCard.astro
│   │   │   ├── ProductImage.astro
│   │   │   ├── CategoryCard.astro
│   │   │   ├── Newsletter.astro
│   │   │   ├── ScrollReveal.astro
│   │   │   └── Footer.astro
│   │   │
│   │   ├── lib/                  # Shared utilities
│   │   │   └── api.ts            # API client — typed fetch wrapper
│   │   │
│   │   └── styles/
│   │       └── global.css        # Design system (colors, animations, utilities)
│   │
│   ├── public/                   # Static files served as-is
│   │   └── favicon.svg
│   │
│   ├── astro.config.mjs          # Astro configuration
│   └── package.json              # Node.js dependencies
│
├── justfile                      # Dev commands (like a Makefile)
├── .gitignore
└── README.md
```

## Key Concept: Separation of Concerns

Each folder has **one job**:

| Folder | Responsibility | Talks to |
|--------|---------------|----------|
| `Controllers/` | Handle HTTP requests, return responses | Models, DbContext |
| `Models/` | Define data shape for the **database** | Nothing (pure data) |
| `Dtos/` | Define data shape for **API responses** | Nothing (pure data) |
| `Data/` | Configure database, seed initial data | Models |
| `pages/` | Define URL routes, fetch data, render HTML | `lib/api.ts` |
| `components/` | Reusable UI pieces, receive data via props | Nothing external |
| `layouts/` | Shared page structure (nav, footer) | Nothing external |
| `lib/` | Shared logic (API calls) | .NET API (via fetch) |
| `styles/` | Visual design system | Nothing |

## Why Two Servers?

In production you'd probably have one server, but during development:

- **Astro dev server (4321)** — instant hot-reload when you change HTML/CSS/JS
- **.NET server (5000)** — rebuilds when you change C# code

The Astro Vite config proxies `/api` requests to port 5000 for browser-side `fetch()` calls. Server-side Astro code fetches directly from `http://localhost:5000`.

## What You Should Do Now

1. Read through the file tree above and open each file
2. For each file, write one sentence about what it does
3. Run both servers and open `http://localhost:4321`
4. Open browser DevTools → Network tab → watch the requests
5. Continue to [Phase 1: .NET API Fundamentals](01-dotnet-api.md)
