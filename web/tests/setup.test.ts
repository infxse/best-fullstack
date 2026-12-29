import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { cpSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { pathToFileURL } from 'node:url';
import * as current from '../src/lib/shop.config.ts';

const root = join(import.meta.dirname, '..', '..');
const templates = ['protein-shop', 'music-shop', 'fashion-shop'];

// Same layout as the repo, since the wizard finds the config relative to itself
function copyOfRepo() {
  const dir = mkdtempSync(join(tmpdir(), 'setup-'));
  cpSync(join(root, 'scripts'), join(dir, 'scripts'), { recursive: true });
  mkdirSync(join(dir, 'web', 'src', 'lib'), { recursive: true });
  cpSync(join(root, 'web', 'src', 'lib', 'shop.config.ts'), join(dir, 'web', 'src', 'lib', 'shop.config.ts'));
  return dir;
}

function runWizard(dir: string, answers: string[]) {
  const result = spawnSync('node', [join(dir, 'scripts', 'setup.mjs')], {
    input: answers.join('\n') + '\n',
    encoding: 'utf-8',
  });
  assert.equal(result.status, 0, result.stderr);
}

async function loadConfig(dir: string) {
  return import(pathToFileURL(join(dir, 'web', 'src', 'lib', 'shop.config.ts')).href + `?t=${Math.random()}`);
}

for (const name of templates) {
  test(`example ${name} has the exports and shop keys of shop.config.ts`, async () => {
    const example = await import(pathToFileURL(join(root, 'scripts', 'examples', `${name}.ts`)).href);
    assert.deepEqual(Object.keys(example).sort(), Object.keys(current).sort());
    assert.deepEqual(Object.keys(example.shop).sort(), Object.keys(current.shop).sort());
  });
}

test('choosing a template and pressing Enter gives that shop', async () => {
  for (const [index, name] of templates.entries()) {
    const dir = copyOfRepo();
    try {
      runWizard(dir, [String(index + 1)]);
      const example = await import(pathToFileURL(join(root, 'scripts', 'examples', `${name}.ts`)).href);
      const config = await loadConfig(dir);
      assert.deepEqual(config.shop, example.shop);
      assert.ok(!readFileSync(join(dir, 'web', 'src', 'lib', 'shop.config.ts'), 'utf-8').includes('Copy this content'));
    } finally {
      rmSync(dir, { recursive: true, force: true });
    }
  }
});

test('keeping the current config and pressing Enter changes no value', async () => {
  const dir = copyOfRepo();
  try {
    const file = join(dir, 'web', 'src', 'lib', 'shop.config.ts');
    // A customized shop, including a currency that is not in the wizard's list
    writeFileSync(
      file,
      readFileSync(file, 'utf-8')
        .replace('VØLT', 'MYSHOP')
        .replace("code: 'USD', symbol: '$', locale: 'en-US'", "code: 'SEK', symbol: 'kr', locale: 'sv-SE'"),
    );
    const before = (await loadConfig(dir)).shop;
    assert.equal(before.name, 'MYSHOP');
    runWizard(dir, []);
    assert.deepEqual((await loadConfig(dir)).shop, before);
  } finally {
    rmSync(dir, { recursive: true, force: true });
  }
});

test('answers replace the values of the chosen template', async () => {
  const dir = copyOfRepo();
  try {
    runWizard(dir, ['2', 'Tuned', '', '', '', '3']);
    const { shop } = await loadConfig(dir);
    assert.equal(shop.name, 'Tuned');
    assert.equal(shop.currency.code, 'GBP');
    assert.equal(shop.tagline, 'Gear That Speaks Volumes.');
  } finally {
    rmSync(dir, { recursive: true, force: true });
  }
});
