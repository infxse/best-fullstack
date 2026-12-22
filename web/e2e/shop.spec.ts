import { expect, test, type Page } from '@playwright/test';

// Scripts attach their listeners after load; wait for the network to settle before clicking.
const open = (page: Page, path: string) => page.goto(path, { waitUntil: 'networkidle' });

test('live search finds a product and opens it', async ({ page }) => {
  await open(page, '/');
  await page.getByRole('button', { name: 'Search' }).click();
  await page.getByPlaceholder('Search products...').fill('product two');
  await page.locator('.search-result-item').click();
  await expect(page.getByRole('heading', { level: 1 })).toHaveText('Sample Product Two');
});

test('an added product is in the cart', async ({ page }) => {
  await open(page, '/products/sample-product-two');
  await page.locator('#add-to-cart-btn').click();
  await expect(page.locator('#cart-badge')).toHaveText('1');
  await open(page, '/cart');
  await expect(page.locator('.cart-product-name')).toHaveText('Sample Product Two');
});

test('register, log out and log in again', async ({ page }) => {
  const email = `e2e-${Date.now()}@shop.test`;
  const password = 'a long test password';
  const submit = async (path: string, button: string) => {
    await open(page, path);
    await page.getByLabel('Email').fill(email);
    await page.getByLabel('Password').fill(password);
    await page.getByRole('button', { name: button }).click();
    await expect(page).toHaveURL('/account');
    await expect(page.getByText(email)).toBeVisible();
  };

  await submit('/register', 'Create account');
  await page.getByRole('button', { name: 'Log out' }).click();
  await expect(page).toHaveURL('/');
  await submit('/login', 'Log in');
});
