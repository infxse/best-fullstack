import { mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { defineConfig } from '@playwright/test';

// A fresh database per run, so tests never touch api/shop.db.
const data = mkdtempSync(join(tmpdir(), 'shop-e2e-'));

export default defineConfig({
  testDir: 'e2e',
  forbidOnly: !!process.env.CI,
  use: { baseURL: 'http://localhost:4321', trace: 'retain-on-failure' },
  // The dev server, because only it proxies /api to the API.
  webServer: [
    {
      command: 'dotnet run --project ../api --no-launch-profile',
      url: 'http://localhost:5000/api/health',
      timeout: 120_000,
      env: {
        ASPNETCORE_ENVIRONMENT: 'Development',
        ASPNETCORE_URLS: 'http://localhost:5000',
        ConnectionStrings__Shop: `Data Source=${join(data, 'shop.db')}`,
        Admin__Email: 'admin@shop.test',
        Admin__Password: 'test-only-admin-password',
      },
    },
    { command: 'npm run dev', url: 'http://localhost:4321' },
  ],
});
