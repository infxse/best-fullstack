import type { PaginatedResult, Product } from '../lib/api.ts';
import { escapeHtml } from '../lib/html.ts';
import { formatPrice } from '../lib/shop.config.ts';

const byId = (id: string) => document.getElementById(id);

export function openSearch() {
  const overlay = byId('search-overlay');
  if (!overlay) return;
  overlay.style.display = 'block';
  byId('search-input')?.focus();
}

export function closeSearch() {
  const overlay = byId('search-overlay');
  const results = byId('search-results');
  const input = byId('search-input') as HTMLInputElement | null;
  if (overlay) overlay.style.display = 'none';
  if (results) results.style.display = 'none';
  if (input) input.value = '';
}

export function setMobileMenu(open: boolean) {
  const menu = byId('mobile-menu');
  const backdrop = byId('mobile-menu-backdrop');
  if (menu) menu.style.transform = open ? 'translateX(0)' : 'translateX(-100%)';
  if (backdrop) backdrop.style.display = open ? 'block' : 'none';
  document.body.style.overflow = open ? 'hidden' : '';
}

let timeout: ReturnType<typeof setTimeout>;

export function liveSearch(value: string) {
  const results = byId('search-results');
  if (!results) return;
  const query = value.trim();
  clearTimeout(timeout);
  if (query.length < 2) {
    results.style.display = 'none';
    return;
  }
  timeout = setTimeout(async () => {
    const res = await fetch(`/api/products?search=${encodeURIComponent(query)}&pageSize=5`).catch(() => null);
    if (!res?.ok) return;
    const data: PaginatedResult<Product> = await res.json();
    results.innerHTML =
      data.items.length === 0
        ? `<div class="search-no-results">No products found for "${escapeHtml(query)}"</div>`
        : data.items
            .map(
              (p) => `
          <a href="/products/${escapeHtml(p.slug)}" class="search-result-item">
            <div class="search-result-thumb"><img src="${escapeHtml(p.imageUrl)}" alt="${escapeHtml(p.name)}" loading="lazy" data-hide-on-error></div>
            <div class="search-result-info">
              <span class="search-result-name">${escapeHtml(p.name)}</span>
              <span class="search-result-category">${escapeHtml(p.categoryName)}</span>
            </div>
            <span class="search-result-price">${formatPrice(p.price)}</span>
          </a>`,
            )
            .join('') +
          `<a href="/products?search=${encodeURIComponent(query)}" class="search-view-all">View all results &rarr;</a>`;
    results.style.display = 'block';
  }, 250);
}
