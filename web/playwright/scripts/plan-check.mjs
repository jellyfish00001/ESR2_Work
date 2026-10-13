/**
 * 檢查 plans/ 群組計畫 MD 與實際 Playwright 測試是否一致
 *   node scripts/plan-check.mjs           只檢查並輸出摘要（有錯誤 exit 1）
 *   node scripts/plan-check.mjs --write   另重產 plans/ar/INDEX.md（覆蓋率、待開發、規格章節索引）
 */
import { spawnSync } from 'child_process';
import fs from 'fs';
import path from 'path';
import { createRequire } from 'module';

const require = createRequire(import.meta.url);
const { ROOT, STATUSES, loadCases } = require('./lib/plan-parser.cjs');
const cli = path.join(ROOT, 'node_modules', '@playwright', 'test', 'cli.js');
const write = process.argv.includes('--write');

function listTests() {
  const r = spawnSync(process.execPath, [cli, 'test', '--list', '--reporter=json', '--project=chromium'], {
    cwd: ROOT,
    encoding: 'utf8',
    maxBuffer: 64 * 1024 * 1024,
  });
  const out = r.stdout || '';
  const json = JSON.parse(out.slice(out.indexOf('{')));
  const titles = new Map();
  const walk = (suite) => {
    for (const s of suite.specs || []) titles.set(s.title, s.file);
    for (const c of suite.suites || []) walk(c);
  };
  for (const s of json.suites || []) walk(s);
  return titles;
}

const cases = loadCases();
const tests = listTests();
const testTitles = [...tests.keys()];
const errors = [];
const warnings = [];

const seen = new Map();
for (const c of cases) {
  if (seen.has(c.id)) errors.push(`${c.id} 重複（${seen.get(c.id)} / ${c.file}）`);
  seen.set(c.id, c.file);
  if (!STATUSES.includes(c.status)) errors.push(`${c.id} 狀態「${c.status}」不合法（${c.file}）`);
}

const claimed = new Set();
for (const c of cases) {
  const byId = testTitles.filter((t) => t.includes(`[${c.id}]`));
  const byList = c.scripts.map((s) => ({ s, hit: testTitles.filter((t) => t.includes(s)) }));
  byId.forEach((t) => claimed.add(t));
  byList.forEach((x) => x.hit.forEach((t) => claimed.add(t)));
  c.hasScript = byId.length > 0 || byList.some((x) => x.hit.length > 0);

  if (c.status === 'scripted') {
    if (c.scripts.length === 0 && byId.length === 0) errors.push(`${c.id} 狀態 scripted 但「腳本」欄空白且標題無 [${c.id}]`);
    for (const x of byList) if (x.hit.length === 0) errors.push(`${c.id} 腳本找不到：${x.s}`);
  }
  if ((c.status === 'draft' || c.status === 'approved') && c.hasScript) {
    warnings.push(`${c.id} 已有腳本但狀態為 ${c.status}（請改 scripted 或確認）`);
  }
}

for (const t of testTitles) {
  const m = t.match(/\[([A-Z]{2,4}-\d{2,3})\]/);
  if (m && !seen.has(m[1])) errors.push(`測試標題含 [${m[1]}] 但計畫 MD 無此案例：${t}`);
}
const orphans = testTitles.filter((t) => !claimed.has(t));

const byGroup = new Map();
for (const c of cases) {
  if (!byGroup.has(c.group)) byGroup.set(c.group, Object.fromEntries(STATUSES.map((s) => [s, 0])));
  if (byGroup.get(c.group)[c.status] !== undefined) byGroup.get(c.group)[c.status] += 1;
}
const backlog = cases.filter((c) => c.status === 'approved' && !c.hasScript);
const total = Object.fromEntries(STATUSES.map((s) => [s, cases.filter((c) => c.status === s).length]));

const row = (name, o) => `| ${name} | ${STATUSES.map((s) => o[s] || 0).join(' | ')} | ${Object.values(o).reduce((a, b) => a + b, 0)} |`;
const head = `| 群組 | ${STATUSES.join(' | ')} | 合計 |\n|---|${STATUSES.map(() => '---').join('|')}|---|`;

console.log(`\n計畫案例 ${cases.length} 筆；實際測試 ${testTitles.length} 筆\n`);
console.log(head);
for (const [g, o] of byGroup) console.log(row(g, o));
console.log(row('**合計**', total));
console.log(`\n待開發（approved 且無腳本）：${backlog.length}`);
backlog.forEach((c) => console.log(`  - ${c.id} ${c.scenario}（${c.file}）`));
console.log(`\n孤兒測試（未被任何案例認領）：${orphans.length}`);
orphans.forEach((t) => console.log(`  - ${t}`));
if (warnings.length) console.log(`\n警告 ${warnings.length}\n` + warnings.map((w) => `  - ${w}`).join('\n'));
if (errors.length) console.log(`\n錯誤 ${errors.length}\n` + errors.map((e) => `  - ${e}`).join('\n'));

if (write) {
  const chapters = new Map();
  for (const c of cases) {
    const key = (c.spec || '（未填）').split(/[#＃]/)[0].trim() || '（未填）';
    if (!chapters.has(key)) chapters.set(key, []);
    chapters.get(key).push(c);
  }
  const md = [
    '# 計畫索引（自動產生，勿手改）',
    '',
    '> 由 `npm run plan:index` 產生；來源為本目錄各群組 MD 的案例表與實際測試清單',
    '',
    '## 1. 覆蓋率',
    '',
    head,
    ...[...byGroup].map(([g, o]) => row(`[${g}](./${g}.md)`, o)),
    row('**合計**', total),
    '',
    '## 2. 待開發（approved 且尚無腳本）',
    '',
    backlog.length ? backlog.map((c) => `- ${c.id} ${c.scenario}（[${c.group}](./${c.group}.md)）`).join('\n') : '（無）',
    '',
    '## 3. 待審核（draft）',
    '',
    `共 ${total.draft} 筆；請在各群組 MD 審核後把狀態改為 \`approved\`（或 \`dropped\`）`,
    '',
    '## 4. 規格出處 → 案例（規格異動時用來決定該跑哪些）',
    '',
    ...[...chapters].flatMap(([k, list]) => [`### ${k}`, '', list.map((c) => `- ${c.id}（${c.status}）${c.scenario}`).join('\n'), '']),
    '## 5. 孤兒測試（有腳本但沒有案例認領）',
    '',
    orphans.length ? orphans.map((t) => `- ${t}`).join('\n') : '（無）',
    '',
  ].join('\n');
  fs.writeFileSync(path.join(ROOT, 'plans', 'ar', 'INDEX.md'), md, 'utf8');
  console.log('\n已寫入 plans/ar/INDEX.md');
}

process.exit(errors.length ? 1 : 0);
