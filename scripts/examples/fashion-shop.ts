// Example config for a fashion/clothing shop
// Applied by `node scripts/setup.mjs` as web/src/lib/shop.config.ts

export const shop = {
  name: 'ATELIER',
  tagline: 'Wear Your Story.',
  description: 'Curated fashion and accessories from independent designers worldwide.',
  badge: "Spring/Summer '27",
  currency: { code: 'GBP', symbol: '£', locale: 'en-GB' },

  shipping: { freeFrom: 120, fee: 4.95 },

  // Shown on the product, about and info pages
  policies: { returnDays: 30, warrantyYears: 1 },

  nav: {
    links: [
      { label: 'Home', href: '/' },
      { label: 'Shop', href: '/products' },
      { label: 'New In', href: '/products?tag=new' },
      { label: 'Sale', href: '/products?tag=sale' },
    ],
  },
  hero: {
    heading: 'Wear Your',
    headingAccent: 'Story.',
    subtitle: 'Independent designers, sustainable materials, timeless pieces. Fashion that feels as good as it looks.',
    cta: { label: 'Shop Collection', href: '/products' },
    ctaSecondary: { label: 'New Arrivals', href: '/products?tag=new' },
  },
  footer: {
    tagline: 'Conscious fashion, curated for you.',
    columns: [
      {
        title: 'Shop',
        links: [
          { label: 'All Products', href: '/products' },
          { label: 'New In', href: '/products?tag=new' },
          { label: 'Trending', href: '/products?tag=trending' },
          { label: 'Sale', href: '/products?tag=sale' },
        ],
      },
      {
        title: 'Company',
        links: [
          { label: 'Our Story', href: '/about' },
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
