import { Component, Input, Output, EventEmitter, OnInit, OnChanges, SimpleChanges, ElementRef, ViewChild, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { EnvironmentconfigService } from 'src/app/shared/service/environmentconfig.service';
import lodashCloneDeep from 'lodash-es/cloneDeep';
import lodashEach from 'lodash-es/each';
import lodashOrderBy from 'lodash-es/orderBy';
import {
  AccountingDetailEditableColumns,
  AccountingDetailAmountColumns,
  AccountingDetailDateColumns,
  AccountingDetailSelectColumns,
  AccountingDetailAreaEditableConfig
} from './classes/data-item';
import { AccountingDetailTableColumn } from './classes/table-column';
import { UntypedFormBuilder } from '@angular/forms';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { TranslateService } from '@ngx-translate/core';
import { CommonService } from 'src/app/shared/service/common.service';
import { FormatService } from 'src/app/shared/service/format.service';
import { CashCarry_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import Decimal from 'decimal.js';
import { dateToString2, convertToAsiaTime } from 'src/app/shared/service/date';
import { ERSConstants } from 'src/app/common/constant';
import { finalize } from 'rxjs';
import { Console } from 'console';
@Component({
  standalone: false,
  selector: 'app-cash-carry-detail-table',
  templateUrl: './CashCarrytable.component.html',
  styleUrls: ['./CashCarrytable.component.scss']
})
export class CashCarryTableComponent implements OnInit, OnChanges, OnDestroy {
  readonly tagColors = CashCarry_TAG_COLORS;
  /** Line Text 欄位最大字數（與後端 FieldLengthLimit 一致） */
  private static readonly LINE_TEXT_MAX_LENGTH = 50;
  // 父元件傳入的必要參數
  @Input() rno: string = '';
  @Input() company: string = '';
  @Input() area: string = '';
  @Input() userInfo: any;
  @Input() actamt: number = 0; // 實際報銷總金額
  @Input() baseCurrency: string = ''; // 基準幣別
  @Input() signList: any[]; //所有签核流程

  // 表格數據和欄位
  public tableData: any[] = [];
  /** 畫面上顯示的欄位（隱藏 hiddenInUI 的欄位；API/下載仍使用完整 tableData） */
  get tableColumns(): any[] {
    return AccountingDetailTableColumn.filter((c: any) => !c.hiddenInUI);
  }
  /** 編輯彈出視窗內顯示的欄位（再排除 hiddenInEditModal；資料仍保留於 tableData 並會傳至後端） */
  get editModalColumns(): any[] {
    const areaKey = (this.area || '').toUpperCase();
    return AccountingDetailTableColumn.filter((c: any) => {
      if (c.hiddenInUI) {
        return false;
      }
      if (c.columnKey === 'specgl' && areaKey === 'MY') {
        return true;
      }
      return !c.hiddenInEditModal;
    });
  }
  /** 編輯彈窗表格用欄位：TW 地區移除 seq 欄位排序，其他照舊 */
  get editModalColumnsForTable(): any[] {
    const cols = this.editModalColumns;
    if ((this.area || '').toUpperCase() !== 'TW') return cols;
    return cols.map((c: any) =>
      c.columnKey === 'seq' ? { ...c, sortFn: null } : c
    );
  }
  /**
   * 編輯彈窗表格資料（僅編輯彈窗使用）。
   * TW：開啟彈窗當下已為 postkey=31/39 的 DB 列不顯示；新增列或編輯中改為 31/39 仍顯示。
   * 主畫面列表請用 tableData（完整顯示）。
   */
  get editModalTableData(): any[] {
    const data = this.tableData || [];
    if ((this.area || '').toUpperCase() !== 'TW') {
      return data;
    }
    return data.filter((row: any) => !this.twEditModalHiddenRowIds.has(String(row?.id ?? '')));
  }
  orginalAccountingDetailsList: any[] = [];
  currList: any[] = [];
  orderList: any[] = [];
  isLoading = false;
  isSaveLoading = false;
  hasReversedStatus = false;
  // 是否可新增编辑
  canNewOrEdit: boolean = true;
  // 是否具備 Finance1 / Finance2 角色權限（透過 API 檢查）
  hasFinanceRole: boolean = false;
  // 當前簽核流程是否為 Finance1、Finance2 或 Finance1ReverseResend
  isCurrentStepFinance: boolean = false;
  // 判斷是否為 MX 地區
  isMXRegion: boolean = false;
  // 修改更新統一紀錄
  showEditAccountingDetails: boolean = false;
  @ViewChild('editModalTableContainer') editModalTableContainer?: ElementRef<HTMLElement>;
  private editModalResizeObserver: ResizeObserver | null = null;
  private editModalTableScrollY: string = 'calc(70vh - 200px)';
  // 批量更新相關
  ADAccountNumber: string = '';
  ADTaxCode: string = '';
  ADLineText: string = '';
  /** 批量更新-Posting Date (TW only) */
  ADPostDate: Date | null = null;
  /** 批量刪除確認 */
  showBatchDeleteConfirm: boolean = false;
  /** 新增明細確認 */
  showAddNewRowConfirm: boolean = false;
  private editableColumnSet = new Set<string>(AccountingDetailEditableColumns);
  private readonly amountColumnSet = new Set<string>(AccountingDetailAmountColumns);
  private readonly dateColumnSet = new Set<string>(AccountingDetailDateColumns);
  private readonly selectColumnSet = new Set<string>(AccountingDetailSelectColumns);
  /**
   * 貸方匯總行：一般單據為 31/39；折讓單為 21（由後端調整產出）
   * 顯示、同步、檢核邏輯需一併處理。
   */
  private static readonly POSTKEY_CREDIT_LINES = new Set<string>(['31', '39', '21']);
  private static isCreditLinePostkey(pk: any): boolean {
    return CashCarryTableComponent.POSTKEY_CREDIT_LINES.has(String(pk ?? ''));
  }
  /** TW 編輯彈窗：開啟當下即為 postkey=31/39 的 DB 列 id（新增/編輯中改為 31 不在此集合） */
  private twEditModalHiddenRowIds = new Set<string>();
  // 是否所有明細都是 Posted 狀態
  isAllPosted: boolean = false;
  // 是否可以重新抛送（單據已關閉 且 是 Finance2 角色）
  canRePost: boolean = false;
  // 重新抛送按钮加载状态
  isRePostLoading: boolean = false;
  // 重新拋送（生成入賬明細）按鈕加載狀態
  isRepostLoading: boolean = false;
  // 是否可以駁回（所有明細都已迴轉）
  canReject: boolean = false;
  // 駁回彈出視窗顯示狀態
  showRejectModal: boolean = false;
  showReturnModal: boolean = false;
  // 駁回原因
  rejectComment: string = '';
  returnComment: string = '';
  isQueryLoading = false;
  // 批量更新勾選狀態
  setOfCheckedId = new Set<string>();
  isAllChecked = false;
  isIndeterminate = false;
  // 用於生成新增明細的唯一臨時 ID
  private tempIdCounter = 0;

  /**
   * 取得新增一筆空白列時的預設值，避免必填欄位傳 null 導致後端檢核失敗
   * 字串欄位給 ''、數字欄位給 0、日期欄位給當日
   * 若有現有明細，formcode 與其他「非編輯、非隱藏」欄位從第一筆帶入預設值（用戶無法在 UI 填寫，故由此處給值）
   */
  private getDefaultNewRow(): Record<string, any> {
    const now: Date = new Date();
    // 倒數第一筆資料
    const first = (this.tableData && this.tableData.length > 0) ? this.tableData[this.tableData.length - 1] : null;
    const fallbackPaytyp = (this.tableData || [])
      .slice()
      .reverse()
      .map((r: any) => (r?.paytyp ?? '').toString().trim())
      .find((v: string) => !!v) || 'T';
    const fallbackPayterm = (this.tableData || [])
      .slice()
      .reverse()
      .map((r: any) => (r?.payterm ?? '').toString().trim())
      .find((v: string) => !!v) || '';

    const defaults: Record<string, any> = {
      carryno: 0,
      seq: 0,
      CarryItem: 0,
      carritem: 0,
      post_status: 'Unposted',
      docno: '',
      sapmessage: '',
      docdate: now,
      // 新增明細：Posting Date 預設null
      postdate: null,
      companysap: '',
      // 單據幣別：優先沿用既有明細（對應 carryHead），沒有才 fallback 用 head/baseCurrency
      headBaseCurr: (first?.headBaseCurr || this.baseCurrency || ''),
      basecurr: this.baseCurrency || '',
      rate: 1,
      ref: '',
      dochead: '',
      doctyp: 'KR',
      postkey: '',
      acctcode: '',
      specgl: '',
      actamt1: 0,
      actamt2: 0,
      // Payment Method / Payment Term：新增列無 UI 編輯時，優先沿用其他明細；若都沒有再給空/預設
      paytyp: fallbackPaytyp,
      payterm: fallbackPayterm,
      baslindate: now,
      txtcode: '',
      taxamt1: 0,
      taxamt2: 0,
      wtaxtyp: '',
      wtaxcode: '',
      wtaxamt1: 0,
      wtaxamt2: 0,
      costcenter: '',
      order: '',
      linetext: '',
      asinmnt: '',
      proficenter1: '',
      proficenter2: '',
      custercode: '',
      plant: '',
      busityp: '',
      ecuster: '',
      mtrldiv: '',
      salsdiv: '',
      ref1: '',
      ref2: '',
      ref3: '',
      formcode: '',
      pstitem: 0,
      stat: 'Y',
      excelline: '',
      tradingpartner: '',
      acctant: '',
      bank: '',
      unifycode: '',
      certificate: '',
      item: 0,
      docdateDisplay: dateToString2(convertToAsiaTime(now, false)),
      postdateDisplay: '',
      baslindateDisplay: dateToString2(now),
      docdateForEdit: convertToAsiaTime(now, false),
    };

    // 若有現有明細：formcode 及所有「非編輯、非隱藏」欄位從倒數第一筆帶入預設值
    if (first) {
      const nonEditableVisibleKeys = AccountingDetailTableColumn
        .filter((c: any) => !c.hiddenInUI)
        .map((c: any) => c.columnKey)
        .filter((key: string) => !this.editableColumnSet.has(key));
        console.log('nonEditableVisibleKeys', nonEditableVisibleKeys);
      const keysFromFirst = ['formcode', ...nonEditableVisibleKeys];
      keysFromFirst.forEach((key: string) => {
        if (first[key] !== undefined && first[key] !== null) {
          defaults[key] = first[key];
          console.log('defaults[key]', defaults[key]);
        }
      });
      // 若從第一筆帶入日期欄位，同步顯示用欄位
      if (first.docdate != null) {
        defaults.docdateDisplay = first.docdateDisplay ?? (typeof first.docdate === 'string' ? first.docdate : dateToString2(convertToAsiaTime(new Date(first.docdate), false)));
        defaults.docdateForEdit = first.docdateForEdit ?? (first.docdate ? convertToAsiaTime(new Date(first.docdate), false) : now);
      }
      if (first.postdate != null) {
        defaults.postdateDisplay = first.postdateDisplay ?? (typeof first.postdate === 'string' ? first.postdate : dateToString2(new Date(first.postdate)));
      }
      if (first.baslindate != null) {
        defaults.baslindateDisplay = first.baslindateDisplay ?? (typeof first.baslindate === 'string' ? first.baslindate : dateToString2(new Date(first.baslindate)));
      }
      if (first.actrate != null) {
        defaults.actrate = first.actrate ?? 1;
      }
    }

    return defaults;
  }

  @Output() validationResult = new EventEmitter<{ isValid: boolean, errorMessage?: string }>();
  @Output() carryDetailData = new EventEmitter<any[]>();

  /**
   * 表格滾動配置，高度根據視窗大小動態計算
   */
  getTableScrollConfig(): { x: string, y: string } {
    return {
      x: '100%',
      y: this.editModalTableScrollY
    };
  }

  constructor(
    private Service: WebApiService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private fb: UntypedFormBuilder,
    private message: NzMessageService,
    private modal: NzModalService,
    public translate: TranslateService,
    private commonSrv: CommonService,
    private formatService: FormatService,
    private cdr: ChangeDetectorRef,
  ) { }

  ngOnDestroy(): void {
    this.teardownEditModalResizeObserver();
  }

  private setupEditModalResizeObserver(): void {
    this.teardownEditModalResizeObserver();
    const el = this.editModalTableContainer?.nativeElement;
    if (!el || typeof ResizeObserver === 'undefined') {
      return;
    }

    const update = () => this.updateEditModalTableScrollY();
    this.editModalResizeObserver = new ResizeObserver(() => update());
    this.editModalResizeObserver.observe(el);
    // 立即算一次（避免第一次開啟還用舊值）
    update();
  }

  private teardownEditModalResizeObserver(): void {
    this.editModalResizeObserver?.disconnect();
    this.editModalResizeObserver = null;
  }

  private updateEditModalTableScrollY(): void {
    const container = this.editModalTableContainer?.nativeElement;
    if (!container) return;

    // container 內包含整個 table（header/body/pagination），nzScroll.y 只控制 body 高度
    // 因此需要扣掉「實際」的表頭與分頁高度，避免留白太多或出現第二層捲動。
    const containerH = container.clientHeight;
    const tableHeaderH =
      container.querySelector<HTMLElement>('.ant-table-header')?.offsetHeight ??
      container.querySelector<HTMLElement>('thead')?.offsetHeight ??
      0;
    const paginationH = container.querySelector<HTMLElement>('.ant-pagination')?.offsetHeight ?? 0;
    const extraPadding = 16; // container 內 padding/間距的保守扣除

    const reserved = tableHeaderH + paginationH + extraPadding;
    // 強制最小 70px：保留至少一行的顯示空間
    const y = Math.max(containerH - reserved, 70);
    this.editModalTableScrollY = `${y}px`;
  }

  ngOnInit(): void {
    this.refreshEditableColumns();
    // 元件初始化時自動調用 API 獲取數據
    this.getCashCarryDetailData();
    this.getCurrency();
    this.getOrderList();
    this.GetAppconfig();
    // 檢查是否可以重新抛送
    this.checkRePostPermission();
    // 檢查 Finance 權限（角色檢查和流程檢查）
    this.checkFinancePermission();
    // 檢查是否可以駁回
    this.checkRejectPermission();
  }

  get showRejectButton(): boolean {
    // canReject 为 true，signList 为空或不是数组时返回 false
    if (!this.canReject) return false;
    if (!this.signList || !Array.isArray(this.signList)) return false;
    // 只要有 Finance1ReverseReturn 或 Finance1ReverseReject 就隐藏按钮
    const hasFinance1ReverseReject = this.signList.some(item => item.step === ERSConstants.FlowStep.Finance1ReverseReturn || item.step === ERSConstants.FlowStep.Finance1AllReverseReturn || item.step === ERSConstants.FlowStep.Finance1ReverseReject);
    return !hasFinance1ReverseReject;
  }

  get showReturnButton(): boolean {
    // 只有 hasReversedStatus 为 true 且 signList 不包含 Finance1ReverseReturn 或 Finance1ReverseReject 时才显示按钮
    if (!this.hasReversedStatus) return false;
    if (!this.signList || !Array.isArray(this.signList)) return true;
    const hasFinance1ReverseReturn = this.signList.some(item => item.step === ERSConstants.FlowStep.Finance1ReverseReturn || item.step === ERSConstants.FlowStep.Finance1AllReverseReturn || item.step === ERSConstants.FlowStep.Finance1ReverseReject);
    return !hasFinance1ReverseReturn;
  }

  /**
   * 是否顯示重新產生入帳按鈕（當前簽核是 Finance1 且入賬明細為空）
   */
  get showRepostButton(): boolean {
    // 檢查入賬明細是否為空
    if (!this.tableData || this.tableData.length > 0) return false;

    // 檢查當前簽核流程是否為 Finance1
    if (!this.signList || !Array.isArray(this.signList) || this.signList.length === 0) return false;

    const currentStep = this.signList.find(
      step => step.status === ERSConstants.FormStatus.PendingApproval
    );

    if (!currentStep) return false;

    const stepName = currentStep.step;

    return stepName === ERSConstants.FlowStep.Finance1 && this.hasFinanceRole;
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['rno'] && changes['rno'].currentValue !== changes['rno'].previousValue) {
      if (this.rno) {
        this.getCashCarryDetailData();
        this.checkRePostPermission();
        this.checkFinancePermission();
        this.checkRejectPermission();
      }
    }
    // 當 company 改變時重新判斷
    if (changes['company'] && changes['company'].currentValue !== changes['company'].previousValue) {
      this.refreshEditableColumns();
      this.checkRePostPermission();
      this.checkFinancePermission();
      this.checkRejectPermission();
    }
    if (changes['area'] && changes['area'].currentValue !== changes['area'].previousValue) {
      this.refreshEditableColumns();
    }
    // 當 signList 改變時重新檢查流程
    if (changes['signList'] && changes['signList'].currentValue !== changes['signList'].previousValue) {
      this.checkCurrentStepIsFinance();
    }
    // 當 baseCurrency 改變時更新 headBaseCurr
    if (changes['baseCurrency'] && changes['baseCurrency'].currentValue !== changes['baseCurrency'].previousValue) {
      if (this.tableData && this.tableData.length > 0) {
        this.tableData.forEach(item => {
          // 只更新「沒有後端 carryHead 幣別」的列，避免覆寫正確來源
          if (!item.headBaseCurr) {
            item.headBaseCurr = this.baseCurrency;
          }
        });
        this.tableData = [...this.tableData];
      }
    }
  }
  /**
   * 使用者資訊
   */
  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) {
      this.message.error(
        'Can not get user information. Please refresh the page...',
        { nzDuration: 6000 }
      );
    }
  }
  /**
   * 判斷資料列是否為新增的資料（檢查 historyUpdate 是否包含 'NEW'）
   */
  isRowNew(rowData: any): boolean {
    if (!rowData?.historyUpdate) {
      return false;
    }
    try {
      const historyArray = typeof rowData.historyUpdate === 'string'
        ? JSON.parse(rowData.historyUpdate)
        : rowData.historyUpdate;
      return Array.isArray(historyArray) && historyArray.includes('NEW');
    } catch {
      return false;
    }
  }
  /**
   * 判斷指定欄位是否可供編輯
   */
  isEditableCell(columnKey: string, rowData: any): boolean {
    // Posted 狀態不可編輯該條明細
    if (rowData?.post_status === 'Posted') {
      return false;
    }
    // 地區可編輯設定；新增列可編輯全部
    return this.isRowNew(rowData) || this.editableColumnSet.has(columnKey);
  }
  /**
   * 判斷欄位是否需顯示下拉選單
   */
  shouldRenderSelect(columnKey: string, rowData: any): boolean {
    return this.selectColumnSet.has(columnKey) && this.isEditableCell(columnKey, rowData);
  }
  /**
   * 判斷欄位是否需顯示日期選擇器
   */
  shouldRenderDatePicker(columnKey: string, rowData: any): boolean {
    return this.dateColumnSet.has(columnKey) && this.isEditableCell(columnKey, rowData);
  }
  /**
   * 判斷欄位是否需顯示文字輸入框
   */
  shouldRenderTextInput(columnKey: string, rowData: any): boolean {
    return this.isEditableCell(columnKey, rowData) &&
      !this.shouldRenderSelect(columnKey, rowData) &&
      !this.shouldRenderDatePicker(columnKey, rowData);
  }
  /**
   * 取得欄位對應的下拉選單佔位文字
   */
  getSelectPlaceholder(columnKey: string): string {
    if (columnKey === 'order') {
      return this.translate.instant('tips.input-project-code-search');
    }
    return '';
  }
  /**
   * 取得欄位對應的下拉選單選項
   */
  getSelectOptions(columnKey: string): any[] {
    if (columnKey === 'basecurr') {
      return this.currList;
    }
    if (columnKey === 'order') {
      return this.orderList;
    }
    return [];
  }
  /**
   * 取得下拉選項的值
   */
  getSelectValue(columnKey: string, option: any): string {
    if (columnKey === 'order') {
      if (typeof option === 'string' && option.includes('-')) {
        return option.split('-')[0];
      }
      return option;
    }
    return option;
  }
  /**
   * 取得下拉選項的顯示文字
   */
  getSelectLabel(columnKey: string, option: any): string {
    if (option === null || option === undefined) {
      return '';
    }
    if (columnKey === 'order') {
      return option;
    }
    return `${option}`;
  }
  /**
   * 依據地區配置更新可編輯欄位清單
   */
  private refreshEditableColumns(): void {
    const updatedColumns = new Set<string>(AccountingDetailEditableColumns);
    const areaKey = (this.area || '').toUpperCase();
    const additionalColumns = AccountingDetailAreaEditableConfig[areaKey];

    if (additionalColumns && additionalColumns.length > 0) {
      additionalColumns.forEach(columnKey => updatedColumns.add(columnKey));
    }

    this.editableColumnSet = updatedColumns;
  }
  /**
   * 取得文字輸入欄位的最大長度限制
   */
  getInputMaxLength(columnKey: string): number | null {
    if (['acctcode', 'costcenter', 'txtcode'].includes(columnKey)) {
      return 20;
    }
    if (columnKey === 'linetext') {
      return null;
    }
    return 500;
  }
  /**
   * 判斷 Line Text 是否超過最大字數限制
   */
  isLineTextExceedsMaxLength(value: string | null | undefined): boolean {
    const text = value ?? '';
    return text.length > CashCarryTableComponent.LINE_TEXT_MAX_LENGTH;
  }
  /**
   * 判斷是否顯示成本中心錯誤訊息
   */
  shouldShowCostCenterError(rowData: any): boolean {
    return rowData?.costcenterStatus == false;
  }
  /**
   * 判斷欄位是否需要高亮顯示
   */
  shouldHighlightCell(rowData: any, columnKey: string): boolean {
    return Array.isArray(rowData?.historyUpdate) && rowData.historyUpdate.includes(columnKey);
  }
  /**
   * 取得顯示用欄位值
   */
  getDisplayValue(rowData: any, columnKey: string): string {
    if (!rowData) {
      return '';
    }

    if (this.dateColumnSet.has(columnKey)) {
      const displayKey = `${columnKey}Display`;
      if (rowData[displayKey]) {
        return rowData[displayKey];
      }
      if (rowData[columnKey]) {
        return dateToString2(new Date(rowData[columnKey]));
      }
      return '';
    }

    if (this.amountColumnSet.has(columnKey)) {
      const originalValue = rowData[columnKey];
      if (originalValue === null || originalValue === undefined || originalValue === '') {
        return '';
      }
      const decimalValue = new Decimal(originalValue || 0);
      return decimalValue.toNumber().toLocaleString(undefined, {
        minimumFractionDigits: 0,
        maximumFractionDigits: 2
      });
    }

    // 處理 CarryItem 欄位：嘗試多種可能的欄位名稱格式
    if (columnKey === 'CarryItem') {
      const value = rowData['CarryItem'] ?? rowData['carryItem'] ?? rowData['carritem'] ?? null;
      if (value !== null && value !== undefined) {
        return String(value);
      }
      return '';
    }

    const value = rowData[columnKey];
    // 處理數字型態：0 也是有效值，不應被轉為空字串
    if (typeof value === 'number') {
      return String(value);
    }
    return value ?? '';
  }
  /**
   * 處理一般輸入欄位的變更事件
   * Document date / Posting date 依 seq 在 onDateChange 同步
   * Reference 依 seq 同步後，再依 ref 合併或拆分 seq（相同 ref 共用 seq；新 ref 分配獨立 seq）
   * Unify code、Line Text、Certificate 依 seq 同步（修改 40 line 時會同步同 seq 的 31 line）
   * Tax Code 改為 21 時（postkey=40）：同 line 的 Certificate 設 1 並同步同 seq
   * 排除 postkey=50
   */
  onCellValueChange(rowData: any, columnKey: string, newValue: any): void {
    // Tax Base Amount / LC Tax Base Amount：同一條 line 依匯率互算
    if (columnKey === 'taxamt1' || columnKey === 'taxamt2') {
      this.onTaxAmtChange(newValue, rowData, columnKey);
      return;
    }
    if (this.amountColumnSet.has(columnKey)) {
      this.onActAmtChange(newValue, rowData, columnKey);
      return;
    }
    // postkey=31/39/21：Item（CarryItem）為匯總行，固定為 0
    if (columnKey === 'postkey') {
      const pk = newValue != null ? String(newValue).trim() : '';
      rowData.postkey = pk;
      if (CashCarryTableComponent.isCreditLinePostkey(pk)) {
        rowData.CarryItem = 0;
        rowData.carritem = 0;
        if (rowData.carryItem !== undefined) {
          rowData.carryItem = 0;
        }
      }
      this.trackModifiedRow(rowData);
      this.tableData = [...this.tableData];
      return;
    }
    // 修改 Reference：同 seq 同步 ref 後，依 ref 合併或分配獨立 seq
    if (columnKey === 'ref') {
      const newRef = (newValue != null ? newValue : '').toString().trim();
      const oldSeq = rowData.seq;
      rowData.ref = newRef;
      this.syncSameSeqField(oldSeq, 'ref', newRef);
      this.adjustSeqByRefChange(oldSeq, newRef);
      const effectiveSeq = rowData.seq;
      // ref / seq 變更後：同步同 seq 的匯率資訊，避免新增列 rate/actrate 停留在 1
      this.syncSameSeqRates(effectiveSeq);
      this.trackModifiedRow(rowData);
      this.tableData = [...this.tableData];
      return;
    }

    // 修改 Unify code 同 seq 的列同步更新
    if (columnKey === 'unifycode') {
      rowData.unifycode = newValue != null ? newValue : '';
      this.syncSameSeqField(rowData.seq, 'unifycode', newValue != null ? newValue : '', '50');
      this.trackModifiedRow(rowData);
      this.tableData = [...this.tableData];
      return;
    }
    // 修改 Line Text：TW 地區才同 seq 同步；
    if (columnKey === 'linetext') {
      const newLineText = newValue != null ? newValue : '';
      rowData.linetext = newLineText;
      const areaKey = (this.area || '').toUpperCase();
      const pk = (rowData?.postkey ?? '').toString();
      // TW：一般單據由 40 同步 31/39；折讓單由 50 同步 21
      if (areaKey === 'TW' && (pk === '40' || pk === '50')) {
        const seq = rowData.seq;
        const sameSeqRows = (this.tableData || []).filter((r: any) => r.seq == seq);
        const rows40 = sameSeqRows.filter((r: any) => (r?.postkey ?? '') === '40');
        const rows50 = sameSeqRows.filter((r: any) => (r?.postkey ?? '') === '50');
        const has21 = sameSeqRows.some((r: any) => (r?.postkey ?? '') === '21');
        const count40 = rows40.length;

        const syncCreditLine = () => {
          sameSeqRows.forEach((r: any) => {
            const rpk = (r?.postkey ?? '').toString();
            if ((!has21 && (rpk === '31' || rpk === '39')) || (has21 && rpk === '21')) {
              r.linetext = newLineText;
            }
          });
        };

        // 多筆 40：同 seq 內排除 15033100 後 carryitem 最小者才同步 31/39；僅一筆 40 則一律同步
        if (!has21) {
          if (count40 > 1) {
            if (String(rowData?.acctcode ?? '') !== '15033100') {
              const minCarryItem = rows40
                .filter((r: any) => String(r?.acctcode ?? '') !== '15033100')
                .reduce((min: number, r: any) => Math.min(min, r.carryitem ?? r.CarryItem), Infinity);
              const carryItem = rowData.carryitem ?? rowData.CarryItem;
              if (carryItem === minCarryItem) {
                syncCreditLine();
              }
            }
          } else {
            syncCreditLine();
          }
        } else {
          // 折讓單：以 50 為主，任一筆 50 變更都同步 21
          if (rows50.length > 0) {
            syncCreditLine();
          }
        }
      }
      this.trackModifiedRow(rowData);
      this.tableData = [...this.tableData];
      return;
    }
    // 修改 Certificate 同 seq 的列同步更新
    if (columnKey === 'certificate') {
      const newCert = newValue != null ? newValue : '';
      rowData.certificate = newCert;
      this.syncSameSeqField(rowData.seq, 'certificate', newCert, '50');
      this.trackModifiedRow(rowData);
      this.tableData = [...this.tableData];
      return;
    }
    // 修改 Tax Code：
    // - 若改為 RN：同一條 line 的 Tax Base Amount / Local Tax Base Amount 清空
    // - postkey=40 且改為 21 時：同 line 的 Certificate 設 1 並同步同 seq
    if (columnKey === 'txtcode') {
      const newTxt = newValue != null ? String(newValue).trim() : '';
      rowData.txtcode = newTxt;

      if (newTxt.toUpperCase() == 'RN') {
        rowData.taxamt1 = null;
        rowData.taxamt2 = null;
      }

      if (rowData?.postkey == '40' && newTxt == '21') {
        rowData.certificate = '1';
        this.syncSameSeqField(rowData.seq, 'certificate', '1', '50');
      }

      this.trackModifiedRow(rowData);
      this.tableData = [...this.tableData];
      return;
    }

    // 處理 CarryItem 欄位：確保儲存為數字型態
    if (columnKey === 'CarryItem') {
      const numValue = newValue === '' || newValue === null || newValue === undefined
        ? null
        : parseInt(newValue, 10);
      if (!isNaN(numValue)) {
        rowData['CarryItem'] = numValue;
      } else if (newValue === '' || newValue === null || newValue === undefined) {
        rowData['CarryItem'] = null;
      }
    }
    this.trackModifiedRow(rowData);
  }
  /**
   * 處理下拉選單變更事件
   */
  async onSelectChange(rowData: any, columnKey: string, newValue: any): Promise<void> {
    if (columnKey === 'basecurr') {
      rowData[columnKey] = newValue;
      await this.onCurrencyChange(rowData);
      this.trackModifiedRow(rowData);
      return;
    }

    rowData[columnKey] = newValue;
    this.trackModifiedRow(rowData);
  }
  /**
   * 處理下拉選單搜尋事件
   */
  handleSelectSearch(columnKey: string, searchValue: string): void {
    if (columnKey === 'order') {
      this.getOrderList(searchValue);
    }
  }
  /**
   * 登記被修改的入賬明細資料
   */
  private trackModifiedRow(rowData: any): void {
    // 不再需要追蹤狀態，這個方法保留用於未來可能需要的標記功能
  }
  /**
   * 是否可新增编辑
   */
  GetAppconfig() {
    this.commonSrv.CheckAppconfigByCompany('AccountCanNewAndEdit', this.company).subscribe((result) => {
      this.canNewOrEdit = true;
    });
  }
  /**
   * 監聽金額輸入
   */
  private isDocumentCurrencyNTD(rowData: any): boolean {
    return String(rowData?.headBaseCurr ?? '').toUpperCase() === 'NTD';
  }
  private normalizeDocumentCurrencyAmount(rowData: any, value: Decimal.Value): number {
    const d = new Decimal(value || 0);
    // NTD 金額只能為整數
    const normalized = this.isDocumentCurrencyNTD(rowData)
      ? d.toDecimalPlaces(0, Decimal.ROUND_HALF_UP)
      : d.toDecimalPlaces(2, Decimal.ROUND_HALF_UP);
    const n = normalized.toNumber();
    return isNaN(n) ? 0 : n;
  }
  private isLocalCurrencyNTD(rowData: any): boolean {
    return String(rowData?.basecurr ?? '').toUpperCase() === 'NTD';
  }
  private normalizeLocalCurrencyAmount(rowData: any, value: Decimal.Value): number {
    const d = new Decimal(value || 0);
    // NTD 本位幣金額只能為整數
    const normalized = this.isLocalCurrencyNTD(rowData)
      ? d.toDecimalPlaces(0, Decimal.ROUND_HALF_UP)
      : d.toDecimalPlaces(2, Decimal.ROUND_HALF_UP);
    const n = normalized.toNumber();
    return isNaN(n) ? 0 : n;
  }
  onActAmtChange(inputValue: string, rowData: any, columnKey: string): void {
    // Decimal.js 計算
    const inputAmount = new Decimal(inputValue || '0');

    // 更新金額
    if (columnKey === 'actamt1') {
      const rate = new Decimal(rowData.actrate || '1');
      // NTD 時 actamt1 強制整數
      const normalizedActamt1 = this.normalizeDocumentCurrencyAmount(rowData, inputAmount);
      rowData.actamt1 = normalizedActamt1;
      // 只能是數字且不能小於0
      const actamt2Value = new Decimal(normalizedActamt1).times(rate);
      rowData.actamt2 = this.normalizeLocalCurrencyAmount(rowData, actamt2Value);
      if (rowData.actamt2 === 0) {
        rowData.actamt1 = 0;
      }
    } else if (columnKey === 'actamt2') {
      const rate = new Decimal(rowData.actrate || '1');
      // NTD 時 actamt2 強制整數
      const normalizedActamt2 = this.normalizeLocalCurrencyAmount(rowData, inputAmount);
      rowData.actamt2 = normalizedActamt2;
      const actamt1ValueRaw = new Decimal(normalizedActamt2).div(rate);
      const actamt1Value = this.normalizeDocumentCurrencyAmount(rowData, actamt1ValueRaw);
      // 只能是數字且不能小於0
      rowData.actamt1 = isNaN(actamt1Value) || actamt1Value === 0 ? 0 : actamt1Value;
      if (rowData.actamt1 === 0) {
        rowData.actamt2 = 0;
      }
    }

    // 修改金額，依同 seq 計算 postkey=31/39（40-50=31）
    if (rowData?.postkey === '40' || rowData?.postkey === '50') {
      this.recalcPostkey31AmountsBySeq(rowData?.seq);
    }

    this.trackModifiedRow(rowData);
    this.tableData = [...this.tableData];
  }
  /**
   * Tax Base Amount / LC Tax Base Amount：同一條 line 依匯率互算
   */
  onTaxAmtChange(inputValue: string, rowData: any, columnKey: string): void {
    const inputAmount = new Decimal(inputValue || '0');
    const rate = new Decimal(rowData.actrate || '1');

    // 套用與 actamt1/actamt2 相同規則：NTD 時強制整數
    if (columnKey === 'taxamt1') {
      const normalizedTaxamt1 = this.normalizeDocumentCurrencyAmount(rowData, inputAmount);
      rowData.taxamt1 = normalizedTaxamt1;

      const taxamt2ValueRaw = new Decimal(normalizedTaxamt1).times(rate);
      rowData.taxamt2 = this.normalizeLocalCurrencyAmount(rowData, taxamt2ValueRaw);

      if (rowData.taxamt2 === 0) {
        rowData.taxamt1 = 0;
      }
    } else if (columnKey === 'taxamt2') {
      const normalizedTaxamt2 = this.normalizeLocalCurrencyAmount(rowData, inputAmount);
      rowData.taxamt2 = normalizedTaxamt2;

      const taxamt1ValueRaw = new Decimal(normalizedTaxamt2).div(rate);
      const normalizedTaxamt1 = this.normalizeDocumentCurrencyAmount(rowData, taxamt1ValueRaw);
      rowData.taxamt1 = isNaN(normalizedTaxamt1) || normalizedTaxamt1 === 0 ? 0 : normalizedTaxamt1;

      if (rowData.taxamt1 === 0) {
        rowData.taxamt2 = 0;
      }
    } else {
      // fallback（理論上不會進來）
      const parsed = this.formatService.toDecimal(inputValue).toDecimalPlaces(2).toNumber();
      rowData[columnKey] = isNaN(parsed) || parsed < 0 ? 0 : parsed;
    }

    this.trackModifiedRow(rowData);
    this.tableData = [...this.tableData];
  }
  /**
   * 依 seq 回填貸方匯總行金額：
   * - 一般單據：31/39 = 40 - 50
   * - 折讓單：21 = 50
   * 折讓單加入後可能出現相同 ref，因此回填不可用 ref 當 key。
   */
  private recalcPostkey31AmountsBySeq(seq: any): void {
    if (seq == null) return;

    const sameSeqItems = (this.tableData || []).filter((x: any) => x?.seq == seq);
    if (!sameSeqItems.length) return;

    const items40 = sameSeqItems.filter((x: any) => x?.postkey === '40');
    const items50 = sameSeqItems.filter((x: any) => x?.postkey === '50');
    const creditLines = sameSeqItems.filter((x: any) => CashCarryTableComponent.isCreditLinePostkey(x?.postkey));
    if (!creditLines.length) return;
    const has21 = creditLines.some((x: any) => String(x?.postkey ?? '') === '21');

    const sumField = (items: any[], field: string): Decimal =>
      items.reduce((acc: Decimal, it: any) => acc.plus(this.formatService.toDecimal(it?.[field])), new Decimal(0));

    const newActAmt1 = has21
      ? sumField(items50, 'actamt1').toDecimalPlaces(2, Decimal.ROUND_HALF_UP)
      : sumField(items40, 'actamt1').minus(sumField(items50, 'actamt1')).toDecimalPlaces(2, Decimal.ROUND_HALF_UP);
    const newActAmt2Raw = has21
      ? sumField(items50, 'actamt2')
      : sumField(items40, 'actamt2').minus(sumField(items50, 'actamt2'));
    const newActAmt2 = this.isLocalCurrencyNTD(sameSeqItems[0]) ? newActAmt2Raw.toDecimalPlaces(0, Decimal.ROUND_HALF_UP) : newActAmt2Raw.toDecimalPlaces(2, Decimal.ROUND_HALF_UP);
    const taxAmt1Raw = has21
      ? sumField(items50, 'taxamt1')
      : sumField(items40, 'taxamt1').minus(sumField(items50, 'taxamt1'));
    const taxAmt2Raw = has21
      ? sumField(items50, 'taxamt2')
      : sumField(items40, 'taxamt2').minus(sumField(items50, 'taxamt2'));
    const newTaxAmt1 = this.isDocumentCurrencyNTD(sameSeqItems[0])
      ? taxAmt1Raw.toDecimalPlaces(0, Decimal.ROUND_HALF_UP)
      : taxAmt1Raw.toDecimalPlaces(2, Decimal.ROUND_HALF_UP);
    const newTaxAmt2 = this.isLocalCurrencyNTD(sameSeqItems[0])
      ? taxAmt2Raw.toDecimalPlaces(0, Decimal.ROUND_HALF_UP)
      : taxAmt2Raw.toDecimalPlaces(2, Decimal.ROUND_HALF_UP);

    // 同 seq 對應的 31/39 或 21 分錄
    creditLines.forEach((rowCredit: any) => {
      const pk = String(rowCredit?.postkey ?? '');
      if ((has21 && pk !== '21') || (!has21 && pk === '21')) return;
      rowCredit.actamt1 = newActAmt1.toNumber();
      rowCredit.actamt2 = newActAmt2.toNumber();
      rowCredit.taxamt1 = newTaxAmt1.toNumber();
      rowCredit.taxamt2 = newTaxAmt2.toNumber();
    });
  }
  /**
   * 同 seq 的列同步指定欄位（31/40 一致）
   * @param excludePostkey 可選，同步時排除 postkey 為此值的列（例如 '50' 用於 Line Text / Certificate / Unify Code）
   * @param excludeAcctcode 可選，同步時排除 Account Number 為此值的列（例如 Line Text 多條 40 時排除 '15033100'）
   */
  private syncSameSeqField(seq: any, columnKey: string, newValue: any, excludePostkey?: string, excludeAcctcode?: string): void {
    if (seq == null) return;
    const data = this.tableData || [];
    data.forEach((row: any) => {
      if (row.seq != seq) return;
      if (excludePostkey != null && (row?.postkey ?? '') === excludePostkey) return;
      if (excludeAcctcode != null && String(row?.acctcode ?? '') === excludeAcctcode) return;
      row[columnKey] = newValue;
    });
  }

  /**
   * ref 變更時，同步同 seq 的 rate / actrate
   * 折讓單加入後可能出現相同 ref，因此匯率同步不可再用 ref 當 key。
   */
  private syncSameSeqRates(seq: any): void {
    if (seq == null) return;
    const rows = (this.tableData || []).filter((r: any) => r?.seq == seq);
    if (!rows.length) return;

    // 優先取同 seq 其他列的匯率作為來源；找不到就取第一列（不強制改為 1）
    const source =
      rows.find((r: any) => r != null && (r.actrate != null || r.rate != null) && (r.actrate !== 1 || r.rate !== 1))
      ?? rows.find((r: any) => r != null && (r.actrate != null || r.rate != null))
      ?? rows[0];

    if (!source) return;
    const srcRate = source.rate;
    const srcActRate = source.actrate;

    rows.forEach((r: any) => {
      if (srcRate != null && srcRate !== '') r.rate = srcRate;
      if (srcActRate != null && srcActRate !== '') r.actrate = srcActRate;
    });
  }

  /**
   * Reference 變更後依 ref 調整 seq：
   * - 與其他列 ref 相同 → 合併為該 ref 既有的 seq
   * - 新 ref（無其他列使用）→ 分配新的獨立 seq
   */
  private adjustSeqByRefChange(currentSeq: any, newRef: string): void {
    if (currentSeq == null || !newRef) {
      return;
    }

    const rows = this.tableData || [];
    const sameSeqRows = rows.filter((r: any) => r?.seq == currentSeq);
    if (!sameSeqRows.length) {
      return;
    }

    const matchingOtherSeqRows = rows.filter((r: any) => {
      const ref = (r?.ref ?? '').toString().trim();
      return ref === newRef && r?.seq != currentSeq;
    });

    let targetSeq: number;
    if (matchingOtherSeqRows.length > 0) {
      const existingSeqs = matchingOtherSeqRows
        .map((r: any) => Number(r?.seq))
        .filter((n: number) => Number.isFinite(n));
      targetSeq = existingSeqs.length ? Math.min(...existingSeqs) : Number(matchingOtherSeqRows[0].seq);
    } else {
      const seqNumbers = rows
        .map((r: any) => Number(r?.seq))
        .filter((n: number) => Number.isFinite(n));
      const maxSeq = seqNumbers.length ? Math.max(...seqNumbers) : 0;
      targetSeq = maxSeq + 1;
    }

    if (!Number.isFinite(targetSeq) || targetSeq == currentSeq) {
      return;
    }

    sameSeqRows.forEach((r: any) => {
      r.seq = targetSeq;
    });
    this.recalcPostkey31AmountsBySeq(targetSeq);
  }

  /**
   * 下拉選單
   */
  getCurrency() {
    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCurrencyList, null
    ).subscribe((res) => {
      if (res && res.status === 200) {
        this.currList = res.body.map((item) => item.currency);
      } else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }
  /**
   * 獲取 Order 列表（參考 Project Code 實現）
   */
  getOrderList(searchValue?: string) {
    if (!this.company) {
      return;
    }
    // 如果有搜尋值且長度大於 0，則進行查詢
    if (searchValue && searchValue.length > 0) {
      const params = {
        code: searchValue,
        company: this.company,
      };
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetProjectCode,
        params
      ).subscribe((res) => {
        if (res && res.status === 200) {
          this.orderList = res.body.map(
            (item) => `${item.code}-${item.description}`
          );
        } else {
          this.message.error(res.message, { nzDuration: 6000 });
        }
      });
    } else {
      this.orderList = [];
    }
  }
  /**
   * 輸入 Order 時觸發搜尋
   */
  onOrderSearch(value: string): void {
    this.getOrderList(value);
  }
  /**
   * 將現有的 Order 值加入下拉選單
   */
  private populateExistingOrders(): void {
    if (!this.tableData || this.tableData.length === 0) {
      return;
    }
    // 收集所有非空的 Order 值
    const existingOrders = new Set<string>();
    this.tableData.forEach(item => {
      if (item.order && item.order.trim() !== '') {
        existingOrders.add(item.order);
      }
    });
    // 將現有的 Order 值加入到 orderList 中（去重）
    const existingOrderArray = Array.from(existingOrders);
    this.orderList = [...new Set([...this.orderList, ...existingOrderArray])];
  }
  /**
   * 封裝獲取數據邏輯
   */
  public getCashCarryDetailData(): void {
    this.isLoading = true; // 開始載入

    const params = { rno: this.rno };
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCashCarryDetailData,
      params
    ).pipe(
      finalize(() => {
        // 不管成功或失敗都會執行
        this.isLoading = false;
        this.cdr.detectChanges();
      })
    ).subscribe({
      next: (res) => {
        if (res && res.status === 200) {
          // 排序資料
          res.body.data = lodashOrderBy(res.body.data,
            ['seq', 'carryItem', 'postkey', 'acctcode'],
            ['asc', 'asc', 'asc', 'desc']
          );

          this.tableData = res.body.data;

          this.tableData.forEach(item => {
            item._originalDocdate = item.docdate;
            item._originalBaslindate = item.baslindate;
            item._originalPostdate = item.postdate;

            if (item.CarryItem === undefined && item.carryItem !== undefined) {
              item.CarryItem = item.carryItem;
            }
            if (item.CarryItem === undefined && item.carritem !== undefined) {
              item.CarryItem = item.carritem;
            }
            if (item.CarryItem !== null && item.CarryItem !== undefined) {
              item.CarryItem = parseInt(item.CarryItem, 10);
            }

            if (!item.headBaseCurr && this.baseCurrency) {
              item.headBaseCurr = this.baseCurrency;
            }

            item.docdateDisplay = item.docdate ? dateToString2(convertToAsiaTime(new Date(item.docdate), false)) : '';
            item.baslindateDisplay = item.baslindate ? dateToString2(new Date(item.baslindate)) : '';
            item.postdateDisplay = item.postdate ? dateToString2(new Date(item.postdate)) : '';

            if (item.docdate) {
              item.docdateForEdit = convertToAsiaTime(new Date(item.docdate), false);
            }
          });

          this.orginalAccountingDetailsList = lodashCloneDeep(this.tableData);

          lodashEach(this.tableData, (item) => {
            const formGroup = this.fb.group({ item });
          });

          this.checkAllPostedStatus();
          this.hasReversedStatus = this.tableData?.some(item => item.post_status === 'Reversed');
          this.carryDetailData.emit(this.tableData);
          this.validationResult.emit({ isValid: true });
          this.checkCurrentStepIsFinance();
        } else {
          this.message.error(res.message, { nzDuration: 6000 });
        }
      },
      error: (err) => {
        this.message.error('API 呼叫失敗', { nzDuration: 6000 });
        console.error(err);
      }
    });
  }

  /**
   * 下載數據
   */
  DownloadFlow(flow: any[]) {
    const title: string[] = [
      'Seq', 'Item', 'DocumentDate', 'PostingDate', 'Company', 'Currency', 'ExchangeRate', 'Reference', 'DocumentHeaderText', 'DocumentType', 'PostingKey', 'AccountNumber', 'SpecialGLIndicator', 'AmountInDocumentCurrency', 'AmountInLocalCurrency', 'PaymentTerm', 'PaymentMethod', 'BaseLineDate', 'TaxCode', 'TaxBaseAmount', 'LCTaxBaseAmount', 'WithholdingTaxType', 'WithholdingTaxCode', 'WithholdingTaxBaseAmount', 'Withholdingtaxamount', 'CostCenter', 'Order', 'LineText', 'AssignmentNumber', 'ProfitCenter', 'PartnerProfitCenter', 'CustomerCode', 'Plant', 'BusinessType', 'EndCustomer', 'MaterialDivision', 'SalesDivision', 'Reference1', 'Reference2', 'Reference3', 'UnifyCode', 'Certificate', 'PostStatus', 'DocumentNumber', 'SAPErrorMessage'
    ];
    const rows = (flow || []).map((item) => [
      item.seq, item.CarryItem, convertToAsiaTime(item.docdate), convertToAsiaTime(item.postdate, true, false),
      item.companysap, item.headBaseCurr, item.rate, item.ref, item.dochead, item.doctyp, item.postkey,
      item.acctcode, item.specgl, item.actamt1, item.actamt2, item.payterm, item.paytyp,
      convertToAsiaTime(item.baslindate), item.txtcode, item.taxamt1, item.taxamt2, item.wtaxtyp, item.wtaxcode,
      item.wtaxamt1, item.wtaxamt2, item.costcenter, item.order, item.linetext, item.asinmnt, item.proficenter1,
      item.proficenter2, item.custercode, item.plant, item.busityp, item.ecuster, item.mtrldiv, item.salsdiv,
      item.ref1, item.ref2, item.ref3, item.unifycode, item.certificate, item.post_status, item.docno, item.sapmessage
    ]);
    this.commonSrv.exportTable(title, rows, 'AccountingDetailInfo.xlsx');
  }
  /**
   * 編輯入賬清單
   */
  editAccountingDetails() {
    this.tableData = lodashCloneDeep(this.orginalAccountingDetailsList);
    // TW：僅隱藏「開啟彈窗時」已是 31/39/21 的 DB 列；之後新增或改 postkey 不列入
    this.twEditModalHiddenRowIds = new Set(
      (this.tableData || [])
        .filter((r: any) => !this.isRowNew(r) && CashCarryTableComponent.isCreditLinePostkey(r?.postkey))
        .map((r: any) => String(r?.id ?? ''))
        .filter(Boolean)
    );
    this.showEditAccountingDetails = true;
    // 清空勾選狀態
    this.setOfCheckedId.clear();
    // 刷新勾選狀態
    this.refreshCheckedStatus();
    // 將現有的 Order 值加入下拉選單
    this.populateExistingOrders();

    // 依彈窗實際高度動態調整 table scroll.y，避免縮放後出現雙滾輪
    setTimeout(() => this.setupEditModalResizeObserver());
  }
  /**
   * 入賬清單 取消
   */
  handleADCancel() {
    this.showEditAccountingDetails = false;
    this.twEditModalHiddenRowIds.clear();
    this.teardownEditModalResizeObserver();
    // 清空勾選狀態
    this.setOfCheckedId.clear();
    this.refreshCheckedStatus();
  }
  /**
   * 驗證 postkey 分錄金額邏輯 (外幣需要取 actamt1)
   * postkey=31/39 的 actamt2 應等於 (postkey=40 的 actamt2 - postkey=50 的 actamt2)
   * 且 postkey=31/39 的金額不能高於實際報銷總金額 actamt
   */
  private validatePostkeyAmounts(): { isValid: boolean, errorMessage?: string } {
    const rows = this.tableData || [];
    if (!rows.length) return { isValid: true };

    // 逐 seq 檢核（折讓單加入後可能出現相同 ref，必須用 seq 拆分檢核）
    const seqs = Array.from(
      new Set(rows.map((r: any) => r?.seq).filter((s: any) => s != null))
    );

    const sumActAmt1 = (items: any[]): Decimal =>
      items.reduce((acc, it) => acc.plus(new Decimal(it?.actamt1 || 0)), new Decimal(0));

    for (const seq of seqs) {
      const sameSeq = rows.filter((r: any) => r?.seq == seq);
      const items40 = sameSeq.filter((r: any) => r?.postkey === '40');
      const items50 = sameSeq.filter((r: any) => r?.postkey === '50');
      const items31Or39 = sameSeq.filter((r: any) => r?.postkey === '31' || r?.postkey === '39');
      const items21 = sameSeq.filter((r: any) => r?.postkey === '21');

      // 一般單據：31/39 = 40 - 50
      if (items31Or39.length > 0) {
        const expected = sumActAmt1(items40).minus(sumActAmt1(items50));
        const actual = sumActAmt1(items31Or39);
        if (!actual.toDecimalPlaces(2).equals(expected.toDecimalPlaces(2))) {
          return { isValid: false, errorMessage: this.translate.instant('CarryDetailAmtCountError') };
        }
      }

      // 折讓單：21 = 50
      if (items21.length > 0) {
        const expected = sumActAmt1(items50);
        const actual = sumActAmt1(items21);
        if (!actual.toDecimalPlaces(2).equals(expected.toDecimalPlaces(2))) {
          return { isValid: false, errorMessage: this.translate.instant('CarryDetailAmtCountError') };
        }
      }
    }

    // 檢查所有貸方匯總行（31/39/21）金額不能高於實際報銷總金額
    const actualAmount = new Decimal(this.actamt || 0);
    const creditLines = rows.filter((r: any) => CashCarryTableComponent.isCreditLinePostkey(r?.postkey));
    let totalCredit = sumActAmt1(creditLines);

    // 若為 CASH_5 (廠商)單據，且存在任何明細幣別非 TWD，則改用 actamt1 (外幣)的合計做比較
    if (rows.length > 0) {
      const firstFormCode = rows[0].formcode;
      const firstBaseCurr = rows[0].basecurr;
      if (firstFormCode == "CASH_5" && firstBaseCurr != "TWD") {
        totalCredit = sumActAmt1(creditLines);
      }
    }

    if (totalCredit.greaterThan(actualAmount)) {
      return { isValid: false, errorMessage: this.translate.instant('Postkey31AmountExceedsActualAmount') };
    }

    return { isValid: true };
  }
  /**
   * 入賬清單 保存
   */
  handleADOk() {
    // 防止連點造成重複送出
    if (this.isSaveLoading) return;

    // 先進行驗證
    const validation = this.validatePostkeyAmounts();
    if (!validation.isValid) {
      // 加上多語言翻譯
      this.message.error(this.translate.instant(validation.errorMessage));
      // 發送驗證結果事件，避免後續流程使用錯誤的驗證結果
      this.validationResult.emit(validation);
      // 檢核失敗時還原為原先的明細內容，避免錯誤內容繼續顯示在 UI 上
      this.revertTableDataToOriginal();
      return;
    }

    // 傳送明細（seq 供後端對應 Head）
    const params = this.tableData.map(item => {
      // 如果是臨時 ID（新增的明細），則設為 null，讓後端識別為新增記錄
      const itemId = item.id && typeof item.id === 'string' && item.id.startsWith('temp_')
        ? null
        : (item.id || null);

      const param = {
        ...item,
        Id: itemId,
        rno: this.rno,
        acctcode: item.acctcode,
        seq: item.seq,
        CarryItem: item.CarryItem ?? item.carryItem,
      };
      param.docdate = item.docdate ? convertToAsiaTime(item.docdate) : null;
      param.postdate = item.postdate ? convertToAsiaTime(item.postdate) : null;
      param.baslindate = item.baslindate ? convertToAsiaTime(item.baslindate) : null;
      return param;
    });

    const requestBody = {
      rno: this.rno,
      formCollection: params
    }

    this.isSaveLoading = true;
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.UpdateCashCarrydetailData, requestBody
    ).subscribe({
      next: (res) => {
        if (res && res.status === 200 && !!res.body) {
          if (res.body.status == 1) {
            this.message.success(this.translate.instant('save-successfully'));
            this.showEditAccountingDetails = false;
            this.twEditModalHiddenRowIds.clear();
            this.teardownEditModalResizeObserver();
            this.getCashCarryDetailData();
            // 發送資料變更事件
            this.carryDetailData.emit(this.tableData);
          } else {
            this.message.error(res.body.message, { nzDuration: 6000 });
            // 後端檢核失敗時還原為原先的明細內容，避免錯誤內容繼續顯示在 UI 上
            this.revertTableDataToOriginal();
          }
        } else {
          this.message.error(
            res.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
          // 請求失敗時還原為原先的明細內容
          this.revertTableDataToOriginal();
        }
      },
      error: () => {
        this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
        this.revertTableDataToOriginal();
      },
      complete: () => {
        this.isSaveLoading = false;
      }
    });
  }
  /**
   * 將編輯彈窗檢核錯誤時呼叫，還原內容，避免內容誤導使用者以為存檔成功
   */
  private revertTableDataToOriginal(): void {
    this.tableData = lodashCloneDeep(this.orginalAccountingDetailsList);
    // 確保 docdate 的編輯用欄位一致
    lodashEach(this.tableData, (item: any) => {
      if (item.docdate) {
        item.docdateForEdit = convertToAsiaTime(new Date(item.docdate), false);
      }
    });
    this.tableData = [...this.tableData];
  }
  /**
   * 入賬明細批量更新 (只更新勾選的項目)
   */
  batchUpdate() {
    const accountNumber = (this.ADAccountNumber || '').trim();
    const taxCode = (this.ADTaxCode || '').trim();
    const lineText = (this.ADLineText || '').trim();
    const postDate = this.ADPostDate || null;

    if (!accountNumber && !taxCode && !lineText && !postDate) {
      this.message.warning(this.translate.instant('please-enter-update-content'));
      return;
    }

    if (this.setOfCheckedId.size === 0) {
      this.message.warning(this.translate.instant('please-select-items-to-update'));
      return;
    }

    this.tableData
      .filter(row => this.setOfCheckedId.has(row.id))
      .forEach(row => {
        // 批量更新：Account number、Tax code 不同步到貸方匯總行（31/39/21）
        const isCreditLine = CashCarryTableComponent.isCreditLinePostkey(row?.postkey);
        if (accountNumber && !isCreditLine) {
          row.acctcode = accountNumber;
        }
        if (taxCode && !isCreditLine) {
          row.txtcode = taxCode;
          if (taxCode.toUpperCase() === 'RN') {
            row.taxamt1 = null;
            row.taxamt2 = null;
          }
        }
        if (lineText) {
          row.linetext = lineText;
        }
        // TW: 批量更新 Posting Date
        if (postDate) {
          row.postdate = postDate;
          // 同步顯示與原始值以符合現有顯示邏輯
          row._originalPostdate = postDate;
          row.postdateDisplay = dateToString2(new Date(postDate));
        }
        this.trackModifiedRow(row);
      });

    this.tableData = [...this.tableData];
  }
  /**
   * 全選/取消全選
   */
  onAllChecked(checked: boolean): void {
    this.tableData
      .filter(
        item => item.post_status !== 'Posted' && item.post_status !== 'Posting'
      )
      .forEach(item => this.updateCheckedSet(item.id, checked));
    this.refreshCheckedStatus();
  }
  /**
   * 單一勾選
   */
  onItemChecked(id: string, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
  }
  /**
   * 更新勾選集合
   */
  private updateCheckedSet(id: string, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(id);
    } else {
      this.setOfCheckedId.delete(id);
    }
  }
  /**
   * 刷新勾選狀態
   */
  private refreshCheckedStatus(): void {
    const unpostedItems = this.tableData.filter(
      item => item.post_status !== 'Posted' && item.post_status !== 'Posting'
    );
    this.isAllChecked = unpostedItems.length > 0 && unpostedItems.every(item => this.setOfCheckedId.has(item.id));
    this.isIndeterminate = unpostedItems.some(item => this.setOfCheckedId.has(item.id)) && !this.isAllChecked;
  }
  /**
   * 判斷該項目是否可勾選
   */
  isItemCheckable(item: any): boolean {
    return item.post_status !== 'Posted' && item.post_status !== 'Posting';
  }
  /**
   * 生成唯一的臨時 ID（用於新增明細）
   */
  private generateTempId(): string {
    this.tempIdCounter++;
    return `temp_${Date.now()}_${this.tempIdCounter}_${Math.random().toString(36).substr(2, 9)}`;
  }
  /**
   * 點擊「新增明細」：先顯示確認視窗
   */
  onAddNewRowClick(): void {
    this.showAddNewRowConfirm = true;
  }
  /**
   * 確認新增明細
   */
  confirmAddNewRow(): void {
    this.showAddNewRowConfirm = false;
    this.addNewRow();
  }
  /**
   * 取消新增明細
   */
  cancelAddNewRow(): void {
    this.showAddNewRowConfirm = false;
  }
  /**
   * 入賬明細 新增/複製
   */
  addNewRow(sourceId?: string) {
    let newRow: any;
    let templateItem: any = null;
    let sourceIndex: number = -1;

    // 如果有傳入 sourceId，找到對應的資料作為模板
    if (sourceId) {
      sourceIndex = this.tableData.findIndex(item => item.id === sourceId);
      if (sourceIndex !== -1) {
        templateItem = this.tableData[sourceIndex];
      }
    }

    // 生成唯一的臨時 ID
    const tempId = this.generateTempId();

    // 如果有模板資料，複製它
    if (templateItem) {
      newRow = {
        ...lodashCloneDeep(templateItem),
        // 使用臨時 ID 確保唯一性
        id: tempId,
        // 清空 SAP 相關訊息
        sapmessage: '',
        // 標記為新增資料
        historyUpdate: JSON.stringify(['NEW'])
      };
    } else {
      // 空白新列：使用預設值，避免必填欄位傳 null 導致後端檢核失敗
      newRow = {
        ...this.getDefaultNewRow(),
        id: tempId,
        historyUpdate: JSON.stringify(['NEW'])
      };

      // 新增空白列（方案調整）：
      // - 若目前仍有「空 ref 的新增列」，代表使用者還沒開始編輯 Reference，此時連續點多筆新增應視為同一張入帳單（同一個 seq）
      // - 只有在「不存在空 ref 的新增列」時，才開新單據：seq = 目前最大值 + 1
      const emptyRefNewRows = (this.tableData || []).filter((r: any) => {
        const ref = (r?.ref ?? '').toString().trim();
        return this.isRowNew(r) && !ref && Number.isFinite(Number(r?.seq)) && Number(r?.seq) > 0;
      });
      const reuseSeq = emptyRefNewRows.length
        ? Math.max(...emptyRefNewRows.map((r: any) => Number(r.seq)))
        : 0;
      if (reuseSeq > 0) {
        newRow.seq = reuseSeq;
      } else {
        const seqNumbers = (this.tableData || [])
          .map((r: any) => Number(r?.seq))
          .filter((n: number) => Number.isFinite(n));
        const maxSeq = seqNumbers.length ? Math.max(...seqNumbers) : 0;
        newRow.seq = maxSeq + 1;
      }
    }

    // 設置 headBaseCurr（head 的 basecurry）
    // 新增列：若模板/預設已帶入 carryHead 幣別則保留；否則 fallback 用 head/baseCurrency
    if (!newRow.headBaseCurr && this.baseCurrency) {
      newRow.headBaseCurr = this.baseCurrency;
    }

    // 如果有 sourceId，將新行插入到被複製行的下方；否則添加到最後
    if (sourceId && sourceIndex !== -1) {
      this.tableData = [
        ...this.tableData.slice(0, sourceIndex + 1),
        newRow,
        ...this.tableData.slice(sourceIndex + 1)
      ];
    } else {
      this.tableData = [...this.tableData, newRow];
    }
  }
  /**
   * 入賬明細 複製（使用 addNewRow 實現）
   */
  copyRow(id: string, tableStatus: string) {
    this.addNewRow(id);
  }
  /**
   * 批量刪除勾選的項目
   */
  batchDelete() {
    if (this.setOfCheckedId.size === 0) {
      this.message.warning(this.translate.instant('please-select-items-to-delete'));
      return;
    }

    // 顯示確認對話框
    this.showBatchDeleteConfirm = true;
  }
  /**
   * 確認批量刪除
   */
  confirmBatchDelete() {
    const deleteCount = this.setOfCheckedId.size;

    // 從表格移除勾選的資料
    this.tableData = this.tableData.filter(row => !this.setOfCheckedId.has(row.id));

    // 其餘 ref 的 31 行沒有 40 就一併刪除
    const seqsWith40 = new Set<any>(
      (this.tableData || [])
        .filter((r: any) => (r?.postkey ?? '') === '40')
        .map((r: any) => r?.seq)
        .filter((s: any) => s != null)
    );
    this.tableData = this.tableData.filter(
      (row: any) =>
        !CashCarryTableComponent.isCreditLinePostkey(row?.postkey) ||
        seqsWith40.has(row?.seq)
    );

    // 刪除後重新計算所有仍存在 31/39 分錄的 seq 金額
    const seqsToRecalc = new Set<any>(
      (this.tableData || [])
        .filter((r: any) => CashCarryTableComponent.isCreditLinePostkey(r?.postkey))
        .map((r: any) => r?.seq)
        .filter((s: any) => s != null)
    );
    seqsToRecalc.forEach(seq => this.recalcPostkey31AmountsBySeq(seq));

    // 清空勾選狀態
    this.setOfCheckedId.clear();
    this.refreshCheckedStatus();

    // 關閉確認對話框
    this.showBatchDeleteConfirm = false;

    this.message.success(
      this.commonSrv.FormatString(
        this.translate.instant('batch-delete-success'),
        deleteCount.toString()
      )
    );
  }
  /**
   * 取消批量刪除
   */
  cancelBatchDelete() {
    this.showBatchDeleteConfirm = false;
  }
  /**
   * 入賬明細狀態切換 Posted <> Reversed
   */
  toggleStatus(id: string, newStatus: string) {
    const accountItem = this.tableData.find(item => item.id === id);

    if (!accountItem || accountItem.post_status === newStatus) {
      return;
    }

    accountItem.post_status = newStatus;
    this.trackModifiedRow(accountItem);
    this.tableData = [...this.tableData];
  }
  /**
   * 檢查欄位是否屬金額型
   */
  isAmountColumn(columnKey: string): boolean {
    return this.amountColumnSet.has(columnKey);
  }
  /**
   * 檢查欄位是否屬日期型
   */
  isDateColumn(columnKey: string): boolean {
    return this.dateColumnSet.has(columnKey);
  }
  /**
   * 檢查是否所有明細都是 Posted 狀態
   */
  checkAllPostedStatus(): void {
    if (!this.tableData || this.tableData.length === 0) {
      this.isAllPosted = false;
      return;
    }
    // 檢查是否所有明細有不可修改的狀態
    this.isAllPosted = this.tableData.every(
      item => item.post_status === 'Posted' ||
       item.post_status === 'Posting' ||
       item.post_status === 'ApprovedReversed' ||
       item.post_status === 'Reversing'
      );
  }
  /**
   * 檢查是否可以重新抛送（單據已關閉 且 是 Finance2 角色）
   */
  checkRePostPermission(): void {
    if (!this.rno || !this.company) {
      this.canRePost = false;
      return;
    }

    const alluserid = (this.userInfo?.alluserid || []).join(',');
    const url = `${this.EnvironmentconfigService.authConfig.ersUrl}${URLConst.CheckIsPostFailandFinance2}?rno=${this.rno}&type=${ERSConstants.FlowStep.Finance2}&company=${this.company}&alluserid=${encodeURIComponent(alluserid)}`;

    this.Service.Post(url, null).subscribe((res) => {
      if (res && res.status === 200) {
        this.canRePost = res.body === true;
      } else {
        this.canRePost = false;
      }
    });
  }
  /**
   * 檢查當前簽核流程是否為 Finance1、Finance2 或 Finance1ReverseResend
   * 如果已經拋送失敗，不需要管簽核流程，直接顯示編輯按鈕
   * Finance1 已通過且明細皆 Unposted（等待排程拋 SAP）時不可編輯，避免與排程競態
   */
  private checkCurrentStepIsFinance(): void {
    if (!this.signList || !Array.isArray(this.signList) || this.signList.length === 0) {
      this.isCurrentStepFinance = false;
      return;
    }
    // 查找當前待簽核的步驟（status 為 pending_approval）
    const currentStep = this.signList.find(
      step => step.status === ERSConstants.FormStatus.PendingApproval
    );

    if (currentStep) {
      const stepName = currentStep.step || currentStep.stepname;
      const isFinanceStep =
        stepName === ERSConstants.FlowStep.Finance1 ||
        stepName === ERSConstants.FlowStep.Finance2 ||
        stepName === ERSConstants.FlowStep.Finance1Confirm ||
        stepName === ERSConstants.FlowStep.Finance1ReverseResend;

      // 取簽核工號/人名（格式：工號/人名，取 / 前面）
      const signUserArray = (currentStep.signUser || '').split(';').filter(item => item.trim() !== '');
      const emplidList = signUserArray.map(item => {
        const trimmed = item.trim();
        return trimmed.split('/')[0] || '';
      }).filter(emplid => emplid !== '');
      const isSignUser = emplidList.some(emplid => this.userInfo?.alluserid?.includes(emplid));

      // 必須同時為財會步驟且為當前簽核人（含代理）
      this.isCurrentStepFinance = isFinanceStep && isSignUser;
    } else {
      this.isCurrentStepFinance = false;
    }

    // 如果已經拋送失敗，不需要管簽核流程，直接顯示編輯按鈕
    const hasPostFailureStatus = this.tableData &&
      this.tableData.length > 0 &&
      this.tableData.some(item =>
        item.post_status != 'Posted' && item.post_status != 'Posting' && item.post_status != 'Unposted'
      );
    if (hasPostFailureStatus) {
      this.isCurrentStepFinance = true;
      return;
    }

    // Finance1 已簽核通過、且已無 Finance1 待簽，明細卻仍全為 Unposted（尚未被排程拋 SAP）→ 不可編輯
    const isFinance1Step = (step: any) =>
      step.step === ERSConstants.FlowStep.Finance1 || step.stepname === ERSConstants.FlowStep.Finance1;
    const finance1Approved = this.signList.some(
      step => isFinance1Step(step) && step.status === ERSConstants.FormStatus.Approved
    );
    const finance1Pending = this.signList.some(
      step => isFinance1Step(step) && step.status === ERSConstants.FormStatus.PendingApproval
    );
    const allUnposted = this.tableData &&
      this.tableData.length > 0 &&
      this.tableData.every(item => item.post_status === 'Unposted');

    if (finance1Approved && !finance1Pending && allUnposted) {
      const currentStepName = currentStep?.step || currentStep?.stepname;
      // 迴轉重送／確認等後續財會步驟仍允許編輯；其餘（含 Post Review、已結案）一律關閉
      const allowEditAfterFinance1 =
        currentStepName === ERSConstants.FlowStep.Finance2 ||
        currentStepName === ERSConstants.FlowStep.Finance1Confirm ||
        currentStepName === ERSConstants.FlowStep.Finance1ReverseResend;
      if (!allowEditAfterFinance1) {
        this.isCurrentStepFinance = false;
      }
    }
  }
  /**
   * 透過 API 驗證使用者是否具備 Finance1 或 Finance2 角色權限
   */
  private checkFinanceRole(): void {
    if (!this.rno || !this.company) {
      this.hasFinanceRole = false;
      return;
    }

    const alluserid = (this.userInfo?.alluserid || []).join(',');
    const url = `${this.EnvironmentconfigService.authConfig.ersUrl}${URLConst.CheckIsFinance1or2}?rno=${this.rno}&type=${ERSConstants.FlowStep.Finance1}&company=${this.company}&alluserid=${encodeURIComponent(alluserid)}`;

    this.Service.Post(url, null).subscribe(
      (res) => {
        if (res && res.status === 200) {
          this.hasFinanceRole = res.body === true;
        } else {
          this.hasFinanceRole = false;
        }
      },
      () => {
        this.hasFinanceRole = false;
      }
    );
  }
  /**
   * 檢查 Finance 權限（角色檢查和流程檢查）
   */
  private checkFinancePermission(): void {
    this.checkFinanceRole();
    this.checkCurrentStepIsFinance();
  }
  /**
   * 顯示重新拋送失敗訊息（優先使用後端回傳內容，支援 &lt;br/&gt; 多行檢核訊息）
   */
  private showRePostErrorMessage(message: string | null | undefined): void {
    const content = (message || '').trim();
    if (content) {
      this.modal.error({
        nzTitle: this.translate.instant('repost-failed'),
        nzContent: `<div style="max-height: 60vh; overflow-y: auto;">${content}</div>`,
        nzWidth: 640,
      });
      return;
    }
    this.message.error(this.translate.instant('repost-failed'), { nzDuration: 6000 });
  }

  /**
   * 重新抛送到 SAP
   */
  rePostToSAP(): void {
    if (!this.rno) {
      this.message.error(this.translate.instant('rno-required'));
      return;
    }

    this.isRePostLoading = true;
    const url = `${this.EnvironmentconfigService.authConfig.ersUrl}${URLConst.RePostToSAP}?rno=${this.rno}`;

    this.Service.Post(url, null).subscribe({
      next: (res) => {
        this.isRePostLoading = false;
        if (res && res.status === 200 && res.body) {
          if (res.body.status === 1) {
            this.message.success(
              res.body.message || this.translate.instant('repost-successfully')
            );
            // 重新載入入賬明細資料
            this.getCashCarryDetailData();
            // 重新檢查權限
            this.checkRePostPermission();
          } else {
            this.showRePostErrorMessage(res.body.message);
          }
        } else {
          this.message.error(
            res?.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
        }
      },
      error: (err) => {
        this.isRePostLoading = false;
        const backendMessage = err?.error?.message ?? err?.error?.body?.message;
        this.showRePostErrorMessage(backendMessage);
      }
    });
  }
  /**
   * 計算匯率
   */
  async calculateExchangeRate(fromCurr: string, toCurr: string): Promise<number> {
    return await this.commonSrv.calculateExchangeRate(fromCurr, toCurr);
  }
  /**
   * 重新生成入賬明細
   */
  RegeneratedCarryDetail(): void {
    if (!this.rno) {
      this.message.error(this.translate.instant('rno-required'));
      return;
    }

    this.isRepostLoading = true;
    const url = `${this.EnvironmentconfigService.authConfig.ersUrl}${URLConst.SaveCashCarryHeadAndDetail}?rno=${this.rno}`;

    this.Service.Post(url, null).subscribe(
      (res) => {
        this.isRepostLoading = false;
        if (res && res.status === 200 && res.body) {
          if (res.body.status === 1) {
            this.message.success(
              res.body.message
            );
            // 重新載入入賬明細資料
            this.getCashCarryDetailData();
          } else {
            this.message.error(
              res.body.message
            );
          }
        } else {
          this.message.error(
            this.translate.instant('server-error')
          );
        }
      },
      (error) => {
        this.isRepostLoading = false;
        this.message.error(
          this.translate.instant('operate-failed')
        );
      }
    );
  }
  /**
   * 檢查是否可以駁回（所有明細都已迴轉）
   */
  checkRejectPermission(): void {

    const url = `${this.EnvironmentconfigService.authConfig.ersUrl}${URLConst.CheckAllReversedStatus}?rno=${this.rno}`;

    this.Service.Post(url, null).subscribe((res) => {
      if (res && res.status === 200) {
        this.canReject = res.body === true;
      } else {
        this.canReject = false;
      }
    });
  }
  /**
   * 回转駁回彈出視窗
   */
  openRejectModal(): void {
    this.rejectComment = '';
    this.showRejectModal = true;
  }
  /**
 * 回转返回彈出視窗
 */
  openReturnModal(): void {
    this.returnComment = '';
    this.showReturnModal = true;
  }
  /**
   * 取消駁回
   */
  handleRejectCancel(): void {
    this.showRejectModal = false;
    this.rejectComment = '';
  }
  /**
 * 取消返回
 */
  handleReturnCancel(): void {
    this.showReturnModal = false;
    this.returnComment = '';
  }
  /**
   * 確認駁回
   */
  handleRejectOk(): void {
    if (!this.rejectComment || this.rejectComment.trim() === '') {
      this.message.warning(this.translate.instant('inputReverseRejectReason'));
      return;
    }
    this.showRejectModal = false;
    this.isQueryLoading = true;
    const payload = {
      rno: this.rno,
      comment: this.rejectComment
    };
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.ReverseRejectApi, payload).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('RejectSucess'));
        } else {
          this.message.error(res.body.message);
        }
      }
      this.isQueryLoading = false;
    });

  }
  /**
 * reverse return
 */
  handleReturnOk(): void {
    if (!this.returnComment || this.returnComment.trim() === '') {
      this.message.warning(this.translate.instant('inputReverseReturnReason'));
      return;
    }
    this.showReturnModal = false;
    this.isQueryLoading = true;

    const payload = {
      rno: this.rno,
      comment: this.returnComment
    };
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.ReverseReturnApi, payload).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('ReturnSucess'));
        } else {
          this.message.error(res.body.message);
        }
      }
      this.isQueryLoading = false;
    });

  }
  /**
   * 當幣別變更時重新計算匯率和金額
   */
  async onCurrencyChange(rowData: any): Promise<void> {
    if (!rowData.basecurr || !rowData.headBaseCurr) {
      return;
    }
    // 獲取新的匯率
    const newRate = await this.calculateExchangeRate(rowData.basecurr, rowData.headBaseCurr);
    // 為計算使用 actualRate，避免覆蓋 SAP 拋送用的 rawRate 欄位 `rate`
    rowData.actrate = newRate;
    // 重新計算本位幣金額
    const actamt1 = new Decimal(rowData.actamt1 || '0');
    const rate = new Decimal(newRate);
    // 四捨五入到小數第五位
    rowData.rate = rate.toDecimalPlaces(5, Decimal.ROUND_HALF_UP).toNumber();
    const actamt2Value = actamt1.times(rate);
    rowData.actamt2 = this.normalizeLocalCurrencyAmount(rowData, actamt2Value);
    this.tableData = [...this.tableData];
  }
  /**
   * 日期變更時更新顯示與儲存值Document date 依 seq 同步同組列
   */
  onDateChange(rowData: any, columnKey: string, newDate: Date): void {
    if (!newDate) return;

    if (columnKey === 'docdate') {
      rowData['docdateForEdit'] = newDate;
      rowData['docdateDisplay'] = dateToString2(new Date(newDate));
      rowData['docdate'] = newDate;
      rowData['_originalDocdate'] = newDate;
      this.syncSameSeqDocdate(rowData.seq, newDate);
    } else if (columnKey === 'postdate') {
      const originalKey = '_originalPostdate';
      rowData[originalKey] = newDate;
      rowData['postdateDisplay'] = dateToString2(convertToAsiaTime(new Date(newDate), false));
      rowData['postdate'] = newDate;
      this.syncSameSeqPostdate(rowData.seq, newDate);
    } else {
      const originalKey = `_original${columnKey.charAt(0).toUpperCase()}${columnKey.slice(1)}`;
      rowData[originalKey] = newDate;
      const displayKey = `${columnKey}Display`;
      rowData[displayKey] = dateToString2(convertToAsiaTime(new Date(newDate), false));
      rowData[columnKey] = newDate;
    }

    this.trackModifiedRow(rowData);
    this.tableData = [...this.tableData];
  }

  /**
   * 同 seq 的列同步 Document date（修改 40 line 時同步 31 line）
   */
  private syncSameSeqDocdate(seq: any, newDate: Date): void {
    if (seq == null) return;
    const data = this.tableData || [];
    const displayStr = dateToString2(new Date(newDate));
    data.forEach((row: any) => {
      if (row.seq == seq) {
        row['docdateForEdit'] = newDate;
        row['docdateDisplay'] = displayStr;
        row['docdate'] = newDate;
        row['_originalDocdate'] = newDate;
      }
    });
  }
  /**
   * 同 seq 的列同步 Posting date（修改 40 line 時同步 31 line）
   */
  private syncSameSeqPostdate(seq: any, newDate: Date): void {
    if (seq == null) return;
    const data = this.tableData || [];
    const displayStr = dateToString2(convertToAsiaTime(new Date(newDate), false));
    data.forEach((row: any) => {
      if (row.seq == seq) {
        row['_originalPostdate'] = newDate;
        row['postdateDisplay'] = displayStr;
        row['postdate'] = newDate;
      }
    });
  }
}
