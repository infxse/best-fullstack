# Phase 5: Interactive Features

## Cart Architecture

The cart is split across two layers:

**Backend:** In-memory dictionary mapping cartId to items. API endpoints for CRUD.

**Frontend:** localStorage stores the cartId. JavaScript manages UI state and calls the API. The Layout component holds the cart drawer, badge, and toast container.

## The Cart Flow

1. User clicks "Add to Cart"
2. Browser JS calls POST /api/cart with productId
3. API creates/updates cart, returns full cart state
4. JS updates badge count, drawer items, shows toast
5. cartId stored in localStorage for persistence

## Global Functions via window

Cart functions need to work from any page:

```typescript
window.addToCart = async function(productId, quantity) {
  const res = await fetch('/api/cart', { ... });
  // update UI
};
```

## Toast Notifications

Temporary messages that auto-dismiss after 2.5 seconds using setTimeout and CSS transitions.

## Cart Drawer

Always present in Layout.astro. Slides in from the right via CSS transform. Backdrop has blur effect.

## Keyboard Shortcuts

Cmd+K opens search. Uses `document.addEventListener('keydown', ...)`.

## localStorage

Simple key-value browser storage. Persists across page reloads. String-only (JSON.stringify for objects).

## Scroll Animations

Uses Intersection Observer API instead of scroll event listeners. Much more performant. Elements start invisible and animate in when they enter the viewport.

## Continue

See [Phase 6: CSS and Design System](06-css-design.md)
