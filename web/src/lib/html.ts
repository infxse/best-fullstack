import { formatPrice } from './shop.config.ts';
import type { CartItem, Product } from './api.ts';

const entities: Record<string, string> = { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' };

// Everything that came from the API or the user goes through this before innerHTML.
export function escapeHtml(value: unknown): string {
  return String(value ?? '').replace(/[&<>"']/g, (c) => entities[c]);
}

export function starsHtml(rating: number): string {
  return Array.from(
    { length: 5 },
    (_, i) =>
      `<svg class="star" viewBox="0 0 24 24" fill="${i < Math.floor(rating) ? 'currentColor' : 'none'}" stroke="currentColor" stroke-width="2" style="width:16px;height:16px;color:var(--warning);"><polygon points="12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"/></svg>`,
  ).join('');
}

export function productCardHtml(p: Product, options: { actions?: boolean } = {}): string {
  const compare = p.compareAtPrice ? `<span class="price-compare">${formatPrice(p.compareAtPrice)}</span>` : '';
  const remove = options.actions
    ? `<button class="wishlist-remove" data-action="wishlist" data-id="${p.id}" aria-label="Remove from wishlist">&times;</button>`
    : '';
  const add = options.actions
    ? `<button class="btn btn-primary btn-sm" style="width:100%;margin-top:0.75rem;" data-action="add-to-cart" data-id="${p.id}">Add to Cart</button>`
    : '';
  return `
    <article class="product-card animate-fade-in-up">
      <a href="/products/${escapeHtml(p.slug)}" class="product-card-link">
        <div class="product-card-image" style="aspect-ratio:4/3;overflow:hidden;background:var(--gradient-card);position:relative;">
          <img src="${escapeHtml(p.imageUrl)}" alt="${escapeHtml(p.name)}" style="width:100%;height:100%;object-fit:cover;" data-hide-on-error>
          ${remove}
        </div>
        <div style="padding:1rem 1.25rem 1.25rem;">
          <span style="font-size:0.75rem;color:var(--accent-light);font-weight:500;text-transform:uppercase;letter-spacing:0.05em;">${escapeHtml(p.categoryName)}</span>
          <h3 style="font-size:1rem;font-weight:600;margin:0.35rem 0 0.5rem;line-height:1.3;">${escapeHtml(p.name)}</h3>
          <div style="display:flex;align-items:baseline;gap:0.5rem;">
            <span class="price" style="font-size:1.1rem;">${formatPrice(p.price)}</span>
            ${compare}
          </div>
          ${add}
        </div>
      </a>
    </article>`;
}

export function cartItemHtml(item: CartItem): string {
  return `
    <div class="cart-item" style="animation: fadeIn 0.3s ease-out;">
      <div class="cart-item-image">
        <div class="cart-item-thumb">
          <img src="${escapeHtml(item.imageUrl)}" alt="${escapeHtml(item.name)}" loading="lazy" data-hide-on-error>
        </div>
      </div>
      <div class="cart-item-info">
        <h4>${escapeHtml(item.name)}</h4>
        <span class="price">${formatPrice(item.price)}</span>
      </div>
      <div class="cart-item-actions">
        ${quantityControlsHtml(item)}
        <button data-action="cart-set" data-id="${item.productId}" data-quantity="0" class="btn-ghost" style="color:var(--danger);font-size:0.8rem;">Remove</button>
      </div>
    </div>`;
}

export function quantityControlsHtml(item: CartItem): string {
  return `
    <div class="quantity-controls">
      <button data-action="cart-set" data-id="${item.productId}" data-quantity="${item.quantity - 1}" class="qty-btn" aria-label="Decrease quantity">−</button>
      <span class="qty-value">${item.quantity}</span>
      <button data-action="cart-set" data-id="${item.productId}" data-quantity="${item.quantity + 1}" class="qty-btn" aria-label="Increase quantity">+</button>
    </div>`;
}
