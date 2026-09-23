import { Component, OnInit, Injector } from '@angular/core';
import { UntypedFormGroup, Validators } from '@angular/forms';
import { catchError, firstValueFrom, of, switchMap } from 'rxjs';
import { BaseComponent } from '../../base.component';
import { ERSConstants } from 'src/app/common/constant';
import { ArPaymentService } from '../services/ar-payment';
import { NzModalService } from 'ng-zorro-antd/modal';
import { ArPaymentDetailDto, ArPaymentHeadDto, ArPaymentOption, ArPaymentSlipResponse, PaymentSlipStatus, ArPaymentProjectDto } from '../classes/data-item';

@Component({ 
  standalone: false, 
  selector: 'app-ar-payment-slip', 
  templateUrl: './ar-payment-slip.component.html', 
  styleUrls: ['./ar-payment-slip.component.scss'] 
})
export class ArPaymentSlipComponent extends BaseComponent implements OnInit {
  /** Controls the page-level loading indicator during lookup and slip requests. */
  isSpinning = false;
  /** 標記數據是否已加載完成（確保 applyResponse 執行完後才計算 editable） */
  isDataLoaded = false;
  /** Header form containing the payment slip master data. */
  headForm!: UntypedFormGroup;
  /** Local form used by the Detail Editor for add/edit operations. */
  detailForm!: UntypedFormGroup;
  /** Current Header data returned by the Payment Slip API. */
  head: ArPaymentHeadDto = {};
  /** Active detail rows currently displayed and submitted by the page. */
  details: ArPaymentDetailDto[] = [];
  /** Existing and pending attachment records associated with the slip. */
  files: any[] = [];
  /** Document status used to determine edit or read-only presentation. */
  /** 文件狀態／簽核重載計數 */
  status: PaymentSlipStatus | string = ERSConstants.FormStatus.Temporary;
  /** 簽核區重載 key（同意後仍 pending 時強制拉 flows） */
  signRefreshKey = 0;
  /** Indicates whether the current route opened an existing slip. */
  isExistingSlip = false;
  /** Company area metadata used for TW-specific Header behavior. */
  companyAreas: Array<{ company: string; area: string }> = [];
  /** Available currency list for the current context. */
  currList: any[] = [];
  /** Company metadata used for base currency and area-dependent detail behavior. */
  companyOptions: Array<{ companyCategory: string; baseCurrency?: string; area?: string; primary?: boolean }> = [];
  /** Payment project allocation details for AR04 payment type when count > 1 */
  paymentProjects: ArPaymentProjectDto[] = [];

  /** Injects page services and the AR Payment domain service. */
  constructor(
    injector: Injector, 
    private modal: NzModalService,
    private arPayment: ArPaymentService,
  ) { super(injector); }

  paymentItemsOptions: ArPaymentOption[] = [];

  /** Loads user context, company metadata, lookups, and optional existing-slip data. */
  ngOnInit(): void {
    this.isSpinning = true;

    // 使用者資料
    this.getEmployeeInfo();

    // 載入下拉選項與幣別列表
    this.arPayment.getOptions().subscribe(options => {
      this.paymentItemsOptions = options.paymentOptions || [];
      this.companyOptions = options.companies || [];
      this.companyAreas = this.companyOptions.map(item => ({ company: item.companyCategory, area: item.area || '' }));
      const primaryCompany = this.companyOptions.find(item => item.primary)?.companyCategory;
      if (!this.headForm?.get('company')?.value && primaryCompany) {
        this.headForm?.patchValue({ company: primaryCompany });
      }
    });

    this.arPayment.getCurrency().subscribe(list => {
      this.currList = list;
    });

    // 抓取單據預設資料 (有 rno 才抓) 沒有就是新增單據
    this.getArRnoInfo().subscribe((res) => {
      if (res) {
        this.applyResponse(res);
      }
      else{
        this.createForms();
        this.isDataLoaded = true;  // 新增單據時也標記為已準備好
      }
    });
  }

  private createForms(): void {
    const user = this.userInfo || {};
    this.headForm = this.fb.group({
      rno: [{ value: '', disabled: true }], 
      formcode: ['AR_1'], 
      company: ['', Validators.required], 
      payment_method: ['', Validators.required], 
      payment_type: ['', Validators.required], 
      payment_subject: ['', [Validators.required, Validators.maxLength(100)]], 
      category: ['Employee', Validators.required], 
      customer_code: [''], 
      applicant_emplid: [{ value: user.emplid || '', disabled: true }],
      applicant_dept: [{ value: user.deptid || '', disabled: true }], 
      applicant_name: [{ value: user.cname || '', disabled: true }], 
      cdate: [{ value: new Date().toLocaleString(), disabled: true }],
      mobile_barcode: [''], 
      donate_invoice: ['N'], 
      print_invoice: ['N'], 
      total_amount: [{ value: '', disabled: true }], 
      status: [{ value: this.status, disabled: true }], 
      check_status: ['Unpaid'],
    });
    this.detailForm = this.fb.group({ 
        line_no: [''], 
        item_desc: [''], 
        payee_dept: [{ value: user.deptid || '', disabled: true }],
        rno: [''], 
        payment_date: [{ value: new Date().toISOString().slice(0, 10), disabled: true }], 
        amount: [null, Validators.required], 
        exchange_rate: [{ value: 1, disabled: true }], 
        amount_lc: [{ value: 0, disabled: true }], 
        amount_before_tax_lc: [{ value: 0, disabled: true }], 
        payer_name: [''], 
        currency: ['TWD', Validators.required],
        description: [''],
        slip_code: [''],
        stmt_id: [''],
        // A01～A08 不在此全設 required，改由 body syncModuleValidators 依 module 動態控制
        advance_agent: [''],
        advance_item: [''],
        advance_rno: [''],
        social_agent: [''],
        social_agent_dept: [''],
        vendor_name: [''],
        claim_person: [''],
        claim_person_dept: [''],
        training_dept: [''],
        material_no: [''],
        scrap_rno: [''],
        gov_unit: [''],
        subsidy_item: [''],
        order_no: [''],
        product_name: [''],
        issue_receipt: ['N'],
    });

    const defaultCompany = user.company || this.companyOptions.find(item => item.primary)?.companyCategory;
    if (defaultCompany) this.headForm.patchValue({ company: defaultCompany });

    this.isSpinning = false;
  }

  private async applyResponse(response: ArPaymentSlipResponse): Promise<void> {
    this.isDataLoaded = false;  // 開始加載，標記為未就緒
    this.createForms();
    this.head = response.head || {};
    this.details = response.details || [];
    this.paymentProjects = response.projects || [];
    this.status = this.head.status || ERSConstants.FormStatus.Temporary;
    this.rno = this.head.rno || this.rno;
    this.headForm.patchValue(this.head);
    await this.refreshDetailExchangeRates();
    
    // 異步處理文件列表，確保傳給子元件時已經完整
    const rawFiles = response.files || [];
    if (rawFiles.length > 0) {
      try {
        this.files = await Promise.all(
          rawFiles.map(async (file: any) => {
            const originFileObj = await this.commonSrv.getFileData(
              file.url,
              file.filename,
              file.type || file.filetype
            );
            
            return {
              id: file.id,
              uid: file.id,
              name: file.filename,
              status: file.status,
              url: this.commonSrv.changeDomain(file.url),
              type: file.filetype,
              filetype: file.filetype,
              filename: file.filename,
              originFileObj: originFileObj
            };
          })
        );
      } catch (error) {
        console.error('Error processing files:', error);
        // 如果轉換失敗，使用原始文件列表
        this.files = rawFiles;
      }
    } else {
      this.files = [];
    }
    
    this.isDataLoaded = true;  // 數據加載完成，標記為就緒，子元件現在才能正確使用 editable
    this.isSpinning = false;
  }

  /** Word 第六節：暫存／駁回／取消可編輯；其餘唯讀（含審核中） */
  get editable(): boolean {
    return this.status === ERSConstants.FormStatus.Temporary
      || this.status === ERSConstants.FormStatus.Rejected
      || this.status === ERSConstants.FormStatus.Canceled
      || this.status === ERSConstants.FormStatus.Returned;
  }
  /** Enables Submit only when the document has at least one detail row. */
  get hasDetails(): boolean { return this.details.length > 0; }

  /** Determines if payment project allocation section should be displayed. Shows when payment_type = AR04 and project count > 1 */
  get shouldShowPaymentProjects(): boolean {
    const paymentType = this.headForm?.get('payment_type')?.value;
    return paymentType === 'AR04' && this.paymentProjects.length > 1;
  }

  /** TODO: Determine if current user is AR_Finance for the selected company to enable edit in approval mode. Implementation pending after API design for role check */
  get isCurrentUserArFinance(): boolean {
    // TODO: Add API call to check if user has AR_Finance role for current company
    // This is required for approval mode editing capability
    return false;
  }

  /** 判斷所選公司是否使用台灣抬頭規則。 */
  get isTwCompany(): boolean { return this.getCompanyArea(this.headForm?.get('company')?.value) === 'TW'; }

  /** Resolves current payment_subject_module code (A00 ~ A08) from headForm payment_subject. */
  get currentPaymentSubjectModule(): string {
    const company = this.headForm?.get('company')?.value;
    const subjectCode = this.headForm?.get('payment_subject')?.value;
    if (!subjectCode) return 'A01';
    const matched = this.paymentItemsOptions.find(
      item => item.code === subjectCode && (!company || !item.company || item.company === company)
    );
    return matched?.module || 'A01';
  }

  get currentPaymentItemCostCenter(): string {
    const company = this.headForm?.get('company')?.value;
    const subjectCode = this.headForm?.get('payment_subject')?.value;
    return this.paymentItemsOptions.find(item =>
      item.code === subjectCode && item.company === company
    )?.costCenter || '';
  }

  get currentBaseCurrency(): string {
    const company = this.headForm?.get('company')?.value;
    return this.companyOptions.find(item => item.companyCategory === company)?.baseCurrency || 'TWD';
  }

  /** 規格：issue_receipt 列表／modal 僅 WZS、WTZS 公司別顯示 */
  get showIssueReceiptColumn(): boolean {
    const company = this.headForm?.get('company')?.value;
    return ['WZS', 'WTZS'].includes(company);
  }
  /** Returns unique payment types available for the selected company. */

  /** Clears dependent Header and Detail values when Company changes. */
  onCompanyChange(): void { this.clearDependentData('company'); }
  /** Clears Payment Item and Detail values when Payment Type changes. */
  onPaymentTypeChange(): void { this.clearDependentData('payment_type'); }
  /** Applies the selected Payment Item customer and resets affected details. */
  onPaymentItemChange(): void {
    if (this.details.length) this.details = [];
  }
  /** Switches customer behavior between Employee and Vendor payees. */
  onPayeeTypeChange(): void {
    this.headForm.patchValue({ customer_code: '' });
  }

  /** Applies the confirmed upstream-field change to dependent form state. */
  private clearDependentData(source: string): void {
    if (!this.editable) return;
    if (this.details.length) {
      this.details = [];
      this.headForm?.patchValue({ total_amount: 0 }, { emitEvent: false });
    }
    if (source === 'company') this.headForm.patchValue({ payment_type: '', payment_subject: '', customer_code: '' });
    if (source === 'payment_type') this.headForm.patchValue({ payment_subject: '', customer_code: '' });
  }

  /** Loads Vendor customer candidates using the existing AR customer API. */
  /** Resolves the company area used by TW-specific presentation rules. */
  private getCompanyArea(company: string): string {
    return this.companyAreas.find(item => item.company === company)?.area || '';
  }

  /** 簽核同意／駁回／返回後重載單據 */
  onSigned(): void {
    if (!this.rno) {
      return;
    }
    this.isSpinning = true;
    this.commonSrv.getArRnoInfo(this.rno).subscribe({
      next: (response) => {
        if (response) {
          this.applyResponse(response);
          this.signRefreshKey++;
        } else {
          this.isSpinning = false;
        }
      },
      error: () => {
        this.isSpinning = false;
        this.message.error(this.translate.instant('operate-failed'));
      },
    });
  }

  /** Persists Header, Detail, and Attachment state without entering approval. */
  saveDraft(): void { this.persist(false); }
  /** Persists the slip and requests backend submission into approval workflow. */
  submit(): void { this.persist(true); }

  /** Converts NzUploadFile[] to backend ArPaymentFileDto[] format (metadata only, no binary files). */
  private convertFilesToPayloadFormat(uploadFiles: any[]): any[] {
    if (!uploadFiles || uploadFiles.length === 0) return [];
    
    return uploadFiles.map((file, index) => {
      const filename = file.name || '';
      const filetype = this.getFileType(filename);
      
      return {
        rno: this.rno,
        seq: index + 1,
        item: 0,
        category: 'attachmentList',
        filetype: filetype,
        filename: filename,
        tofn: filename,
        status: 'A',
        ishead: 'N',
        company: this.headForm.get('company')?.value || ''
      };
    });
  }

  /** Extracts file type from filename. */
  private getFileType(filename: string): string {
    if (!filename) return '';
    const parts = filename.split('.');
    return parts.length > 1 ? parts[parts.length - 1].toLowerCase() : '';
  }

  /** Validates and sends the shared Save/Submit payload to the backend. */
  private persist(submit: boolean): void {
    if (!this.headForm.valid || !this.details.length) { 
      this.message.error(this.translate.instant('operate-failed')); 
      return; 
    }
    
    this.isSpinning = true;
    const convertedFiles = this.convertFilesToPayloadFormat(this.files);
    const uploadedFiles = this.files.map((file: any) => file.originFileObj).filter((f: any) => f);
    
    // 明確構建 head 對象，從 disabled 欄位也要用 getRawValue() 讀取
    const headRaw = this.headForm.getRawValue();
    const head: ArPaymentHeadDto = {
      rno: this.rno || undefined,
      formcode: headRaw.formcode,
      company: headRaw.company,
      payment_method: headRaw.payment_method,
      payment_type: headRaw.payment_type,
      payment_subject: headRaw.payment_subject,
      category: headRaw.category,
      customer_code: headRaw.customer_code,
      applicant_dept: headRaw.applicant_dept,
      applicant_name: headRaw.applicant_name,
      mobile_barcode: headRaw.mobile_barcode,
      donate_invoice: headRaw.donate_invoice,
      print_invoice: headRaw.print_invoice,
      total_amount: headRaw.total_amount,
      status: headRaw.status,
      check_status: headRaw.check_status
    };
    
    const payload: ArPaymentSlipResponse = { 
      head: head, 
      details: this.details, 
      files: convertedFiles,
      uploadedFiles: uploadedFiles
    };
    
    const request$ = submit ? this.arPayment.submit(payload) : this.arPayment.save(payload);
    request$.subscribe({ 
      next: res => { 
        if (res?.body?.status === 1) { 
          if (submit) {
            this.modal.success({
              nzTitle: this.translate.instant('submit-successfully'),
              nzContent: `<p>Request NO: ${res.body.message}</p>`,
              nzOkText: this.translate.instant('createNew'),
              nzClosable: false,
              nzOnOk: () => this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
                this.router.navigate(['/ers/ar-payment-slip']);
              }), // reset form data
            });
          } else {
            this.rno = res.body.message;
            // 暫存後重載：同步後端產生的 id、檔案 path 等，避免前後端 session 不一致
            this.commonSrv.getArRnoInfo(this.rno).subscribe(response => {
              if (response) {
                this.applyResponse(response);
              }
            });
            this.message.success(this.translate.instant('save-successfully'));
          }
        } else {
          this.message.error(this.translate.instant('operate-failed'));
        }
      },
      error: () => this.message.error(this.translate.instant('operate-failed')),
      complete: () => {
        this.isSpinning = false;
      }
    });
  }

  /** 重開單時 exchange_rate／amount_lc 不存 DB，需依幣別重查匯率後重算列表 */
  private async refreshDetailExchangeRates(): Promise<void> {
    const base = this.currentBaseCurrency;
    await Promise.all(this.details.map(async detail => {
      const currency = detail.currency || base;
      if (currency === base) {
        detail.exchange_rate = 1;
      } else {
        detail.exchange_rate = await firstValueFrom(this.arPayment.getExchangeRate(currency, base));
      }
      this.recalculateDetailLc(detail, base);
    }));
  }

  /** 與 body updateDerivedAmounts 同一套 LC 規則，供列表欄顯示 */
  private recalculateDetailLc(detail: ArPaymentDetailDto, base: string): void {
    const amount = Number(detail.amount || 0);
    const rate = Number(detail.exchange_rate || 1);
    const amountLcRaw = amount * rate;
    if (base === 'TWD' || base === 'NTD') {
      detail.amount_lc = Math.round(amountLcRaw);
    } else {
      detail.amount_lc = Number(amountLcRaw.toFixed(2));
    }
    detail.amount_before_tax_lc = this.isTwCompany
      ? Math.round((detail.amount_lc || 0) / 1.05)
      : 0;
  }
}
