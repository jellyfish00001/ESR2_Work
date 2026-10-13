/**
 * 依案例編號／群組／規格章節執行已有腳本的案例
 *   npm run test:case -- ISS-03 APV-07
 *   npm run test:case -- --group 04-issue-save-submit
 *   npm run test:case -- --spec 簽核流程          （規格出處含關鍵字）
 *   npm run test:smoke                            （備註含 SMOKE 的案例）
 * 其餘參數放在 `--` 之後會原樣傳給 playwright test；加 --no-preflight 可略過開測前檢查
 */
import { spawnSync } from 'child_process';
import path from 'path';
import { createRequire } from 'module';

const require = createRequire(import.meta.url);
const { ROOT, loadCases } = require('./lib/plan-parser.cjs');
const cli = path.join(ROOT, 'node_modules', '@playwright', 'test', 'cli.js');

const args = process.argv.slice(2);
const sep = args.indexOf('--');
const own = sep < 0 ? args : args.slice(0, sep);
const pass = sep < 0 ? [] : args.slice(sep + 1);

const ids = [];
let group = '';
let spec = '';
let smoke = false;
let preflight = true;
for (let i = 0; i < own.length; i++) {
  const a = own[i];
  if (a === '--group') group = own[++i];
  else if (a === '--spec') spec = own[++i];
  else if (a === '--smoke') smoke = true;
  else if (a === '--no-preflight') preflight = false;
  else ids.push(a);
}

const esc = (s) => s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
const picked = loadCases().filter(
  (c) =>
    c.status === 'scripted' &&
    ((ids.length && ids.includes(c.id)) ||
      (group && c.group === group) ||
      (spec && c.spec.includes(spec)) ||
      (smoke && /SMOKE/i.test(c.note))),
);
if (!picked.length) {
  console.error('沒有符合條件且狀態為 scripted 的案例（draft／approved 尚無腳本）');
  process.exit(2);
}
console.log(`執行 ${picked.length} 個案例：${picked.map((c) => c.id).join(', ')}`);

if (preflight) {
  const r = spawnSync(process.execPath, [path.join(ROOT, 'scripts', 'preflight.mjs')], { cwd: ROOT, stdio: 'inherit' });
  if (r.status !== 0) process.exit(r.status ?? 2);
}

const parts = picked.flatMap((c) => [esc(`[${c.id}]`), ...c.scripts.map(esc)]);
const r = spawnSync(process.execPath, [cli, 'test', '--project=chromium', '--grep', parts.join('|'), ...pass], {
  cwd: ROOT,
  stdio: 'inherit',
  env: process.env,
});
process.exit(r.status ?? 1);
