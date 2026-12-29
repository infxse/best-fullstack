import { formatPrice } from './shop.config.ts';
import type { CartItem, Product } from './api.ts';

const entities: Record<string, string> = { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' };

// Everything that came from the API or the user goes through this before innerHTML.
export function escapeHtml(value: unknown): string {
  return String(value ?? '').replace(/[&<>"']/g, (c) => entities[c]);
}

export function starsHtml(rating: number, size = 16): string {
  return Array.from(
    { length: 5 },
    (_, i) =>
      `<svg class="star" viewBox="0 0 24 24" fill="${i < Math.floor(rating) ? 'currentColor' : 'none'}" stroke="currentColor" stroke-width="2" style="width:${size}px;height:${size}px;color:var(--warning);"><polygon points="12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"/></svg>`,
  ).join('');
}

export function productCardHtml(p: Product, options: { actions?: boolean } = {}): string {
  const compare = p.compareAtPrice ? `<span class="price-compare">${formatPrice(p.compareAtPrice)}</span>` : '';
  const remove = options.actions
    ? `<button class="wishlist-remove" data-action="wishlist" data-id="${p.id}" aria-label="Remove from wishlist">&times;</button>`
    : '';
  const addButton = isSoldOut(p)
    ? `<button class="btn btn-primary btn-sm" style="width:100%;margin-top:0.75rem;" disabled>Sold out</button>`
    : `<button class="btn btn-primary btn-sm" style="width:100%;margin-top:0.75rem;" data-action="add-to-cart" data-id="${p.id}">Add to Cart</button>`;
  const add = options.actions ? addButton : '';
  return `
    <article class="product-card animate-fade-in-up">
      <a href="/products/${escapeHtml(p.slug)}" class="product-card-link">
        <div class="product-card-image">
          <img src="${escapeHtml(p.imageUrl)}" alt="${escapeHtml(p.name)}" data-hide-on-error>
          ${remove}
        </div>
        <div class="product-card-body">
          <span class="product-card-category">${escapeHtml(p.categoryName)}</span>
          <h3 class="product-card-name">${escapeHtml(p.name)}</h3>
          <div class="product-card-price">
            <span class="price">${formatPrice(p.price)}</span>
            ${compare}
          </div>
          ${add}
        </div>
      </a>
    </article>`;
}

// The API refuses both.
export function isSoldOut(p: Pick<Product, 'inStock' | 'stockCount'>): boolean {
  return !p.inStock || p.stockCount === 0;
}

export function quickViewHtml(p: Product): string {
  const tags = p.tags
    .split(',')
    .filter(Boolean)
    .map((t) => `<span class="badge badge-${escapeHtml(t)}">${escapeHtml(t)}</span>`)
    .join('');
  const add = isSoldOut(p)
    ? `<button class="btn btn-primary btn-lg" disabled>Sold out</button>`
    : `<button class="btn btn-primary btn-lg" data-action="add-to-cart" data-id="${p.id}">Add to Cart</button>`;
  return `
      <div class="quick-view-grid">
        <div class="quick-view-image">
          <img src="${escapeHtml(p.imageUrl)}" alt="${escapeHtml(p.name)}" data-hide-on-error>
        </div>
        <div class="quick-view-details">
          <span class="quick-view-category">${escapeHtml(p.categoryName)}</span>
          <h2 class="quick-view-name">${escapeHtml(p.name)}</h2>
          <div class="quick-view-rating">${starsHtml(p.rating)} <span style="color:var(--text-muted);font-size:0.85rem;">(${p.reviewCount} reviews)</span></div>
          <div class="quick-view-price">
            <span class="price" style="font-size:1.5rem;">${formatPrice(p.price)}</span>
            ${p.compareAtPrice ? `<span class="price-compare">${formatPrice(p.compareAtPrice)}</span>` : ''}
          </div>
          <p class="quick-view-desc">${escapeHtml(p.description)}</p>
          <div class="quick-view-buttons">
            ${add}
            <a href="/products/${escapeHtml(p.slug)}" class="btn btn-secondary btn-lg">View Details</a>
          </div>
          <div class="quick-view-meta">
            ${isSoldOut(p) ? '<span style="color:var(--danger);">Out of Stock</span>' : '<span style="color:var(--success);">&#x2713; In Stock</span>'}
            ${tags}
          </div>
        </div>
      </div>`;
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
