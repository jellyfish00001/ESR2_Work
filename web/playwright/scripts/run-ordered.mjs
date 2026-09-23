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

/** 主鏈：簽核／暫存／送出／再開（含 R0 內嵌校驗） */
const mainWaves = [
  '開立繳款單並暫存|開立頁可填寫表頭|開立規格|主檔煙霧',
  '開立繳款單並送出',
  '已申請暫存單編輯再暫存|已申請取消暫存單|列表詳情導頁：已申請',
  '待簽核列表出現送出單|列表詳情導頁：待簽核詳情|待簽核分攤',
  '開立送出後同意|開立送出後駁回|開立送出後返回',
  '簽核同意後|駁回後再開立|返回後再開立|同意後已申請不可取消',
  '同意後已簽核|同意後開立頁QR|Paid選對帳單',
  '已申請取消審核中單|已申請取消後再開立編輯',
  'API核准後查VA|列表詳情導頁：已簽核|開立QR預覽',
];

/** 嚴謹波：開立校驗／情境／查詢條件／主檔輕量（不拉長主鏈） */
const rigorousWaves = [
  '開立校驗|開立規格',
  '開立情境|開立矩陣',
  '查詢條件|已申請重設|已簽核簽核人|待簽核依條件',
  '主檔輕量|主檔CRUD',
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
