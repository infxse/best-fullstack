import { test } from 'node:test';
import assert from 'node:assert/strict';
import { escapeHtml, productCardHtml, cartItemHtml, quickViewHtml, starsHtml } from '../src/lib/html.ts';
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

test('quick view offers Add to Cart only for products in stock', () => {
  const product = { id: 1, name: 'Mug', slug: 'mug', imageUrl: '', categoryName: 'Home', description: '', tags: '' };
  const inStock = quickViewHtml({ ...product, inStock: true } as never);
  assert.ok(inStock.includes('data-action="add-to-cart"'));
  assert.ok(inStock.includes('Add to Cart'));
  const soldOut = quickViewHtml({ ...product, inStock: false } as never);
  assert.ok(!soldOut.includes('add-to-cart'));
  assert.ok(soldOut.includes('disabled>Sold out</button>'));
  assert.equal(quickViewHtml({ ...product, inStock: true, stockCount: 0 } as never), soldOut);
});

test('product card offers Add to Cart only for products in stock', () => {
  const product = {
    id: 1,
    name: 'Mug',
    slug: 'mug',
    imageUrl: '',
    categoryName: 'Home',
    price: 5,
    compareAtPrice: null,
  };
  const inStock = productCardHtml({ ...product, inStock: true, stockCount: 3 } as never, { actions: true });
  assert.ok(inStock.includes('data-action="add-to-cart"'));
  const soldOut = productCardHtml({ ...product, inStock: false } as never, { actions: true });
  assert.ok(!soldOut.includes('add-to-cart'));
  assert.ok(soldOut.includes('disabled>Sold out</button>'));
  assert.equal(productCardHtml({ ...product, inStock: true, stockCount: 0 } as never, { actions: true }), soldOut);
});

test('starsHtml draws five stars and fills the whole ones', () => {
  const filled = (html: string) => html.split('fill="currentColor"').length - 1;
  for (const [rating, count] of [
    [0, 0],
    [3.7, 3],
    [5, 5],
  ]) {
    const html = starsHtml(rating);
    assert.equal(html.split('<svg').length - 1, 5);
    assert.equal(filled(html), count);
  }
  assert.ok(starsHtml(4, 14).includes('width:14px;height:14px;'));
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
