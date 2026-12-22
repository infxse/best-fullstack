// @ts-check
import { defineConfig } from 'astro/config';

import node from '@astrojs/node';

export default defineConfig({
  server: { port: 4321 },

  vite: {
    server: {
      proxy: {
        '/api': 'http://localhost:5000',
      },
    },
  },

  adapter: node({
    mode: 'standalone',
  }),
});
