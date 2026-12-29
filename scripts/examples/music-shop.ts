// Example config for a music gear shop
// Applied by `node scripts/setup.mjs` as web/src/lib/shop.config.ts

export const shop = {
  name: 'SOUNDHAUS',
  tagline: 'Gear That Speaks Volumes.',
  description: 'Professional audio equipment, instruments, and accessories for musicians and producers.',
  badge: 'Winter Sale — Up to 40% Off',
  currency: { code: 'EUR', symbol: '€', locale: 'de-DE' },

  shipping: { freeFrom: 149, fee: 7.99 },

  // Shown on the product, about and info pages
  policies: { returnDays: 30, warrantyYears: 2 },

  nav: {
    links: [
      { label: 'Home', href: '/' },
      { label: 'Shop', href: '/products' },
      { label: 'New Gear', href: '/products?tag=new' },
      { label: 'Sale', href: '/products?tag=sale' },
    ],
  },
  hero: {
    heading: 'Gear That Speaks',
    headingAccent: 'Volumes.',
    subtitle: 'From studio monitors to stage rigs — handpicked audio gear for musicians, producers, and audiophiles.',
    cta: { label: 'Browse Gear', href: '/products' },
    ctaSecondary: { label: 'On Sale', href: '/products?tag=sale' },
  },
  footer: {
    tagline: 'Professional audio for every stage.',
    columns: [
      {
        title: 'Shop',
        links: [
          { label: 'All Gear', href: '/products' },
          { label: 'New Gear', href: '/products?tag=new' },
          { label: 'Sale', href: '/products?tag=sale' },
          { label: 'Premium', href: '/products?tag=premium' },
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
