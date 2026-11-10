import { Component, OnInit, Injector, ChangeDetectorRef } from '@angular/core';
import { UntypedFormGroup, Validators } from '@angular/forms';
import { catchError, firstValueFrom, of, switchMap } from 'rxjs';
import { ActivatedRoute } from '@angular/router';
import { BaseComponent } from '../../base.component';
import { ERSConstants } from 'src/app/common/constant';
import { ArPaymentService } from '../services/ar-payment';
import { NzModalService } from 'ng-zorro-antd/modal';
import { NzUploadFile } from 'ng-zorro-antd/upload';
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
  /** 包含繳款單主資料的表頭表單。 */
  headForm!: UntypedFormGroup;
  /** 詳細編輯器用於新增/編輯操作的本地表單。 */
  detailForm!: UntypedFormGroup;
  /** 繳款單 API 返回的當前表頭資料。 */
  head: ArPaymentHeadDto = {};
  /** 頁面當前顯示和提交的活躍詳細行。 */
  details: ArPaymentDetailDto[] = [];
  /** 繳款事項 */
  option: ArPaymentOption | undefined;
  /** 與單據相關聯的現有和待處理附件記錄。 */
  files: any[] = [];
  attachmentFiles: NzUploadFile[] = [];
  /** 用於確定編輯或唯讀呈現的文件狀態。 */
  /** 文件狀態／簽核重載計數 */
  status: string = '';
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
  /** 繳款事項模組 */
  payment_subject_module?: string;
  /** 預設可編輯 */
  editable: boolean = true;
  /** 繳款狀態 */
  paymentStatus: string = '';
  /** 繳款方式 */
  paymentMethod: string = '';
  /** 地區 */
  area: string = '';

  /** 注入頁面服務和 AR 繳款域服務。 */
  constructor(
    injector: Injector, 
    private modal: NzModalService,
    private arPayment: ArPaymentService,
    private cdr: ChangeDetectorRef,
    private activatedRoute: ActivatedRoute,
  ) { super(injector); }

  paymentItemsOptions: ArPaymentOption[] = [];
  /** 表頭目前選擇的繳款事項（由 head 子元件回傳，傳給 body 子元件） */
  selectedPaymentOption?: ArPaymentOption;

  /** 載入用戶上下文、公司元資料、查詢和可選的現有單據資料。 */
  ngOnInit(): void {
    // 訂閱查詢參數變化，確保每次都重置狀態（解決返回鍵時狀態殘留問題）
    this.activatedRoute.queryParams.subscribe(() => {
      this.isSpinning = true;
      this.resetComponentState();
      this.getEmployeeInfo();

      // 抓取單據預設資料 (有 rno 才抓) 沒有就是新增單據
      this.getArRnoInfo().subscribe(async(res) => {
        if (res) {
          // 有單據：先應用（這樣 editable 和 status 會被設定）
          await this.applyResponse(res);
          
          // 根據 editable 決定邏輯
          if (this.editable) {
            // 編輯模式：載入完整的 options
            this.loadEditOptions();
            this.isSpinning = false;
          } else {
            // 唯讀仍需公司地區，否則 TW 的 QR 欄會被判成非台灣而隱藏
            this.loadCompanyContext(false);
            this.isSpinning = false;
          }
        } else {
          // 新增單據：創建表單 + 載入 options
          this.createForms();
          this.loadEditOptions();
          this.isSpinning = false;
        }
      });
    });
  }

  /** 重置組件狀態（解決返回鍵時狀態殘留問題） */
  private resetComponentState(): void {
    this.editable = true;
    this.status = '';
    this.head = {};
    this.details = [];
    this.files = [];
    this.attachmentFiles = [];
    this.paymentProjects = [];
    this.rno = '';
    this.signRefreshKey = 0;
    this.currList = [];
    this.companyOptions = [];
    this.companyAreas = [];
    this.paymentItemsOptions = [];
    this.selectedPaymentOption = undefined;
    // getOptions 在 service 內有 shareReplay 快取，重建子元件也不會重打 API，需先清除
    this.arPayment.clearOptionsCache();
    // 銷毀並重建整個表單區塊，讓 head／body 子元件重新 ngOnInit（重新訂閱新表單、重新查詢 options）
    this.headForm = undefined as unknown as UntypedFormGroup;
    this.cdr.detectChanges();
  }

  /** 編輯模式：載入完整的下拉選項 */
  private loadEditOptions(): void {
    this.loadCompanyContext(true);

    this.arPayment.getCurrency().subscribe(list => {
      this.currList = list;
    });
  }

  /** 公司別與地區；唯讀頁也要載，TW 的 QR 欄才不會被藏起來 */
  private loadCompanyContext(applyPrimary: boolean): void {
    this.arPayment.getOptions().subscribe(options => {
      this.paymentItemsOptions = options.paymentOptions || [];
      this.companyOptions = options.companies || [];
      this.companyAreas = this.companyOptions.map(item => ({
        company: item.companyCategory,
        area: item.area || ''
      }));
      if (applyPrimary) {
        const primaryCompany = this.companyOptions.find(item => item.primary)?.companyCategory;
        if (!this.headForm?.get('company')?.value && primaryCompany) {
          this.headForm?.patchValue({ company: primaryCompany });
        }
      }
      this.syncTwBarcodeValidators();
      this.cdr.detectChanges();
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
      mobile_barcode: [''], 
      donate_invoice: [''],
      print_invoice: [''],
      charity_id: [''],
      charity_name: [{ value: '', disabled: true }],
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
    this.headForm.get('company')?.valueChanges.subscribe(() => this.syncTwBarcodeValidators());
    if (defaultCompany) this.headForm.patchValue({ company: defaultCompany });
    this.syncTwBarcodeValidators();
  }

  /** 台灣公司：行動條碼、捐贈發票、列印發票必填；行動條碼以 readonly 保留驗證，其餘公司移除必填 */
  private syncTwBarcodeValidators(): void {
    ['mobile_barcode', 'donate_invoice', 'print_invoice'].forEach(key => {
      const control = this.headForm?.get(key);
      if (!control) return;
      if (this.isTwCompany) {
        control.addValidators(Validators.required);
      } else {
        control.removeValidators(Validators.required);
      }
      control.updateValueAndValidity({ emitEvent: false });
    });
  }

  private async applyResponse(response: ArPaymentSlipResponse): Promise<void> {
    this.createForms();
    this.head = {
      ...response.head,
      cdate: response.head?.cdate?.split('T')[0]
    };
    this.details = (response.details || []).map((detail, index) => ({
      ...detail,
      receipt_item: index + 1
    }));
    this.option = response.option;
    this.paymentProjects = response.projects || [];
    this.status = this.head.status || '';
    this.area = this.head.area || '';
    this.paymentStatus = this.head.check_status || '';
    this.paymentMethod = this.head.payment_method || '';
    this.rno = this.head.rno || this.rno;
    this.headForm.patchValue({
      ...this.head,
      applicant_emplid: this.head.cuser || '',
      customer_code: this.head.customer_code || ''
    }, { emitEvent: false });

    this.payment_subject_module = this.option?.module;
    this.editable = this.checkEditable(this.head.cuser?.trim() || '');

    // 明細金額計算依賴公司本位幣與地區，須先載入公司資料（編輯／唯讀皆需要）
    await this.loadCompanyMeta();
    await this.refreshDetailExchangeRates();
    
    // 異步處理文件列表，確保傳給子元件時已經完整
    const rawFiles = response.files || [];
    this.files = await Promise.all(
      rawFiles.map(async (file: any) => {
        const url = file.url ? this.commonSrv.changeDomain(file.url) : '';
        let originFileObj: File | undefined;
        if (file.url) {
          try {
            originFileObj = await this.commonSrv.getFileData(
              file.url,
              file.filename,
              file.type || file.filetype
            );
          } catch (error) {
            console.error('Error processing files:', error);
          }
        }
        return {
          id: file.id,
          uid: file.id,
          name: file.filename,
          status: file.status,
          url,
          item: file.item,
          category: file.category,
          type: file.filetype,
          filetype: file.filetype,
          filename: file.filename,
          originFileObj
        };
      })
    );
    this.attachmentFiles = this.files.filter(file => file.item === 0);

    this.cdr.detectChanges();
    // ngOnInit 會根據 editable 決定是否繼續載 options
  }
  
  /** 僅當單據至少有一行明細時啟用提交。 */
  get hasDetails(): boolean { return this.details.length > 0; }

  /** 任一明細 check_status 為 Shortfall（傳給簽核區補繳鈕） */
  get hasShortfallDetail(): boolean {
    return (this.details || []).some(
      (d) => String(d?.check_status || '').trim().toLowerCase() === 'shortfall',
    );
  }

  /** 僅當繳款類別為 AR04 且分攤列數大於 1 時顯示專案分攤（以 head／form 代碼比對，不用顯示名稱） */
  get shouldShowPaymentProjects(): boolean {
    const paymentType = String(this.head?.payment_type || this.headForm?.get('payment_type')?.value || '')
      .trim()
      .toUpperCase();
    return paymentType === 'AR04' && this.paymentProjects.length > 1;
  }

  /** 判斷所選公司是否使用台灣抬頭規則。 */
  get isTwCompany(): boolean { 
    let companyArea = this.companyAreas.find(x => x.company === this.headForm?.get('company')?.value);
    let area = companyArea?.area || '';
    return area === 'TW' || this.area === 'TW'; 
  }

  /** Resolves current payment_subject_module code (A00 ~ A08) from headForm payment_subject. */
  get currentPaymentSubjectModule(): string {
    const company = this.headForm?.get('company')?.value;
    const subjectCode = this.headForm?.get('payment_subject')?.value;
    if (!subjectCode) return 'A01';
    const matched = this.paymentItemsOptions.find(
      item => item.code === subjectCode && (!company || !item.company || item.company === company)
    );
    return matched?.module ?? this.payment_subject_module ?? 'A01';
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

  /** 表頭繳款事項變更：記錄所選項目，供明細子元件計算稅前金額 */
  onPaymentItemChange(option?: ArPaymentOption): void {
    this.selectedPaymentOption = option;
  }

  /** 表頭變更時清除詳細行和重計總額（表頭欄位清除由子元件自己處理） */
  clearDetailsByHeaderChange(): void {
    if (!this.editable) return;
    this.selectedPaymentOption = undefined;
    if (this.details.length) {
      this.details = [];
      this.headForm?.patchValue({ total_amount: 0 }, { emitEvent: false });
    }
    this.isTwCompany; // 觸發 getter，必要時可用於其他邏輯
  }

  /** 使用現有 AR 客戶 API 載入供應商客戶候選者。 */
  /** 解析用於台灣特定呈現規則的公司區域。 */
  private getCompanyArea(company: string): string {
    return this.companyAreas.find(item => item.company === company)?.area || '';
  }

  /** 簽核同意／駁回／返回後，導向待簽核報表 */
  onSigned(): void {
    this.router.navigate(['/ers/ar-payment-report-pending-approval']);
  }

  /** 在不進入批准的情況下持久化表頭、詳細和附件狀態。 */
  saveDraft(): void { this.persist(false); }
  /** 持久化單據並請求後端提交到批准工作流。 */
  submit(): void { this.persist(true); }

  onAttachmentFilesChange(files: NzUploadFile[]): void {
    this.attachmentFiles = files.map(file => ({ ...file, item: 0 }));
    this.files = [...this.files.filter(file => file.item !== 0), ...this.attachmentFiles];
  }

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
    const convertedFiles = this.convertFilesToPayloadFormat(this.attachmentFiles);
    const uploadedFiles = this.attachmentFiles.map(file => file.originFileObj).filter((file): file is File => !!file);
    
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
            this.headForm.patchValue({ rno: this.rno });
            this.status = ERSConstants.FormStatus.Temporary;
            this.message.success(this.translate.instant('save-successfully') + 'Request NO :' + this.rno);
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

  /** 載入公司資料（本位幣、地區）；getOptions 有快取，重複呼叫不會重打 API */
  private async loadCompanyMeta(): Promise<void> {
    try {
      const options = await firstValueFrom(this.arPayment.getOptions());
      this.companyOptions = options.companies || [];
      this.companyAreas = this.companyOptions.map(item => ({
        company: item.companyCategory,
        area: item.area || ''
      }));
      this.syncTwBarcodeValidators();
    } catch (error) {
      console.error('Error loading company options:', error);
    }
  }

  /** 匯率查詢 */
  private async refreshDetailExchangeRates(): Promise<void> {
    const company = this.headForm.get('company')?.value;
    // 優先用已載入的公司資料；取不到才調用 API 查詢本位幣
    const base = this.companyOptions.find(item => item.companyCategory === company)?.baseCurrency
      || await firstValueFrom(this.arPayment.getExchangeRateByCompany(company));

    await Promise.all(this.details.map(async detail => {
      const currency = detail.currency || base;
      if (currency === base) {
        detail.exchange_rate = 1;
      } else {
        detail.exchange_rate = await firstValueFrom(this.arPayment.getExchangeRate(currency, base));
      }
      console.log(this.selectedPaymentOption);
      console.log(this.option);
      this.arPayment.calculateDerivedAmounts(detail, base, this.isTwCompany, this.selectedPaymentOption ?? this.option);
    }));
  }

  /** 檢測是否可編輯
   * 申請人才可編輯
   * 暫存／駁回／取消／返回 可編輯；其餘唯讀（含審核中） 
   */
  private checkEditable(cuser: string): boolean {
    return (this.status === ERSConstants.FormStatus.Temporary
      || this.status === ERSConstants.FormStatus.Rejected
      || this.status === ERSConstants.FormStatus.Canceled
      || this.status === ERSConstants.FormStatus.Returned) && cuser === this.userInfo?.emplid;
  }
}
