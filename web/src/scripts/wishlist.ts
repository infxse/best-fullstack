import { toast } from './toast.ts';

export function getWishlist(): number[] {
  try {
    return JSON.parse(localStorage.getItem('wishlist') || '[]');
  } catch {
    return [];
  }
}

// Updates the badge and every heart button on the page.
export function syncWishlist() {
  const list = getWishlist();
  const badge = document.getElementById('wishlist-badge');
  if (badge) {
    badge.textContent = String(list.length);
    badge.style.display = list.length > 0 ? 'flex' : 'none';
  }
  document.querySelectorAll('[data-wishlist-id]').forEach((el) => {
    el.classList.toggle('wishlisted', list.includes(Number(el.getAttribute('data-wishlist-id'))));
  });
}

export function toggleWishlist(productId: number) {
  const list = getWishlist();
  const next = list.includes(productId) ? list.filter((id) => id !== productId) : [...list, productId];
  localStorage.setItem('wishlist', JSON.stringify(next));
  toast(next.includes(productId) ? 'Added to wishlist!' : 'Removed from wishlist');
  syncWishlist();
  document.dispatchEvent(new CustomEvent('wishlist:changed'));
}
