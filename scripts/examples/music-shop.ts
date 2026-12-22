// Example config for a music gear shop
// Copy this content to web/src/lib/shop.config.ts

export const shop = {
  name: 'SOUNDHAUS',
  tagline: 'Gear That Speaks Volumes.',
  description: 'Professional audio equipment, instruments, and accessories for musicians and producers.',
  badge: 'Winter Sale — Up to 40% Off',
  currency: { code: 'EUR', symbol: '€', locale: 'de-DE' },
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
          { label: 'Headphones', href: '/products?category=headphones' },
          { label: 'Speakers', href: '/products?category=speakers' },
          { label: 'Instruments', href: '/products?category=instruments' },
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
