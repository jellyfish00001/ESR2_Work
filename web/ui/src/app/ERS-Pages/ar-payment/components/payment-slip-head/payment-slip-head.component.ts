import { ChangeDetectorRef, Component, EventEmitter, Input, OnChanges, OnDestroy, OnInit, Output, SimpleChanges } from '@angular/core';
import { UntypedFormGroup, Validators } from '@angular/forms';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { Subject, debounceTime, finalize, take, takeUntil } from 'rxjs';
import { ArPaymentHeadDto, ArPaymentOption, ArPaymentSlipOptions, PAYMENT_TYPE_I18N_KEYS, PAYMENT_METHOD_I18N_KEYS, PaymentSlipStatus } from '../../classes/data-item';
import { ArPaymentService } from '../../services/ar-payment';
import { CommonService } from 'src/app/shared/service/common.service';
import { TranslateService } from '@ngx-translate/core';
import { ERSConstants } from 'src/app/common/constant';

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
  @Input() status: string = '';
  /** Enables or disables editable Header controls. */
  @Input() editable = true;
  /** Locks Payment Item once the slip already has detail rows, since it drives the detail's custom fields. */
  @Input() hasDetails = false;
  /** Emitted when Company changes so the parent can clear dependent data. */
  @Output() companyChange = new EventEmitter<string>();
  /** Emitted when Payment Type changes so the parent can refresh dependent items. */
  @Output() paymentTypeChange = new EventEmitter<string>();
  /** Emitted when Payment Item changes so the parent can update custom fields. */
  @Output() paymentItemChange = new EventEmitter<ArPaymentOption | undefined>();
  /** Emitted when Employee/Vendor selection changes. */
  @Output() payeeTypeChange = new EventEmitter<string>();
  /** Emitted while the Header is querying options so the parent can toggle its loading spinner. */
  @Output() loadingChange = new EventEmitter<boolean>();

  /** 控制行動條碼模態框的顯示/隱藏 */
  mobileBarcodeModalVisible = false;

  options: ArPaymentSlipOptions = { companies: [], paymentOptions: [] };
  paymentMethods: Array<{ code: string; name: string }> = [];
  paymentTypes: Array<{ code: string; name: string }> = [];
  paymentItems: ArPaymentOption[] = [];
  customerOptions: Array<{ code: string; name: string }> = [];
  charityOptions: Array<{ code: string; name: string }> = [];
  barcodeAnnouncement: SafeHtml = '';
  showSopPathUrl: boolean = false;
  minioSopPathUrl: string = '';
  showMobileBarcodeModal = false;
  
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

  /** 新單（無狀態）或暫存單不顯示「金額不符」繳款狀態選項 */
  get showIncorrectAmountOption(): boolean {
    return !!this.status && this.status !== ERSConstants.FormStatus.Temporary;
  }

  /** 依顯示文字估算欄寬（em）：中日韓字元算 1em，其餘約 0.6em，加上內距；最小 8em */
  textWidthEm(text: string | null | undefined): number {
    let width = 0;
    for (const ch of text || '') {
      width += /[\u2E80-\u9FFF\uFF00-\uFFEF]/.test(ch) ? 1 : 0.6;
    }
    return Math.max(8, Math.ceil(width) + 2);
  }

  get selectedArea(): string {
    const company = this.form?.get('company')?.value;
    return this.options.companies.find(item => item.companyCategory === company)?.area || '';
  }

  constructor(
    private arPayment: ArPaymentService, 
    private sanitizer: DomSanitizer,
    private commonSrv: CommonService,
    private cdr: ChangeDetectorRef,
    private translate: TranslateService) {}

  ngOnInit(): void {
    this.syncFormControlState();

    // 只有編輯模式才載入下拉選項和相關邏輯
    if (this.editable) {
      this.setupEditModeSubscriptions();
    } 
  }

  ngOnChanges(changes: SimpleChanges): void {
    // 監聽 editable 屬性的變化
    // 當 editable 變化時，強制觸發變更檢測，讓模板中依賴 editable 的地方重新渲染
    // 例如：*ngIf="!editable" 和 [nzDisabled]="!editable"
    if (changes['editable']) {
      this.syncFormControlState();
      this.cdr.markForCheck();
    }

    // 當 rno 變化時（路由返回時會改變），重新初始化
    if (changes['rno']) {
      this.destroy$.next();
      // 重新訂閱邏輯
      if (this.editable) {
        this.setupEditModeSubscriptions();
      }
    }
    
    // 觸發 isTwCompany getter，必要時可用於其他邏輯
    if (changes['isTwCompany']) {
      // 如果沒有資料才做 繳款狀態的調整
      if (!this.data.check_status) {
        this.patchCheckStatus();
      }
    }
  }

  /** 唯讀顯示：繳款方式名稱（form 仍保留 DB 代碼） */
  get paymentMethodDisplayName(): string {
    return this.resolveCodeDisplayName(this.form?.get('payment_method')?.value, PAYMENT_METHOD_I18N_KEYS);
  }

  /** 唯讀顯示：繳款類別名稱（form 仍保留 DB 代碼） */
  get paymentTypeDisplayName(): string {
    return this.resolveCodeDisplayName(this.form?.get('payment_type')?.value, PAYMENT_TYPE_I18N_KEYS);
  }

  /** 代碼轉顯示名稱；查無 i18n 則回傳原代碼 */
  private resolveCodeDisplayName(code: string | null | undefined, i18nKeys: Readonly<Record<string, string>>): string {
    const raw = String(code || '').trim();
    if (!raw) {
      return '';
    }
    const i18nKey = i18nKeys[raw.toUpperCase()];
    if (!i18nKey) {
      return raw;
    }
    return this.translate.instant(i18nKey);
  }

  /** 根據 唯讀 狀態同步表單控制項啟用／停用；不覆寫代碼欄位值 */
  private syncFormControlState(): void {
    const controls = ['company', 'payment_method', 'payment_type', 'payment_subject', 'customer_code'];
    controls.forEach(name => {
      const control = this.form?.get(name);
      if (!control) return;

      if (this.editable) {
        control.enable({ emitEvent: false });
      } else {
        // 名稱另以 paymentMethodDisplayName／paymentTypeDisplayName 顯示，form 保留 DB 代碼
        control.disable({ emitEvent: false });
      }
    });
  }

  /** 以 microtask 通知父層，避免在變更偵測期間改動父層綁定（NG0100），且保持 true／false 的先後順序 */
  private setLoading(loading: boolean): void {
    Promise.resolve().then(() => this.loadingChange.emit(loading));
  }

  private setupEditModeSubscriptions(): void {
    this.setLoading(true);
    this.arPayment.getOptions().pipe(
      takeUntil(this.destroy$),
      finalize(() => this.setLoading(false))
    ).subscribe(options => {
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

    const initialPaymentItem = this.form.get('payment_subject')?.value;
    if (initialPaymentItem) {
      // 初始化（開啟既有單據）：保留已存的客戶代碼
      this.onPaymentItemChange(initialPaymentItem, true);
    }

    // 捐贈發票 監聽
    this.form.get('donate_invoice')?.valueChanges.pipe(takeUntil(this.destroy$)).subscribe(donate => {
      this.applyDonateRule(donate);
    });
    this.applyDonateRule(this.form.get('donate_invoice')?.value);

    this.form.get('company')?.valueChanges.pipe(takeUntil(this.destroy$)).subscribe(company => {
      this.loadPaymentTypes(company || '');
      this.loadPaymentItems(company || '', '');
      this.loadPaymentMethods(company || '');
      this.loadCustomers(company || '');
      this.patchCheckStatus();
    });
    this.customerSearch$.pipe(debounceTime(300), takeUntil(this.destroy$)).subscribe(keyword => {
      this.loadCustomers(this.form.get('company')?.value || '', keyword);
    });
    this.form.get('payment_type')?.valueChanges.pipe(takeUntil(this.destroy$)).subscribe(paymentType => {
      this.loadPaymentItems(this.form.get('company')?.value || '', paymentType || '');
    });

    this.form.get('applicant_emplid')?.valueChanges.pipe(takeUntil(this.destroy$)).subscribe(emplid => {
      if (emplid && this.editable) {
        this.loadBarcodeData(emplid);
      }
    });

    const initialEmplid = this.form.get('applicant_emplid')?.value;
    // 已儲存的單據（已有手機條碼／愛心碼）不可被主檔資料覆蓋
    const hasSavedBarcode = !!(this.form.get('mobile_barcode')?.value || this.form.get('charity_id')?.value);
    if (initialEmplid && this.editable && !hasSavedBarcode) {
      this.loadBarcodeData(initialEmplid);
    }

    // 載入愛心捐贈選項
    this.arPayment.getCharities().pipe(takeUntil(this.destroy$)).subscribe(charities => {
      this.charityOptions = charities;
    });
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

  /** 載入客戶代碼下拉（後端已排除凍結客戶），並保留目前選取值；以公司別對應的 SAP 公司代碼查詢 */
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

    // 該公司只有一個繳款類別時才預設帶入；多個則由使用者自行選擇。以 valueChanges 觸發載入對應的繳款事項
    this.arPayment.getPaymentTypes(value).pipe(take(1), takeUntil(this.destroy$)).subscribe(types => {
      this.paymentTypes = types;
      if (types?.length === 1) {
        this.form.get('payment_type')?.patchValue(types[0].code);
      }
    });

    // 該公司只有一個繳款類別時才預設帶入；多個則由使用者自行選擇。以 valueChanges 觸發載入對應的繳款事項
    this.arPayment.getPaymentMethods(value).pipe(take(1), takeUntil(this.destroy$)).subscribe(types => {
      this.paymentMethods = types;
      if (types?.length === 1) {
        this.form.get('payment_method')?.patchValue(types[0].code);
      }
    });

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
    this.paymentItemChange.emit(item);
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

  /**
   * 客戶代碼規則：Employee 且事項有客戶代碼時自動帶入並鎖定；其餘開放從客戶主檔選擇
   * @param item 目前所選繳款事項；未選時為 undefined
   * @param keepCurrentCustomer true 時保留目前客戶代碼不清空（開啟既有單據時使用）
   */
  private applyCustomerCodeRule(item: ArPaymentOption | undefined, keepCurrentCustomer: boolean): void {
    const control = this.form.get('customer_code');
    if (!control) return;

    // 規則 1：開啟既有單據時，已存的客戶代碼不可被覆蓋，直接鎖定；使用者手動換事項／對象則不走這裡，改為重新套用規則
    if (keepCurrentCustomer && this.form.get('customer_code')?.value) 
    {
      control.disable({ emitEvent: false });
       return;
    }

    // 規則 2：Employee 且事項設定了客戶代碼 → 自動帶入並鎖定
    const itemCustomerCode = (item?.customerCode || '').trim();
    if (itemCustomerCode && this.form.get('category')?.value === 'Employee') {
      // 下拉選項裡沒有此代碼時先補上，避免鎖定後欄位顯示空白
      if (!this.customerOptions.some(x => x.code === itemCustomerCode)) {
        this.customerOptions = [{ code: itemCustomerCode, name: '' }, ...this.customerOptions];
      }
      control.patchValue(itemCustomerCode, { emitEvent: false });
      control.disable({ emitEvent: false });
      return;
    }

    // 規則 3：事項沒有指定客戶代碼 → 清空，讓使用者自己選（既有單據則保留）
    if (!keepCurrentCustomer) {
      control.patchValue('', { emitEvent: false });
    }

    // 尚未選繳款事項的 Employee 先鎖定，等選了事項再依規則處理
    if (!item && this.form.get('category')?.value === 'Employee') {
      control.disable({ emitEvent: false });
      return;
    }

    // 其餘情況（Vendor 或事項無客戶代碼）：可編輯時開放從客戶主檔選擇
    if (this.editable) {
      control.enable({ emitEvent: false });
    }
  }


  /** 依使用者工號載入手機條碼（取第一筆），帶入表單 */
  private loadBarcodeData(emplid: string): void {
    this.arPayment.getBarcodeData(emplid).pipe(takeUntil(this.destroy$)).subscribe(response => {
      if (response?.body?.status !== 1) return;
      const first = response.body.data?.[0];
      // 沒有資料（[]）或沒有行動條碼，都顯示管理按鈕
      this.showMobileBarcodeModal = !first?.barcode_id;
      if (first) {
        this.patchBarcode(first);
      }
    });
  }

  /** 捐贈發票 Y：列印發票固定 N 並鎖定、愛心碼必填；N：清除並鎖定愛心碼、列印發票可選 */
  private applyDonateRule(donate: string): void {
    if (!this.editable) return;
    const printControl = this.form.get('print_invoice');
    const charityControl = this.form.get('charity_id');
    if (donate === 'Y') {
      printControl?.setValue('N', { emitEvent: false });
      printControl?.disable({ emitEvent: false });
      charityControl?.setValidators(Validators.required);
      charityControl?.enable({ emitEvent: false });
    } else {
      printControl?.enable({ emitEvent: false });
      charityControl?.setValue('', { emitEvent: false });
      charityControl?.clearValidators();
      charityControl?.disable({ emitEvent: false });
    }
    charityControl?.updateValueAndValidity({ emitEvent: false });
  }

  /** 將手機條碼設定帶入表單；未捐贈時不帶愛心碼 */
  private patchBarcode(barcode: { barcode_id?: string; donate_indicator?: string; print_indicator?: string; charity_id?: string; charity_descr?: string }): void {
    const donate = barcode.donate_indicator || 'N';
    this.form.patchValue({
      mobile_barcode: barcode.barcode_id || '',
      donate_invoice: donate,
      print_invoice: donate === 'Y' ? 'N' : (barcode.print_indicator || 'N'),
      charity_id: donate === 'Y' ? (barcode.charity_id || '') : '',
      charity_name: donate === 'Y' && barcode.charity_id ? `${barcode.charity_id} : (${barcode.charity_descr || ''})` : ''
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

  /** 根據是否為台灣公司，設定繳款狀態 */
  private patchCheckStatus(): void {
    if (this.isTwCompany) {
      this.form.get('check_status')?.setValue('Unpaid', { emitEvent: false });
      this.form.get('check_status')?.disable({ emitEvent: false });
    } else {
      this.form.get('check_status')?.setValue('Paid', { emitEvent: false });
      this.form.get('check_status')?.enable({ emitEvent: false });
    }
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
    if (!formData) return;
    this.patchBarcode({
      barcode_id: formData.mobileBarcode,
      donate_indicator: formData.donateInvoice,
      print_indicator: formData.printInvoice,
      charity_id: formData.loveCode,
      charity_descr: formData.loveCodeDescr
    });
  }
}