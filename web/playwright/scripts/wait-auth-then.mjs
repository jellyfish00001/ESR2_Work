/**
 * 啟動（或等待）npm run auth，偵測 .auth/user.json 更新後執行後續指令
 * 用法：node scripts/wait-auth-then.mjs -- npm run test:case -- APV-40
 * 若 session 仍有效會立刻通過；否則開 headed 視窗等人登入（最多 10 分鐘）
 */
import { spawn } from 'child_process';
import fs from 'fs';
import path from 'path';
import { fileURLToPath } from 'url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const authFile = path.join(root, '.auth', 'user.json');
const lockFile = path.join(root, '.auth', 'auth.lock');
const maxWaitMs = Number(process.env.ERS_AUTH_WAIT_MS || 10 * 60_000);
const pollMs = 2000;

const dash = process.argv.indexOf('--');
const followArgs = dash >= 0 ? process.argv.slice(dash + 1) : [];

function authLooksValid() {
  if (!fs.existsSync(authFile)) return false;
  try {
    const raw = JSON.parse(fs.readFileSync(authFile, 'utf8'));
    return !!(raw?.cookies?.length || raw?.origins?.length);
  } catch {
    return false;
  }
}

function sleep(ms) {
  return new Promise((r) => setTimeout(r, ms));
}

async function run(cmd, args, opts = {}) {
  return new Promise((resolve, reject) => {
    const child = spawn(cmd, args, {
      cwd: root,
      stdio: 'inherit',
      shell: process.platform === 'win32',
      ...opts,
    });
    child.on('exit', (code) => {
      if (code === 0) resolve();
      else reject(new Error(`${cmd} ${args.join(' ')} exit ${code}`));
    });
  });
}

async function main() {
  fs.mkdirSync(path.dirname(authFile), { recursive: true });

  const beforeMtime = fs.existsSync(authFile) ? fs.statSync(authFile).mtimeMs : 0;

  // 清掉過期 lock，避免上次中斷擋住
  if (fs.existsSync(lockFile)) {
    const age = Date.now() - fs.statSync(lockFile).mtimeMs;
    if (age > 10 * 60_000) fs.unlinkSync(lockFile);
  }

  console.log('[wait-auth] 啟動 npm run auth（請只在跳出的那一個 Chromium 登入）…');
  const authProc = spawn('npm', ['run', 'auth'], {
    cwd: root,
    stdio: 'inherit',
    shell: process.platform === 'win32',
  });

  const started = Date.now();
  let authDone = false;
  authProc.on('exit', (code) => {
    authDone = true;
    if (code !== 0) {
      console.error(`[wait-auth] auth 結束碼 ${code}`);
    }
  });

  while (Date.now() - started < maxWaitMs) {
    await sleep(pollMs);
    if (!authLooksValid()) continue;
    const mtime = fs.statSync(authFile).mtimeMs;
    // 新寫入，或 auth 行程已結束且檔案有效
    if (mtime > beforeMtime || authDone) {
      // 再等一下讓 auth 行程收尾
      await sleep(1000);
      break;
    }
  }

  if (!authLooksValid()) {
    try {
      authProc.kill('SIGTERM');
    } catch {
      // ignore
    }
    console.error('[wait-auth] 逾時仍無有效 .auth/user.json');
    process.exit(2);
  }

  console.log('[wait-auth] 登入檔就緒');

  if (followArgs.length === 0) {
    process.exit(0);
  }

  console.log('[wait-auth] 繼續執行：', followArgs.join(' '));
  const [cmd, ...args] = followArgs;
  await run(cmd, args);
}

main().catch((err) => {
  console.error(err);
  process.exit(1);
});
