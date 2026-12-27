// ─────────────────────────────────────────────
// SHOP BLUEPRINT — Edit this file to rebrand
// Run `node scripts/setup.mjs` for a guided setup
// ─────────────────────────────────────────────

export const shop = {
  name: 'VØLT',
  tagline: 'Discover Products That Inspire.',
  description: "Curated selection of premium products from the world's finest brands.",
  badge: 'New Collection 2027',

  // Currency: change code, symbol, and locale together
  // Examples: USD/$, EUR/€, GBP/£, CHF/CHF, JPY/¥
  currency: { code: 'USD', symbol: '$', locale: 'en-US' },

  shipping: { freeFrom: 99, fee: 9.99 },

  // Shown on the product, about and info pages
  policies: { returnDays: 30, warrantyYears: 2 },

  nav: {
    links: [
      { label: 'Home', href: '/' },
      { label: 'Shop', href: '/products' },
      { label: 'New Arrivals', href: '/products?tag=new' },
      { label: 'Sale', href: '/products?tag=sale' },
    ],
  },

  hero: {
    heading: 'Discover Products',
    headingAccent: 'That Inspire.',
    subtitle:
      "Curated selection of premium products from the world's finest brands. Quality you can feel, design you can see.",
    cta: { label: 'Explore Collection', href: '/products' },
    ctaSecondary: { label: 'Best Sellers', href: '/products?tag=bestseller' },
  },

  footer: {
    tagline: 'Premium products, curated for you.',
    columns: [
      {
        title: 'Shop',
        links: [
          { label: 'All Products', href: '/products' },
          { label: 'New Arrivals', href: '/products?tag=new' },
          { label: 'Best Sellers', href: '/products?tag=bestseller' },
          { label: 'Sale', href: '/products?tag=sale' },
        ],
      },
      {
        title: 'Company',
        links: [
          { label: 'About', href: '/about' },
          { label: 'Contact', href: '/contact' },
          { label: 'Shipping and Returns', href: '/info' },
        ],
      },
    ],
  },

  images: {
    placeholder: 'svg',
    productDir: '/images/products/',
    categoryDir: '/images/categories/',
  },
} as const;

export function shippingFee(total: number): number {
  return total >= shop.shipping.freeFrom ? 0 : shop.shipping.fee;
}

export function formatPrice(price: number): string {
  return new Intl.NumberFormat(shop.currency.locale, {
    style: 'currency',
    currency: shop.currency.code,
  }).format(price);
}
