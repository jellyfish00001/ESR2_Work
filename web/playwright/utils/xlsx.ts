/** Minimal xlsx reader / writer for download and upload checks (no third-party dependency) */
import * as zlib from 'zlib';

const LOCAL_HEADER = 0x04034b50;
const CENTRAL_HEADER = 0x02014b50;
const END_OF_CENTRAL = 0x06054b50;
const METHOD_STORE = 0;
const METHOD_DEFLATE = 8;

/**
 * Read every entry of a zip archive into memory
 */
function unzip(buffer: Buffer): Map<string, Buffer> {
  let end = buffer.length - 22;
  while (end >= 0 && buffer.readUInt32LE(end) !== END_OF_CENTRAL) {
    end--;
  }
  if (end < 0) {
    throw new Error('Not a zip archive');
  }
  const count = buffer.readUInt16LE(end + 10);
  let offset = buffer.readUInt32LE(end + 16);
  const entries = new Map<string, Buffer>();
  for (let i = 0; i < count; i++) {
    if (buffer.readUInt32LE(offset) !== CENTRAL_HEADER) {
      throw new Error('Broken zip central directory');
    }
    const method = buffer.readUInt16LE(offset + 10);
    const compressedSize = buffer.readUInt32LE(offset + 20);
    const nameLength = buffer.readUInt16LE(offset + 28);
    const extraLength = buffer.readUInt16LE(offset + 30);
    const commentLength = buffer.readUInt16LE(offset + 32);
    const localOffset = buffer.readUInt32LE(offset + 42);
    const name = buffer.toString('utf8', offset + 46, offset + 46 + nameLength);
    if (buffer.readUInt32LE(localOffset) !== LOCAL_HEADER) {
      throw new Error(`Broken zip local header for ${name}`);
    }
    const dataStart = localOffset + 30 + buffer.readUInt16LE(localOffset + 26) + buffer.readUInt16LE(localOffset + 28);
    const raw = buffer.subarray(dataStart, dataStart + compressedSize);
    if (method === METHOD_DEFLATE) {
      entries.set(name, zlib.inflateRawSync(raw));
    } else if (method === METHOD_STORE) {
      entries.set(name, Buffer.from(raw));
    } else {
      throw new Error(`Unsupported zip method ${method} for ${name}`);
    }
    offset += 46 + nameLength + extraLength + commentLength;
  }
  return entries;
}

/**
 * Decode XML entities inside cell text
 */
function decodeXml(value: string): string {
  return value
    .replace(/&#x([0-9a-f]+);/gi, (_, hex: string) => String.fromCodePoint(parseInt(hex, 16)))
    .replace(/&#(\d+);/g, (_, dec: string) => String.fromCodePoint(Number(dec)))
    .replace(/&lt;/g, '<')
    .replace(/&gt;/g, '>')
    .replace(/&quot;/g, '"')
    .replace(/&apos;/g, "'")
    .replace(/&amp;/g, '&');
}

/**
 * Concatenate every <t> text run inside an XML fragment
 */
function textRuns(fragment: string): string {
  const parts: string[] = [];
  for (const match of fragment.matchAll(/<t(?:\s[^>]*)?>([\s\S]*?)<\/t>/g)) {
    parts.push(decodeXml(match[1]));
  }
  return parts.join('');
}

/**
 * Zero-based column index from a cell reference such as "AB12"
 */
function columnIndex(reference: string): number {
  const letters = (reference.match(/^[A-Z]+/i)?.[0] || 'A').toUpperCase();
  let index = 0;
  for (const letter of letters) {
    index = index * 26 + (letter.charCodeAt(0) - 64);
  }
  return index - 1;
}

/**
 * Path of the first worksheet declared in the workbook
 */
function firstSheetPath(entries: Map<string, Buffer>): string {
  const workbook = entries.get('xl/workbook.xml')?.toString('utf8') || '';
  const rels = entries.get('xl/_rels/workbook.xml.rels')?.toString('utf8') || '';
  const relationId = workbook.match(/<sheet\b[^>]*\br:id="([^"]+)"/)?.[1];
  const target = relationId
    ? rels.match(new RegExp(`<Relationship\\b[^>]*Id="${relationId}"[^>]*Target="([^"]+)"`))?.[1]
      || rels.match(new RegExp(`<Relationship\\b[^>]*Target="([^"]+)"[^>]*Id="${relationId}"`))?.[1]
    : undefined;
  if (!target) {
    return 'xl/worksheets/sheet1.xml';
  }
  return target.startsWith('/') ? target.slice(1) : `xl/${target}`;
}

/**
 * Rows of the first worksheet as text; missing cells become empty strings
 */
export function readXlsxRows(buffer: Buffer): string[][] {
  const entries = unzip(buffer);
  const shared: string[] = [];
  const sharedXml = entries.get('xl/sharedStrings.xml')?.toString('utf8') || '';
  for (const match of sharedXml.matchAll(/<si>([\s\S]*?)<\/si>/g)) {
    shared.push(textRuns(match[1]));
  }
  const sheetXml = entries.get(firstSheetPath(entries))?.toString('utf8');
  if (sheetXml === undefined) {
    throw new Error('Worksheet not found in xlsx');
  }
  const rows: string[][] = [];
  for (const rowMatch of sheetXml.matchAll(/<row\b([^>]*?)(?:\/>|>([\s\S]*?)<\/row>)/g)) {
    const rowNumber = Number(rowMatch[1].match(/\br="(\d+)"/)?.[1] || rows.length + 1);
    const cells: string[] = [];
    for (const cellMatch of (rowMatch[2] || '').matchAll(/<c\b([^>]*?)(?:\/>|>([\s\S]*?)<\/c>)/g)) {
      const attributes = cellMatch[1];
      const body = cellMatch[2] || '';
      const reference = attributes.match(/\br="([A-Z]+\d+)"/i)?.[1];
      const index = reference ? columnIndex(reference) : cells.length;
      const type = attributes.match(/\bt="([^"]+)"/)?.[1];
      const value = body.match(/<v>([\s\S]*?)<\/v>/)?.[1];
      let text = '';
      if (type === 's' && value !== undefined) {
        text = shared[Number(value)] ?? '';
      } else if (type === 'inlineStr') {
        text = textRuns(body);
      } else if (value !== undefined) {
        text = decodeXml(value);
      }
      while (cells.length < index) {
        cells.push('');
      }
      cells[index] = text;
    }
    while (rows.length < rowNumber - 1) {
      rows.push([]);
    }
    rows[rowNumber - 1] = cells;
  }
  return rows;
}

/**
 * 金額儲存格的數字格式（含內建 #,##0.00）；沒有套用格式的格子不列入
 */
export function readCellNumberFormats(buffer: Buffer): Array<{ row: number; column: number; format: string }> {
  const entries = unzip(buffer);
  const styles = entries.get('xl/styles.xml')?.toString('utf8') || '';
  const customFormats = new Map<string, string>();
  for (const match of styles.matchAll(/<numFmt\b([^>]*)\/?>/g)) {
    const formatId = match[1].match(/\bnumFmtId="(\d+)"/)?.[1];
    const formatCode = match[1].match(/\bformatCode="([^"]*)"/)?.[1];
    if (formatId && formatCode) {
      customFormats.set(formatId, decodeXml(formatCode));
    }
  }
  const builtinFormats: Record<string, string> = { '4': '#,##0.00' };
  const cellFormats: string[] = [];
  const xfBody = styles.match(/<cellXfs\b[^>]*>([\s\S]*?)<\/cellXfs>/)?.[1] || '';
  for (const xf of xfBody.matchAll(/<xf\b([^>]*)\/?>/g)) {
    const formatId = xf[1].match(/\bnumFmtId="(\d+)"/)?.[1] || '0';
    cellFormats.push(customFormats.get(formatId) || builtinFormats[formatId] || '');
  }

  const sheetXml = entries.get(firstSheetPath(entries))?.toString('utf8');
  if (sheetXml === undefined) {
    throw new Error('Worksheet not found in xlsx');
  }
  const found: Array<{ row: number; column: number; format: string }> = [];
  for (const rowMatch of sheetXml.matchAll(/<row\b([^>]*?)(?:\/>|>([\s\S]*?)<\/row>)/g)) {
    for (const cellMatch of (rowMatch[2] || '').matchAll(/<c\b([^>]*?)(?:\/>|>([\s\S]*?)<\/c>)/g)) {
      const attributes = cellMatch[1];
      const reference = attributes.match(/\br="([A-Z]+)(\d+)"/i);
      const styleIndex = attributes.match(/\bs="(\d+)"/)?.[1];
      if (!reference || styleIndex === undefined) {
        continue;
      }
      const format = cellFormats[Number(styleIndex)] || '';
      if (!format) {
        continue;
      }
      found.push({
        row: Number(reference[2]) - 1,
        column: columnIndex(reference[1]),
        format,
      });
    }
  }
  return found;
}

/**
 * 儲存格實心底色；回傳 `indexed:<n>` 或 `rgb:<ARGB>`，沒有底色的格子不列入
 */
export function readCellFills(buffer: Buffer): Array<{ row: number; column: number; fill: string }> {
  const entries = unzip(buffer);
  const styles = entries.get('xl/styles.xml')?.toString('utf8') || '';
  const fills: string[] = [];
  const fillsBody = styles.match(/<fills\b[^>]*>([\s\S]*?)<\/fills>/)?.[1] || '';
  for (const fill of fillsBody.matchAll(/<fill\b[^>]*>([\s\S]*?)<\/fill>/g)) {
    const solid = /patternType="solid"/.test(fill[1]);
    const indexed = fill[1].match(/<fgColor\b[^>]*\bindexed="(\d+)"/)?.[1];
    const rgb = fill[1].match(/<fgColor\b[^>]*\brgb="([0-9A-Fa-f]+)"/)?.[1];
    let value = '';
    if (solid && indexed) {
      value = `indexed:${indexed}`;
    } else if (solid && rgb) {
      value = `rgb:${rgb.toUpperCase()}`;
    }
    fills.push(value);
  }
  const cellFills: string[] = [];
  const xfBody = styles.match(/<cellXfs\b[^>]*>([\s\S]*?)<\/cellXfs>/)?.[1] || '';
  for (const xf of xfBody.matchAll(/<xf\b([^>]*)\/?>/g)) {
    const fillId = Number(xf[1].match(/\bfillId="(\d+)"/)?.[1] || '0');
    cellFills.push(fills[fillId] || '');
  }

  const sheetXml = entries.get(firstSheetPath(entries))?.toString('utf8');
  if (sheetXml === undefined) {
    throw new Error('Worksheet not found in xlsx');
  }
  const found: Array<{ row: number; column: number; fill: string }> = [];
  for (const cellMatch of sheetXml.matchAll(/<c\b([^>]*?)(?:\/>|>)/g)) {
    const attributes = cellMatch[1];
    const reference = attributes.match(/\br="([A-Z]+)(\d+)"/i);
    const styleIndex = attributes.match(/\bs="(\d+)"/)?.[1];
    if (!reference || styleIndex === undefined) {
      continue;
    }
    const fill = cellFills[Number(styleIndex)] || '';
    if (!fill) {
      continue;
    }
    found.push({ row: Number(reference[2]) - 1, column: columnIndex(reference[1]), fill });
  }
  return found;
}

const CRC_TABLE = (() => {
  const table = new Uint32Array(256);
  for (let n = 0; n < 256; n++) {
    let c = n;
    for (let k = 0; k < 8; k++) {
      if (c & 1) {
        c = 0xedb88320 ^ (c >>> 1);
      } else {
        c = c >>> 1;
      }
    }
    table[n] = c >>> 0;
  }
  return table;
})();

/**
 * CRC-32 used by zip entries
 */
function crc32(data: Buffer): number {
  let crc = 0xffffffff;
  for (const byte of data) {
    crc = CRC_TABLE[(crc ^ byte) & 0xff] ^ (crc >>> 8);
  }
  return (crc ^ 0xffffffff) >>> 0;
}

/**
 * Build a stored (uncompressed) zip archive
 */
function zip(files: { name: string; data: Buffer }[]): Buffer {
  const locals: Buffer[] = [];
  const centrals: Buffer[] = [];
  let offset = 0;
  for (const file of files) {
    const name = Buffer.from(file.name, 'utf8');
    const crc = crc32(file.data);
    const local = Buffer.alloc(30);
    local.writeUInt32LE(LOCAL_HEADER, 0);
    local.writeUInt16LE(20, 4);
    local.writeUInt16LE(0x0800, 6);
    local.writeUInt16LE(METHOD_STORE, 8);
    local.writeUInt32LE(crc, 14);
    local.writeUInt32LE(file.data.length, 18);
    local.writeUInt32LE(file.data.length, 22);
    local.writeUInt16LE(name.length, 26);
    const central = Buffer.alloc(46);
    central.writeUInt32LE(CENTRAL_HEADER, 0);
    central.writeUInt16LE(20, 4);
    central.writeUInt16LE(20, 6);
    central.writeUInt16LE(0x0800, 8);
    central.writeUInt16LE(METHOD_STORE, 10);
    central.writeUInt32LE(crc, 16);
    central.writeUInt32LE(file.data.length, 20);
    central.writeUInt32LE(file.data.length, 24);
    central.writeUInt16LE(name.length, 28);
    central.writeUInt32LE(offset, 42);
    locals.push(local, name, file.data);
    centrals.push(central, name);
    offset += local.length + name.length + file.data.length;
  }
  const centralSize = centrals.reduce((sum, part) => sum + part.length, 0);
  const end = Buffer.alloc(22);
  end.writeUInt32LE(END_OF_CENTRAL, 0);
  end.writeUInt16LE(files.length, 8);
  end.writeUInt16LE(files.length, 10);
  end.writeUInt32LE(centralSize, 12);
  end.writeUInt32LE(offset, 16);
  return Buffer.concat([...locals, ...centrals, end]);
}

/**
 * Escape text for an XML text node
 */
function encodeXml(value: string): string {
  return value.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
}

/**
 * Column letters for a zero-based index
 */
function columnName(index: number): string {
  let name = '';
  let rest = index + 1;
  while (rest > 0) {
    const remainder = (rest - 1) % 26;
    name = String.fromCharCode(65 + remainder) + name;
    rest = Math.floor((rest - 1) / 26);
  }
  return name;
}

/**
 * One-sheet xlsx with every cell written as an inline string
 */
export function writeXlsx(rows: string[][], sheetName = 'sheet'): Buffer {
  const sheetRows = rows.map((cells, rowIndex) => {
    const xmlCells = cells.map((value, columnIndexValue) => {
      const reference = `${columnName(columnIndexValue)}${rowIndex + 1}`;
      return `<c r="${reference}" t="inlineStr"><is><t xml:space="preserve">${encodeXml(value ?? '')}</t></is></c>`;
    });
    return `<row r="${rowIndex + 1}">${xmlCells.join('')}</row>`;
  });
  const xml = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>';
  const files = [
    {
      name: '[Content_Types].xml',
      data: `${xml}<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">` +
        '<Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>' +
        '<Default Extension="xml" ContentType="application/xml"/>' +
        '<Override PartName="/xl/workbook.xml" ' +
        'ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>' +
        '<Override PartName="/xl/worksheets/sheet1.xml" ' +
        'ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/></Types>',
    },
    {
      name: '_rels/.rels',
      data: `${xml}<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">` +
        '<Relationship Id="rId1" ' +
        'Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" ' +
        'Target="xl/workbook.xml"/></Relationships>',
    },
    {
      name: 'xl/workbook.xml',
      data: `${xml}<workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" ` +
        'xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">' +
        `<sheets><sheet name="${encodeXml(sheetName)}" sheetId="1" r:id="rId1"/></sheets></workbook>`,
    },
    {
      name: 'xl/_rels/workbook.xml.rels',
      data: `${xml}<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">` +
        '<Relationship Id="rId1" ' +
        'Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" ' +
        'Target="worksheets/sheet1.xml"/></Relationships>',
    },
    {
      name: 'xl/worksheets/sheet1.xml',
      data: `${xml}<worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">` +
        `<sheetData>${sheetRows.join('')}</sheetData></worksheet>`,
    },
  ];
  return zip(files.map((file) => ({ name: file.name, data: Buffer.from(file.data, 'utf8') })));
}
