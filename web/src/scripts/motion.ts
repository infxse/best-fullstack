const reduced = () => matchMedia('(prefers-reduced-motion: reduce)').matches;

export function pop(element: Element | null | undefined) {
  if (!element || reduced()) return;
  element.animate({ scale: ['1', '1.35', '1'] }, { duration: 320, easing: 'cubic-bezier(0.2, 0.8, 0.2, 1)' });
}

// Sends a copy of the product image to the cart icon, so it is clear where the product went.
export function flyToCart(button: Element) {
  const source = button
    .closest('.product-card, .product-layout, .quick-view-grid')
    ?.querySelector('.product-img, .product-card-image, .quick-view-image');
  const target = document.getElementById('cart-toggle');
  if (!source || !target || reduced()) return;

  const from = source.getBoundingClientRect();
  const to = target.getBoundingClientRect();
  const copy = source.cloneNode(true) as HTMLElement;
  copy.setAttribute('aria-hidden', 'true');
  copy.querySelectorAll('button, .product-badges').forEach((element) => element.remove());
  Object.assign(copy.style, {
    position: 'fixed',
    left: `${from.left}px`,
    top: `${from.top}px`,
    width: `${from.width}px`,
    height: `${from.height}px`,
    margin: '0',
    borderRadius: 'var(--radius-lg)',
    overflow: 'hidden',
    pointerEvents: 'none',
    zIndex: '1100',
  });
  document.body.append(copy);

  const x = to.left + to.width / 2 - (from.left + from.width / 2);
  const y = to.top + to.height / 2 - (from.top + from.height / 2);
  const flight = copy.animate(
    { translate: ['0 0', `${x}px ${y}px`], scale: ['1', '0.06'], opacity: [1, 1, 0.4] },
    { duration: 600, easing: 'cubic-bezier(0.5, 0, 0.2, 1)' },
  );
  flight.finished.catch(() => {}).finally(() => copy.remove());
}

// Cross-fades the page between two states where the browser can.
export function crossFade(update: () => void) {
  if (!document.startViewTransition || reduced()) return update();
  document.startViewTransition(update);
}
