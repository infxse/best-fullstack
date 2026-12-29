#!/usr/bin/env node
import { readFileSync, writeFileSync } from 'fs';
import { createInterface } from 'readline';
import { fileURLToPath, pathToFileURL } from 'url';
import { dirname, join } from 'path';

const __dirname = dirname(fileURLToPath(import.meta.url));
const configPath = join(__dirname, '..', 'web', 'src', 'lib', 'shop.config.ts');
const templates = { 1: 'protein-shop', 2: 'music-shop', 3: 'fashion-shop' };

// Read lines one by one, so piped input is not lost between questions
const rl = createInterface({ input: process.stdin, output: process.stdout });
const lines = rl[Symbol.asyncIterator]();
const ask = async (q) => {
  process.stdout.write(q);
  const { value } = await lines.next();
  if (value === undefined) process.stdout.write('\n');
  return value ?? '';
};

console.log('\n🛍️  Shop Setup Wizard\n');

console.log('Template: 0) keep the current config  1) protein  2) music  3) fashion');
const templateChoice = (await ask('Pick [0]: ')).trim() || '0';
if (templateChoice !== '0') {
  if (!templates[templateChoice]) throw new Error(`Unknown template "${templateChoice}"`);
  const example = readFileSync(join(__dirname, 'examples', `${templates[templateChoice]}.ts`), 'utf-8');
  writeFileSync(configPath, example.replace(/^\/\/ Applied by .*\n/m, ''), 'utf-8');
}

const { shop } = await import(pathToFileURL(configPath).href);

console.log('\nAnswer a few questions to rebrand the shop.\n');
console.log('Press Enter to keep the current value shown in [brackets].\n');

const short = (text) => (text.length > 40 ? `${text.slice(0, 40)}...` : text);
const askText = async (label, current) => (await ask(`${label} [${short(current)}]: `)).trim() || current;

const name = await askText('Shop name', shop.name);
const tagline = await askText('Tagline', shop.tagline);
const description = await askText('Description', shop.description);
const badge = await askText('Badge text', shop.badge);

const currencies = { 1: 'USD', 2: 'EUR', 3: 'GBP', 4: 'CHF', 5: 'JPY' };
const symbols = { USD: '$', EUR: '€', GBP: '£', CHF: 'CHF', JPY: '¥' };
const locales = { USD: 'en-US', EUR: 'de-DE', GBP: 'en-GB', CHF: 'de-CH', JPY: 'ja-JP' };
console.log('\nCurrency: 1) USD  2) EUR  3) GBP  4) CHF  5) JPY');
const currentChoice = Object.keys(currencies).find((key) => currencies[key] === shop.currency.code);
const currChoice = (await ask(`Pick [${currentChoice ?? shop.currency.code}]: `)).trim() || currentChoice;
// A currency outside the list stays as it is on Enter
const currency = currencies[currChoice] || shop.currency.code;
const currencyConfig = currencies[currChoice]
  ? { code: currency, symbol: symbols[currency], locale: locales[currency] }
  : shop.currency;

const heroHeading = await askText('\nHero heading', shop.hero.heading);
const heroAccent = await askText('Hero heading accent', shop.hero.headingAccent);

rl.close();

let config = readFileSync(configPath, 'utf-8');

// Match the whole line, so the quote style of the config does not matter.
// Only values that changed are written, so Enter leaves the file as it is.
const replacements = [
  [name !== shop.name, /name:\s.*,$/m, `name: ${JSON.stringify(name)},`],
  [tagline !== shop.tagline, /tagline:\s.*,$/m, `tagline: ${JSON.stringify(tagline)},`],
  [description !== shop.description, /description:\s.*,$/m, `description: ${JSON.stringify(description)},`],
  [badge !== shop.badge, /badge:\s.*,$/m, `badge: ${JSON.stringify(badge)},`],
  [
    currencyConfig.code !== shop.currency.code,
    /currency:\s.*,$/m,
    `currency: { code: "${currencyConfig.code}", symbol: "${currencyConfig.symbol}", locale: "${currencyConfig.locale}" },`,
  ],
  [heroHeading !== shop.hero.heading, /heading:\s.*,$/m, `heading: ${JSON.stringify(heroHeading)},`],
  [heroAccent !== shop.hero.headingAccent, /headingAccent:\s.*,$/m, `headingAccent: ${JSON.stringify(heroAccent)},`],
];

for (const [changed, pattern, replacement] of replacements) {
  if (!changed) continue;
  if (!pattern.test(config)) throw new Error(`No line in shop.config.ts matches ${pattern}`);
  config = config.replace(pattern, () => replacement);
}

writeFileSync(configPath, config, 'utf-8');

console.log(`\n✅ Shop configured as "${name}"`);
console.log(`   Currency: ${currency} (${currencyConfig.symbol})`);
console.log(`   Config: web/src/lib/shop.config.ts`);
console.log(`\n📸 Next steps:`);
console.log(`   1. Add product images to web/public/images/products/`);
console.log(`   2. Edit api/Data/SeedData.cs with your products`);
console.log(`   3. Delete api/shop.db and restart the API`);
console.log(`   4. Or use the API endpoints to manage products at runtime`);
console.log(`   5. Run "just format" to format the changed config\n`);
