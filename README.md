# VØLT — Premium Fullstack Shop

A modern e-commerce storefront built with **Astro 7** and **.NET 11**, featuring a dark-themed UI with smooth animations, product catalog, cart functionality, search, and filtering.

## Tech Stack

| Layer | Technology |
|-------|------------|
| Frontend | [Astro 7](https://astro.build) — SSR pages, View Transitions |
| Backend | [.NET 11](https://dotnet.microsoft.com) — Web API with Controllers |
| Database | SQLite via EF Core — zero-config, file-based |
| Styling | Custom CSS — animations, glass morphism, gradients |

## Features

- Product catalog with 20 curated products across 5 categories
- Full-text search with filters (category, price, tags, sort)
- Product detail pages with reviews and related products
- Shopping cart with slide-out drawer and quantity controls
- Toast notifications for cart actions
- Responsive design with mobile-first approach
- Dark theme with accent gradients
- Keyboard shortcut `Cmd+K` for search
- Animated page transitions

## Quick Start

```bash
# Install dependencies
cd api && dotnet restore
cd ../web && npm install

# Start API (port 5000)
cd ../api && ASPNETCORE_URLS="http://localhost:5000" dotnet run &

# Start frontend (port 4321)
cd ../web && npm run dev
```

Open [http://localhost:4321](http://localhost:4321)

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/health` | Health check |
| GET | `/api/products` | List products (paginated, filterable) |
| GET | `/api/products/featured` | Featured products |
| GET | `/api/products/{slug}` | Product detail |
| POST | `/api/products` | Create product |
| PUT | `/api/products/{slug}` | Update product |
| DELETE | `/api/products/{slug}` | Delete product |
| GET | `/api/categories` | List categories |
| GET | `/api/categories/{slug}` | Category detail |
| POST | `/api/categories` | Create category |
| PUT | `/api/categories/{slug}` | Update category |
| DELETE | `/api/categories/{slug}` | Delete category |
| GET | `/api/cart` | Get cart |
| POST | `/api/cart` | Add to cart |
| PUT | `/api/cart/{productId}` | Update quantity |
| DELETE | `/api/cart/{productId}` | Remove from cart |
| GET | `/api/images/products` | List products with image status |
| POST | `/api/images/products/{id}` | Upload product image |
| PUT | `/api/images/products/{id}/url` | Set image URL |
| DELETE | `/api/images/products/{id}` | Remove product image |

### Query Parameters for `/api/products`

- `category` — filter by category slug
- `search` — full-text search in name/description
- `tag` — filter by tag (new, bestseller, sale, trending, premium)
- `sort` — price-asc, price-desc, rating, newest, popular
- `minPrice` / `maxPrice` — price range
- `page` / `pageSize` — pagination

## Customization

This shop is a **ready-to-use template** for any niche. See [docs/CUSTOMIZATION.md](docs/CUSTOMIZATION.md) for the full guide.

**Quick version:** edit `web/src/lib/shop.config.ts` to rebrand, drop images into `web/public/images/products/`, edit seed data for your products, change CSS variables for colors. Full product and category CRUD is available via the API — no code changes needed to swap the catalog.

## Learning Path

This repo doubles as a **hands-on learning resource** for .NET + Astro fullstack development. The docs contain a structured 8-phase curriculum with guides and exercises.

### Phases

| # | Phase | Guide | Exercises |
|---|-------|-------|-----------|
| 0 | Setup & Architecture | [guide](docs/guides/00-architecture.md) | [exercises](docs/exercises/00-setup.md) |
| 1 | .NET API Fundamentals | [guide](docs/guides/01-dotnet-api.md) | [exercises](docs/exercises/01-api.md) |
| 2 | Entity Framework Core | [guide](docs/guides/02-ef-core.md) | [exercises](docs/exercises/02-data.md) |
| 3 | Astro Frontend | [guide](docs/guides/03-astro-frontend.md) | [exercises](docs/exercises/03-frontend.md) |
| 4 | API Integration | [guide](docs/guides/04-api-integration.md) | [exercises](docs/exercises/04-integration.md) |
| 5 | Interactive Features | [guide](docs/guides/05-interactivity.md) | [exercises](docs/exercises/05-interactivity.md) |
| 6 | CSS & Design System | [guide](docs/guides/06-css-design.md) | [exercises](docs/exercises/06-css.md) |
| 7 | Production & Deployment | [guide](docs/guides/07-production.md) | [exercises](docs/exercises/07-production.md) |

**Start here:** [docs/LEARNING-PATH.md](docs/LEARNING-PATH.md) | **Quick ref:** [docs/CHEATSHEET.md](docs/CHEATSHEET.md)

## Project Structure

```
best-fullstack/
├── api/                    # .NET 11 Web API
│   ├── Controllers/        # API endpoints
│   ├── Models/             # Entity models
│   ├── Data/               # EF Core context & seed data
│   ├── Dtos/               # Data transfer objects
│   └── Program.cs          # App entry point
├── web/                    # Astro 7 Frontend
│   ├── src/
│   │   ├── components/     # Astro components
│   │   ├── layouts/        # Page layouts
│   │   ├── pages/          # Routes
│   │   ├── lib/            # API client
│   │   └── styles/         # Global CSS
│   └── public/             # Static assets
├── docs/                   # Learning documentation
│   ├── LEARNING-PATH.md    # Curriculum overview
│   ├── CHEATSHEET.md       # Quick reference
│   ├── guides/             # Concept guides (0-7)
│   └── exercises/          # Hands-on exercises (0-7)
├── justfile                # Dev commands
└── README.md
```

## License

MIT
