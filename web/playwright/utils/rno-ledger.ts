import fs from 'fs';
import path from 'path';
import type {
  DbSnapshot,
  PickRnoOptions,
  RecordRnoInput,
  RnoLedgerEntry,
  RnoLedgerFile,
  RnoNextStage,
} from './rno-ledger.types';

const DEFAULT_CLAIM_TTL_MS = 4 * 60 * 60 * 1000;
const LEDGER_PATH = path.resolve(__dirname, '../fixtures/rno-ledger.json');

/**
 * 單號 ledger 檔路徑（個人本機；目錄隨 playwright gitignore）
 */
export function getRnoLedgerPath(): string {
  return LEDGER_PATH;
}

/**
 * 讀取 ledger；不存在則回空檔
 */
export function loadRnoLedger(): RnoLedgerFile {
  if (!fs.existsSync(LEDGER_PATH)) {
    return { updatedAt: new Date().toISOString(), entries: [] };
  }
  try {
    const raw = JSON.parse(fs.readFileSync(LEDGER_PATH, 'utf8')) as RnoLedgerFile;
    if (!Array.isArray(raw.entries)) {
      return { updatedAt: new Date().toISOString(), entries: [] };
    }
    return raw;
  } catch {
    return { updatedAt: new Date().toISOString(), entries: [] };
  }
}

/**
 * 寫回 ledger（原子寫：先 tmp 再 rename）
 */
export function saveRnoLedger(ledger: RnoLedgerFile): void {
  fs.mkdirSync(path.dirname(LEDGER_PATH), { recursive: true });
  ledger.updatedAt = new Date().toISOString();
  const tmp = `${LEDGER_PATH}.${process.pid}.tmp`;
  fs.writeFileSync(tmp, `${JSON.stringify(ledger, null, 2)}\n`, 'utf8');
  fs.renameSync(tmp, LEDGER_PATH);
}

/**
 * 驗證產出單號寫入／更新 ledger（同 rno 覆寫核心欄位並重置為 available）
 */
export function recordRno(input: RecordRnoInput): RnoLedgerEntry {
  const ledger = loadRnoLedger();
  expireStaleClaims(ledger, DEFAULT_CLAIM_TTL_MS);

  const now = new Date().toISOString();
  const existing = ledger.entries.find((e) => e.rno === input.rno);
  const entry: RnoLedgerEntry = {
    rno: input.rno,
    createdAt: existing?.createdAt || now,
    source: input.source,
    persona: input.persona,
    cuser: input.cuser,
    company: input.company,
    expectedStatus: input.expectedStatus,
    checkStatus: input.checkStatus,
    nextStage: input.nextStage,
    lifecycle: 'available',
    claimedBy: undefined,
    claimedAt: undefined,
    lastKnownStatus: input.expectedStatus,
    lastVerifiedAt: now,
    staleReason: undefined,
    notes: input.notes,
  };

  if (existing) {
    Object.assign(existing, entry);
  } else {
    ledger.entries.unshift(entry);
  }

  saveRnoLedger(ledger);
  return entry;
}

/**
 * 取一筆可供後續測試的單號並標記 claimed；找不到回 null
 */
export function claimRno(options: PickRnoOptions = {}): RnoLedgerEntry | null {
  const ledger = loadRnoLedger();
  const ttl = options.claimTtlMs ?? DEFAULT_CLAIM_TTL_MS;
  expireStaleClaims(ledger, ttl);

  const candidates = ledger.entries.filter((e) => matchesPick(e, options));
  const picked = candidates[0];
  if (!picked) {
    saveRnoLedger(ledger);
    return null;
  }

  picked.lifecycle = 'claimed';
  picked.claimedBy = options.claimBy || 'unnamed-script';
  picked.claimedAt = new Date().toISOString();
  saveRnoLedger(ledger);
  return { ...picked };
}

/**
 * 僅查詢、不認領（預覽可用單）
 */
export function peekAvailableRnos(options: PickRnoOptions = {}): RnoLedgerEntry[] {
  const ledger = loadRnoLedger();
  expireStaleClaims(ledger, options.claimTtlMs ?? DEFAULT_CLAIM_TTL_MS);
  saveRnoLedger(ledger);
  return ledger.entries.filter((e) => matchesPick(e, options)).map((e) => ({ ...e }));
}

/**
 * 認領後完成：標記 consumed，並可更新 expected／nextStage
 */
export function markRnoConsumed(
  rno: string,
  patch?: Partial<Pick<RnoLedgerEntry, 'expectedStatus' | 'nextStage' | 'checkStatus' | 'notes'>>,
): void {
  updateEntry(rno, (e) => {
    e.lifecycle = 'consumed';
    e.lastVerifiedAt = new Date().toISOString();
    if (patch?.expectedStatus) {
      e.expectedStatus = patch.expectedStatus;
      e.lastKnownStatus = patch.expectedStatus;
    }
    if (patch?.nextStage) {
      e.nextStage = patch.nextStage;
    }
    if (patch?.checkStatus) {
      e.checkStatus = patch.checkStatus;
    }
    if (patch?.notes) {
      e.notes = patch.notes;
    }
    e.claimedBy = undefined;
    e.claimedAt = undefined;
  });
}

/**
 * 釋放認領（腳本失敗／取消），回到 available
 */
export function releaseRnoClaim(rno: string, note?: string): void {
  updateEntry(rno, (e) => {
    if (e.lifecycle === 'claimed') {
      e.lifecycle = 'available';
    }
    e.claimedBy = undefined;
    e.claimedAt = undefined;
    if (note) {
      const previousNote = (e.notes || '').trim();
      if (!previousNote) {
        e.notes = note;
      } else if (!previousNote.includes(note)) {
        e.notes = `${previousNote}\n${note}`;
      }
    }
  });
}

/**
 * 以庫快照核對；狀態不符或已刪 → stale（排除被人工中途使用）
 * 回傳 true 表示仍可用（與 expectedStatus 一致）
 */
export function reconcileRnoAgainstDb(rno: string, snapshot: DbSnapshot, expectedStatus?: string): boolean {
  const ledger = loadRnoLedger();
  const entry = ledger.entries.find((e) => e.rno === rno);
  if (!entry) {
    return false;
  }

  const expectStatus = expectedStatus || entry.expectedStatus;
  const now = new Date().toISOString();
  entry.lastVerifiedAt = now;

  if (snapshot.isDeleted === true) {
    markStale(entry, 'isdeleted=true');
    saveRnoLedger(ledger);
    return false;
  }

  if (snapshot.status && snapshot.status !== expectStatus) {
    markStale(
      entry,
      `status=${snapshot.status} expected=${expectStatus}（疑似人工或其他流程已推進）`,
    );
    entry.lastKnownStatus = snapshot.status;
    saveRnoLedger(ledger);
    return false;
  }

  if (snapshot.checkStatus && entry.checkStatus && snapshot.checkStatus !== entry.checkStatus) {
    markStale(
      entry,
      `check_status=${snapshot.checkStatus} expected=${entry.checkStatus}`,
    );
    saveRnoLedger(ledger);
    return false;
  }

  if (snapshot.status) {
    entry.lastKnownStatus = snapshot.status;
  }
  if (snapshot.checkStatus) {
    entry.checkStatus = snapshot.checkStatus;
  }
  if (snapshot.cuser) {
    entry.cuser = snapshot.cuser;
  }

  // 核對通過：若先前 stale 但現已對齊，不自動復活；僅 available／claimed 維持
  saveRnoLedger(ledger);
  return entry.lifecycle === 'available' || entry.lifecycle === 'claimed';
}

/**
 * 手動標記 stale
 */
export function markRnoStale(rno: string, reason: string): void {
  updateEntry(rno, (e) => markStale(e, reason));
}

function markStale(entry: RnoLedgerEntry, reason: string): void {
  entry.lifecycle = 'stale';
  entry.staleReason = reason;
  entry.claimedBy = undefined;
  entry.claimedAt = undefined;
}

function matchesPick(e: RnoLedgerEntry, options: PickRnoOptions): boolean {
  if (e.lifecycle !== 'available') {
    return false;
  }
  if (options.rno && e.rno !== options.rno) {
    return false;
  }
  if (options.expectedStatus && e.expectedStatus !== options.expectedStatus) {
    return false;
  }
  if (options.company && e.company && e.company !== options.company) {
    return false;
  }
  if (options.cuser && e.cuser && e.cuser.toLowerCase() !== options.cuser.toLowerCase()) {
    return false;
  }
  if (options.sources && options.sources.length > 0 && !options.sources.includes(e.source)) {
    return false;
  }
  if (options.nextStage && options.nextStage !== 'any') {
    if (e.nextStage !== options.nextStage && e.nextStage !== 'any') {
      return false;
    }
  }
  return true;
}

function expireStaleClaims(ledger: RnoLedgerFile, ttlMs: number): void {
  const now = Date.now();
  for (const e of ledger.entries) {
    if (e.lifecycle !== 'claimed' || !e.claimedAt) {
      continue;
    }
    const claimedAt = Date.parse(e.claimedAt);
    if (!Number.isFinite(claimedAt)) {
      continue;
    }
    if (now - claimedAt > ttlMs) {
      e.lifecycle = 'abandoned';
      e.staleReason = `claimed TTL exceeded (${ttlMs}ms) by ${e.claimedBy || '?'}`;
      e.claimedBy = undefined;
      e.claimedAt = undefined;
    }
  }
}

function updateEntry(rno: string, mutator: (e: RnoLedgerEntry) => void): void {
  const ledger = loadRnoLedger();
  const entry = ledger.entries.find((e) => e.rno === rno);
  if (!entry) {
    return;
  }
  mutator(entry);
  saveRnoLedger(ledger);
}

/** 階段建議對照（開立產出時用） */
export function nextStageForStatus(status: string): RnoNextStage {
  const normalized = (status || '').toLowerCase();
  if (normalized === 'temporary') {
    return 'submit';
  }
  if (normalized === 'pending_approval' || normalized === 'returned') {
    return 'pending_list';
  }
  if (normalized === 'canceled' || normalized === 'cancelled') {
    return 'reopen';
  }
  if (normalized === 'approved') {
    return 'approved_report';
  }
  return 'any';
}
