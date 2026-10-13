import { spawnSync } from 'node:child_process';
import { availableParallelism, freemem } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const specs = [
    'specs/ar/issue/issue-header-approved.spec.ts',
    'specs/ar/issue/issue-detail-calculations-receipts.spec.ts',
    'specs/ar/issue/issue-detail-qr-edit-delete.spec.ts',
];
let workers = 2;
let listOnly = false;
for (const argument of process.argv.slice(2)) {
    if (argument === '--list') {
        listOnly = true;
    } else if (/^--workers=[123]$/.test(argument)) {
        workers = Number(argument.split('=')[1]);
    } else {
        console.error(`Unsupported argument: ${argument}; use --workers=1|2|3 or --list`);
        process.exit(2);
    }
}

const freeGiB = freemem() / 1024 ** 3;
const requiredGiB = [0, 1, 2, 4][workers];
if (!listOnly && (freeGiB < requiredGiB || availableParallelism() < workers)) {
    console.error(`Insufficient resources for ${workers} workers: free RAM ${freeGiB.toFixed(1)} GiB; need ${requiredGiB} GiB`);
    process.exit(2);
}
console.log(`Read-only suite: ${specs.length} files, ${workers} workers, free RAM ${freeGiB.toFixed(1)} GiB`);
if (!listOnly) {
    const preflight = spawnSync(process.execPath, [path.join(root, 'scripts/preflight.mjs')], {
        cwd: root, stdio: 'inherit',
    });
    if (preflight.status !== 0) {
        process.exit(preflight.status ?? 2);
    }
}
const argumentsForTest = [
    path.join(root, 'node_modules/@playwright/test/cli.js'),
    'test', '--project=chromium', `--workers=${workers}`, ...specs,
];
if (listOnly) {
    argumentsForTest.push('--list');
}
const result = spawnSync(process.execPath, argumentsForTest, { cwd: root, stdio: 'inherit' });
process.exit(result.status ?? 1);