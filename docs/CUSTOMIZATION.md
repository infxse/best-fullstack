# Customization Guide

This shop is designed to be fully customizable. Whether you're selling clothes, PCs, protein, food, music gear, or anything else — here's how to make it yours.

## 1. Rebrand the Shop (2 minutes)

Edit `web/src/lib/shop.config.ts`:

```typescript
export const shop = {
  name: "YOUR BRAND",           // Navbar, footer, page titles
  tagline: "Your tagline here",
  badge: "Summer Sale 2027",    // Short note in the hero
  currency: { code: "EUR", symbol: "€", locale: "de-DE" },
  // ...
};
```

**Everything updates automatically:** navbar logo, hero section, footer, page titles, price formatting.

Shipping costs, return period and warranty are in the same file (`shipping`, `policies`). The info page (`web/src/pages/info.astro`) uses them; replace its texts with your own terms.

## 2. Replace Product Images (drop files)

Drop images into `web/public/images/products/`:

```
web/public/images/products/
├── nebula-pro-laptop.jpg       ← matches the product slug
├── quantum-wireless-earbuds.webp
└── arctic-runner-jacket.png
```

The naming convention is `{product-slug}.{jpg|png|webp|avif}`.

**Or via API** (needs an admin, see the README):
```bash
# Log in once; -b cookies.txt sends the session with each request
curl -c cookies.txt -H "Content-Type: application/json" \
  -d '{"email":"you@example.com","password":"..."}' http://localhost:5000/api/auth/login

# Upload a file
curl -b cookies.txt -X POST http://localhost:5000/api/images/products/1 \
  -F "file=@photo.jpg"

# Set an external URL
curl -b cookies.txt -X PUT http://localhost:5000/api/images/products/1/url \
  -H "Content-Type: application/json" \
  -d '{"imageUrl": "https://example.com/photo.jpg"}'
```

## 3. Change Products & Categories (seed data)

Edit `api/Data/SeedData.cs` to replace the demo products with yours:

```csharp
new Category {
    Id = 1,
    Name = "Protein",
    Slug = "protein",
    Description = "Premium protein powders and bars",
    Icon = "dumbbell"
},
new Product {
    Id = 1,
    Name = "Whey Gold Standard",
    Slug = "whey-gold-standard",
    Description = "24g protein per serving...",
    Price = 59.99m,
    ImageUrl = "/images/products/whey-gold-standard.jpg",
    CategoryId = 1,
    // ...
},
```

Then delete `api/shop.db` and restart the API — the database rebuilds from seed.

## 4. Change Colors (CSS custom properties)

Edit `web/src/styles/global.css`:

```css
:root {
  --accent: #ffd21f;       /* Buttons and other filled areas */
  --accent-dark: #f0c000;  /* The same areas on hover */
  --on-accent: #16181a;    /* Text on top of the accent */
  --accent-text: light-dark(#6e5300, #ffd84d); /* Accent as text: light theme, dark theme */
}
```

`light-dark(a, b)` holds the light value first, then the dark one. Every surface and text color works the same way.

**Example color schemes:**

| Niche | `--accent` | `--on-accent` |
|-------|--------|----------|
| Fashion | `#f28ab5` (pink) | `#16181a` |
| Food / Organic | `#1f7a4d` (green) | `#ffffff` |
| Sports / Fitness | `#ff7a1a` (orange) | `#16181a` |
| Music / Audio | `#2f5bea` (blue) | `#ffffff` |

## 5. Change Category Icons

Log in as admin, open `/admin/categories`, edit a category and pick its icon. Available icons:

`cpu`, `shirt`, `home`, `dumbbell`, `headphones`, `book`, `music`, `coffee`, `camera`, `heart`, `star`, `gift`, `truck`, `zap`, `leaf`, `utensils`, `monitor`, `smartphone`, `package`

To add a new icon, add its SVG path to `iconMap` in `web/src/lib/icons.ts`. It then also appears in the admin panel.

## 6. Change the Favicon

Replace `web/public/favicon.svg` with your own SVG. For a quick change, just edit the color and letter in the existing SVG.

## 7. Navigation Links

Edit the `nav.links` array in `shop.config.ts`:

```typescript
nav: {
  links: [
    { label: "Home", href: "/" },
    { label: "Shop", href: "/products" },
    { label: "Deals", href: "/products?tag=sale" },
    { label: "About", href: "/about" },
  ],
},
```

## 8. Currency & Locale

```typescript
// USD
currency: { code: "USD", symbol: "$", locale: "en-US" }

// EUR (German formatting: 1.299,99 €)
currency: { code: "EUR", symbol: "€", locale: "de-DE" }

// GBP
currency: { code: "GBP", symbol: "£", locale: "en-GB" }

// JPY (no decimals)
currency: { code: "JPY", symbol: "¥", locale: "ja-JP" }
```

## Quick Start: Protein Shop Example

1. Run `node scripts/setup.mjs`, pick template `1` (protein) and press Enter for the rest
2. Replace categories: Protein, Creatine, Pre-Workout, Vitamins, Snacks
3. Replace products with your supplements
4. Drop product photos into `web/public/images/products/`
5. Delete `api/shop.db`, restart

The templates live in `scripts/examples/` (protein, music, fashion). Picking one replaces `web/src/lib/shop.config.ts`.
