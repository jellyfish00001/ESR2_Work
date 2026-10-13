/** Backend (ABP) localization lookup so API message assertions do not depend on the request culture */
import * as fs from 'fs';
import * as path from 'path';

const LOCALIZATION_DIR = path.resolve(__dirname, '../../api/src/ERS.Domain.Shared/Localization/ERS');
const CULTURES = ['en', 'zh-TW', 'zh-CN'];

let cache: Record<string, string>[] | undefined;

/**
 * Text tables of every supported backend culture
 */
function tables(): Record<string, string>[] {
  if (!cache) {
    cache = CULTURES
      .map((culture) => path.join(LOCALIZATION_DIR, `${culture}.json`))
      .filter((file) => fs.existsSync(file))
      .map((file) => JSON.parse(fs.readFileSync(file, 'utf8').replace(/^\uFEFF/, '')).texts as Record<string, string>);
  }
  return cache;
}

/**
 * Escape text for a RegExp source
 */
function escapeRegExp(value: string): string {
  return value.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}

/**
 * Backend text of a key in every culture; {n} placeholders become wildcards or the given arguments
 */
export function apiTextRegex(key: string, args: string[] = []): RegExp {
  const sources = new Set<string>();
  for (const table of tables()) {
    const text = table[key];
    if (!text) {
      continue;
    }
    const source = text.split(/(\{\d+\})/).map((part) => {
      const placeholder = part.match(/^\{(\d+)\}$/);
      if (!placeholder) {
        return escapeRegExp(part);
      }
      const arg = args[Number(placeholder[1])];
      if (arg === undefined) {
        return '.*?';
      }
      return escapeRegExp(arg);
    }).join('');
    sources.add(source);
  }
  if (sources.size === 0) {
    throw new Error(`Backend localization key not found: ${key}`);
  }
  return new RegExp([...sources].join('|'), 'i');
}

/**
 * Backend text of a key in every culture
 */
export function apiTexts(key: string): string[] {
  return tables().map((table) => table[key]).filter((text): text is string => !!text);
}
