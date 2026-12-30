# VØLT — Fullstack E-Commerce Blueprint

fully written with claude to test it's capabilities. Also using it to learn .NET and Astro using the issues. using claude as teacher.

A **ready-to-use shop skeleton** built with **Astro 7** and **.NET 11**. Clone it, fill in your products — works for any niche: clothing, tech, food, music, supplements, you name it. VØLT is the name, the blueprint is the game.

Everything is wired up: product catalog, cart, search, filters, wishlist, admin image manager, and full CRUD API. Just swap the config, drop in your images, and you have a shop.

## Quick Setup (Rebrand in 60 seconds)

```bash
# 1. Run the interactive setup wizard
node scripts/setup.mjs

# 2. Edit seed data with your products
#    → api/Data/SeedData.cs

# 3. Drop product images into
#    → web/public/images/products/{product-slug}.jpg

# 4. Change accent color in
#    → web/src/styles/global.css (CSS variables at the top)

# 5. Delete the database and restart
rm api/shop.db
```

The wizard first asks for a template, which replaces `web/src/lib/shop.config.ts`:

| Choice | Template |
|--------|----------|
| 0 | Keep the current config (default) |
| 1 | Protein shop (GAINZ) |
| 2 | Music shop (SOUNDHAUS) |
| 3 | Fashion shop (ATELIER) |

It then asks for name, tagline, currency and more, using the values of the config as defaults. The templates are in `scripts/examples/`.

Or manage everything at runtime via the API — no code changes needed.

## Tech Stack

| Layer | Technology |
|-------|------------|
| Frontend | [Astro 7](https://astro.build) — SSR pages, View Transitions |
| Backend | [.NET 11](https://dotnet.microsoft.com) — Web API with Controllers |
| Database | SQLite via EF Core — zero-config, file-based |
| Styling | Custom CSS — design tokens, light and dark theme |

## What's Included

**Storefront:**
- Product catalog with categories, filters, sorting, and pagination
- Full-text search with instant live results (Cmd+K)
- Product detail pages with reviews, related products, share button
- Shopping cart with slide-out drawer and quantity controls
- Wishlist (heart toggle, localStorage, dedicated page)
- Recently viewed products on homepage
- Quick View modal — preview products without navigating
- About page, Contact page with form
- Smooth page transitions (Astro View Transitions)
- Mobile hamburger menu, back-to-top button
- Dark theme with CSS custom properties (easy to retheme)

**Admin / API:**
- Full product CRUD (create, update, delete via API)
- Full category CRUD
- Image management: upload files, set URLs, or drop into folder
- Admin product manager at `/admin/products` (create, edit, delete)
- Admin category manager at `/admin/categories` (create, edit, delete, pick an icon)
- Admin image dashboard at `/admin/images`
- Cart with session-based persistence

**Customization:**
- Central config file (`shop.config.ts`) — name, tagline, currency, nav, hero, footer
- Interactive setup wizard (`node scripts/setup.mjs`)
- Example configs for protein shop, music shop, fashion boutique
- CSS variables for complete color/theme control
- 20+ category icon options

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

| Page | Address |
|------|---------|
| Landing page | <http://localhost:4321/> |
| Login | <http://localhost:4321/login> |
| Admin panel | <http://localhost:4321/admin/products>, [`/admin/categories`](http://localhost:4321/admin/categories), [`/admin/images`](http://localhost:4321/admin/images) |
| API | <http://localhost:5000/api/health> |

The admin panel needs an [admin account](#accounts-and-admin). To use a name such as `volt.localhost` instead of
`localhost`, see [docs/LOCAL-HOSTS.md](docs/LOCAL-HOSTS.md).

## Accounts and admin

Visitors can register at `/register`. Changing products, categories or images needs an admin.
There is no default admin: set these once before starting the API.

```bash
export Admin__Email="you@example.com"
export Admin__Password="<at least 12 characters>"
```

In PowerShell use `$env:Admin__Email = "..."`. The account is created on start if the address is unused.

- Passwords are hashed with Argon2id; no RSA or other public-key signatures are involved.
- The session is an HttpOnly, SameSite=Strict cookie. Five wrong passwords lock an account for 15 minutes. Login is also limited to 10 attempts per minute per client IP; further attempts get `429 Too Many Requests` with a `Retry-After` header. The client IP comes from `X-Forwarded-For`, which the API trusts only from loopback (the Astro dev proxy). Any other reverse proxy has to be added as a known proxy (`ForwardedHeadersOptions.KnownProxies` or `KnownNetworks`), or all visitors share one limit.
- Outside development the cookie is only sent over HTTPS.
- **Upgrading an older checkout:** delete `api/shop.db` so the account tables get created. This removes its data.

With curl, log in once and reuse the cookie:

```bash
curl -c cookies.txt -H "Content-Type: application/json" \
  -d '{"email":"you@example.com","password":"..."}' http://localhost:5000/api/auth/login
curl -b cookies.txt -X DELETE http://localhost:5000/api/products/sample-product-one
```

## Tests

```bash
dotnet test tests/api.Tests     # API
cd web && npm test              # frontend helpers
```

`just check` runs all quality checks, tests and the build. See [docs/CODING-STANDARDS.md](docs/CODING-STANDARDS.md).

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/health` | Health check |
| POST | `/api/auth/register` | Create an account |
| POST | `/api/auth/login` | Log in |
| POST | `/api/auth/logout` | Log out |
| GET | `/api/auth/me` | Current user |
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

Creating, updating and deleting products and categories, and all `/api/images` endpoints, require an admin.

### Query Parameters for `/api/products`

- `category` — filter by category slug
- `search` — full-text search in name/description
- `tag` — filter by tag (new, bestseller, sale, trending, premium)
- `sort` — price-asc, price-desc, rating, newest, popular
- `ids` — comma-separated product ids, at most 100 (non-numbers are ignored)
- `minPrice` / `maxPrice` — price range
- `page` / `pageSize` — pagination

## Customization Guide

| What to change | Where |
|----------------|-------|
| Shop name, tagline, hero text | `web/src/lib/shop.config.ts` |
| Accent color & theme | `web/src/styles/global.css` (CSS variables at top) |
| Products & categories | `api/Data/SeedData.cs` or via API |
| Product images | `web/public/images/products/{slug}.jpg` or upload via API |
| About page content | `web/src/pages/about.astro` |
| Contact info | `web/src/pages/contact.astro` |
| Favicon | `web/public/favicon.svg` |

See [docs/CUSTOMIZATION.md](docs/CUSTOMIZATION.md) for the full guide with examples.

## Project Structure

```
best-fullstack/
├── api/                        # .NET 11 Web API
│   ├── Controllers/            # API endpoints (Auth, Products, Categories, Cart, Images, Health)
│   ├── Data/
│   │   ├── SeedData.cs         # ← EDIT: Your products & categories go here
│   │   └── ShopContext.cs      # EF Core database context
│   ├── Models/                 # Entity models (Product, Category, Review, CartItem)
│   ├── Dtos/                   # Request/response DTOs
│   ├── Services/               # Admin seed, password hashing, cart store, slugs
│   └── Program.cs              # App entry point
├── web/                        # Astro 7 Frontend
│   ├── src/
│   │   ├── lib/
│   │   │   ├── shop.config.ts  # ← EDIT: Shop name, currency, hero, nav, footer
│   │   │   └── api.ts          # Server-side API client
│   │   ├── components/         # Reusable UI (Navbar, Hero, ProductCard, etc.)
│   │   ├── layouts/            # Layout with cart drawer, quick view, transitions
│   │   ├── pages/              # File-based routing (/, /products, /about, etc.)
│   │   ├── scripts/            # Client-side scripts (cart, wishlist, quick view, etc.)
│   │   └── styles/
│   │       └── global.css      # ← EDIT: Theme colors (CSS variables at top)
│   ├── public/
│   │   └── images/products/    # ← DROP: Product images here ({slug}.jpg)
│   ├── tests/                  # Frontend unit tests
│   └── e2e/                    # Browser tests (Playwright)
├── tests/
│   └── api.Tests/              # API tests
├── scripts/
│   ├── setup.mjs               # Interactive rebranding wizard
│   └── examples/               # Example configs (protein, music, fashion)
├── docs/                       # Learning documentation
│   ├── LEARNING-PATH.md        # Curriculum overview
│   ├── CHEATSHEET.md           # Quick reference
│   ├── CODING-STANDARDS.md     # Code style and quality checks
│   ├── CUSTOMIZATION.md        # Full customization guide
│   ├── AI-TICKETS.md           # AI ticket workflow
│   ├── LOCAL-HOSTS.md          # Local addresses and the hosts file
│   ├── guides/                 # Concept guides (0-7)
│   └── exercises/              # Hands-on exercises (0-7)
├── justfile                    # Dev commands
└── README.md
```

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

## License

MIT
