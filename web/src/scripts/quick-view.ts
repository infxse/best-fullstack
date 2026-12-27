import type { Product } from '../lib/api.ts';
import { quickViewHtml } from '../lib/html.ts';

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
    content.innerHTML = quickViewHtml(p);
  } catch {
    content.innerHTML = '<div class="quick-view-loading"><p>Could not load product</p></div>';
  }
}
