/* eslint-disable no-console */

const fs = require('fs');
const path = require('path');

/**
 * Very small TS codemod:
 * - Converts `import _ from 'lodash'` / `import * as _ from 'lodash'`
 *   into per-method imports: `import lodashIsEmpty from 'lodash/isEmpty'`
 * - Rewrites `_.isEmpty(x)` -> `lodashIsEmpty(x)`
 *
 * Notes:
 * - Skips files using lodash chaining `_(` to avoid breaking behavior.
 * - Intentionally uses prefixed identifiers (lodashXxx) to avoid name clashes.
 */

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

function capitalizeFirst(text) {
  if (!text) return text;
  return text[0].toUpperCase() + text.slice(1);
}

function replaceAllByMethod(content, method, replacement) {
  const re = new RegExp(`\\b_\\.${method}\\b`, 'g');
  return content.replace(re, replacement);
}

function convertFile(filePath) {
  const original = fs.readFileSync(filePath, 'utf8');

  // Match both quote styles.
  const lodashImportRe = /^\s*import\s+(?:\*\s+as\s+_\s+|_\s+)from\s+['"]lodash['"];?\s*$/m;
  if (!lodashImportRe.test(original)) return { changed: false };

  // Skip lodash chaining usages: _(value).map(...)
  const hasChaining = /\b_\s*\(/m.test(original);
  if (hasChaining) return { changed: false, skipped: 'lodash chaining `_(` detected' };

  const methods = new Set();
  const methodRe = /\b_\.(\w+)\b/g;
  let match;
  while ((match = methodRe.exec(original)) !== null) {
    methods.add(match[1]);
  }

  if (methods.size === 0) {
    // Imported but not used; just remove import.
    const updated = original.replace(lodashImportRe, '').replace(/\n{3,}/g, '\n\n');
    return { changed: updated !== original, updated };
  }

  // Build deterministic import list.
  const methodList = Array.from(methods).sort();
  const importLines = methodList
    .map((m) => {
      const localName = `lodash${capitalizeFirst(m)}`;
      return { m, localName, line: `import ${localName} from 'lodash-es/${m}';` };
    });

  let updated = original;
  // Replace calls first (so we don't accidentally touch the new imports).
  for (const { m, localName } of importLines) {
    updated = replaceAllByMethod(updated, m, localName);
  }

  // Replace the lodash import with per-method imports.
  updated = updated.replace(lodashImportRe, importLines.map((x) => x.line).join('\n'));

  // Cleanup excessive blank lines near imports.
  updated = updated.replace(/\n{3,}/g, '\n\n');

  return { changed: updated !== original, updated, methods: methodList };
}

function main() {
  const filePaths = [];
  walk(srcRoot, filePaths);

  const changedFiles = [];
  const skippedFiles = [];

  for (const filePath of filePaths) {
    const res = convertFile(filePath);
    if (res && res.skipped) {
      skippedFiles.push({ filePath, reason: res.skipped });
      continue;
    }
    if (res && res.changed) {
      fs.writeFileSync(filePath, res.updated, 'utf8');
      changedFiles.push({ filePath, methods: res.methods || [] });
    }
  }

  console.log(`Converted lodash imports in ${changedFiles.length} file(s).`);
  for (const f of changedFiles) {
    console.log(`- ${path.relative(workspaceRoot, f.filePath)} (${f.methods.length} method(s))`);
  }

  if (skippedFiles.length) {
    console.log(`\nSkipped ${skippedFiles.length} file(s):`);
    for (const s of skippedFiles) {
      console.log(`- ${path.relative(workspaceRoot, s.filePath)}: ${s.reason}`);
    }
  }
}

main();
