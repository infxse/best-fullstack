import { expect, test, type Page } from '@playwright/test';
import { formatPrice } from '../src/lib/shop.config.ts';

// Scripts attach their listeners after load; wait for the network to settle before clicking.
const open = (page: Page, path: string) => page.goto(path, { waitUntil: 'networkidle' });

async function loginAsAdmin(page: Page) {
  await open(page, '/login');
  await page.getByLabel('Email').fill('admin@shop.test');
  await page.getByLabel('Password').fill('test-only-admin-password');
  await page.getByRole('button', { name: 'Log in' }).click();
  await expect(page).toHaveURL('/account');
}

test('an admin creates, edits and deletes a product', async ({ page }) => {
  const name = `E2E Lamp ${Date.now()}`;
  await loginAsAdmin(page);
  await open(page, '/admin/products?pageSize=100');

  await page.getByLabel('Name').fill(name);
  await page.getByLabel('Description').fill('A lamp for the browser test');
  await page.getByLabel('Price', { exact: true }).fill('20');
  await page.getByLabel('Compare-at price').fill('30');
  await page.getByRole('button', { name: 'Create product' }).click();
  await expect(page.getByRole('row', { name })).toContainText(formatPrice(20));

  await page.getByRole('row', { name }).getByRole('link', { name: 'Edit' }).click();
  await expect(page.getByLabel('Compare-at price')).toHaveValue('30');
  await page.getByLabel('Price', { exact: true }).fill('25');
  await page.getByLabel('Compare-at price').fill('');
  await page.getByRole('button', { name: 'Save changes' }).click();
  await expect(page.getByRole('row', { name })).toContainText(formatPrice(25));

  // The sale price is gone.
  await page.getByRole('row', { name }).getByRole('link', { name: 'Edit' }).click();
  await expect(page.getByLabel('Compare-at price')).toHaveValue('');

  await open(page, '/admin/products?pageSize=100');
  page.once('dialog', (dialog) => dialog.accept());
  await page.getByRole('row', { name }).getByRole('button', { name: 'Delete' }).click();
  await expect(page.getByRole('row', { name })).toHaveCount(0);
});

test('an error from the API is shown and the values stay', async ({ page }) => {
  await loginAsAdmin(page);
  await open(page, '/admin/products');
  await page.getByLabel('Name').fill('E2E Invalid');
  await page.getByLabel('Description').fill('keep me');
  // Drop the browser limit so the API's own validation answers.
  await page.getByLabel('Price', { exact: true }).evaluate((el: HTMLInputElement) => el.removeAttribute('max'));
  await page.getByLabel('Price', { exact: true }).fill('2000000');
  await page.getByRole('button', { name: 'Create product' }).click();
  await expect(page.getByRole('alert')).not.toBeEmpty();
  await expect(page.getByLabel('Description')).toHaveValue('keep me');
});

test('a customer gets 403', async ({ page }) => {
  await open(page, '/register');
  await page.getByLabel('Email').fill(`e2e-customer-${Date.now()}@shop.test`);
  await page.getByLabel('Password').fill('a long test password');
  await page.getByRole('button', { name: 'Create account' }).click();
  await expect(page).toHaveURL('/account');
  const response = await page.goto('/admin/products');
  expect(response?.status()).toBe(403);
});

test('a visitor is sent to the login', async ({ page }) => {
  await page.goto('/admin/products');
  await expect(page).toHaveURL('/login');
});
