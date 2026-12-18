# Phase 6: CSS & Design System

## Design Tokens (Custom Properties)

Open `web/src/styles/global.css`. The `:root` block defines the entire design system:

```css
:root {
  /* Colors */
  --bg-primary: #0a0a0f;
  --accent: #7c5cfc;

  /* Spacing expressed through consistent border-radius */
  --radius-sm: 8px;
  --radius-md: 12px;

  /* Motion */
  --transition-fast: 150ms cubic-bezier(0.4, 0, 0.2, 1);
}
```

**Why tokens?** Change `--accent` once, and every button, link, badge updates. This is a design system.

## Dark Theme Principles

1. **Background hierarchy:** `--bg-primary` (darkest) > `--bg-secondary` > `--bg-card` > `--bg-elevated`
2. **Text hierarchy:** `--text-primary` (brightest) > `--text-secondary` > `--text-muted`
3. **Borders are subtle:** `--border` is barely visible, just enough to separate sections
4. **Accents pop:** Bright colors on dark backgrounds create visual hierarchy
5. **Avoid pure black/white:** `#0a0a0f` instead of `#000`, `#f0f0f5` instead of `#fff`

## The Gradient System

```css
--gradient-primary: linear-gradient(135deg, #7c5cfc 0%, #00c2ff 100%);
```

Used for: buttons, logo text, stat numbers, decorative orbs. The 135-degree angle creates a consistent diagonal flow across the page.

## Animation Library

### Entrance Animations
```css
@keyframes fadeInUp {
  from { opacity: 0; transform: translateY(30px); }
  to { opacity: 1; transform: translateY(0); }
}
```

### Stagger Pattern
```css
.stagger-1 { animation-delay: 0.1s; }
.stagger-2 { animation-delay: 0.2s; }
```

Cards animate in one after another, creating a "wave" effect.

### Hover Microinteractions
```css
.product-card:hover {
  transform: translateY(-4px);
  box-shadow: var(--shadow-lg);
}
```

Subtle lift on hover gives a tactile feel.

## Glass Morphism

```css
.navbar {
  background: rgba(10, 10, 15, 0.8);
  backdrop-filter: blur(20px) saturate(1.8);
}
```

Semi-transparent background + backdrop blur = frosted glass effect. The navbar lets the content behind it blur through.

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
| `backdrop-filter` | Navbar, cart backdrop | Glass effect |
| `@keyframes` | Page load, hover | Animation |
| `-webkit-line-clamp` | Product names | Text truncation |
| `aspect-ratio` | Product images | Consistent sizing |
| `position: sticky` | Navbar, filters sidebar | Scroll behavior |

## Continue

See [Phase 7: Production](07-production.md)
