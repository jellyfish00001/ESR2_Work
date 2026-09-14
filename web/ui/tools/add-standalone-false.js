/* eslint-disable no-console */
// Adds `standalone: false` to Angular @Component/@Directive/@Pipe decorators
// when the metadata object literal does not already contain a `standalone:` key.
//
// Why: Some Angular 19.x builds may treat decorators as standalone by default in this repo;
// explicitly setting `standalone: false` preserves the existing NgModule-based architecture.

const fs = require('fs');
const path = require('path');

const ROOT = path.resolve(__dirname, '..');
const SRC_APP = path.join(ROOT, 'src', 'app');

const SKIP_DIRS = new Set(['node_modules', 'dist', '.angular']);
const SKIP_FILE_RE = /(\.spec\.ts$|\.module\.ts$|\.routing\.module\.ts$|\.d\.ts$)/i;

function isLikelyTsSource(filePath) {
  return filePath.endsWith('.ts') && !SKIP_FILE_RE.test(filePath);
}

function walk(dirPath, out) {
  const entries = fs.readdirSync(dirPath, { withFileTypes: true });
  for (const entry of entries) {
    const fullPath = path.join(dirPath, entry.name);
    if (entry.isDirectory()) {
      if (SKIP_DIRS.has(entry.name)) continue;
      walk(fullPath, out);
    } else if (entry.isFile()) {
      if (isLikelyTsSource(fullPath)) out.push(fullPath);
    }
  }
}

function detectNewline(text) {
  return text.includes('\r\n') ? '\r\n' : '\n';
}

function scanToMatchingBrace(text, openIndex) {
  // Scans forward from the opening '{' to its matching '}'
  // while ignoring strings and comments.
  let depth = 0;
  let i = openIndex;
  let inSQuote = false;
  let inDQuote = false;
  let inTemplate = false;
  let inLineComment = false;
  let inBlockComment = false;

  for (; i < text.length; i++) {
    const ch = text[i];
    const next = i + 1 < text.length ? text[i + 1] : '';

    if (inLineComment) {
      if (ch === '\n') inLineComment = false;
      continue;
    }
    if (inBlockComment) {
      if (ch === '*' && next === '/') {
        inBlockComment = false;
        i++;
      }
      continue;
    }

    if (inSQuote) {
      if (ch === '\\') {
        i++;
        continue;
      }
      if (ch === "'") inSQuote = false;
      continue;
    }
    if (inDQuote) {
      if (ch === '\\') {
        i++;
        continue;
      }
      if (ch === '"') inDQuote = false;
      continue;
    }
    if (inTemplate) {
      if (ch === '\\') {
        i++;
        continue;
      }
      if (ch === '`') inTemplate = false;
      continue;
    }

    // comment starts
    if (ch === '/' && next === '/') {
      inLineComment = true;
      i++;
      continue;
    }
    if (ch === '/' && next === '*') {
      inBlockComment = true;
      i++;
      continue;
    }

    // string starts
    if (ch === "'") {
      inSQuote = true;
      continue;
    }
    if (ch === '"') {
      inDQuote = true;
      continue;
    }
    if (ch === '`') {
      inTemplate = true;
      continue;
    }

    if (ch === '{') {
      depth++;
      continue;
    }
    if (ch === '}') {
      depth--;
      if (depth === 0) return i;
      continue;
    }
  }
  return -1;
}

function addStandaloneFalseInDecorator(text, decoratorName) {
  // Returns { text, changed }
  const newline = detectNewline(text);
  const decoRe = new RegExp(`@${decoratorName}\\s*\\(`, 'g');
  let match;
  let changed = false;
  let offset = 0;
  let result = text;

  while ((match = decoRe.exec(result)) !== null) {
    const start = match.index;
    const afterParenIndex = match.index + match[0].length;

    // Skip whitespace
    let j = afterParenIndex;
    while (j < result.length && /\s/.test(result[j])) j++;

    if (result[j] !== '{') continue; // not an object literal

    const openBraceIndex = j;
    const closeBraceIndex = scanToMatchingBrace(result, openBraceIndex);
    if (closeBraceIndex < 0) continue;

    const objLiteral = result.slice(openBraceIndex, closeBraceIndex + 1);
    if (/\bstandalone\s*:/.test(objLiteral)) continue;

    // Insert after '{'
    const afterOpen = openBraceIndex + 1;
    const afterOpenToClose = result.slice(afterOpen, closeBraceIndex);

    // Determine if multiline
    const firstNonWs = afterOpenToClose.match(/\S/);
    const isMultiline = result.slice(afterOpen, Math.min(afterOpen + 50, result.length)).includes(newline);

    let insertion;
    if (isMultiline) {
      const indentMatch = result.slice(afterOpen).match(new RegExp(`${newline}([\\t ]*)\\S`));
      const indent = indentMatch ? indentMatch[1] : '  ';
      insertion = `${newline}${indent}standalone: false,`;
    } else {
      insertion = ` standalone: false,`;
    }

    result = result.slice(0, afterOpen) + insertion + result.slice(afterOpen);
    changed = true;

    // Move regex cursor forward to avoid infinite loop on same decorator
    decoRe.lastIndex = closeBraceIndex + insertion.length + 1;
  }

  return { text: result, changed };
}

function processFile(filePath) {
  const original = fs.readFileSync(filePath, 'utf8');
  let next = original;
  let changed = false;

  for (const deco of ['Component', 'Directive', 'Pipe']) {
    const out = addStandaloneFalseInDecorator(next, deco);
    next = out.text;
    changed = changed || out.changed;
  }

  if (changed && next !== original) {
    fs.writeFileSync(filePath, next, 'utf8');
    return true;
  }
  return false;
}

function main() {
  if (!fs.existsSync(SRC_APP)) {
    console.error(`Not found: ${SRC_APP}`);
    process.exit(1);
  }

  const files = [];
  walk(SRC_APP, files);

  let changedCount = 0;
  const changedFiles = [];

  for (const file of files) {
    try {
      if (processFile(file)) {
        changedCount++;
        changedFiles.push(path.relative(ROOT, file));
      }
    } catch (e) {
      console.warn(`Skip (error): ${path.relative(ROOT, file)} -> ${e && e.message ? e.message : e}`);
    }
  }

  console.log(`Updated files: ${changedCount}`);
  if (changedFiles.length) {
    console.log(changedFiles.join('\n'));
  }
}

main();
