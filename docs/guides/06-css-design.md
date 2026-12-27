# Phase 6: CSS & Design System

## Design Tokens (Custom Properties)

Open `web/src/styles/global.css`. The `:root` block defines the entire design system:

```css
:root {
  /* Colors */
  --bg-primary: light-dark(#f6f7f8, #131416);
  --accent: #ffd21f;

  /* Spacing expressed through consistent border-radius */
  --radius-sm: 6px;
  --radius-md: 8px;

  /* Motion */
  --transition-fast: 150ms cubic-bezier(0.4, 0, 0.2, 1);
}
```

**Why tokens?** Change `--accent` once, and every button, link, badge updates. This is a design system.

## Light and Dark Theme

`light-dark(a, b)` returns the first value in a light theme and the second in a dark one. The browser picks by `color-scheme`, so each token is defined once:

```css
:root {
  color-scheme: light dark; /* follow the system setting */
  --text-primary: light-dark(#16181a, #f1f2f3);
}
```

1. **Surfaces:** `--bg-primary` is the page, `--bg-secondary` a quiet area, `--bg-card` a raised one
2. **Text hierarchy:** `--text-primary` > `--text-secondary` > `--text-muted`
3. **One accent:** `--accent` fills buttons in both themes, always with `--on-accent` as text
4. **Accent as text needs its own token:** yellow is unreadable on white, so `--accent-text` is darker in the light theme

The button in the navbar sets `data-theme` on `<html>`, which switches `color-scheme`. The choice is saved in `localStorage`, and an inline script in `Layout.astro` applies it before the first paint.

## Animation Library

### Entrance Animations
```css
@keyframes fadeInUp {
  from { opacity: 0; transform: translateY(12px); }
  to { opacity: 1; transform: translateY(0); }
}
```

### Stagger Pattern
```css
.stagger-1 { animation-delay: 40ms; }
.stagger-2 { animation-delay: 80ms; }
```

Cards animate in one after another, creating a "wave" effect.

### Scroll-Driven Entrances
```css
@supports (animation-timeline: view()) {
  .animate-fade-in-up {
    animation: fadeInUp linear both;
    animation-timeline: view();
    animation-range: entry 0% entry 40%;
  }
}
```

The scroll position drives the animation, so no JavaScript is needed. Other browsers keep the version with delays.

### Animations With a Start and a Target
The product image that flies to the cart needs measured positions, so it uses `element.animate()` in `web/src/scripts/motion.ts`. All motion is off with `prefers-reduced-motion`.

### Hover Feedback
```css
.product-card-link:hover .product-card-name {
  text-decoration: underline;
}
```

The name reacts, the card stays still.

## Responsive Design

Mobile-first approach using `min-width` media queries:

```css
.product-grid {
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
}
```

`auto-fill` with `minmax` creates a responsive grid that adapts without media queries. Cards are at least 280px wide and fill available space.

For layout changes:
```css
@media (max-width: 768px) {
  .products-layout {
    grid-template-columns: 1fr;  /* Stack sidebar below */
  }
}
```

## CSS Techniques Used

| Technique | Where | Purpose |
|-----------|-------|---------|
| CSS Grid | Product grids, cart layout | 2D layout |
| Flexbox | Navbar, card internals | 1D alignment |
| Custom Properties | Everywhere | Theming |
| `light-dark()` | Color tokens | Two themes in one place |
| `@keyframes` | Page load, hover | Animation |
| `text-wrap: balance` | Headings | Even line lengths |
| `aspect-ratio` | Product images | Consistent sizing |
| `position: sticky` | Navbar, filters sidebar | Scroll behavior |

## Continue

See [Phase 7: Production](07-production.md)
