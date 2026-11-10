import { Component, EventEmitter, Input, Output, ChangeDetectorRef, OnChanges, OnDestroy, OnInit, SimpleChanges } from '@angular/core';
import { Subject, debounceTime, switchMap, takeUntil } from 'rxjs';
import { ArCheckStatus_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { UntypedFormGroup, ValidatorFn, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { ArPaymentDetailDto, ArPaymentOption, ArPaymentReceiptFile, FubonQrPreviewItem, PaymentSlipStatus, ArPaymentPriviewDto,PAYMENT_STATUS_I18N_KEYS } from '../../classes/data-item';
import { arPaymentDetailTableColumns, ArPaymentTableColumnModel, getQrColumns, getRemitColumns } from '../../classes/table-column';
import { FormatService } from 'src/app/shared/service/format.service';
import { ArPaymentService } from '../../services/ar-payment';
import { ArBankStmtQrDetail, ArBankStmtIcbcDetail, ArBankStmtCcbDetail, ArBankStmtUnifiedDetail } from '../../../ar-bank-stmt/classes/data-item';
import { EmplidData } from 'src/app/shared/classes/data-item';

type AgentField = 'advance_agent' | 'social_agent' | 'claim_person';

@Component({ standalone: false, selector: 'app-payment-slip-body', templateUrl: './payment-slip-body.component.html' })
export class PaymentSlipBodyComponent implements OnChanges, OnInit, OnDestroy {
   readonly checkStatusTagColors = ArCheckStatus_TAG_COLORS;
  /** Active detail rows displayed in the payment slip table. */
  @Input() details: ArPaymentDetailDto[] = [];
  @Input() files: ArPaymentReceiptFile[] = [];
  /** Emits the updated detail list so the parent's reference stays in sync. */
  @Output() detailsChange = new EventEmitter<ArPaymentDetailDto[]>();
  /** Local Detail Editor form coordinated by the parent page. */
  @Input() detailForm!: UntypedFormGroup;
  /** Header Form to synchronize total_amount on detail changes. */
  @Input() headForm?: UntypedFormGroup;
  /** Current document status used by the body presentation. */
  @Input() status: PaymentSlipStatus | string = 'temporary';
  /** Available currency list for the current context. */
  @Input() currList: any[] = [];
  /** Controls whether detail mutation actions are available. */
  @Input() editable = true;
  /** Current payment subject module code (e.g., A01 ~ A09) used for dynamic columns. */
  @Input() paymentSubjectModule = 'A01';
  /** Payment option currently selected in the header (payment_subject); undefined when none. */
  @Input() paymentOption?: ArPaymentOption;
  /** Applicant department fallback used when the selected payment item has no cost center. */
  @Input() applicantDepartment = '';
  /** Selected payment item's cost center, used as the payee department default when present. */
  @Input() paymentItemCostCenter = '';
  /** Company area used by the local-currency tax calculation. */
  @Input() isTwCompany = false;
  /** Selected company's base currency. */
  @Input() baseCurrency = 'NTD';
  /** Payment slip status: determines if amount input is disabled. */
  @Input() isPaidStatus = false;
  /** Whether issue_receipt column should appear (WZS/WTZS). */
  @Input() showIssueReceiptColumn = false;

  agentSelections: Record<AgentField, EmplidData | null> = {
    advance_agent: null,
    social_agent: null,
    claim_person: null
  };

  /** Controls the Add/Edit Detail modal visibility. */
  isModalVisible = false;
  /** Index of the row being edited in `details`; null while adding a new row. */
  editingIndex: number | null = null;
  /** Controls the Receipt Preview image modal visibility. */
  isReceiptPreviewVisible = false;
  /** Object URL for the currently displayed receipt preview image. */
  receiptPreviewImageUrl: string | null = null;
  receiptDownloadBlob: Blob | null = null;
  receiptDownloadName = 'receipt.pdf';
  private receiptPreviewRequestId = 0;

  /** Controls the Paid Documents modal visibility. */
  isPaidDocumentsModalVisible = false;
  /** List of paid documents matching the current detail context. */
  paidDocuments: any[] = [];
  /** Current selected paid document. */
  selectedPaidDocument: any = null;
  /** Columns to display in paid documents table, varies by payment method. */
  paidDocumentColumns: any[] = [];
  /** Fubon QR preview modal */
  isFubonQrModalVisible = false;
  fubonQrItems: FubonQrPreviewItem[] = [];
  fubonQrLoading = false;
  /** 部門共用下拉選項（後端關鍵字搜尋結果） */
  trainingDeptOptions: { deptid: string; descr: string }[] = [];
  private readonly trainingDeptSearch$ = new Subject<string>();
  private readonly destroy$ = new Subject<void>();
  /** QR 彈窗／列表：後端 Fubon:BankCode */
  fubonBankCode = '';
  /** QR 彈窗／列表：後端 Fubon:BankName */
  fubonBankName = '';
  screenWidth = window.innerWidth < 580 ? window.innerWidth * 0.9 + 'px' : '580px';
  /** 明細自由文字欄位上限，對齊 ArPaymentDetail Entity StringLength */
  readonly detailMaxLength: Record<string, number> = {
    payee_dept: 20,
    payer_name: 100,
    advance_agent: 50,
    advance_item: 200,
    advance_rno: 15,
    social_agent: 50,
    social_agent_dept: 20,
    vendor_name: 100,
    claim_person: 50,
    claim_person_dept: 20,
    training_dept: 20,
    material_no: 50,
    scrap_rno: 15,
    gov_unit: 100,
    subsidy_item: 200,
    order_no: 15,
    product_name: 200
  };

  constructor(
    private arPayment: ArPaymentService,
    private translate: TranslateService,
    private message: NzMessageService,
    private modal: NzModalService,
    private cdr: ChangeDetectorRef,
    public formatService: FormatService,
  ) {}

  /**
   * 金額變更時重算本幣；載入 TW 富邦銀行代碼／名稱（與簽核產號同一組設定）
   */
  ngOnInit(): void {
    this.detailForm?.get('amount')?.valueChanges.subscribe(() => this.onAmountChange());
    this.headForm?.get('payment_method')?.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => this.syncAmountControlState());
    this.syncAmountControlState();
    this.arPayment.getOptions().subscribe(options => {
      this.fubonBankCode = (options.fubon_bank_code || '').trim();
      this.fubonBankName = (options.fubon_bank_name || '').trim();
      this.cdr.detectChanges();
    });
    this.trainingDeptSearch$.pipe(
      debounceTime(150),
      switchMap(keyword => this.arPayment.getDeptList(keyword, this.headForm?.get('company')?.value || '')),
      takeUntil(this.destroy$)
    ).subscribe(list => {
      this.trainingDeptOptions = this.withCurrentTrainingDept(list);
      this.cdr.detectChanges();
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  /** 培訓／社團部門關鍵字搜尋（防抖後查後端；空字串不查，保留現有選項以維持已選項目的顯示文字） */
  onTrainingDeptSearch(keyword: string): void {
    const text = (keyword || '').trim();
    if (!text) return;
    this.trainingDeptSearch$.next(text);
  }

  /** 選項由後端搜尋提供，關閉前端過濾 */
  skipFilterOption = (): boolean => true;

  private get currentDepartment(): string {
    const column = this.extraColumns.find(col =>
      col.columnKey === 'training_dept' || col.columnKey === 'social_agent_dept' || col.columnKey === 'claim_person_dept'
    );
    return column ? this.detailForm?.get(column.columnKey)?.value || '' : '';
  }

  /** 確保目前已選的部門仍在選項內，並沿用先前選項的 descr，讓選取後仍顯示「代碼 : 名稱」 */
  private withCurrentTrainingDept(list: { deptid: string; descr: string }[]): { deptid: string; descr: string }[] {
    const current = this.currentDepartment;
    if (!current || list.some(item => item.deptid === current)) return list;
    const previous = this.trainingDeptOptions.find(item => item.deptid === current);
    return [previous ?? { deptid: current, descr: '' }, ...list];
  }

  /** 編輯既有明細時只有部門代碼，補查名稱以顯示「代碼 : 名稱」 */
  private loadCurrentTrainingDeptName(): void {
    const current = this.currentDepartment;
    if (!current) return;
    this.arPayment.getDeptList(current, this.headForm?.get('company')?.value || '')
      .pipe(takeUntil(this.destroy$))
      .subscribe(list => {
        const matched = list.find(item => item.deptid === current);
        if (!matched) return;
        this.trainingDeptOptions = [matched, ...this.trainingDeptOptions.filter(item => item.deptid !== current)];
        this.cdr.detectChanges();
      });
  }

  /**
   * 明細原幣；未選時用公司本位幣，供 app-number-input 取位
   */
  get detailCurrency(): string {
    return this.detailForm?.get('currency')?.value || this.baseCurrency;
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['isPaidStatus'] || changes['headForm']) {
      this.syncAmountControlState();
    }

    if (changes['isTwCompany']) { 
      this.cdr.detectChanges();
    }
  }

  /** 金額欄是否鎖定：與「選取已繳款單據」同一條件（canQueryPaidDocuments），金額改由單據帶入 */
  private syncAmountControlState(): void {
    const amountControl = this.detailForm?.get('amount');
    if (!amountControl) return;
    if (this.canQueryPaidDocuments) {
      amountControl.disable({ emitEvent: false });
    } else {
      amountControl.enable({ emitEvent: false });
    }
    this.cdr.detectChanges();
  }

  /** 明細列表欄；issue_receipt 僅 WZS/WTZS，module 欄依 payment_subject 過濾 */
  get visibleColumns(): ArPaymentTableColumnModel[] {
    return arPaymentDetailTableColumns.filter(col => {
      if (col.isReadable && this.editable) {
        return false;
      }
      if (col.twCompanyOnly && !this.isTwCompany) {
        return false;
      }
      // 承辦人同意後才有銀行名稱或繳款帳號
      if ((col.columnKey === 'bank_name' || col.columnKey === 'bank_account') && !this.hasBankInfo) {
        return false;
      }
      if (col.issueReceiptOnly && !this.showIssueReceiptColumn) {
        return false;
      }
      if (col.module) {
        return col.module === this.paymentSubjectModule;
      }
      return true;
    });
  }

  /** Only the fields matching the current payment_subject_module are shown in the Add/Edit modal. */
  get extraColumns(): ArPaymentTableColumnModel[] {
    return arPaymentDetailTableColumns.filter(col => col.module === this.paymentSubjectModule);
  }

  /** Issue Receipt is only offered for WZS and WTZS companies. */
  get isReceiptEligibleCompany(): boolean {
    return ['WZS', 'WTZS'].includes(this.headForm?.get('company')?.value);
  }

  /** Maps the Issue Receipt checkbox to the Y/N field; confirms before removing existing receipt data. */
  onIssueReceiptChange(checked: boolean): void {
    const control = this.detailForm.get('issue_receipt');
    if (control?.value === 'Y' && !checked) {
      this.modal.confirm({
        nzTitle: this.translate.instant('confirm-remove-receipt-title'),
        nzContent: this.translate.instant('confirm-remove-receipt-content'),
        nzOnOk: () => {
          control.setValue('N');
          this.closeReceiptPreview();
        }
      });
      return;
    }
    control?.setValue(checked ? 'Y' : 'N');
  }

  get defaultPayeeDepartment(): string {
    return this.paymentItemCostCenter || this.applicantDepartment;
  }

  /** 任一明細已有銀行名稱或繳款帳號才顯示這兩欄 */
  get hasBankInfo(): boolean {
    return (this.details || []).some(detail => !!detail.bank_account || !!detail.bank_name);
  }

  /** 台灣銀行代碼／名稱：後端設定 Fubon:BankCode + BankName */
  get twBankCodeName(): string {
    if (!this.fubonBankCode && !this.fubonBankName) {
      return '';
    }
    return `${this.fubonBankCode} ${this.fubonBankName}`.trim();
  }

  /** 個人支付編碼（slip_code）僅 QR 繳款方式顯示，與 Paid 選單邏輯分離 */
  get isQrPayment(): boolean {
    return this.headForm?.get('payment_method')?.value === 'QR';
  }

  /** 已付款單具查詢 */
  get canQueryPaidDocuments(): boolean {
    const value = this.headForm?.get('payment_method')?.value;

    // 如果付款方式為現金，則不可查詢已付款單具
    if (value === "CASH") {
      return false;
    }

    // 如果付款方式不為空，且已付款
    if (value && this.isPaidStatus) {
      return true;
    }

    return false;
  }

  /** 規格 ccurfrom=明細幣別、ccurto=公司本位幣；對齊 rq401 呼叫方向 */
  onCurrencyChange(currency: string): void {
    const base = this.baseCurrency || 'NTD';
    if (!currency || currency === base) {
      this.detailForm.patchValue({ exchange_rate: 1 }, { emitEvent: false });
      this.updateDerivedAmounts();
      return;
    }
    // 初版誤用 getExchangeRate(base, currency)，方向已修正
    this.arPayment.getExchangeRate(currency, base).subscribe(rate => {
      this.detailForm.patchValue({ exchange_rate: rate }, { emitEvent: false });
      this.updateDerivedAmounts();
    });
  }

  onAmountChange(): void {
    this.updateDerivedAmounts();
  }

  /** Requests the receipt preview PNG and shows it in an in-page modal instead of a new window. */
  previewReceipt(detail?: ArPaymentDetailDto): void {
    const detailIndex = detail ? this.details.indexOf(detail) : this.editingIndex;
    if (detailIndex !== null && (detailIndex < 0 || detailIndex >= this.details.length)) {
      console.error('Receipt preview detail is not in the detail list');
      this.message.error(this.translate.instant('receipt-preview-failed'));
      return;
    }
    const requestId = ++this.receiptPreviewRequestId;
    const receiptFile = detail ? this.getReceiptFile(detail) : undefined;
    this.receiptDownloadBlob = null;
    this.receiptDownloadName = receiptFile?.name || receiptFile?.filename || 'receipt.pdf';
    if (receiptFile) {
      void this.loadReceiptDownloadFile(receiptFile, requestId);
    }

    const headRaw = this.headForm?.getRawValue();
    const payload: ArPaymentPriviewDto = { 
          rno : headRaw.rno,
          company : headRaw.company,
          payment_subject : headRaw.payment_subject,
          applicant_name : headRaw.applicant_name,
          check_status : headRaw.check_status,
          cdate : headRaw.cdate,
          amount : detail ? detail.amount ?? 0 : this.detailForm?.get('amount')?.value || 0,
          detailCount : String(detailIndex === null ? this.details.length + 1 : detailIndex + 1)
    };
      
    this.arPayment.previewReceipt(payload).subscribe({
      next: image => {
        if (requestId !== this.receiptPreviewRequestId) return;
        if (this.receiptPreviewImageUrl) URL.revokeObjectURL(this.receiptPreviewImageUrl);
        this.receiptPreviewImageUrl = URL.createObjectURL(image);
        this.isReceiptPreviewVisible = true;
      },
      error: () => {
        if (requestId !== this.receiptPreviewRequestId) return;
        this.message.error(this.translate.instant('receipt-preview-failed'));
      }
    });
  }

  getReceiptFile(detail: ArPaymentDetailDto): ArPaymentReceiptFile | undefined {
    if (detail.receipt_item == null) return undefined;
    return this.files.find(file =>
      file.category === 'receipt' && file.status !== 'I' && file.item === detail.receipt_item
    );
  }

  private async loadReceiptDownloadFile(file: ArPaymentReceiptFile, requestId: number): Promise<void> {
    try {
      let blob: Blob;
      if (file.originFileObj) {
        blob = file.originFileObj;
      } else {
        if (!file.url) throw new Error('Receipt file URL is missing');
        const response = await fetch(file.url);
        if (!response.ok) throw new Error(`Receipt download failed: ${response.status}`);
        blob = await response.blob();
      }
      if (!blob.size) throw new Error('Receipt download returned an empty file');
      if (requestId === this.receiptPreviewRequestId) {
        this.receiptDownloadBlob = blob;
      }
    } catch (error) {
      console.error('Receipt download failed', error);
      if (requestId === this.receiptPreviewRequestId) {
        this.message.error(this.translate.instant('server-error'));
      }
    }
  }

  downloadReceipt(): void {
    if (!this.receiptDownloadBlob) return;
    const url = URL.createObjectURL(this.receiptDownloadBlob);
    const link = document.createElement('a');
    link.href = url;
    link.download = this.receiptDownloadName;
    document.body.appendChild(link);
    link.click();
    link.remove();
    setTimeout(() => URL.revokeObjectURL(url), 1000);
  }

  /** Closes the Receipt Preview image modal and releases the object URL. */
  closeReceiptPreview(): void {
    this.receiptPreviewRequestId++;
    this.isReceiptPreviewVisible = false;
    this.receiptDownloadBlob = null;
    if (this.receiptPreviewImageUrl) {
      URL.revokeObjectURL(this.receiptPreviewImageUrl);
      this.receiptPreviewImageUrl = null;
    }
  }

  /** Opens the modal with a blank form for a new detail row. */
  openAddModal(): void {
    if (!this.editable || !this.detailForm) return;
    if (!this.hasRequiredHeaderContext()) return;
    this.editingIndex = null;
    console.log(this.currList);
    const baseCurrency = this.isTwCompany ? 'NTD' : this.baseCurrency;
    this.detailForm.reset({
      payee_dept: this.defaultPayeeDepartment,
      currency: baseCurrency,
      payment_date: new Date().toISOString().slice(0, 10),
      exchange_rate: 1,
      amount_lc: 0,
      amount_before_tax_lc: 0,
      issue_receipt: 'N',
      slip_code: '',
      stmt_id: ''
    });
    this.initializeAgentSelections();
    this.syncModuleValidators();
    this.onCurrencyChange(baseCurrency);
    this.trainingDeptOptions = [];
    this.isModalVisible = true;
  }

  private hasRequiredHeaderContext(): boolean {
    const requiredControls = ['company', 'payment_method', 'payment_type', 'payment_subject'];
    const missingControl = requiredControls.find(key => !this.headForm?.get(key)?.value);
    if (missingControl || !this.baseCurrency || !this.currList.length) {
      this.message.error(this.translate.instant('ar-payment-detail-context-required'));
      return false;
    }
    return true;
  }

  /** Opens the modal preloaded with the selected row's values. */
  openEditModal(detail: ArPaymentDetailDto): void {
    if (!this.editable || !this.detailForm) return;
    this.editingIndex = this.details.indexOf(detail);
    console.log(detail);
    
    // 日期格式统一处理：支持字符串和 Date 对象
    const getDateString = (date: any): string | null => {
      if (!date) return null;
      if (typeof date === 'string') {
        return date.includes('T') ? date.split('T')[0] : date;
      }
      if (date instanceof Date) {
        return date.toISOString().split('T')[0];
      }
      return null;
    };

    const formValue = {
      ...detail,
      payroll_month: detail.payroll_month
        ? new Date(
            Number(detail.payroll_month.substring(0, 4)),
            Number(detail.payroll_month.substring(4, 6)) - 1,
            1
          )
        : null,
      payment_date: getDateString(detail.payment_date),
    };

    this.detailForm.patchValue(formValue);
    this.initializeAgentSelections(detail);
    this.syncModuleValidators();
    this.trainingDeptOptions = this.withCurrentTrainingDept([]);
    this.loadCurrentTrainingDeptName();
    this.isModalVisible = true;
  }

  onAgentSelected(field: AgentField, user: EmplidData | null): void {
    this.agentSelections[field] = user;
    this.detailForm.get(field)?.setValue(user?.emplid ?? '');
  }

  private initializeAgentSelections(detail?: Partial<ArPaymentDetailDto>): void {
    this.agentSelections = {
      advance_agent: this.toAgentSelection(detail?.advance_agent),
      social_agent: this.toAgentSelection(detail?.social_agent),
      claim_person: this.toAgentSelection(detail?.claim_person)
    };
  }

  private toAgentSelection(emplid?: string): EmplidData | null {
    const id = emplid?.trim();
    return id ? { emplid: id, name: '', nameA: '', display: id } : null;
  }

  /** 驗證 modal 固定欄＋當前 module 動態欄，不再只驗 visibleColumns */
  confirmModal(): void {
    const requiredKeys = this.getModalRequiredKeys();
    const hasInvalidField = requiredKeys.some(key => {
      const control = this.detailForm.get(key);
      return control && control.invalid;
    });

    if (hasInvalidField) {
      requiredKeys.forEach(key => this.detailForm.get(key)?.markAsTouched());
      this.message.error(this.translate.instant('fill-in-form'));
      return;
    }
    // Paid 金額只能由已繳款單據帶入，amount disabled 不參與 required
    if (this.canQueryPaidDocuments && !this.detailForm.get('stmt_id')?.value) {
      this.message.error(this.translate.instant('please-select-document'));
      return;
    }
    this.updateDerivedAmounts();
    const value = this.detailForm.getRawValue();
    
    // 日期格式统一转换为字符串 YYYY-MM-DD
    if (value.payment_date) {
      if (value.payment_date instanceof Date) {
        value.payment_date = value.payment_date.toISOString().split('T')[0];
      } else if (typeof value.payment_date === 'string' && value.payment_date.includes('T')) {
        value.payment_date = value.payment_date.split('T')[0];
      }
    }
    
    if (value.payroll_month) {
      const date = new Date(value.payroll_month);
      value.payroll_month =`${date.getFullYear()}${String(date.getMonth() + 1).padStart(2, '0')}`;
    }

    if (this.editingIndex === null) {
      this.details = [...this.details, { ...value, 
        line_no: String(this.details.length + 1)}];
    } else {
      this.details = this.details.map((item, index) => index === this.editingIndex ? { ...item, ...value } : item);
    }
    this.detailsChange.emit(this.details);
    this.recalculateTotal();
    this.closeModal();
  }

  /** LC／未稅 LC 僅前端 session 計算，不進 DB；重開單由父層 refreshDetailExchangeRates 重算 */
  private updateDerivedAmounts(): void {
    const base = this.baseCurrency || 'NTD';
    const detail: ArPaymentDetailDto = {
      currency: this.detailForm.get('currency')?.value,
      amount: Number(this.detailForm.get('amount')?.value || 0),
      exchange_rate: Number(this.detailForm.get('exchange_rate')?.value || 1),
    };
    this.arPayment.calculateDerivedAmounts(detail, base, this.isTwCompany, this.paymentOption);
    this.detailForm.patchValue(
      {
        amount_lc: detail.amount_lc,
        amount_before_tax_lc: detail.amount_before_tax_lc
      },
      { emitEvent: false }
    );
  }

  /** modal 必填鍵：固定欄 + QR slip_code + 當前 module 的 extraColumns */
  private getModalRequiredKeys(): string[] {
    const keys = ['currency', 'amount', 'payer_name'];
    if (this.isQrPayment) {
      keys.push('slip_code');
    }
    return [...keys, ...this.extraColumns.map(col => col.columnKey)];
  }

  /** 依 payment_subject_module 動態 required，取代父表單 A01～A08 全欄必填 */
  private syncModuleValidators(): void {
    const requiredByModule: Record<string, string[]> = {
      A01: ['advance_agent', 'advance_item', 'advance_rno'],
      A02: ['social_agent', 'social_agent_dept'],
      A03: ['vendor_name'],
      A04: ['claim_person', 'claim_person_dept'],
      A05: ['training_dept'],
      A06: ['material_no', 'scrap_rno'],
      A07: ['gov_unit', 'subsidy_item'],
      A08: ['order_no', 'product_name'],
      A09: ['payroll_month']
    };
    const requiredKeys = requiredByModule[this.paymentSubjectModule] || [];
    arPaymentDetailTableColumns
      .filter(column => column.module)
      .forEach(column => {
        const control = this.detailForm.get(column.columnKey);
        if (!control) return;
        const validators: ValidatorFn[] = [];
        if (requiredKeys.includes(column.columnKey)) {
          validators.push(Validators.required);
        }
        const maxLength = this.detailMaxLength[column.columnKey];
        if (maxLength) {
          validators.push(Validators.maxLength(maxLength));
        }
        control.setValidators(validators);
        control.updateValueAndValidity({ emitEvent: false });
      });
    // slip_code 無 DB 欄，僅 QR 繳款方式必填（查已繳款單據用）
    const slipCodeControl = this.detailForm.get('slip_code');
    if (slipCodeControl) {
      slipCodeControl.setValidators(this.isQrPayment ? Validators.required : null);
      slipCodeControl.updateValueAndValidity({ emitEvent: false });
    }
  }

  /** Closes the modal without persisting unsaved changes. */
  closeModal(): void {
    this.isModalVisible = false;
    this.editingIndex = null;
  }

  /** Removes a detail from the current editable collection and recalculates total. */
  deleteDetail(detail: ArPaymentDetailDto): void {
    if (this.editable) {
      const index = this.details.indexOf(detail);
      if (index !== -1) {
        this.details = this.details.filter((_, i) => i !== index);
        this.detailsChange.emit(this.details);
        this.recalculateTotal();
      }
    }
  }

  /** Keeps Header total_amount synchronized with active detail amounts. */
  private recalculateTotal(): void {
    const total = this.details.reduce((sum, item) => sum + Number(item.amount_lc || 0), 0);
    this.headForm?.patchValue({ total_amount: total }, { emitEvent: false });
  }

  /** Opens the Paid Documents modal and queries matching records by payment method. */
  openPaidDocumentsModal(): void {
    if (!this.headForm || !this.headForm.get('payment_method')?.value) return;
    
    // Don't open modal yet - reset data and query API first
    this.selectedPaidDocument = null;
    this.paidDocuments = [];
    this.paidDocumentColumns = [];
    this.queryPaidDocuments();
  }

  /** Closes the Paid Documents modal without selecting. */
  closePaidDocumentsModal(): void {
    this.isPaidDocumentsModalVisible = false;
    this.paidDocuments = [];
    this.selectedPaidDocument = null;
  }

  /** Queries paid documents by payment method. */
  private queryPaidDocuments(): void {
    const paymentMethod = this.headForm?.get('payment_method')?.value;
    const paymentDate = this.detailForm?.get('payment_date')?.value;
    const payerName = this.detailForm?.get('payer_name')?.value;
    const company = this.headForm?.get('company')?.value;
    const slipCode = this.detailForm?.get('slip_code')?.value;

    if (!paymentMethod || !paymentDate || !company) {
      this.message.error(this.translate.instant('ar-payment-detail-context-required'));
      return;
    }

    const queryParams = {
      paymentMethod,
      paymentDate,
      payerName: payerName || '',
      company,
      slipCode: slipCode || ''
    };

    this.arPayment.queryPaidDocuments(queryParams).subscribe({
      next: (res: any) => {
        try {      
          // 後端返回格式：{ status: 1, message: '...', data: {...}, total: 2 }
          if (res?.status === 1 && res?.data) {
            this.paidDocuments = this.extractDocuments(paymentMethod, res.data);
            this.setTableColumns(paymentMethod);
            this.cdr.detectChanges();
            this.isPaidDocumentsModalVisible = true;
            if (this.paidDocuments.length === 0) {
              this.message.info(this.translate.instant(res?.message));
            }
          } else {
            console.error('Invalid response format:', res);
            this.message.error(this.translate.instant(res?.message));
          }
        } catch (error) {
          console.error('Error parsing paid documents response:', error);
          this.message.error(this.translate.instant('query-failed'));
        }
      },
      error: (err: any) => {
        console.error('Query paid documents error:', err);
        this.message.error(this.translate.instant('query-failed'));
      }
    });
  }

  /** Extracts documents from API response based on payment method. */
  private extractDocuments(paymentMethod: string, data: any): any[] {
    switch (paymentMethod) {
      case 'QR':
        return (data.arBankStmtQr || []) as ArBankStmtQrDetail[];
      case 'REMIT':
        // Combine ICBC, CCB, and Unified
        return [
          ...(data.arBankStmtIcbe || []) as ArBankStmtIcbcDetail[],
          ...(data.arBankStmtCc || []) as ArBankStmtCcbDetail[],
          ...(data.arBankStmtUnified || []) as ArBankStmtUnifiedDetail[]
        ];
      default:
        return [];
    }
  }

  /** Sets the table columns based on payment method. */
  private setTableColumns(paymentMethod: string): void {
    switch (paymentMethod) {
      case 'QR':
        this.paidDocumentColumns = getQrColumns;
        break;
      case 'REMIT':
        this.paidDocumentColumns = getRemitColumns;
        break;
      default:
        this.paidDocumentColumns = [];
    }
  }

  /** Called when user selects a paid document from the table. */
  onPaidDocumentSelect(isChecked: boolean, document: any): void {
    if (isChecked) {
      this.selectedPaidDocument = document;
    } else {
      this.selectedPaidDocument = null;
    }
  }

  /** 選已繳款單據：帶入金額並寫 stmt_id，submit 時後端回寫對帳單 rno */
  selectPaidDocument(): void {
    if (!this.selectedPaidDocument) {
      this.message.warning(this.translate.instant('please-select-document'));
      return;
    }

    const paymentMethod = this.headForm?.get('payment_method')?.value;
    let amount = 0;
    let slipCode = '';

    if (paymentMethod === 'QR') {
      amount = this.selectedPaidDocument.totalAmount || 0;
      slipCode = this.selectedPaidDocument.icbcOrderNo || '';
    } else if (paymentMethod === 'REMIT') {
      // Unified table uses 'amount', others use 'creditAmount'
      amount = this.selectedPaidDocument.amount || this.selectedPaidDocument.creditAmount || 0;
    }

    this.detailForm.patchValue({
      amount,
      slip_code: slipCode,
      // stmt_id 持久化至 ar_payment_detail，供 BindPaymentSlipRnoAsync 定位對帳單
      stmt_id: this.selectedPaidDocument.id || this.selectedPaidDocument.Id || ''
    });

    this.onAmountChange();
    this.closePaidDocumentsModal();
    this.message.success(this.translate.instant('operate-successfully'));
  }

  /** bank_account 以 ; 或 , 拆成各自可點的繳款帳號 */
  splitBankAccounts(bankAccount: string): string[] {
    return (bankAccount || '')
      .split(/[;,]/)
      .map(account => account.trim())
      .filter(account => account.length > 0);
  }

  /**
   * 開立頁只預覽 QR；bank_account 由簽核 TryIssueTwVirtualAccounts 寫入
   * account 有值時彈窗只顯示該帳號
   */
  openFubonQrModal(detail: ArPaymentDetailDto, account?: string): void {
    if (!detail.bank_account || !detail.amount) {
      return;
    }
    this.fubonQrLoading = true;
    this.fubonQrItems = [];
    this.arPayment.getFubonQrPreview(Number(detail.amount), detail.bank_account).subscribe({
      next: items => {
        const selected = (account || '').trim();
        if (selected) {
          this.fubonQrItems = items.filter(item => (item.bankAccount || '').trim() === selected);
        } else {
          this.fubonQrItems = items;
        }
        this.isFubonQrModalVisible = true;
        this.fubonQrLoading = false;
      },
      error: (err) => {
        console.error('getFubonQrPreview 錯誤:', err);
        this.fubonQrLoading = false;
        this.message.error(this.translate.instant('query-failed'));
      }
    });
  }

  closeFubonQrModal(): void {
    this.isFubonQrModalVisible = false;
    this.fubonQrItems = [];
  }

  /** 明細狀態顯示 key（舊 Paid→even；其餘小寫） */
  normalizeDetailCheckStatusKey(status?: string): string {
    if (!status) {
      return PAYMENT_STATUS_I18N_KEYS.Unpaid;
    }

    // 使用 PAYMENT_STATUS_I18N_KEYS 查詢對應的 i18n key
    return PAYMENT_STATUS_I18N_KEYS[status] || status;
  }

  /** 明細狀態 Tag 色（含舊 Paid／IncorrectAmount） */
  detailCheckStatusColor(status?: string): string {
    const key = status || 'Unpaid';
    if (key.toLowerCase() === 'paid') {
      return this.checkStatusTagColors['Even'] || 'default';
    }
    return this.checkStatusTagColors[key] || 'default';
  }
}
