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

test('two products added quickly by a new visitor are both in the cart', async ({ page }) => {
  await open(page, '/products');
  const buttons = page.locator('[data-action="add-to-cart"]');
  expect(await buttons.count()).toBeGreaterThan(1);
  let first = true;
  await page.route('**/api/cart', async (route) => {
    if (route.request().method() === 'POST' && first) {
      first = false;
      await new Promise((resolve) => setTimeout(resolve, 1000));
    }
    await route.continue();
  });
  await buttons.nth(0).click();
  await buttons.nth(1).click();
  await expect(page.locator('#cart-badge')).toHaveText('2');
  await open(page, '/cart');
  await expect(page.locator('.cart-product-name')).toHaveCount(2);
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
