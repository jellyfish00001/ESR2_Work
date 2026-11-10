/** 原中文檔名：查詢繳款 maillog — 唯讀查 DEV maillog 並可 dump HTML */
import { execFileSync } from 'child_process';
import { mkdirSync, mkdtempSync, writeFileSync } from 'fs';
import { tmpdir } from 'os';
import { join } from 'path';

export type MailLogRow = {
  emplid?: string;
  mail?: string;
  mailContent?: string;
  status?: string;
  exception?: string;
  remark?: string;
  cdate?: string;
};

const WEB_ROOT = 'd:/ERS2.0/web';
const DUMP_DIR = join(WEB_ROOT, '.cursor/temp/mail-compare/runtime');

/**
 * 查 maillog（唯讀 SQL；cwd 須為 web 根）
 */
export async function queryMailLogRows(rno: string, remark: string, limit = 5): Promise<MailLogRow[]> {
  const dir = mkdtempSync(join(tmpdir(), 'ers-maillog-'));
  const sqlPath = join(dir, 'q.sql');
  writeFileSync(
    sqlPath,
    `SELECT emplid, remark, cuser, mail, "mailContent", status, exception, cdate
     FROM maillog
     WHERE rno = '${rno.replace(/'/g, "''")}'
       AND remark = '${remark.replace(/'/g, "''")}'
       AND COALESCE(isdeleted,false)=false
     ORDER BY cdate DESC NULLS LAST
     LIMIT ${Math.max(1, limit)}`,
    'utf8',
  );
  try {
    const out = execFileSync('node', [join(WEB_ROOT, '.cursor/temp/db-query/db-query.mjs'), sqlPath], {
      encoding: 'utf8',
      cwd: WEB_ROOT,
      env: { ...process.env, ERS_DB_READONLY_TARGET: 'dev' },
      timeout: 90_000,
    });
    const json = JSON.parse(out);
    return (json.rows || []) as MailLogRow[];
  } catch (err) {
    console.warn(`[maillog] query failed for ${rno}/${remark}:`, err);
    return [];
  }
}

/**
 * 斷言 mailContent 無未替換占位符
 */
export function assertNoUnreplacedPlaceholders(content: string, label: string): void {
  const leftover = content.match(/\{\d\}/g);
  if (leftover && leftover.length > 0) {
    throw new Error(`${label} still has placeholders: ${leftover.join(',')}`);
  }
}

/**
 * 將最新 mailContent dump 成 HTML 供對照
 */
export function dumpMailContentHtml(
  caseId: string,
  rno: string,
  remark: string,
  subject: string,
  content: string,
): string {
  mkdirSync(DUMP_DIR, { recursive: true });
  const stamp = new Date().toISOString().replace(/[:.]/g, '-');
  const file = join(DUMP_DIR, `${caseId}-${rno}-${remark}-${stamp}.html`);
  writeFileSync(
    file,
    `<!DOCTYPE html><html><head><meta charset="utf-8"><title>${caseId} ${rno} ${remark}</title></head>`
      + `<body><h1>${subject || '(no subject)'}</h1><p>rno=${rno} remark=${remark}</p><hr/>${content}</body></html>`,
    'utf8',
  );
  return file;
}
