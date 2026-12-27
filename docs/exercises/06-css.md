# Exercises: Phase 6 — CSS & Design

## Exercise 6.1: A Third Theme

The shop has a light and a dark theme. Add a high-contrast one:

1. Read how `light-dark()` and `[data-theme]` work together in `web/src/styles/global.css`
2. Add `[data-theme="contrast"]` with its own values for text, surfaces and borders
3. Let the theme button in `web/src/scripts/shop.ts` step through all three
4. Test every page — are there any hard-to-read elements?

**Think about:** `light-dark()` only knows two values. Which tokens does the third theme have to override?

## Exercise 6.2: Animation Performance

1. Open DevTools > Performance tab
2. Record while scrolling the homepage
3. Are there any janky (stuttering) animations?
4. Check: are animations using `transform` and `opacity` only? (These are GPU-accelerated)
5. Find and fix any animation that triggers layout (width, height, top, left)

## Exercise 6.3: Custom Component Styles

Create a "Feature Card" component for a features section:

1. 3 cards in a row: "Free Shipping", "24/7 Support", "Easy Returns"
2. Each has an icon, title, and description
3. On hover: subtle glow effect using box-shadow
4. Use CSS Grid for the layout
5. Make it responsive: stack on mobile

## Exercise 6.4: Typography Scale

The project uses arbitrary font sizes. Create a consistent type scale:

1. Define sizes: `--text-xs` through `--text-4xl`
2. Use a modular scale (each step is 1.25x the previous)
3. Replace all hardcoded font-sizes with variables
4. Define corresponding line-heights

## Exercise 6.5: Skeleton Loading Animation

Create a skeleton screen component:

```css
@keyframes shimmer {
  0% { background-position: -200% 0; }
  100% { background-position: 200% 0; }
}

.skeleton {
  background: linear-gradient(
    90deg,
    var(--bg-card) 25%,
    var(--bg-elevated) 50%,
    var(--bg-card) 75%
  );
  background-size: 200% 100%;
  animation: shimmer 1.5s infinite;
  border-radius: var(--radius-sm);
}
```

Build skeleton versions of: ProductCard, CategoryCard, and product detail page.

## Exercise 6.6: Page Transitions

Add smooth transitions between pages:

1. Research Astro View Transitions API
2. Add `<ViewTransitions />` to the layout
3. Add `transition:name` to elements that should morph between pages
4. The product card image should smoothly expand into the product detail image

## Go Further

- Create a complete design system document (all tokens, components, patterns)
- Add a "compact view" toggle for the product grid (list vs grid)
- Implement a custom cursor that follows the mouse with a trailing effect
- Add parallax scrolling to the hero section
