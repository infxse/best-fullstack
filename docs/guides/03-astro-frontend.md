# Phase 3: Astro Frontend Fundamentals

## What is Astro?

Astro is a web framework for building **content-focused websites**. Its killer feature: it ships **zero JavaScript by default**. Pages are server-rendered as pure HTML.

## Astro Components (.astro files)

Every `.astro` file has two parts separated by a "code fence":

```astro
---
// Frontmatter — runs on the SERVER (Node.js)
// Imports, data fetching, TypeScript logic
import Layout from '../layouts/Layout.astro';
const title = "Hello";
const products = await fetchProducts();
---

<!-- Template — the HTML output -->
<!-- Can use variables from frontmatter with {} -->
<Layout>
  <h1>{title}</h1>
  {products.map(p => <p>{p.name}</p>)}
</Layout>

<style>
  /* Scoped CSS — only applies to THIS component */
  h1 { color: var(--accent); }
</style>
```

**Key idea:** The frontmatter runs at build time (or request time in SSR mode). The template is pure HTML. No React, no virtual DOM.

## File-Based Routing

Files in `src/pages/` become URL routes:

```
src/pages/index.astro        → /
src/pages/cart.astro          → /cart
src/pages/products/index.astro → /products
src/pages/products/[slug].astro → /products/nebula-pro-laptop
```

`[slug]` is a **dynamic route** — the value comes from the URL:

```astro
---
const { slug } = Astro.params;  // "nebula-pro-laptop"
const product = await getProduct(slug);
---
```

## Props — Passing Data to Components

Components receive data through props, like function arguments:

```astro
---
// ProductCard.astro
interface Props {
  name: string;
  price: number;
}
const { name, price } = Astro.props;
---

<div class="card">
  <h3>{name}</h3>
  <span>${price.toFixed(2)}</span>
</div>
```

Usage:

```astro
<ProductCard name="Laptop" price={2499.99} />
```

## Layouts — Shared Page Structure

A layout wraps pages in common HTML:

```astro
---
// Layout.astro
const { title } = Astro.props;
---

<html>
  <head><title>{title}</title></head>
  <body>
    <nav>...</nav>
    <slot />          <!-- Page content goes here -->
    <footer>...</footer>
  </body>
</html>
```

Usage in a page:

```astro
<Layout title="Products">
  <h1>All Products</h1>  <!-- This fills the <slot /> -->
</Layout>
```

## Static vs Server Rendering

By default, Astro **prerenders** pages at build time (static HTML).

For pages that need request-time data (query params, dynamic slugs), opt out:

```astro
---
export const prerender = false;  // Render on each request
---
```

Our shop uses this for:
- **Homepage** — fetches featured products from the API
- **Product listing** — reads query params (?category=, ?search=)
- **Product detail** — dynamic [slug] route

## CSS Scoping

Styles in `.astro` files are **scoped by default** — they only affect the component they're in:

```astro
<h1>Hello</h1>

<style>
  /* This ONLY styles the h1 in THIS component */
  h1 { color: red; }
</style>
```

Astro adds a unique attribute (like `data-astro-cid-xyz`) to scope the CSS.

For **global styles**, use a dedicated CSS file imported in the layout:

```astro
---
import '../styles/global.css';
---
```

Or use `is:global`:

```astro
<style is:global>
  /* Applies everywhere */
  body { background: #000; }
</style>
```

## Client-Side JavaScript

Astro ships zero JS by default. For interactivity, add `<script>` tags:

```astro
<button id="add-btn">Add to Cart</button>

<script>
  // This runs in the BROWSER
  document.getElementById('add-btn')?.addEventListener('click', () => {
    fetch('/api/cart', { method: 'POST', ... });
  });
</script>
```

**Important distinction:**
- **Frontmatter** `---` block → runs on the **server**
- **`<script>`** tag → runs in the **browser**

## Template Expressions

```astro
---
const items = ['a', 'b', 'c'];
const show = true;
---

<!-- Variable -->
<h1>{title}</h1>

<!-- Loop -->
{items.map(item => <li>{item}</li>)}

<!-- Conditional -->
{show && <p>Visible!</p>}
{show ? <p>Yes</p> : <p>No</p>}

<!-- Dynamic attributes -->
<div class={`card ${active ? 'active' : ''}`}>
<a href={`/products/${slug}`}>
```

## Continue

→ [Phase 4: Connecting Frontend to Backend](04-api-integration.md)
