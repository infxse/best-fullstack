// ─────────────────────────────────────────────
// SHOP BLUEPRINT — Edit this file to rebrand
// Run `node scripts/setup.mjs` for a guided setup
// ─────────────────────────────────────────────

export const shop = {
  // TODO: Replace with your shop name
  name: "MYBRAND",
  tagline: "Your tagline goes here.",
  description: "A short description of your shop for search engines and social sharing.",
  badge: "Now Open",

  // Currency: change code, symbol, and locale together
  // Examples: USD/$, EUR/€, GBP/£, CHF/CHF, JPY/¥
  currency: { code: "USD", symbol: "$", locale: "en-US" },

  nav: {
    links: [
      { label: "Home", href: "/" },
      { label: "Shop", href: "/products" },
      { label: "New Arrivals", href: "/products?tag=new" },
      { label: "Sale", href: "/products?tag=sale" },
    ],
  },

  hero: {
    heading: "Your Headline",
    headingAccent: "Goes Here.",
    subtitle: "Write a compelling subtitle for your hero section. Two sentences work best — describe what makes your shop special.",
    cta: { label: "Shop Now", href: "/products" },
    ctaSecondary: { label: "Best Sellers", href: "/products?tag=bestseller" },
  },

  footer: {
    tagline: "Your footer tagline.",
    columns: [
      {
        title: "Shop",
        links: [
          { label: "All Products", href: "/products" },
          { label: "New Arrivals", href: "/products?tag=new" },
          { label: "Best Sellers", href: "/products?tag=bestseller" },
          { label: "Sale", href: "/products?tag=sale" },
        ],
      },
      {
        title: "Company",
        links: [
          { label: "About", href: "/about" },
          { label: "Contact", href: "/contact" },
        ],
      },
    ],
  },

  images: {
    placeholder: "svg",
    productDir: "/images/products/",
    categoryDir: "/images/categories/",
  },
} as const;

export function formatPrice(price: number): string {
  return new Intl.NumberFormat(shop.currency.locale, {
    style: "currency",
    currency: shop.currency.code,
  }).format(price);
}
