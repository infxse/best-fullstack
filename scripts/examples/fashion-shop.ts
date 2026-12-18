// Example config for a fashion/clothing shop
// Copy this content to web/src/lib/shop.config.ts

export const shop = {
  name: "ATELIER",
  tagline: "Wear Your Story.",
  description: "Curated fashion and accessories from independent designers worldwide.",
  badge: "Spring/Summer '27",
  currency: { code: "GBP", symbol: "£", locale: "en-GB" },
  nav: {
    links: [
      { label: "Home", href: "/" },
      { label: "Shop", href: "/products" },
      { label: "New In", href: "/products?tag=new" },
      { label: "Sale", href: "/products?tag=sale" },
    ],
  },
  hero: {
    heading: "Wear Your",
    headingAccent: "Story.",
    subtitle: "Independent designers, sustainable materials, timeless pieces. Fashion that feels as good as it looks.",
    cta: { label: "Shop Collection", href: "/products" },
    ctaSecondary: { label: "New Arrivals", href: "/products?tag=new" },
  },
  footer: {
    tagline: "Conscious fashion, curated for you.",
    columns: [
      {
        title: "Shop",
        links: [
          { label: "All Products", href: "/products" },
          { label: "Women", href: "/products?category=women" },
          { label: "Men", href: "/products?category=men" },
          { label: "Accessories", href: "/products?category=accessories" },
        ],
      },
      {
        title: "Company",
        links: [
          { label: "Our Story", href: "/about" },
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
