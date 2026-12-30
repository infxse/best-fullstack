// Global behaviour. Listeners sit on document, so they survive page transitions
// and also cover markup that is added later.
import { cartItemHtml } from '../lib/html.ts';
import { formatPrice } from '../lib/shop.config.ts';
import { addToCart, cart, loadCart, setQuantity } from './cart.ts';
import { crossFade, flyToCart, pop } from './motion.ts';
import { closeSearch, liveSearch, openSearch, setMobileMenu } from './navbar.ts';
import { closeQuickView, quickView } from './quick-view.ts';
import { toast } from './toast.ts';
import { syncWishlist, toggleWishlist } from './wishlist.ts';

let emptyCartHtml = '';
let shownCount = 0;

function setCartDrawer(open: boolean) {
  const drawer = document.getElementById('cart-drawer');
  const backdrop = document.getElementById('cart-drawer-backdrop');
  if (drawer) drawer.style.transform = open ? 'translateX(0)' : 'translateX(100%)';
  if (backdrop) backdrop.style.display = open ? 'block' : 'none';
  document.body.style.overflow = open ? 'hidden' : '';
}

function renderCart() {
  const badge = document.getElementById('cart-badge');
  if (badge) {
    badge.textContent = String(cart.count);
    badge.style.display = cart.count > 0 ? 'flex' : 'none';
    if (cart.count > shownCount) pop(badge);
    shownCount = cart.count;
  }
  const items = document.getElementById('cart-items');
  const footer = document.getElementById('cart-footer');
  const total = document.getElementById('cart-total-price');
  if (!items) return;
  emptyCartHtml ||= items.innerHTML;
  items.innerHTML = cart.items.length ? cart.items.map(cartItemHtml).join('') : emptyCartHtml;
  if (footer) footer.style.display = cart.items.length ? 'block' : 'none';
  if (total) total.textContent = formatPrice(cart.total);
}

function toggleTheme() {
  const root = document.documentElement;
  const current = root.dataset.theme ?? (matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light');
  const next = current === 'dark' ? 'light' : 'dark';
  crossFade(() => (root.dataset.theme = next));
  try {
    localStorage.setItem('theme', next);
  } catch {
    // Storage can be blocked; the theme then lasts until the next page.
  }
}

async function share() {
  if (navigator.share) {
    await navigator.share({ title: document.title, url: location.href }).catch(() => {});
  } else {
    await navigator.clipboard.writeText(location.href);
    toast('Link copied to clipboard!');
  }
}

// Typed values can be empty, fractional or out of range, so the field is corrected before it is used.
function readQuantity(id: string, step = 0): number {
  const input = document.getElementById(id) as HTMLInputElement | null;
  if (!input) return 1;
  const quantity = Math.min(Math.max(Math.trunc(Number(input.value)) + step, 1), Number(input.max) || 99);
  input.value = String(quantity);
  return quantity;
}

const actions: Record<string, (el: HTMLElement) => void> = {
  'add-to-cart': (el) => {
    flyToCart(el);
    addToCart(Number(el.dataset.id), el.dataset.quantityFrom ? readQuantity(el.dataset.quantityFrom) : 1);
    closeQuickView();
  },
  'cart-set': (el) => setQuantity(Number(el.dataset.id), Number(el.dataset.quantity)),
  'cart-open': () => setCartDrawer(true),
  'cart-close': () => setCartDrawer(false),
  wishlist: (el) => {
    toggleWishlist(Number(el.dataset.id));
    pop(el.querySelector('svg'));
  },
  'quick-view': (el) => quickView(el.dataset.slug!),
  'quick-view-close': closeQuickView,
  'search-open': openSearch,
  'search-close': closeSearch,
  'menu-open': () => setMobileMenu(true),
  'menu-close': () => setMobileMenu(false),
  'qty-step': (el) => {
    readQuantity('qty-input', Number(el.dataset.step));
  },
  share,
  'theme-toggle': toggleTheme,
  'back-to-top': () => window.scrollTo({ top: 0, behavior: 'smooth' }),
};

document.addEventListener(
  'click',
  (event) => {
    const el = (event.target as Element).closest<HTMLElement>('[data-action]');
    if (!el) return;
    // Buttons inside a product card must not follow the card's link.
    event.preventDefault();
    actions[el.dataset.action!]?.(el);
  },
  true,
); // capture: run before the page-transition router sees the link

document.addEventListener('input', (event) => {
  const el = event.target as HTMLInputElement;
  if (el.id === 'search-input') liveSearch(el.value);
});

document.addEventListener('keydown', (event) => {
  if (event.key === 'Escape') {
    closeQuickView();
    closeSearch();
  }
  if (event.key === 'k' && (event.metaKey || event.ctrlKey)) {
    event.preventDefault();
    openSearch();
  }
});

// "error" does not bubble, so catch it on the way down.
document.addEventListener(
  'error',
  (event) => {
    const el = event.target as HTMLElement;
    if (el.matches?.('[data-hide-on-error]')) el.style.display = 'none';
  },
  true,
);

window.addEventListener('scroll', () => {
  const button = document.getElementById('back-to-top');
  if (button) button.style.display = window.scrollY > 400 ? 'flex' : 'none';
});

document.addEventListener('cart:changed', renderCart);

// Also fires on the first load.
document.addEventListener('astro:page-load', () => {
  document.body.style.overflow = '';
  emptyCartHtml = '';
  syncWishlist();
  if (localStorage.getItem('cartId')) loadCart();
});
