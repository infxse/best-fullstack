import type { CartResponse } from '../lib/api.ts';
import { toast } from './toast.ts';

// The one place that talks to the cart API. Views listen for "cart:changed".
export let cart: CartResponse = { cartId: '', items: [], total: 0, count: 0 };

// Requests run one after the other, so each one reads the cart id stored by the previous one.
let queue: Promise<unknown> = Promise.resolve();

function request(path: string, method = 'GET', body?: unknown): Promise<boolean> {
  const result = queue.then(() => send(path, method, body));
  queue = result;
  return result;
}

async function send(path: string, method: string, body?: unknown): Promise<boolean> {
  const headers: Record<string, string> = { 'Content-Type': 'application/json' };
  const id = localStorage.getItem('cartId');
  if (id) headers['X-Cart-Id'] = id;
  try {
    const res = await fetch(`/api/cart${path}`, { method, headers, body: body ? JSON.stringify(body) : undefined });
    if (!res.ok) throw new Error((await res.json()).message ?? 'Cart update failed');
    cart = await res.json();
    localStorage.setItem('cartId', cart.cartId);
    document.dispatchEvent(new CustomEvent('cart:changed'));
    return true;
  } catch (error) {
    toast(error instanceof Error ? error.message : 'Cart update failed', 'error');
    return false;
  }
}

export const loadCart = () => request('');

export async function addToCart(productId: number, quantity = 1) {
  if (await request('', 'POST', { productId, quantity })) toast('Added to cart!');
}

export const setQuantity = (productId: number, quantity: number) =>
  quantity > 0 ? request(`/${productId}`, 'PUT', { quantity }) : request(`/${productId}`, 'DELETE');
