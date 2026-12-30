import { expect, test, type Page } from '@playwright/test';

// Scripts attach their listeners after load; wait for the network to settle before clicking.
const open = (page: Page, path: string) => page.goto(path, { waitUntil: 'networkidle' });

async function loginAsAdmin(page: Page) {
  await open(page, '/login');
  await page.getByLabel('Email').fill('admin@shop.test');
  await page.getByLabel('Password').fill('test-only-admin-password');
  await page.getByRole('button', { name: 'Log in' }).click();
  await expect(page).toHaveURL('/account');
}

test('an admin creates, edits and deletes a category', async ({ page }) => {
  const name = `E2E Lamps ${Date.now()}`;
  const row = page.getByRole('row', { name });
  await loginAsAdmin(page);
  await open(page, '/admin/categories');

  await page.getByLabel('Name').fill(name);
  await page.getByLabel('Description').fill('Lamps for the browser test');
  await page.getByRole('radio', { name: 'home' }).check();
  await page.getByRole('button', { name: 'Create category' }).click();
  await expect(row.getByRole('img', { name: 'home' })).toBeVisible();

  await row.getByRole('link', { name: 'Edit' }).click();
  await expect(page.getByLabel('Name')).toHaveValue(name);
  await expect(page.getByLabel('Description')).toHaveValue('Lamps for the browser test');
  await expect(page.getByRole('radio', { name: 'home' })).toBeChecked();
  await page.getByLabel('Name').fill(`${name} edited`);
  await page.getByRole('radio', { name: 'zap' }).check();
  await page.getByRole('button', { name: 'Save changes' }).click();
  await expect(row).toContainText(`${name} edited`);
  await expect(row.getByRole('img', { name: 'zap' })).toBeVisible();

  await open(page, '/admin/categories');
  page.once('dialog', (dialog) => dialog.accept());
  await row.getByRole('button', { name: 'Delete' }).click();
  await expect(row).toHaveCount(0);
});

test('deleting a category with products shows the error and keeps the values', async ({ page }) => {
  await loginAsAdmin(page);
  await open(page, '/admin/categories');
  await page.getByLabel('Description').fill('keep me');
  const row = page.getByRole('row', { name: 'category-a' });
  page.once('dialog', (dialog) => dialog.accept());
  await row.getByRole('button', { name: 'Delete' }).click();
  await expect(page.getByRole('alert')).toHaveText('Cannot delete category with products. Remove products first.');
  await expect(page.getByLabel('Description')).toHaveValue('keep me');
  await expect(row).toBeVisible();
});

test('a customer gets 403', async ({ page }) => {
  await open(page, '/register');
  await page.getByLabel('Email').fill(`e2e-customer-${Date.now()}@shop.test`);
  await page.getByLabel('Password').fill('a long test password');
  await page.getByRole('button', { name: 'Create account' }).click();
  await expect(page).toHaveURL('/account');
  const response = await page.goto('/admin/categories');
  expect(response?.status()).toBe(403);
});

test('a visitor is sent to the login', async ({ page }) => {
  await page.goto('/admin/categories');
  await expect(page).toHaveURL('/login');
});
