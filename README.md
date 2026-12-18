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
| GET | `/api/categories` | List categories |
| GET | `/api/categories/{slug}` | Category detail |
| GET | `/api/cart` | Get cart |
| POST | `/api/cart` | Add to cart |
| PUT | `/api/cart/{productId}` | Update quantity |
| DELETE | `/api/cart/{productId}` | Remove from cart |

### Query Parameters for `/api/products`

- `category` — filter by category slug
- `search` — full-text search in name/description
- `tag` — filter by tag (new, bestseller, sale, trending, premium)
- `sort` — price-asc, price-desc, rating, newest, popular
- `minPrice` / `maxPrice` — price range
- `page` / `pageSize` — pagination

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
├── justfile                # Dev commands
└── README.md
```

## License

MIT
