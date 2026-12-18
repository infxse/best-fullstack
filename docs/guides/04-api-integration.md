# Phase 4: Connecting Frontend to Backend

## The API Client

Open `web/src/lib/api.ts`. This is the bridge between frontend and backend.

```typescript
const isServer = typeof window === 'undefined';
const API_BASE = isServer ? 'http://localhost:5000/api' : '/api';
```

**Why two URLs?**
- **Server-side** (Astro rendering a page): Node.js fetches directly from the API
- **Client-side** (browser JavaScript): uses the Vite proxy at `/api`

The Vite proxy (in `astro.config.mjs`) forwards `/api` to `http://localhost:5000`:

```javascript
vite: {
  server: {
    proxy: { '/api': 'http://localhost:5000' }
  }
}
```

## Typed Fetch Wrapper

```typescript
export async function fetchApi<T>(path: string): Promise<T> {
  const res = await fetch(`${API_BASE}${path}`);
  if (!res.ok) throw new Error(`API error: ${res.status}`);
  return res.json();
}
```

The generic `<T>` means: "I'll tell you what shape the JSON has."

```typescript
const products = await fetchApi<Product[]>('/products/featured');
```

## TypeScript Interfaces = API Contract

```typescript
export interface Product {
  id: number;
  name: string;
  slug: string;
  price: number;
  compareAtPrice: number | null;
}
```

These interfaces must match the C# DTOs exactly. ASP.NET auto-converts PascalCase to camelCase.

## Server-Side Data Fetching

In Astro page frontmatter:

```astro
---
import { getFeaturedProducts } from '../lib/api';

let products = [];
try {
  products = await getFeaturedProducts();
} catch (e) {
  // API might be down
}
---

{products.map(p => <ProductCard {...p} />)}
```

**Benefits:** No loading spinners, SEO-friendly, fast.

## Client-Side Data Fetching

For interactive features (cart), use `<script>` tags:

```astro
<script>
  const res = await fetch('/api/cart', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ productId: 1, quantity: 1 }),
  });
</script>
```

## When to Fetch Where?

| Need | Where | Why |
|------|-------|-----|
| Product list for page render | Server (frontmatter) | SEO, no loading state |
| Cart data after user action | Client (script) | Interactive, user-specific |
| Search results | Server (frontmatter) | Query params in URL, SEO |
| Add to cart | Client (script) | User action, needs feedback |

## Continue

See [Phase 5: Interactive Features](05-interactivity.md)
