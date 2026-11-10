import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import Decimal from 'decimal.js';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { CashCarry_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { FormatService } from 'src/app/shared/service/format.service';
import { TableColumnModel } from 'src/app/shared/models';
import { ArPaymentService } from '../../services/ar-payment';
import {
  ArCarryDetailEdit,
  ArCarryDetailInsert,
  ArCarryDetailRow,
  ArCarryDetailSave,
  ArCarryEditableKey,
  ArCarryHeadRow,
  ArCarryTotals,
  ArCarryView,
} from './classes/data-item';
import { ArCarryDetailTableColumn } from './classes/table-column';

/** 會計可編輯字串欄位長度上限（同後端 ERSConsts.ArCashCarry.EditableFieldLengths） */
const EDITABLE_MAX_LENGTH: Partial<Record<ArCarryEditableKey, number>> = {
  postKey: 2,
  acctCode: 10,
  txtCode: 2,
  custerCode: 10,
  tradingPartner: 20,
  lineText: 50,
  asinmnt: 18,
  costCenter: 10,
  profiCenter1: 10,
};

/** 全部可編輯欄位 */
const EDITABLE_KEYS: ArCarryEditableKey[] = [
  'docDate',
  'postDate',
  'postKey',
  'acctCode',
  'actamt1',
  'actamt2',
  'txtCode',
  'taxAmt1',
  'taxAmt2',
  'costCenter',
  'lineText',
  'asinmnt',
  'profiCenter1',
  'custerCode',
  'tradingPartner',
];

const AMOUNT_EDIT_KEYS = new Set<ArCarryEditableKey>(['actamt1', 'actamt2', 'taxAmt1', 'taxAmt2']);
const DATE_EDIT_KEYS = new Set<ArCarryEditableKey>(['docDate', 'postDate']);

/** 需提示客戶代碼／Trading Partner 的會計科目 */
const PARTNER_REQUIRED_ACCT = '42180000';

/** 貸方記帳碼 */
const CREDIT_POST_KEY = '50';

/**
 * 繳款單檢視：入賬明細區（ar_cash_carrydetail 顯示、彈窗白名單編輯、重新產生）
 */
@Component({
  standalone: false,
  selector: 'app-ar-payment-carry-detail',
  templateUrl: './ar-payment-carry-detail.component.html',
  styleUrls: ['./ar-payment-carry-detail.component.scss'],
})
export class ArPaymentCarryDetailComponent implements OnChanges {
  /** 單號 */
  @Input() rno = '';
  /** 上層簽核後遞增，觸發重新載入 */
  @Input() refreshKey = 0;

  readonly columns: TableColumnModel[] = ArCarryDetailTableColumn;
  /** 入賬狀態色，與請款 CashCarrytable 相同 */
  readonly tagColors = CashCarry_TAG_COLORS;
  /** 欄寬加總，避免橫向捲動時欄位被壓窄 */
  readonly tableScrollX = `${ArCarryDetailTableColumn.reduce((sum, column) => {
    const width = parseInt(column.columnWidth, 10);
    return sum + (Number.isNaN(width) ? 0 : width);
  }, 140)}px`;

  heads: ArCarryHeadRow[] = [];
  /** 尚未產生入賬時供空表綁定，保留表頭 */
  readonly emptyRows: ArCarryDetailRow[] = [];
  canView = false;
  canEdit = false;
  canRegenerate = false;
  loaded = false;
  isLoading = false;
  isSaving = false;
  isRegenerating = false;
  /** 編輯彈窗是否開啟 */
  showEditModal = false;
  /** 彈窗內編輯中的明細（原資料的複本，取消即丟棄） */
  editRows: ArCarryDetailRow[] = [];
  /** 待刪除的既有明細 Id（不含 temp_） */
  private deletedIds: string[] = [];
  /** 表頭客戶代碼（42180000 自動帶入） */
  private customerCode = '';
  private tempSeq = 0;

  constructor(
    private arPaymentService: ArPaymentService,
    private message: NzMessageService,
    private modal: NzModalService,
    private translate: TranslateService,
    public formatService: FormatService,
  ) {}

  /**
   * rno 或 refreshKey 變動時重新載入
   */
  ngOnChanges(changes: SimpleChanges): void {
    if (changes['rno'] || changes['refreshKey']) {
      this.load();
    }
  }

  /**
   * 載入入賬主檔與明細及權限旗標
   */
  load(): void {
    if (!this.rno) {
      this.reset();
      return;
    }
    this.isLoading = true;
    this.arPaymentService.getCarryView(this.rno).subscribe({
      next: (res) => {
        this.isLoading = false;
        this.loaded = true;
        if (res && res.status === 200 && res.body?.status === 1) {
          this.applyView(res.body.data as ArCarryView);
          const apiMessage = (res.body?.message ?? '').toString().trim();
          if (this.heads.length === 0 && apiMessage && !this.isOkMessage(apiMessage)) {
            this.message.warning(apiMessage);
          }
          return;
        }
        this.reset();
        this.message.error(res?.body?.message || this.translate.instant('server-error'));
      },
      error: () => {
        this.isLoading = false;
        this.loaded = true;
        this.reset();
        this.message.error(this.translate.instant('server-error'));
      },
    });
  }

  /**
   * 是否為可編輯欄位
   */
  isEditableColumn(key: string): boolean {
    return EDITABLE_KEYS.includes(key as ArCarryEditableKey);
  }

  /**
   * 可編輯字串欄位長度上限
   */
  maxLengthOf(key: string): number | null {
    return EDITABLE_MAX_LENGTH[key as ArCarryEditableKey] ?? null;
  }

  /**
   * 是否為金額編輯欄
   */
  isAmountEditColumn(key: string): boolean {
    return AMOUNT_EDIT_KEYS.has(key as ArCarryEditableKey);
  }

  /**
   * 是否為日期編輯欄
   */
  isDateEditColumn(key: string): boolean {
    return DATE_EDIT_KEYS.has(key as ArCarryEditableKey);
  }

  /**
   * 是否為金額欄位（千分位顯示）
   */
  isAmountColumn(key: string): boolean {
    return key === 'actamt1' || key === 'actamt2' || key === 'taxAmt1' || key === 'taxAmt2' || key === 'rate';
  }

  /**
   * 金額欄（不含匯率）
   */
  isMoneyColumn(key: string): boolean {
    return key === 'actamt1' || key === 'actamt2' || key === 'taxAmt1' || key === 'taxAmt2';
  }

  /**
   * 是否為日期欄位
   */
  isDateColumn(key: string): boolean {
    return key === 'docDate' || key === 'postDate' || key === 'basLinDate';
  }

  /**
   * 金額欄顯示值，空值不進數字格式
   */
  amountValue(head: ArCarryHeadRow, row: ArCarryDetailRow, key: string): number | null {
    const value = this.cellValue(head, row, key);
    if (value === null || value === undefined || value === '') {
      return null;
    }
    const amount = Number(value);
    if (Number.isNaN(amount)) {
      return null;
    }
    return amount;
  }

  /**
   * 入賬狀態色標，色碼與請款 CashCarry_TAG_COLORS 相同
   */
  statusColor(head: ArCarryHeadRow, row: ArCarryDetailRow): string {
    const status = String(this.cellValue(head, row, 'postStatus') ?? '');
    return this.tagColors[status] ?? 'default';
  }

  /**
   * 儲存格顯示值。表頭欄位（入賬狀態、公司等）明細沒有時改看所屬 head
   */
  cellValue(head: ArCarryHeadRow, row: ArCarryDetailRow, key: string): unknown {
    if (key === 'postStatus') {
      return head.postStatus;
    }
    const value = row[key];
    if (value !== null && value !== undefined && value !== '') {
      return value;
    }
    return this.headValue(head, key);
  }

  /**
   * 明細沒有值時改取所屬入賬表頭
   */
  private headValue(head: ArCarryHeadRow, key: string): unknown {
    if (key === 'carryNo') {
      return head.carryNo;
    }
    if (key === 'seq') {
      return head.seq;
    }
    if (key === 'docNo') {
      return head.docNo;
    }
    if (key === 'docDate') {
      return head.docDate;
    }
    if (key === 'postDate') {
      return head.postDate;
    }
    if (key === 'companySap') {
      return head.companySap;
    }
    if (key === 'baseCurr') {
      return head.baseCurr;
    }
    if (key === 'rate') {
      return head.rate;
    }
    if (key === 'docTyp') {
      return head.doctyp;
    }
    if (key === 'ref') {
      return head.reference;
    }
    return '';
  }

  /**
   * 日期顯示成 yyyy/MM/dd，與請款入賬明細一致
   */
  formatDate(value: unknown): string {
    if (value === null || value === undefined || value === '') {
      return '';
    }
    if (value instanceof Date) {
      const y = value.getFullYear();
      const m = String(value.getMonth() + 1).padStart(2, '0');
      const d = String(value.getDate()).padStart(2, '0');
      return `${y}/${m}/${d}`;
    }
    const text = String(value);
    const day = text.slice(0, 10);
    if (day.length === 10 && day.charAt(4) === '-') {
      return day.replace(/-/g, '/');
    }
    return text;
  }

  /**
   * 編輯彈窗內有 42180000 科目時才顯示頂部提示
   */
  get showPartnerHint(): boolean {
    return this.editRows.some((row) =>
      String(row.acctCode ?? '').trim() === PARTNER_REQUIRED_ACCT);
  }

  /**
   * 42180000 科目缺客戶代碼／Trading Partner 時標紅提示（不阻擋存檔）
   */
  isPartnerMissing(row: ArCarryDetailRow, key: string): boolean {
    if (String(row.acctCode ?? '').trim() !== PARTNER_REQUIRED_ACCT) {
      return false;
    }
    if (key !== 'custerCode' && key !== 'tradingPartner') {
      return false;
    }
    return !(row[key] ?? '').toString().trim();
  }

  /**
   * DR／SA 顯示借貸合計（SA 亦有加總 40 借方）
   */
  isDebitHead(head: ArCarryHeadRow): boolean {
    const doctyp = (head.doctyp ?? '').toUpperCase();
    return doctyp === 'DR' || doctyp === 'SA';
  }

  /**
   * 借貸合計（記帳碼 50 為貸方，其餘為借方）
   */
  totalsOf(head: ArCarryHeadRow): ArCarryTotals {
    const totals: ArCarryTotals = { debit1: 0, credit1: 0, debit2: 0, credit2: 0 };
    for (const row of head.carryDetails ?? []) {
      const amount1 = Number(row.actamt1) || 0;
      const amount2 = Number(row.actamt2) || 0;
      if (row.postKey === CREDIT_POST_KEY) {
        totals.credit1 += amount1;
        totals.credit2 += amount2;
      } else {
        totals.debit1 += amount1;
        totals.debit2 += amount2;
      }
    }
    return totals;
  }

  /**
   * 開啟編輯彈窗（以複本編輯，不影響畫面上的明細）
   */
  openEditModal(): void {
    this.deletedIds = [];
    this.tempSeq = 0;
    this.editRows = this.heads.flatMap(head =>
      (head.carryDetails ?? []).map(row => this.mergeHeadFields(head, row))
    );
    this.showEditModal = true;
  }

  /**
   * 關閉編輯彈窗並丟棄未儲存的修改
   */
  cancelEdit(): void {
    if (this.isSaving) {
      return;
    }
    this.showEditModal = false;
    this.editRows = [];
    this.deletedIds = [];
  }

  /**
   * 複製一列（插在來源下方；temp id；清空 sap／docNo）
   */
  copyRow(row: ArCarryDetailRow): void {
    const index = this.editRows.indexOf(row);
    if (index < 0) {
      return;
    }
    this.tempSeq += 1;
    const clone: ArCarryDetailRow = {
      ...JSON.parse(JSON.stringify(row)),
      id: `temp_${Date.now()}_${this.tempSeq}`,
      sourceId: this.isTempId(row.id) ? row.sourceId || row.id : row.id,
      docNo: '',
      sapMessage: '',
      historyUpdate: JSON.stringify(['NEW']),
    };
    this.fillCusterCodeIfNeeded(clone);
    this.editRows.splice(index + 1, 0, clone);
    this.editRows = [...this.editRows];
  }

  /**
   * 刪除一列（既有 Id 記入 deletes；temp 僅自清單移除）
   */
  deleteRow(row: ArCarryDetailRow): void {
    if (!this.isTempId(row.id)) {
      this.deletedIds.push(row.id);
    }
    this.editRows = this.editRows.filter(r => r !== row);
  }

  /**
   * 白名單字串欄變更：acctCode 改為 42180000 時補表頭客戶碼
   */
  onTextEdit(row: ArCarryDetailRow, key: string, value: string): void {
    row[key] = value;
    if (key === 'acctCode') {
      this.fillCusterCodeIfNeeded(row);
    }
  }

  /**
   * 金額變更：比照請款依匯率互算原幣／本幣（含稅基）
   */
  onAmountEdit(row: ArCarryDetailRow, key: string, raw: string | number): void {
    const input = this.formatService.toDecimal(raw);
    const rate = this.formatService.toDecimal(row.rate ?? 1);
    const isNtd = this.isLocalCurrencyNtd(row);

    if (key === 'actamt1') {
      const amt1 = this.normalizeDocAmount(input, isNtd);
      row.actamt1 = amt1;
      row.actamt2 = this.normalizeLocalAmount(new Decimal(amt1).times(rate), isNtd);
      if (row.actamt2 === 0) {
        row.actamt1 = 0;
      }
      return;
    }
    if (key === 'actamt2') {
      const amt2 = this.normalizeLocalAmount(input, isNtd);
      row.actamt2 = amt2;
      const amt1Raw = rate.isZero() ? new Decimal(0) : new Decimal(amt2).div(rate);
      row.actamt1 = this.normalizeDocAmount(amt1Raw, isNtd);
      if (row.actamt1 === 0) {
        row.actamt2 = 0;
      }
      return;
    }
    if (key === 'taxAmt1') {
      const tax1 = this.normalizeDocAmount(input, isNtd);
      row.taxAmt1 = tax1;
      row.taxAmt2 = this.normalizeLocalAmount(new Decimal(tax1).times(rate), isNtd);
      if (row.taxAmt2 === 0) {
        row.taxAmt1 = 0;
      }
      return;
    }
    if (key === 'taxAmt2') {
      const tax2 = this.normalizeLocalAmount(input, isNtd);
      row.taxAmt2 = tax2;
      const tax1Raw = rate.isZero() ? new Decimal(0) : new Decimal(tax2).div(rate);
      row.taxAmt1 = this.normalizeDocAmount(tax1Raw, isNtd);
      if (row.taxAmt1 === 0) {
        row.taxAmt2 = 0;
      }
    }
  }

  /**
   * 送出 updates／inserts／deletes；失敗時保留彈窗供修正
   */
  save(): void {
    const payload = this.collectSavePayload();
    if (payload.updates.length === 0 && payload.inserts.length === 0 && payload.deletes.length === 0) {
      this.message.info(this.translate.instant('ar-carry-detail.no-change'));
      return;
    }
    this.isSaving = true;
    this.arPaymentService.updateCarryDetails(this.rno, payload).subscribe({
      next: (res) => {
        this.isSaving = false;
        if (res && res.status === 200 && res.body?.status === 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.showEditModal = false;
          this.editRows = [];
          this.deletedIds = [];
          this.load();
          return;
        }
        this.showError(res?.body?.message);
      },
      error: () => {
        this.isSaving = false;
        this.showError();
      },
    });
  }

  /**
   * 重新產生入賬資料（按鈕已以 popconfirm 確認）
   */
  regenerate(): void {
    this.isRegenerating = true;
    this.arPaymentService.regenerateCarry(this.rno).subscribe({
      next: (res) => {
        this.isRegenerating = false;
        if (res && res.status === 200 && res.body?.status === 1) {
          this.message.success(this.translate.instant('operate-successfully'));
          this.load();
          return;
        }
        this.showError(res?.body?.message);
      },
      error: () => {
        this.isRegenerating = false;
        this.showError();
      },
    });
  }

  /**
   * 後端成功訊息（無需再提示）
   */
  private isOkMessage(message: string): boolean {
    const normalized = message.trim().toLowerCase();
    return normalized === 'ok' || normalized === 'success';
  }

  /**
   * 套用 API 回應
   */
  private applyView(view: ArCarryView | null | undefined): void {
    if (!view) {
      this.reset();
      return;
    }
    this.heads = (view.heads ?? []).map((head) => ({
      ...head,
      carryDetails: head.carryDetails ?? [],
    }));
    this.canView = !!view.canView;
    this.canEdit = !!view.canEdit;
    this.canRegenerate = !!view.canRegenerate;
    this.customerCode = (view.customerCode ?? '').toString().trim();
  }

  /**
   * 清空狀態
   */
  private reset(): void {
    this.heads = [];
    this.canView = false;
    this.canEdit = false;
    this.canRegenerate = false;
    this.showEditModal = false;
    this.editRows = [];
    this.deletedIds = [];
    this.customerCode = '';
  }

  /**
   * 編輯彈窗列補上表頭欄位，顯示與主表一致
   */
  private mergeHeadFields(head: ArCarryHeadRow, row: ArCarryDetailRow): ArCarryDetailRow {
    return {
      ...row,
      carryNo: row.carryNo || head.carryNo,
      seq: row.seq ?? head.seq,
      postStatus: head.postStatus,
      docNo: row.docNo || head.docNo,
      docDate: this.toEditDate(row.docDate || head.docDate),
      postDate: this.toEditDate(row.postDate || head.postDate),
      companySap: row.companySap || head.companySap,
      baseCurr: row.baseCurr || head.baseCurr,
      rate: row.rate ?? head.rate,
      docTyp: row.docTyp || head.doctyp,
      ref: row.ref || head.reference,
    };
  }

  /**
   * 組存檔 payload：既有列 updates、temp 列 inserts、deletedIds
   */
  private collectSavePayload(): ArCarryDetailSave {
    const originals = new Map(
      this.heads.flatMap((head) =>
        (head.carryDetails ?? []).map((row) => [row.id, this.mergeHeadFields(head, row)] as const)
      )
    );
    const updates: ArCarryDetailEdit[] = [];
    const inserts: ArCarryDetailInsert[] = [];

    for (const row of this.editRows) {
      this.fillCusterCodeIfNeeded(row);
      if (this.isTempId(row.id)) {
        const sourceId = (row.sourceId || '').toString();
        if (!sourceId || this.isTempId(sourceId)) {
          continue;
        }
        const insert: ArCarryDetailInsert = { sourceId };
        const source = originals.get(sourceId);
        for (const key of EDITABLE_KEYS) {
          this.assignChangedField(insert, key, row, source);
        }
        inserts.push(insert);
        continue;
      }

      const original = originals.get(row.id);
      if (!original) {
        continue;
      }
      const edit: ArCarryDetailEdit = { id: row.id };
      let changed = false;
      for (const key of EDITABLE_KEYS) {
        if (this.assignChangedField(edit, key, row, original)) {
          changed = true;
        }
      }
      if (changed) {
        updates.push(edit);
      }
    }

    return {
      updates,
      inserts,
      deletes: [...new Set(this.deletedIds)],
    };
  }

  /**
   * 有異動則寫入目標物件，回傳是否寫入
   */
  private assignChangedField(
    target: Record<string, any>,
    key: ArCarryEditableKey,
    row: ArCarryDetailRow,
    original: ArCarryDetailRow | undefined
  ): boolean {
    if (AMOUNT_EDIT_KEYS.has(key)) {
      const current = this.numberOrNull(row[key]);
      const before = this.numberOrNull(original?.[key]);
      if (current !== before && current !== null) {
        target[key] = current;
        return true;
      }
      return false;
    }
    if (DATE_EDIT_KEYS.has(key)) {
      const current = this.dateKey(row[key]);
      const before = this.dateKey(original?.[key]);
      if (current !== before && current) {
        target[key] = current;
        return true;
      }
      return false;
    }
    const current = (row[key] ?? '').toString().trim();
    const before = (original?.[key] ?? '').toString().trim();
    if (current !== before) {
      target[key] = current;
      return true;
    }
    return false;
  }

  /**
   * acctcode=42180000 且客戶碼空時帶入表頭
   */
  private fillCusterCodeIfNeeded(row: ArCarryDetailRow): void {
    if ((row.acctCode ?? '').toString().trim() !== PARTNER_REQUIRED_ACCT) {
      return;
    }
    if ((row.custerCode ?? '').toString().trim()) {
      return;
    }
    if (!this.customerCode) {
      return;
    }
    row.custerCode = this.customerCode;
  }

  /**
   * 前端暫存列 id
   */
  private isTempId(id: string | undefined | null): boolean {
    return !!id && id.toString().startsWith('temp_');
  }

  /**
   * 顯示錯誤（後端以 br 串接多筆）
   */
  private showError(message?: string): void {
    this.modal.error({
      nzTitle: this.translate.instant('operate-failed'),
      nzContent: message || this.translate.instant('server-error'),
    });
  }

  /**
   * 本位幣是否 NTD／TWD（整數）
   */
  private isLocalCurrencyNtd(row: ArCarryDetailRow): boolean {
    const curr = (row.baseCurr || '').toUpperCase();
    return curr === 'NTD' || curr === 'TWD';
  }

  /**
   * 原幣金額捨入
   */
  private normalizeDocAmount(value: Decimal, isNtd: boolean): number {
    const places = isNtd ? 0 : 2;
    return value.toDecimalPlaces(places, Decimal.ROUND_HALF_UP).toNumber();
  }

  /**
   * 本位幣金額捨入
   */
  private normalizeLocalAmount(value: Decimal, isNtd: boolean): number {
    const places = isNtd ? 0 : 2;
    return value.toDecimalPlaces(places, Decimal.ROUND_HALF_UP).toNumber();
  }

  /**
   * 編輯用日期（Date 或 null）
   */
  private toEditDate(value: string | Date | null | undefined): Date | null {
    if (value === null || value === undefined || value === '') {
      return null;
    }
    if (value instanceof Date) {
      return value;
    }
    const text = String(value).slice(0, 10);
    const parsed = new Date(text);
    if (Number.isNaN(parsed.getTime())) {
      return null;
    }
    return parsed;
  }

  /**
   * 日期比對鍵 yyyy-MM-dd
   */
  private dateKey(value: unknown): string {
    if (value === null || value === undefined || value === '') {
      return '';
    }
    if (value instanceof Date) {
      const y = value.getFullYear();
      const m = String(value.getMonth() + 1).padStart(2, '0');
      const d = String(value.getDate()).padStart(2, '0');
      return `${y}-${m}-${d}`;
    }
    return String(value).slice(0, 10);
  }

  /**
   * 數字正規化（null 表示空）
   */
  private numberOrNull(value: unknown): number | null {
    if (value === null || value === undefined || value === '') {
      return null;
    }
    const n = Number(value);
    if (Number.isNaN(n)) {
      return null;
    }
    return n;
  }
}
