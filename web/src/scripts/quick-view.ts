import type { Product } from '../lib/api.ts';
import { escapeHtml, starsHtml } from '../lib/html.ts';
import { formatPrice } from '../lib/shop.config.ts';

export function closeQuickView() {
  const modal = document.getElementById('quick-view-modal');
  const backdrop = document.getElementById('quick-view-backdrop');
  if (modal) modal.style.display = 'none';
  if (backdrop) backdrop.style.display = 'none';
  document.body.style.overflow = '';
}

export async function quickView(slug: string) {
  const modal = document.getElementById('quick-view-modal');
  const backdrop = document.getElementById('quick-view-backdrop');
  const content = document.getElementById('quick-view-content');
  if (!modal || !backdrop || !content) return;

  content.innerHTML = '<div class="quick-view-loading"><div class="spinner"></div></div>';
  modal.style.display = 'block';
  backdrop.style.display = 'block';
  document.body.style.overflow = 'hidden';

  try {
    const res = await fetch(`/api/products/${encodeURIComponent(slug)}`);
    if (!res.ok) throw new Error();
    const p: Product = await res.json();
    const tags = p.tags
      .split(',')
      .filter(Boolean)
      .map((t) => `<span class="badge badge-${escapeHtml(t)}">${escapeHtml(t)}</span>`)
      .join('');

    content.innerHTML = `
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
            <button class="btn btn-primary btn-lg" data-action="add-to-cart" data-id="${p.id}">Add to Cart</button>
            <a href="/products/${escapeHtml(p.slug)}" class="btn btn-secondary btn-lg">View Details</a>
          </div>
          <div class="quick-view-meta">
            ${p.inStock ? '<span style="color:var(--success);">&#x2713; In Stock</span>' : '<span style="color:var(--danger);">Out of Stock</span>'}
            ${tags}
          </div>
        </div>
      </div>`;
  } catch {
    content.innerHTML = '<div class="quick-view-loading"><p>Could not load product</p></div>';
  }
}
