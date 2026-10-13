import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { TableColumnModel } from 'src/app/shared/models';
import { ArPaymentService } from '../../services/ar-payment';
import {
  ArCarryDetailEdit,
  ArCarryDetailRow,
  ArCarryEditableKey,
  ArCarryHeadRow,
  ArCarryTotals,
  ArCarryView,
} from './classes/data-item';
import { ArCarryDetailTableColumn } from './classes/table-column';

/** 會計可編輯欄位長度上限（同後端 ERSConsts.ArCashCarry.EditableFieldLengths） */
const EDITABLE_MAX_LENGTH: Record<ArCarryEditableKey, number> = {
  custerCode: 10,
  tradingPartner: 20,
  lineText: 50,
  asinmnt: 18,
  costCenter: 10,
  orderNo: 12,
  profiCenter1: 10,
};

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

  heads: ArCarryHeadRow[] = [];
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

  constructor(
    private arPaymentService: ArPaymentService,
    private message: NzMessageService,
    private modal: NzModalService,
    private translate: TranslateService,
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
    return Object.prototype.hasOwnProperty.call(EDITABLE_MAX_LENGTH, key);
  }

  /**
   * 可編輯欄位長度上限（同 SAP 欄位長度）
   */
  maxLengthOf(key: string): number {
    return EDITABLE_MAX_LENGTH[key as ArCarryEditableKey];
  }

  /**
   * 是否為金額欄位（千分位顯示）
   */
  isAmountColumn(key: string): boolean {
    return key === 'actamt1' || key === 'actamt2' || key === 'taxAmt1' || key === 'taxAmt2';
  }

  /**
   * 42180000 科目缺客戶代碼／Trading Partner 時標紅提示（不阻擋存檔）
   */
  isPartnerMissing(row: ArCarryDetailRow, key: string): boolean {
    if (row.acctCode !== PARTNER_REQUIRED_ACCT) {
      return false;
    }
    if (key !== 'custerCode' && key !== 'tradingPartner') {
      return false;
    }
    return !(row[key] ?? '').toString().trim();
  }

  /**
   * DR 類型才顯示借貸合計
   */
  isDebitHead(head: ArCarryHeadRow): boolean {
    return (head.doctyp ?? '').toUpperCase() === 'DR';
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
    this.editRows = this.allRows().map((row) => ({ ...row }));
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
  }

  /**
   * 僅送出有異動的明細列；失敗時保留彈窗供修正
   */
  save(): void {
    const edits = this.collectEdits();
    if (edits.length === 0) {
      this.message.info(this.translate.instant('ar-carry-detail.no-change'));
      return;
    }
    this.isSaving = true;
    this.arPaymentService.updateCarryDetails(this.rno, edits).subscribe({
      next: (res) => {
        this.isSaving = false;
        if (res && res.status === 200 && res.body?.status === 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.showEditModal = false;
          this.editRows = [];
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
  }

  /**
   * 所有主檔下的明細列
   */
  private allRows(): ArCarryDetailRow[] {
    const rows: ArCarryDetailRow[] = [];
    for (const head of this.heads) {
      rows.push(...(head.carryDetails ?? []));
    }
    return rows;
  }

  /**
   * 比對原資料組出異動清單（值已 trim）
   */
  private collectEdits(): ArCarryDetailEdit[] {
    const originals = new Map(this.allRows().map((row) => [row.id, row]));
    const edits: ArCarryDetailEdit[] = [];
    for (const row of this.editRows) {
      const original = originals.get(row.id);
      if (!original) {
        continue;
      }
      const edit: ArCarryDetailEdit = { id: row.id };
      let changed = false;
      for (const key of Object.keys(EDITABLE_MAX_LENGTH) as ArCarryEditableKey[]) {
        const current = (row[key] ?? '').toString().trim();
        const before = (original[key] ?? '').toString().trim();
        if (current !== before) {
          edit[key] = current;
          changed = true;
        }
      }
      if (changed) {
        edits.push(edit);
      }
    }
    return edits;
  }

  /**
   * 顯示錯誤（後端以 <br/> 串接多筆）
   */
  private showError(message?: string): void {
    this.modal.error({
      nzTitle: this.translate.instant('operate-failed'),
      nzContent: message || this.translate.instant('server-error'),
    });
  }
}
