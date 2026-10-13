import fs from 'fs';
import path from 'path';

const root = path.resolve('d:/ERS2.0/web/playwright');

function walk(dir, acc = []) {
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    const p = path.join(dir, e.name);
    if (e.isDirectory()) {
      if (['node_modules', '.auth', 'CLI-test-results', 'playwright-report', 'UI-test-results', 'test-results'].includes(e.name)) {
        continue;
      }
      walk(p, acc);
    } else {
      acc.push(p);
    }
  }
  return acc;
}

function extractFromSpec(src) {
  const tests = [];
  const testRe = /test\(\s*['`]([^'`]+)['`]/g;
  let m;
  while ((m = testRe.exec(src))) {
    tests.push(m[1]);
  }
  const steps = [];
  const stepRe =
    /(?:test\.step\(\s*['`]([^'`]+)['`]|await\s+(?:[\w$]+\.)?([\u4e00-\u9fff][\w\u4e00-\u9fff]*)\s*\()/g;
  const seen = new Set();
  while ((m = stepRe.exec(src))) {
    const label = m[1] || m[2];
    if (!label || seen.has(label)) continue;
    if (['expect', 'recordRno', 'claimRno', 'markRnoConsumed', 'nextStageForStatus'].includes(label)) {
      continue;
    }
    seen.add(label);
    steps.push(label);
  }
  return { tests, steps };
}

/** 保留「名稱對照」區塊（英文檔名／原中文名稱／說明），由改名流程或人工維護 */
function takeNameBlock(existing) {
  const marker = '## 名稱對照';
  const idx = existing.indexOf(marker);
  if (idx < 0) return '';
  const next = existing.indexOf('\n## ', idx + marker.length);
  const end = next < 0 ? existing.length : next;
  return existing.slice(idx, end).trimEnd() + '\n';
}

/** 保留既有 H1（格式：英文檔名（原中文名稱）） */
function takeTitle(existing, fallback) {
  const first = existing.split('\n')[0] || '';
  return first.startsWith('# ') ? first : `# ${fallback}`;
}

function takeManualSupplement(existing) {
  const marker = '## 人工補充';
  const idx = existing.indexOf(marker);
  if (idx < 0) return '';
  return existing.slice(idx).trimEnd() + '\n';
}

const specs = walk(path.join(root, 'specs')).filter((f) => f.endsWith('.spec.ts'));

for (const specPath of specs) {
  const src = fs.readFileSync(specPath, 'utf8');
  const { tests, steps } = extractFromSpec(src);
  const mdPath = specPath.replace(/\.spec\.ts$/, '.md');
  const name = path.basename(specPath, '.spec.ts');
  const rel = path.relative(path.join(root, 'specs'), specPath).replace(/\\/g, '/');
  const existing = fs.existsSync(mdPath) ? fs.readFileSync(mdPath, 'utf8') : '';
  const manual = takeManualSupplement(existing);
  const nameBlock = takeNameBlock(existing);

  const grepHint = tests[0] || name;
  const body = [
    takeTitle(existing, name),
    '',
    ...(nameBlock ? [nameBlock] : []),
    `> 對應測試程式：\`${rel}\``,
    '',
    '## 這是什麼',
    '',
    '本檔說明 **可執行的 Playwright 案例**（`.spec.ts`）。',
    '`steps/` 的 `.ts` 是被 import 的**操作片段**，不是測試入口，因此**不**強制同名 md。',
    '',
    '## 案例（test 標題）',
    '',
    ...(tests.length ? tests.map((t) => `- \`${t}\``) : ['- （無法自動解析）']),
    '',
    '## 步驟與斷言（腳本組裝／呼叫）',
    '',
    ...(steps.length ? steps.map((s, i) => `${i + 1}. ${s}`) : ['1. （請開 `.spec.ts`）']),
    '',
    '## 執行',
    '',
    '```powershell',
    'cd web/playwright',
    `npx playwright test --project=chromium --grep "${grepHint}"`,
    '```',
    '',
    '## 缺測資',
    '',
    '若出現 `DATA_NOT_AVAILABLE`／`test.skip`，屬缺測資略過，**不是**功能 FAIL。',
    '',
  ].join('\n');

  fs.writeFileSync(mdPath, body + (manual ? `\n${manual}` : ''), 'utf8');
  console.log('updated', path.relative(root, mdPath), manual ? '(kept 人工補充)' : '');
}

console.log('done', specs.length);
