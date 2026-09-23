import { ChangeDetectorRef, Component, EventEmitter, Input, OnChanges, OnDestroy, OnInit, Output, SimpleChanges } from '@angular/core';
import { UntypedFormGroup } from '@angular/forms';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { Subject, takeUntil } from 'rxjs';
import { ArPaymentHeadDto, ArPaymentOption, ArPaymentSlipOptions, PaymentSlipStatus } from '../../classes/data-item';
import { ArPaymentService } from '../../services/ar-payment';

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
  /** Emitted when opening Mobile Barcode Master modal. */
  @Output() openMobileBarcodeModal = new EventEmitter<void>();
  /** 控制行動條碼模態框的顯示/隱藏 */
  mobileBarcodeModalVisible = false;

  options: ArPaymentSlipOptions = { companies: [], paymentOptions: [] };
  paymentMethods: Array<{ code: string; name: string }> = [];
  paymentTypes: Array<{ code: string; name: string }> = [];
  paymentItems: ArPaymentOption[] = [];
  customerOptions: Array<{ code: string; name: string }> = [];
  barcodeOptions: Array<{ barcode_id: string; donate_indicator?: string; print_indicator?: string }> = [];
  barcodeAnnouncement: SafeHtml = '';
  private readonly destroy$ = new Subject<void>();

  get selectedArea(): string {
    const company = this.form?.get('company')?.value;
    return this.options.companies.find(item => item.companyCategory === company)?.area || '';
  }

  constructor(private arPayment: ArPaymentService, private sanitizer: DomSanitizer, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.arPayment.getOptions().pipe(takeUntil(this.destroy$)).subscribe(options => {
      this.options = options;
      const company = this.form.get('company')?.value || '';
      this.loadPaymentTypes(company);
      this.loadPaymentItems(company, this.form.get('payment_type')?.value || '');
      this.loadPaymentMethods(company);
      this.loadCustomers(company);
      this.loadBarcodeAnnouncement();
    });

    this.form.get('company')?.valueChanges.pipe(takeUntil(this.destroy$)).subscribe(company => {
      this.loadPaymentTypes(company || '');
      this.loadPaymentItems(company || '', '');
      this.loadPaymentMethods(company || '');
      this.loadCustomers(company || '');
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

  private loadPaymentItems(company: string, paymentType: string): void {
    this.arPayment.getPaymentItems(company, paymentType).pipe(takeUntil(this.destroy$)).subscribe(items => this.paymentItems = items);
  }

  private loadPaymentMethods(company: string): void {
    this.arPayment.getPaymentMethods(company).pipe(takeUntil(this.destroy$)).subscribe(methods => this.paymentMethods = methods);
  }

  private loadCustomers(company: string): void {
    if (!company) { this.customerOptions = []; return; }
    this.arPayment.getCustomers(company).pipe(takeUntil(this.destroy$)).subscribe(response => {
      this.customerOptions = response?.body?.status === 1
        ? (response.body.data || []).map((item: any) => ({ 
            code: item.customer_code, 
            name: item.customer_name 
        })) : [];
    });
  }

  onCompanyChange(value: string): void { this.companyChange.emit(value); }
  onPaymentTypeChange(value: string): void { this.paymentTypeChange.emit(value); }
  onPaymentItemChange(value: string): void {
    const item = this.paymentItems.find(option => option.code === value);
    if (this.form.get('category')?.value === 'Employee') {
      this.form.patchValue({ customer_code: item?.customerCode || '' });
    }
    this.paymentItemChange.emit(value);
  }

  onPayeeTypeChange(value: string): void {
    if (value === 'Employee') {
      const item = this.paymentItems.find(option => option.code === this.form.get('payment_subject')?.value);
      this.form.patchValue({ customer_code: item?.customerCode || '' });
    } else {
      this.form.patchValue({ customer_code: '' });
    }
    this.payeeTypeChange.emit(value);
  }

  onBarcodeChange(barcodeId: string): void {
    const selected = this.barcodeOptions.find(item => item.barcode_id === barcodeId);
    if (selected) {
      this.form.patchValue({
        donate_invoice: selected.donate_indicator || 'N',
        print_invoice: selected.print_indicator || 'N'
      });
    }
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
            this.form.patchValue({
              mobile_barcode: first.barcode_id || '',
              donate_invoice: first.donate_indicator || 'N',
              print_invoice: first.print_indicator || 'N'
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

  /** Load barcode announcement from appconfig */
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

  /** Open Mobile Barcode Master modal */
  onManageMobileBarcodeClick(): void {
    this.mobileBarcodeModalVisible = true;
    this.openMobileBarcodeModal.emit();
  }

  /** 處理行動條碼模態框關閉事件 */
  onMobileBarcodeModalVisibleChange(visible: boolean): void {
    this.mobileBarcodeModalVisible = visible;
  }
}