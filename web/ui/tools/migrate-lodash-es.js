/* eslint-disable no-console */

const fs = require('fs');
const path = require('path');

const workspaceRoot = path.resolve(__dirname, '..');
const srcRoot = path.join(workspaceRoot, 'src');

function walk(dir, filePaths) {
  const entries = fs.readdirSync(dir, { withFileTypes: true });
  for (const entry of entries) {
    const fullPath = path.join(dir, entry.name);
    if (entry.isDirectory()) {
      walk(fullPath, filePaths);
    } else if (entry.isFile() && entry.name.endsWith('.ts') && !entry.name.endsWith('.spec.ts')) {
      filePaths.push(fullPath);
    }
  }
}

function convertFile(filePath) {
  const original = fs.readFileSync(filePath, 'utf8');
  if (!original.includes("from 'lodash/") && !original.includes('from "lodash/')) return { changed: false };

  const updated = original
    .replace(/from\s+'lodash\//g, "from 'lodash-es/")
    .replace(/from\s+"lodash\//g, 'from "lodash-es/');

  return { changed: updated !== original, updated };
}

function main() {
  const filePaths = [];
  walk(srcRoot, filePaths);

  const changed = [];
  for (const filePath of filePaths) {
    const res = convertFile(filePath);
    if (res.changed) {
      fs.writeFileSync(filePath, res.updated, 'utf8');
      changed.push(path.relative(workspaceRoot, filePath));
    }
  }

  console.log(`Updated lodash imports to lodash-es in ${changed.length} file(s).`);
  for (const f of changed) console.log(`- ${f}`);
}

main();
