import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

/**
 * 由 fixtures/rno-ledger.json 整份覆寫 fixtures/RNO-RECORDS.md（人看用單號清單）
 */

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const ledgerPath = path.join(root, 'fixtures', 'rno-ledger.json');
const outputPath = path.join(root, 'fixtures', 'RNO-RECORDS.md');

/** ISO 時間轉 +08 的 YYYY-MM-DD HH:mm */
function toLocal(iso) {
  if (!iso) {
    return '';
  }
  const time = Date.parse(iso);
  if (!Number.isFinite(time)) {
    return '';
  }
  return new Date(time + 8 * 60 * 60 * 1000).toISOString().slice(0, 16).replace('T', ' ');
}

/** 表格儲存格：去換行、跳脫直線 */
function cell(value) {
  return String(value ?? '').replace(/\r?\n/g, '<br>').replace(/\|/g, '\\|').trim();
}

/** 依欄位計數，回傳「key n」清單 */
function countBy(entries, key) {
  const counts = new Map();
  for (const entry of entries) {
    const value = entry[key] || '（空）';
    counts.set(value, (counts.get(value) || 0) + 1);
  }
  return [...counts.entries()].sort((a, b) => b[1] - a[1]).map(([value, count]) => `${value} ${count}`);
}

const ledger = JSON.parse(fs.readFileSync(ledgerPath, 'utf8'));
const entries = [...(ledger.entries || [])].sort((a, b) =>
  String(b.createdAt || '').localeCompare(String(a.createdAt || '')) || String(b.rno).localeCompare(String(a.rno)));

const lines = [
  '# 測試單據紀錄（RNO-RECORDS）',
  '',
  '> 由 `rno-ledger.json` 整份覆寫產生，勿手改；更新：`npm run records:refresh`  ',
  `> ledger 更新：${toLocal(ledger.updatedAt)}（+08）；共 ${entries.length} 筆；依建立時間新到舊  `,
  '> 規範：[plans/ar/README.md](../plans/ar/README.md) §1',
  '',
  '## 統計',
  '',
  `- lifecycle：${countBy(entries, 'lifecycle').join('、')}`,
  `- 結束 status：${countBy(entries, 'expectedStatus').join('、')}`,
  `- 公司：${countBy(entries, 'company').join('、')}`,
  '',
  '## 查庫核對',
  '',
  '```sql',
  'SELECT rno, company, status, check_status, cuser, isdeleted, cdate',
  'FROM ar_payment_head WHERE rno = :rno;',
  '',
  'SELECT rno, step, "order", status, aassignedemplid, approveremplid, comment, count',
  'FROM ar_approval_flow WHERE rno = :rno ORDER BY count DESC, "order";',
  '```',
  '',
  '## 單號清單',
  '',
  '| 單號 | 公司 | 繳款狀態 | 腳本／案例（最後寫入） | 結束 status | 下一階段 | lifecycle | 建立時間 | 最後核對 | 備註 |',
  '| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |',
];

for (const entry of entries) {
  const remarks = [entry.notes, entry.staleReason ? `stale：${entry.staleReason}` : '']
    .filter(Boolean)
    .join('<br>');
  lines.push([
    '',
    cell(entry.rno),
    cell(entry.company),
    cell(entry.checkStatus),
    cell(entry.source),
    cell(entry.expectedStatus),
    cell(entry.nextStage),
    cell(entry.lifecycle),
    cell(toLocal(entry.createdAt)),
    cell(toLocal(entry.lastVerifiedAt)),
    cell(remarks),
    '',
  ].join(' | ').trim());
}

fs.writeFileSync(outputPath, `${lines.join('\n')}\n`, 'utf8');
console.log(`written ${path.relative(root, outputPath)} rows=${entries.length}`);
