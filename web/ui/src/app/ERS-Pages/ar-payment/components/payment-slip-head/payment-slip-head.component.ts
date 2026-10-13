import { ChangeDetectorRef, Component, EventEmitter, Input, OnChanges, OnDestroy, OnInit, Output, SimpleChanges } from '@angular/core';
import { UntypedFormGroup } from '@angular/forms';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { Subject, debounceTime, takeUntil } from 'rxjs';
import { ArPaymentHeadDto, ArPaymentOption, ArPaymentSlipOptions, PaymentSlipStatus } from '../../classes/data-item';
import { ArPaymentService } from '../../services/ar-payment';
import { CommonService } from 'src/app/shared/service/common.service';

@Component({
  standalone: false,
  selector: 'app-payment-slip-head',
  templateUrl: './payment-slip-head.component.html',
})
export class PaymentSlipHeadComponent implements OnInit, OnChanges, OnDestroy {
  /** Existing document number supplied by the parent page. */
  @Input() rno = '';
  /** Header Reactive Form owned and coordinated by the Payment Slip page. */
  @Input() form!: UntypedFormGroup;
  /** Existing header data used when opening an existing payment slip. */
  @Input() data: ArPaymentHeadDto = {};
  /** Whether the Payee Type selector can be changed for the selected company area. */
  @Input() isPayeeTypeEditable = true;
  /** Indicates whether the selected company belongs to the TW area. */
  @Input() isTwCompany = false;
  /** Current document status used for presentation decisions. */
  @Input() status: PaymentSlipStatus | string = 'temporary';
  /** Enables or disables editable Header controls. */
  @Input() editable = true;
  /** Locks Payment Item once the slip already has detail rows, since it drives the detail's custom fields. */
  @Input() hasDetails = false;
  /** Emitted when Company changes so the parent can clear dependent data. */
  @Output() companyChange = new EventEmitter<string>();
  /** Emitted when Payment Type changes so the parent can refresh dependent items. */
  @Output() paymentTypeChange = new EventEmitter<string>();
  /** Emitted when Payment Item changes so the parent can update custom fields. */
  @Output() paymentItemChange = new EventEmitter<string>();
  /** Emitted when Employee/Vendor selection changes. */
  @Output() payeeTypeChange = new EventEmitter<string>();

  /** 控制行動條碼模態框的顯示/隱藏 */
  mobileBarcodeModalVisible = false;

  options: ArPaymentSlipOptions = { companies: [], paymentOptions: [] };
  paymentMethods: Array<{ code: string; name: string }> = [];
  paymentTypes: Array<{ code: string; name: string }> = [];
  paymentItems: ArPaymentOption[] = [];
  customerOptions: Array<{ code: string; name: string }> = [];
  barcodeOptions: Array<{ barcode_id: string; donate_indicator?: string; print_indicator?: string; charity_id?: string }> = [];
  barcodeAnnouncement: SafeHtml = '';
  showSopPathUrl: boolean = false;
  minioSopPathUrl: string = '';
  
  private readonly destroy$ = new Subject<void>();
  private readonly customerSearch$ = new Subject<string>();

  /** 單據狀態翻譯鍵，與已申請查詢的狀態選項一致 */
  get statusLabelKey(): string {
    const labelKeys: Record<string, string> = {
      temporary: 'save-state',
      pending_approval: 'signing',
      approved: 'approved',
      rejected: 'reject',
      canceled: 'cancel',
      posted: 'posted',
      confirmed_posted_approved: 'confirmed_posted_approved',
      confirmed_posted_rejected: 'confirmed_posted_rejected',
      closed: 'closed'
    };
    return labelKeys[this.status] || this.status || '';
  }

  get selectedArea(): string {
    const company = this.form?.get('company')?.value;
    return this.options.companies.find(item => item.companyCategory === company)?.area || '';
  }

  constructor(
    private arPayment: ArPaymentService, 
    private sanitizer: DomSanitizer,
    private commonSrv: CommonService,
    private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.arPayment.getOptions().pipe(takeUntil(this.destroy$)).subscribe(options => {
      this.options = options;
      const company = this.form.get('company')?.value || '';
      this.loadPaymentTypes(company);
      // 打開現有單據：事項清單載入後才能判斷客戶代碼規則，且保留已存的客戶代碼
      this.loadPaymentItems(company, this.form.get('payment_type')?.value || '', () => {
        const initialPaymentItem = this.form.get('payment_subject')?.value;
        if (initialPaymentItem) {
          this.onPaymentItemChange(initialPaymentItem, true);
        }
      });
      this.loadPaymentMethods(company);
      this.loadCustomers(company);
      this.loadBarcodeAnnouncement();
    });

    this.form.get('donate_invoice')?.valueChanges.pipe(takeUntil(this.destroy$)).subscribe(donate => {
      this.syncCharityId(donate);
    });

    this.form.get('company')?.valueChanges.pipe(takeUntil(this.destroy$)).subscribe(company => {
      this.loadPaymentTypes(company || '');
      this.loadPaymentItems(company || '', '');
      this.loadPaymentMethods(company || '');
      this.loadCustomers(company || '');
    });
    this.customerSearch$.pipe(debounceTime(300), takeUntil(this.destroy$)).subscribe(keyword => {
      this.loadCustomers(this.form.get('company')?.value || '', keyword);
    });
    this.form.get('payment_type')?.valueChanges.pipe(takeUntil(this.destroy$)).subscribe(paymentType => {
      this.loadPaymentItems(this.form.get('company')?.value || '', paymentType || '');
    });
    
    // Load barcode data when applicant emplid changes
    this.form.get('applicant_emplid')?.valueChanges.pipe(takeUntil(this.destroy$)).subscribe(emplid => {
      if (emplid) {
        this.loadBarcodeData(emplid);
      }
    });

    // Load barcode data on initial applicant_emplid if exists
    const initialEmplid = this.form.get('applicant_emplid')?.value;
    if (initialEmplid) {
      this.loadBarcodeData(initialEmplid);
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    // 監聽 editable 屬性的變化
    // 當 editable 變化時，強制觸發變更檢測，讓模板中依賴 editable 的地方重新渲染
    // 例如：*ngIf="!editable" 和 [nzDisabled]="!editable"
    if (changes['editable']) {
      this.cdr.markForCheck();
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private loadPaymentTypes(company: string): void {
    this.arPayment.getPaymentTypes(company).pipe(takeUntil(this.destroy$)).subscribe(types => this.paymentTypes = types);
  }

  private loadPaymentItems(company: string, paymentType: string, onLoaded?: () => void): void {
    this.arPayment.getPaymentItems(company, paymentType).pipe(takeUntil(this.destroy$)).subscribe(items => {
      this.paymentItems = items;
      onLoaded?.();
    });
  }

  // 排序 paymentMethods，順序為 REMIT -> QR -> CASH，其他的放在最後
  private loadPaymentMethods(company: string): void {
    this.arPayment.getPaymentMethods(company).pipe(takeUntil(this.destroy$)).subscribe(methods => {
      const sortOrder = ['REMIT', 'QR', 'CASH'];
      this.paymentMethods = (methods || []).sort((a, b) => {
        const indexA = sortOrder.indexOf(a.code);
        const indexB = sortOrder.indexOf(b.code);
        if (indexA === -1 && indexB === -1) return 0;
        if (indexA === -1) return 1;
        if (indexB === -1) return -1;
        return indexA - indexB;
      });
    });
  }

  /** 載入客戶代碼下拉（後端已排除凍結客戶），並保留目前選取值 */
  private loadCustomers(company: string, keyword = ''): void {
    if (!company) { this.customerOptions = []; return; }
    this.arPayment.getCustomers(company, keyword).pipe(takeUntil(this.destroy$)).subscribe(response => {
      let rows: Array<{ code: string; name: string }> = [];
      if (response?.body?.status === 1) {
        rows = (response.body.data || []).map((item: any) => ({
          code: item.customer_code,
          name: item.customer_name || ''
        }));
      }
      this.customerOptions = this.mergeCurrentCustomer(rows);
    });
  }

  /** 目前選取的客戶不在搜尋結果時補到最前面，避免下拉顯示空白 */
  private mergeCurrentCustomer(rows: Array<{ code: string; name: string }>): Array<{ code: string; name: string }> {
    const current = this.form.get('customer_code')?.value;
    if (!current || rows.some(x => x.code === current)) {
      return rows;
    }
    const exist = this.customerOptions.find(x => x.code === current);
    return [exist || { code: current, name: '' }, ...rows];
  }

  /** 客戶代碼關鍵字搜尋（防抖後查後端） */
  onCustomerSearch(keyword: string): void {
    this.customerSearch$.next((keyword || '').trim());
  }

  /** 選項由後端搜尋提供，關閉前端過濾 */
  skipFilterOption = (): boolean => true;

  /** 公司別 變更時清除相依的表頭欄位 */
  onCompanyChange(value: string): void {
    if (!this.editable) return;
    // 清除相依的表頭欄位值；繳款對象回預設 Employee，避免切到 TW 後仍鎖在 Vendor
    this.form.patchValue(
      { payment_method: '', payment_type: '', payment_subject: '', category: 'Employee', customer_code: '' },
      { emitEvent: false }
    );
    this.form.get('customer_code')?.disable();
    // 發出事件讓父元件清除詳細行
    this.companyChange.emit(value);
  }

  /** 繳款類別 變更時清除相依欄位*/
  onPaymentTypeChange(value: string): void {
    if (!this.editable) return;
    // 清除相依的表頭欄位值
    this.form.patchValue({ payment_subject: '', customer_code: '' }, { emitEvent: false });
    this.form.get('customer_code')?.disable();
    // 發出事件讓父元件清除詳細行
    this.paymentTypeChange.emit(value);
  }

  /** 繳款事項 變更時處理相對邏輯*/
  onPaymentItemChange(value: string, keepCurrentCustomer = false): void {
    const item = this.findSelectedPaymentItem(value);

    // 只有在有 SOP 檔案才更新成  true
    this.showSopPathUrl = false;

    if(item?.sop_path_url)
    {
      this.showSopPathUrl = true;
      this.minioSopPathUrl = this.commonSrv.changeDomain(item.sop_path_url);
    }

    this.applyCustomerCodeRule(item, keepCurrentCustomer);
    this.paymentItemChange.emit(value);
  }

  /** 繳款對象 變更時處理相對邏輯*/
  onPayeeTypeChange(value: string): void {
    const item = this.findSelectedPaymentItem(this.form.get('payment_subject')?.value);
    this.applyCustomerCodeRule(item, false);
    this.payeeTypeChange.emit(value);
  }

  /** 依目前公司別找出所選繳款事項 */
  private findSelectedPaymentItem(code: string): ArPaymentOption | undefined {
    if (!code) return undefined;
    const company = this.form.get('company')?.value;
    return this.paymentItems.find(option => option.code === code && option.company === company);
  }

  /** 客戶代碼規則：Employee 且事項有客戶代碼時自動帶入並鎖定；其餘開放從客戶主檔選擇 */
  private applyCustomerCodeRule(item: ArPaymentOption | undefined, keepCurrentCustomer: boolean): void {
    const control = this.form.get('customer_code');
    if (!control) return;
    const itemCustomerCode = (item?.customerCode || '').trim();
    if (itemCustomerCode && this.form.get('category')?.value === 'Employee') {
      if (!this.customerOptions.some(x => x.code === itemCustomerCode)) {
        this.customerOptions = [{ code: itemCustomerCode, name: '' }, ...this.customerOptions];
      }
      control.patchValue(itemCustomerCode, { emitEvent: false });
      control.disable({ emitEvent: false });
      return;
    }
    if (!keepCurrentCustomer) {
      control.patchValue('', { emitEvent: false });
    }
    if (!item && this.form.get('category')?.value === 'Employee') {
      control.disable({ emitEvent: false });
      return;
    }
    if (this.editable) {
      control.enable({ emitEvent: false });
    }
  }

  /** 捐贈發票為 Y 時帶入所選手機條碼的愛心碼，N 時清空 */
  private syncCharityId(donate: string): void {
    if (donate !== 'Y') {
      this.form.patchValue({ charity_id: '' }, { emitEvent: false });
      return;
    }
    const barcode = this.form.get('mobile_barcode')?.value;
    const matched = this.barcodeOptions.find(option => option.barcode_id === barcode);
    this.form.patchValue({ charity_id: matched?.charity_id || '' }, { emitEvent: false });
  }

  /** Load mobile barcode data list from ar_sys_barcode by emplid */
  private loadBarcodeData(emplid: string): void {
    this.arPayment.getBarcodeData(emplid).pipe(takeUntil(this.destroy$)).subscribe({
      next: (response: any) => {
        const rawList = response?.data || response?.body?.data;
        const list = Array.isArray(rawList) ? rawList : (rawList ? [rawList] : []);
        if ((response?.status === 1 || response?.body?.status === 1) && list.length > 0) {
          this.barcodeOptions = list;
          const currentVal = this.form.get('mobile_barcode')?.value;
          const matched = this.barcodeOptions.find(item => item.barcode_id === currentVal);
          if (matched) {
            this.form.patchValue({
              donate_invoice: matched.donate_indicator || 'N',
              print_invoice: matched.print_indicator || 'N'
            });
          } else if (!currentVal && this.barcodeOptions[0]) {
            const first = this.barcodeOptions[0];
            let charityId = '';
            if (first.donate_indicator === 'Y') {
              charityId = first.charity_id || '';
            }
            this.form.patchValue({
              mobile_barcode: first.barcode_id || '',
              donate_invoice: first.donate_indicator || 'N',
              print_invoice: first.print_indicator || 'N',
              charity_id: charityId
            });
          }
        } else {
          this.barcodeOptions = [];
        }
      },
      error: () => {
        this.barcodeOptions = [];
      }
    });
  }

  /** 行動條碼公告 */
  private loadBarcodeAnnouncement(): void {
    this.arPayment.getBarcodeAnnouncement().pipe(takeUntil(this.destroy$)).subscribe({
      next: (announcement: string) => {
        if (announcement) {
          this.barcodeAnnouncement = this.sanitizer.bypassSecurityTrustHtml(this.convertUrlsToLinks(announcement));
        } else {
          this.barcodeAnnouncement = '';
        }
      },
      error: () => {
        this.barcodeAnnouncement = '';
      }
    });
  }

  /** Convert URLs in text to clickable links (opens in new window) */
  private convertUrlsToLinks(text: string): string {
    // Regex to match URLs (http, https, ftp, etc.)
    const urlRegex = /(https?|ftp):\/\/[^\s<>]+/g;
    return text.replace(urlRegex, (url) => {
      return `<a href="${url}" target="_blank" rel="noopener noreferrer">${url}</a>`;
    });
  }

  /** 維護手機條碼 開啟事件 */
  onManageMobileBarcodeClick(): void {
    this.mobileBarcodeModalVisible = true;
  }

  /** 維護手機條碼 關閉事件 */
  onMobileBarcodeModalVisibleChange(visible: boolean): void {
    this.mobileBarcodeModalVisible = visible;
  }

  /** 維護手機條碼表單保存 並更新當前表單 */
  onMobileBarcodeFormSaved(formData: any): void {
    if (formData) {
      console.log('Mobile barcode form data saved:', formData);
      const mobileBarcode = formData.mobileBarcode;
      
      // 檢查 barcode 是否已在 barcodeOptions 中，若無則補加
      if (mobileBarcode && !this.barcodeOptions.find(opt => opt.barcode_id === mobileBarcode)) {
        this.barcodeOptions = [
          {
            barcode_id: mobileBarcode,
            donate_indicator: formData.donateInvoice || 'N',
            print_indicator: formData.printInvoice || 'N',
            charity_id: formData.loveCode || ''
          },
          ...this.barcodeOptions
        ];
      }
      
      // 將 modal 的表單資料映射到當前表單對應欄位
      this.form.patchValue({
        mobile_barcode: mobileBarcode,
        donate_invoice: formData.donateInvoice,
        print_invoice: formData.printInvoice,
        charity_id: formData.loveCode || ''
      });
    }
  }
}