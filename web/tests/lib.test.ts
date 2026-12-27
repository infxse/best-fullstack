import { test } from 'node:test';
import assert from 'node:assert/strict';
import { escapeHtml, productCardHtml, cartItemHtml } from '../src/lib/html.ts';
import { shippingFee, shop } from '../src/lib/shop.config.ts';
import { productsUrl } from '../src/lib/urls.ts';

const evil = '"><img src=x onerror=alert(1)>';

test('escapeHtml neutralizes markup', () => {
  assert.equal(escapeHtml(evil), '&quot;&gt;&lt;img src=x onerror=alert(1)&gt;');
});

test('product and cart markup escape API data', () => {
  const product = { id: 1, name: evil, slug: evil, imageUrl: evil, categoryName: evil, price: 5, compareAtPrice: null };
  const html =
    productCardHtml(product as never, { actions: true }) +
    cartItemHtml({ productId: 1, name: evil, imageUrl: evil, price: 5, quantity: 2 });
  assert.ok(!html.includes('<img src=x'));
});

test('productsUrl keeps filters and resets the page', () => {
  const current = new URLSearchParams('search=mug&page=3&minPrice=5');
  assert.equal(productsUrl(current, { sort: 'rating' }), '/products?search=mug&minPrice=5&sort=rating');
  assert.equal(productsUrl(current, { page: '4' }), '/products?search=mug&page=4&minPrice=5');
  assert.equal(productsUrl(new URLSearchParams('tag=new'), { tag: '' }), '/products');
});

test('shipping is free from the limit on', () => {
  const { freeFrom, fee } = shop.shipping;
  assert.equal(shippingFee(freeFrom - 0.01), fee);
  assert.equal(shippingFee(freeFrom), 0);
});
