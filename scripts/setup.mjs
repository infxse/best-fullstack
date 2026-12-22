#!/usr/bin/env node
import { readFileSync, writeFileSync } from 'fs';
import { createInterface } from 'readline';
import { fileURLToPath } from 'url';
import { dirname, join } from 'path';

const __dirname = dirname(fileURLToPath(import.meta.url));
const configPath = join(__dirname, '..', 'web', 'src', 'lib', 'shop.config.ts');

const rl = createInterface({ input: process.stdin, output: process.stdout });
const ask = (q) => new Promise(resolve => rl.question(q, resolve));

console.log('\n🛍️  Shop Setup Wizard\n');
console.log('Answer a few questions to rebrand the shop.\n');
console.log('Press Enter to keep the default value shown in [brackets].\n');

const name = (await ask('Shop name [VØLT]: ')).trim() || 'VØLT';
const tagline = (await ask('Tagline [Discover Products That Inspire.]: ')).trim() || 'Discover Products That Inspire.';
const description = (await ask('Description [Curated selection of premium products...]: ')).trim() || 'Curated selection of premium products from the world\'s finest brands.';
const badge = (await ask('Badge text [New Collection 2027]: ')).trim() || 'New Collection 2027';

const currencies = { '1': 'USD', '2': 'EUR', '3': 'GBP', '4': 'CHF', '5': 'JPY' };
const symbols = { 'USD': '$', 'EUR': '€', 'GBP': '£', 'CHF': 'CHF', 'JPY': '¥' };
const locales = { 'USD': 'en-US', 'EUR': 'de-DE', 'GBP': 'en-GB', 'CHF': 'de-CH', 'JPY': 'ja-JP' };
console.log('\nCurrency: 1) USD  2) EUR  3) GBP  4) CHF  5) JPY');
const currChoice = (await ask('Pick [1]: ')).trim() || '1';
const currency = currencies[currChoice] || 'USD';

const heroHeading = (await ask(`\nHero heading [Discover Products]: `)).trim() || 'Discover Products';
const heroAccent = (await ask('Hero heading accent [That Inspire.]: ')).trim() || 'That Inspire.';

rl.close();

let config = readFileSync(configPath, 'utf-8');

// Match the whole line, so the quote style of the config does not matter
const replacements = [
  [/name:\s.*,$/m, `name: ${JSON.stringify(name)},`],
  [/tagline:\s.*,$/m, `tagline: ${JSON.stringify(tagline)},`],
  [/description:\s.*,$/m, `description: ${JSON.stringify(description)},`],
  [/badge:\s.*,$/m, `badge: ${JSON.stringify(badge)},`],
  [
    /currency:\s.*,$/m,
    `currency: { code: "${currency}", symbol: "${symbols[currency]}", locale: "${locales[currency]}" },`,
  ],
  [/heading:\s.*,$/m, `heading: ${JSON.stringify(heroHeading)},`],
  [/headingAccent:\s.*,$/m, `headingAccent: ${JSON.stringify(heroAccent)},`],
];

for (const [pattern, replacement] of replacements) {
  if (!pattern.test(config)) throw new Error(`No line in shop.config.ts matches ${pattern}`);
  config = config.replace(pattern, () => replacement);
}

writeFileSync(configPath, config, 'utf-8');

console.log(`\n✅ Shop configured as "${name}"`);
console.log(`   Currency: ${currency} (${symbols[currency]})`);
console.log(`   Config: web/src/lib/shop.config.ts`);
console.log(`\n📸 Next steps:`);
console.log(`   1. Add product images to web/public/images/products/`);
console.log(`   2. Edit api/Data/SeedData.cs with your products`);
console.log(`   3. Delete api/shop.db and restart the API`);
console.log(`   4. Or use the API endpoints to manage products at runtime`);
console.log(`   5. Run "just format" to format the changed config\n`);
