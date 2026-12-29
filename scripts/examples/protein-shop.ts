// Example config for a protein/supplement shop
// Applied by `node scripts/setup.mjs` as web/src/lib/shop.config.ts

export const shop = {
  name: 'GAINZ',
  tagline: 'Fuel Your Potential.',
  description: 'Premium supplements and nutrition for athletes who demand the best.',
  badge: 'New Flavors Drop',
  currency: { code: 'USD', symbol: '$', locale: 'en-US' },

  shipping: { freeFrom: 75, fee: 5.99 },

  // Shown on the product, about and info pages
  policies: { returnDays: 30, warrantyYears: 1 },

  nav: {
    links: [
      { label: 'Home', href: '/' },
      { label: 'Shop', href: '/products' },
      { label: 'New Flavors', href: '/products?tag=new' },
      { label: 'Best Sellers', href: '/products?tag=bestseller' },
    ],
  },
  hero: {
    heading: 'Fuel Your',
    headingAccent: 'Potential.',
    subtitle:
      "Lab-tested supplements, clean ingredients, and flavors you'll actually crave. Free shipping on orders over $75.",
    cta: { label: 'Shop Supplements', href: '/products' },
    ctaSecondary: { label: 'Best Sellers', href: '/products?tag=bestseller' },
  },
  footer: {
    tagline: 'Clean supplements for serious athletes.',
    columns: [
      {
        title: 'Shop',
        links: [
          { label: 'All Products', href: '/products' },
          { label: 'New Flavors', href: '/products?tag=new' },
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
