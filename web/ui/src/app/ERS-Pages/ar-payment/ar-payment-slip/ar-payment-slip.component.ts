import { Component, OnInit, Injector, ChangeDetectorRef } from '@angular/core';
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
  /** 控制頁面級加載指示器，用於查詢和單據請求期間。 */
  isSpinning = false;
  /** 標記數據是否已加載完成（確保 applyResponse 執行完後才計算 editable） */
  isDataLoaded = false;
  /** 包含繳款單主資料的表頭表單。 */
  headForm!: UntypedFormGroup;
  /** 詳細編輯器用於新增/編輯操作的本地表單。 */
  detailForm!: UntypedFormGroup;
  /** 繳款單 API 返回的當前表頭資料。 */
  head: ArPaymentHeadDto = {};
  /** 頁面當前顯示和提交的活躍詳細行。 */
  details: ArPaymentDetailDto[] = [];
  /** 與單據相關聯的現有和待處理附件記錄。 */
  files: any[] = [];
  /** 用於確定編輯或唯讀呈現的文件狀態。 */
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

  /** 注入頁面服務和 AR 繳款域服務。 */
  constructor(
    injector: Injector, 
    private modal: NzModalService,
    private arPayment: ArPaymentService,
    private cdr: ChangeDetectorRef,
  ) { super(injector); }

  paymentItemsOptions: ArPaymentOption[] = [];

  /** 載入用戶上下文、公司元資料、查詢和可選的現有單據資料。 */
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
      payment_method: ['', Validators.required], //繳款方式
      payment_type: ['', Validators.required], // 繳款類別
      payment_subject: ['', [Validators.required, Validators.maxLength(100)]], // 繳款事項
      category: ['Employee', Validators.required],  // 款對象
      customer_code: [{ value: '', disabled: true },Validators.required], // 客戶代碼 
      applicant_emplid: [{ value: user.emplid || '', disabled: true }, Validators.required],
      applicant_dept: [{ value: user.deptid || '', disabled: true },Validators.required], 
      applicant_name: [{ value: user.cname || '', disabled: true }, Validators.required], 
      cdate: [{ value: new Date().toISOString().slice(0, 10), disabled: true }, Validators.required],
      mobile_barcode: [{ value: '', disabled: true }], 
      donate_invoice: ['N'], 
      print_invoice: ['N'], 
      charity_id: [{ value: '', disabled: true }],
      total_amount: [{ value: '', disabled: true }, Validators.required], 
      check_status: ['Unpaid',Validators.required],
    });
    this.detailForm = this.fb.group({ 
        line_no: [''], 
        item_desc: [''], 
        payee_dept: [{ value: user.deptid || '', disabled: true }],
        rno: [''], 
        payment_date: [{ value: new Date().toISOString().slice(0, 10)}], 
        amount: [null, Validators.required], 
        exchange_rate: [{ value: 1, disabled: true }], 
        amount_lc: [{ value: 0, disabled: true }], 
        amount_before_tax_lc: [{ value: 0, disabled: true }], 
        payer_name: [''], 
        currency: ['NTD', Validators.required],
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
        payroll_month: [''],
    });

    const defaultCompany = user.company || this.companyOptions.find(item => item.primary)?.companyCategory;
    if (defaultCompany) this.headForm.patchValue({ company: defaultCompany });

    this.isSpinning = false;
  }

  private async applyResponse(response: ArPaymentSlipResponse): Promise<void> {
    this.isDataLoaded = false;  // 開始加載，標記為未就緒
    this.createForms();
    this.head = {
      ...response.head,
      cdate: response.head?.cdate?.split('T')[0]
    };
    this.details = response.details || [];
    this.paymentProjects = response.projects || [];
    this.status = this.head.status || ERSConstants.FormStatus.Temporary;
    this.rno = this.head.rno || this.rno;
    this.headForm.patchValue({
      ...this.head,
      applicant_emplid: this.head.cuser || this.userInfo?.emplid,
      customer_code: this.head.customer_code || ''
    }, { emitEvent: false });

    // 匯率 & 金額換算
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
    this.cdr.detectChanges();  // 強制變更檢測，確保子元件立即收到更新的 hasDetails 值
    this.isSpinning = false;
  }

  /** 暫存／駁回／取消／返回 可編輯；其餘唯讀（含審核中） */
  get editable(): boolean {
    return this.status === ERSConstants.FormStatus.Temporary
      || this.status === ERSConstants.FormStatus.Rejected
      || this.status === ERSConstants.FormStatus.Canceled
      || this.status === ERSConstants.FormStatus.Returned;
  }
  /** 僅當單據至少有一行明細時啟用提交。 */
  get hasDetails(): boolean { return this.details.length > 0; }

  /** 僅當繳款類別為 AR04 且繳款項目數量大於 1 時顯示 專案分攤。 */
  get shouldShowPaymentProjects(): boolean {
    const paymentType = this.headForm?.get('payment_type')?.value;
    return paymentType === 'AR04' && this.paymentProjects.length > 1;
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
    return this.companyOptions.find(item => item.companyCategory === company)?.baseCurrency || 'NTD';
  }

  /** 規格：issue_receipt 列表／modal 僅 WZS、WTZS 公司別顯示 */
  get showIssueReceiptColumn(): boolean {
    const company = this.headForm?.get('company')?.value;
    return ['WZS', 'WTZS'].includes(company);
  }

  /** 表頭變更時清除詳細行和重計總額（表頭欄位清除由子元件自己處理） */
  clearDetailsByHeaderChange(): void {
    if (!this.editable) return;
    if (this.details.length) {
      this.details = [];
      this.headForm?.patchValue({ total_amount: 0 }, { emitEvent: false });
    }
  }

  /** 使用現有 AR 客戶 API 載入供應商客戶候選者。 */
  /** 解析用於台灣特定呈現規則的公司區域。 */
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

  /** 在不進入批准的情況下持久化表頭、詳細和附件狀態。 */
  saveDraft(): void { this.persist(false); }
  /** 持久化單據並請求後端提交到批准工作流。 */
  submit(): void { this.persist(true); }

  /** 將 NzUploadFile[] 轉換為後端 ArPaymentFileDto[] 格式（僅元資料，無二進制檔案）。 */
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

  /** 從檔名提取檔案類型。 */
  private getFileType(filename: string): string {
    if (!filename) return '';
    const parts = filename.split('.');
    return parts.length > 1 ? parts[parts.length - 1].toLowerCase() : '';
  }

  /** 驗證並將共享的保存/提交負載發送到後端。 */
  private persist(submit: boolean): void {
    if (!this.headForm.valid || !this.details.length) { 
      this.message.error(this.translate.instant('fill-in-form')); 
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
      check_status: headRaw.check_status,
      charity_id: headRaw.charity_id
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
                 this.message.success(this.translate.instant('save-successfully') + ':' + this.rno);
              }
            });
          }
        } 
        else {
          this.message.error(
            `${this.translate.instant('operate-failed')} : ${res.body.message}`
          );
        }
      },
      error: () => this.message.error(this.translate.instant('operate-failed')),
      complete: () => {
        this.isSpinning = false;
      }
    });
  }

  /** 匯率查詢 */
  private async refreshDetailExchangeRates(): Promise<void> {
    const base = this.currentBaseCurrency;
    await Promise.all(this.details.map(async detail => {
      const currency = detail.currency || base;
      if (currency === base) {
        detail.exchange_rate = 1;
      } else {
        detail.exchange_rate = await firstValueFrom(this.arPayment.getExchangeRate(currency, base));
      }
      this.arPayment.calculateDerivedAmounts(detail, base, this.isTwCompany);
    }));
  }
}
