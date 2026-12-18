# Exercises: Phase 3 — Astro Frontend

## Exercise 3.1: Create a New Page

Create a "About" page at `/about`:

1. Create `web/src/pages/about.astro`
2. Import and use the `Layout` component
3. Add a heading, some text, and a link back to the shop
4. Add a link to it in the `Navbar.astro`
5. Navigate to `http://localhost:4321/about`

**Check:** Does the navbar, footer, and styling work automatically? Why?

## Exercise 3.2: Create a New Component

Create a `PriceTag` component:

1. Create `web/src/components/PriceTag.astro`
2. Props: `price: number`, `compareAtPrice?: number`
3. It should display the price, and if `compareAtPrice` exists:
   - Show the original price with strikethrough
   - Show the discount percentage
   - Use the existing CSS classes (`.price`, `.price-compare`, `.price-discount`)
4. Replace the price display in `ProductCard.astro` with `<PriceTag />`

**Why this is good practice:** One component handles all price display logic.

## Exercise 3.3: Understand Scoped Styles

1. In `ProductCard.astro`, add this style:
   ```css
   h3 { color: red; }
   ```
2. Does the `h3` on **other pages** turn red? Why not?
3. Now add it with `is:global`:
   ```css
   <style is:global>
   h3 { color: red; }
   </style>
   ```
4. What happens now?
5. Inspect the element in DevTools — what attribute does Astro add?

**Undo when done!**

## Exercise 3.4: Conditional Rendering

In `ProductCard.astro`, add "Out of Stock" styling:

1. Add an `inStock: boolean` prop
2. If the product is out of stock:
   - Add a "Sold Out" badge (red)
   - Make the image slightly transparent (opacity: 0.5)
   - Disable the "Add to Cart" button
3. Pass `inStock={p.inStock}` from the parent pages

## Exercise 3.5: Dynamic Routes

Create category pages at `/categories/{slug}`:

1. Create `web/src/pages/categories/[slug].astro`
2. Add `export const prerender = false;`
3. Get the slug: `const { slug } = Astro.params;`
4. Fetch the category and its products from the API
5. Display a category header with the category info
6. Show products in a grid using `ProductCard`
7. Add links from the homepage category cards to these pages

## Exercise 3.6: Error Handling

What happens when:

1. You visit `/products/this-does-not-exist`?
2. The API is down and you visit the homepage?

Create a proper error page:

1. Create `web/src/pages/404.astro` (Astro serves this for 404s)
2. Style it nicely — keep the layout, add a "Go Home" button
3. In the product detail page, handle the case where the product doesn't exist

## Go Further

- Add a loading skeleton component (animated placeholder while data loads)
- Create a component that shows "last viewed products" using localStorage
- Add dark/light mode toggle using CSS custom properties
- Implement breadcrumb navigation as a reusable component
