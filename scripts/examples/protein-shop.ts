// Example config for a protein/supplement shop
// Copy this content to web/src/lib/shop.config.ts

export const shop = {
  name: 'GAINZ',
  tagline: 'Fuel Your Potential.',
  description: 'Premium supplements and nutrition for athletes who demand the best.',
  badge: 'New Flavors Drop',
  currency: { code: 'USD', symbol: '$', locale: 'en-US' },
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
          { label: 'Protein', href: '/products?category=protein' },
          { label: 'Pre-Workout', href: '/products?category=pre-workout' },
          { label: 'Vitamins', href: '/products?category=vitamins' },
        ],
      },
      {
        title: 'Company',
        links: [
          { label: 'About', href: '/about' },
          { label: 'Contact', href: '/contact' },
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

export function formatPrice(price: number): string {
  return new Intl.NumberFormat(shop.currency.locale, {
    style: 'currency',
    currency: shop.currency.code,
  }).format(price);
}
