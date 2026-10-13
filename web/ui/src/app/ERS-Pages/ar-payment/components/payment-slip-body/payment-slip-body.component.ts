import { Component, EventEmitter, Input, Output, ChangeDetectorRef, OnChanges, SimpleChanges } from '@angular/core';
import { ArCheckStatus_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { UntypedFormGroup, ValidatorFn, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { ArPaymentDetailDto, FubonQrPreviewItem, PaymentSlipStatus } from '../../classes/data-item';
import { arPaymentDetailTableColumns, ArPaymentTableColumnModel, getQrColumns, getRemitColumns } from '../../classes/table-column';
import { ArPaymentService } from '../../services/ar-payment';
import { ArBankStmtQrDetail, ArBankStmtIcbcDetail, ArBankStmtCcbDetail, ArBankStmtUnifiedDetail } from '../../../ar-bank-stmt/classes/data-item';

@Component({ standalone: false, selector: 'app-payment-slip-body', templateUrl: './payment-slip-body.component.html' })
export class PaymentSlipBodyComponent implements OnChanges {
   readonly checkStatusTagColors = ArCheckStatus_TAG_COLORS;
  /** Active detail rows displayed in the payment slip table. */
  @Input() details: ArPaymentDetailDto[] = [];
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

  /** Controls the Add/Edit Detail modal visibility. */
  isModalVisible = false;
  /** Index of the row being edited in `details`; null while adding a new row. */
  editingIndex: number | null = null;
  /** Controls the Receipt Preview image modal visibility. */
  isReceiptPreviewVisible = false;
  /** Object URL for the currently displayed receipt preview image. */
  receiptPreviewImageUrl: string | null = null;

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
  ) {}

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['isPaidStatus']) {
      const amountControl = this.detailForm?.get('amount');
      if (amountControl) {
        if (this.isPaidStatus) {
          amountControl.disable({ emitEvent: false });
        } else {
          amountControl.enable({ emitEvent: false });
        }
        this.cdr.detectChanges();
      }
    }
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

  /** 個人支付編碼（slip_code）僅 QR 繳款方式顯示，與 Paid 選單邏輯分離 */
  get isQrPayment(): boolean {
    return this.headForm?.get('payment_method')?.value === 'QR';
  }

  get canQueryPaidDocuments(): boolean {
    return !!this.headForm?.get('payment_method')?.value;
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
  previewReceipt(): void {
    const payload = {
      head: this.headForm?.getRawValue(),
     details: [
      {
        amount: this.detailForm?.get('amount')?.value || 0
      }
    ],
      files: []
    };
    this.arPayment.previewReceipt(payload).subscribe({
      next: image => {
        if (this.receiptPreviewImageUrl) URL.revokeObjectURL(this.receiptPreviewImageUrl);
        this.receiptPreviewImageUrl = URL.createObjectURL(image);
        this.isReceiptPreviewVisible = true;
      },
      error: () => {
        this.message.error(this.translate.instant('receipt-preview-failed'));
      }
    });
  }

  /** Closes the Receipt Preview image modal and releases the object URL. */
  closeReceiptPreview(): void {
    this.isReceiptPreviewVisible = false;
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
    const baseCurrency = this.baseCurrency || 'TWD';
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
    this.syncModuleValidators();
    this.onCurrencyChange(baseCurrency);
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
    // 转换日期格式
    const formValue = {
      ...detail,
      payroll_month: detail.payroll_month
        ? new Date(
            Number(detail.payroll_month.substring(0, 4)),
            Number(detail.payroll_month.substring(4, 6)) - 1,
            1
          )
        : null,
      payment_date: detail.payment_date
        ? detail.payment_date.split('T')[0]
        : null,
    };

    this.detailForm.patchValue(formValue);
    this.syncModuleValidators();
    this.isModalVisible = true;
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
    if (this.isPaidStatus && !this.detailForm.get('stmt_id')?.value) {
      this.message.error(this.translate.instant('please-select-document'));
      return;
    }
    this.updateDerivedAmounts();
    const value = this.detailForm.getRawValue();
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
    this.arPayment.calculateDerivedAmounts(detail, base, this.isTwCompany);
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

  /**
   * 開立頁只預覽 QR；bank_account 由簽核 TryIssueTwVirtualAccounts 寫入
   */
  openFubonQrModal(detail: ArPaymentDetailDto): void {
    if (!detail.bank_account || !detail.amount) {
      return;
    }
    this.fubonQrLoading = true;
    this.fubonQrItems = [];
    this.arPayment.getFubonQrPreview(Number(detail.amount), detail.bank_account).subscribe({
      next: items => {
        this.fubonQrItems = items;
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
}
