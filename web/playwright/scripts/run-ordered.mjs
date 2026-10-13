/**
 * 依依賴順序跑繳款 Playwright（避開檔名排序導致 ledger 尚未就緒就 skip）
 * 用法：
 *   node scripts/run-ordered.mjs              → 主鏈（預設）
 *   node scripts/run-ordered.mjs main
 *   node scripts/run-ordered.mjs rigorous
 *   node scripts/run-ordered.mjs all
 */
import { spawnSync } from 'child_process';
import path from 'path';
import { fileURLToPath } from 'url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const cli = path.join(root, 'node_modules', '@playwright', 'test', 'cli.js');

/**
 * 主鏈：簽核／暫存／送出／再開（含 R0 內嵌校驗）
 * grep 對應英文 test 標題；原中文標題見 NAME-MAP.md
 */
const mainWaves = [
  'issue slip and save draft|issue page can fill header|@issue spec:|master smoke',
  'issue slip and submit for approval',
  'edit draft and resave|cancel draft slip|list detail nav: submitted detail',
  'pending list shows submitted slip|list detail nav: pending detail|pending allocation',
  'submit then approve|submit then reject|submit then return',
  'VA after approve|reissue and resubmit after reject|reissue and resubmit after return|after approve cannot cancel',
  'after approve approved|after approve issue page QR|paid select statement',
  'cancel pending-approval slip|cancel then reissue edit',
  'list detail nav: approved detail|approved issue page shows VA or QR',
];

/** 嚴謹波：開立校驗／情境／查詢條件／主檔輕量（不拉長主鏈） */
const rigorousWaves = [
  '@issue validation:|@issue spec:',
  '@issue scenario:|@issue matrix:',
  '@query',
  'master light CRUD',
];

const mode = (process.argv[2] || 'main').toLowerCase();
const waveSets =
  mode === 'rigorous'
    ? [{ name: 'rigorous', waves: rigorousWaves }]
    : mode === 'all'
      ? [
          { name: 'main', waves: mainWaves },
          { name: 'rigorous', waves: rigorousWaves },
        ]
      : [{ name: 'main', waves: mainWaves }];

let failed = 0;
for (const set of waveSets) {
  for (const [i, grep] of set.waves.entries()) {
    console.log(`\n=== [${set.name}] Wave ${i + 1}/${set.waves.length}: ${grep} ===\n`);
    const r = spawnSync(
      process.execPath,
      [cli, 'test', '--project=chromium', '--grep', grep],
      {
        cwd: root,
        stdio: 'inherit',
        env: process.env,
      },
    );
    if ((r.status ?? 1) !== 0) {
      failed += 1;
    }
  }
}

console.log(`\n=== Ordered run (${mode}) done; failed waves=${failed} ===\n`);
process.exit(failed > 0 ? 1 : 0);
