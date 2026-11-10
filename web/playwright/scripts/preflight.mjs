/**
 * 開測前檢查：目標環境白名單、UI／API 是否就緒、登入檔是否存在且不過舊
 * 失敗 exit 2；供 npm run preflight 與 run-case 使用
 */
import dotenv from 'dotenv';
import fs from 'fs';
import path from 'path';
import { fileURLToPath } from 'url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
dotenv.config({ path: path.join(root, '.env') });

const ui = process.env.ERS_UI_BASE_URL || 'http://localhost:4200';
const api = process.env.ERS_API_BASE_URL || 'http://localhost:5000';
const allowed = ['localhost', '127.0.0.1', ...(process.env.ERS_ALLOWED_HOSTS || '').split(',').map((s) => s.trim()).filter(Boolean)];
const maxAgeHours = Number(process.env.ERS_AUTH_MAX_AGE_HOURS || 24);
const problems = [];

for (const [name, url] of [['UI', ui], ['API', api]]) {
  const host = new URL(url).hostname;
  if (!allowed.includes(host)) problems.push(`${name} 主機 ${host} 不在白名單（預設僅 localhost；其他請設 ERS_ALLOWED_HOSTS，PRD 禁止）`);
}

async function probe(name, url) {
  try {
    const c = new AbortController();
    const t = setTimeout(() => c.abort(), 5000);
    const res = await fetch(url, { signal: c.signal });
    clearTimeout(t);
    if (res.status !== 200) return { ok: false, detail: `${name} ${url} 回應 ${res.status}` };
    console.log(`ok  ${name} ${url}`);
    return { ok: true };
  } catch (e) {
    return { ok: false, detail: `${name} ${url} 無法連線（${e.name}）` };
  }
}
if (!problems.length) {
  const uiProbe = await probe('UI', ui);
  if (!uiProbe.ok) problems.push(uiProbe.detail);
  // UI／填表測不依賴 Swagger；先試 ABP 設定，本機可再退回 swagger
  const apiCandidates = [
    process.env.ERS_API_HEALTH_PATH,
    '/api/abp/application-configuration',
    '/swagger/index.html',
  ].filter(Boolean);
  let apiOk = false;
  const apiFails = [];
  for (const pathSuffix of apiCandidates) {
    const path = pathSuffix.startsWith('/') ? pathSuffix : `/${pathSuffix}`;
    const result = await probe('API', `${api.replace(/\/$/, '')}${path}`);
    if (result.ok) {
      apiOk = true;
      break;
    }
    apiFails.push(result.detail);
  }
  if (!apiOk) problems.push(apiFails.join('；'));
}

const auth = path.join(root, '.auth', 'user.json');
if (!fs.existsSync(auth)) problems.push('缺少 .auth/user.json，請先 npm run auth（人工 MFA）');
else {
  const hours = (Date.now() - fs.statSync(auth).mtimeMs) / 3_600_000;
  if (hours > maxAgeHours) problems.push(`登入檔已 ${hours.toFixed(1)} 小時未更新（上限 ${maxAgeHours} 小時），請先 npm run auth`);
  else console.log(`ok  登入檔 ${hours.toFixed(1)} 小時前更新`);
}

if (problems.length) {
  console.error('\npreflight 失敗：\n' + problems.map((p) => `  - ${p}`).join('\n'));
  process.exit(2);
}
console.log('preflight 通過');
