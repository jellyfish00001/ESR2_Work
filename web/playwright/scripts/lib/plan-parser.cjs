/**
 * 解析 plans/ 下的群組計畫 MD，取出案例表（編號／情境／狀態／腳本…）
 * 案例表須含「編號」「狀態」欄；其餘欄位依表頭名稱對應
 */
const fs = require('fs');
const path = require('path');

const ROOT = path.resolve(__dirname, '../..');
const PLANS_DIR = path.join(ROOT, 'plans');
const STATUSES = ['draft', 'approved', 'scripted', 'known-gap', 'blocked', 'dropped'];
const ID_RE = /^[A-Z]{2,4}-\d{2,3}C?$/;
const SKIP_FILES = new Set(['README.md', 'INDEX.md', '_TEMPLATE.md', 'TEST-MATRIX.md']);

function walk(dir, acc = []) {
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    if (e.name.startsWith('_legacy')) continue;
    const p = path.join(dir, e.name);
    if (e.isDirectory()) walk(p, acc);
    else if (e.name.endsWith('.md') && !SKIP_FILES.has(e.name)) acc.push(p);
  }
  return acc;
}

function splitRow(line) {
  return line
    .trim()
    .replace(/^\||\|$/g, '')
    .split(/(?<!\\)\|/)
    .map((c) => c.trim().replace(/\\\|/g, '|'));
}

function parseScripts(cell) {
  if (!cell || cell === '—' || cell === '-') return [];
  return cell
    .split(/<br\s*\/?>/i)
    .map((s) => s.trim().replace(/^`+|`+$/g, '').trim())
    .filter(Boolean);
}

/** 回傳所有案例；每筆含 file／group */
function loadCases() {
  const cases = [];
  if (!fs.existsSync(PLANS_DIR)) return cases;
  for (const file of walk(PLANS_DIR)) {
    const group = path.basename(file, '.md');
    const lines = fs.readFileSync(file, 'utf8').split(/\r?\n/);
    let cols = null;
    let inFence = false;
    for (const line of lines) {
      if (line.trim().startsWith('```')) {
        inFence = !inFence;
        continue;
      }
      if (inFence || !line.trim().startsWith('|')) {
        cols = null;
        continue;
      }
      const cells = splitRow(line);
      if (cells.includes('編號') && cells.includes('狀態')) {
        cols = Object.fromEntries(cells.map((c, i) => [c, i]));
        continue;
      }
      if (!cols || /^:?-{2,}/.test(cells[0] || '')) continue;
      const get = (k) => (cols[k] === undefined ? '' : cells[cols[k]] || '');
      const id = get('編號').replace(/\*/g, '').trim();
      if (!ID_RE.test(id)) continue;
      cases.push({
        id,
        group,
        file: path.relative(ROOT, file).replace(/\\/g, '/'),
        scenario: get('情境'),
        steps: get('步驟摘要'),
        expect: get('預期'),
        spec: get('規格出處'),
        status: get('狀態').replace(/`/g, '').trim(),
        scripts: parseScripts(get('腳本')),
        note: get('備註'),
      });
    }
  }
  return cases;
}

module.exports = { ROOT, PLANS_DIR, STATUSES, ID_RE, loadCases };
