import { Component, Injector, OnInit } from '@angular/core';
import { FormArray, FormGroup, Validators } from '@angular/forms';
import { NzUploadChangeParam, NzUploadFile, NzShowUploadList, UploadFilter } from 'ng-zorro-antd/upload';
import { BehaviorSubject, Observable, Observer, catchError, debounceTime, filter, map, switchMap } from 'rxjs';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashMap from 'lodash-es/map';
import lodashTrim from 'lodash-es/trim';
import lodashUniqWith from 'lodash-es/uniqWith';
import ExcelJS from 'exceljs';
import { saveAs } from 'file-saver';
import { URLConst } from 'src/app/shared/const/url.const';
import { AuthService } from 'src/app/shared/service/auth.service';
import { Approver, AssignStep } from 'src/app/shared/models/assign-step';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item';
import { ERSConstants } from 'src/app/common/constant';
import { formAtLeastRequiredCheckValidator } from 'src/app/shared/validators/validators';
import { BaseComponent } from '../base.component';
import {
  ArSysPaymentItem,
  PaymentSubjectModuleSelectOption,
} from './classes/data-item';
import { PaymentItemTableColumn } from './classes/table-column';

/**
 * 繳款事項維護頁
 */
@Component({
  standalone: false,
  selector: 'app-ar-payment-item',
  templateUrl: './ar-payment-item.component.html',
  styleUrls: ['./ar-payment-item.component.scss']
})
export class ArPaymentItemComponent extends BaseComponent implements OnInit {
  isQueryLoading = false;
  isSaveLoading = false;
  addloading = false;
  batchUploadModal = false;
  batchUploadList: NzUploadFile[] = [];
  sopFileList: NzUploadFile[] = [];
  pendingSopFile: File | null = null;
  clearSop = false;
  /** 既有 SOP 的 MinIO 簽名網址（編輯開窗時取得） */
  sopUrl = '';
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
  };
  filters: UploadFilter[] = [
    {
      name: 'type',
      fn: (fileList: NzUploadFile[]) => {
        const filterFiles = fileList.filter(w => {
          const name = (w.name || '').toLowerCase();
          return name.endsWith('.xls') || name.endsWith('.xlsx');
        });
        if (filterFiles.length !== fileList.length) {
          this.message.error(this.translate.instant('ar-sys-payment-item.excel-type-error'));
          return filterFiles;
        }
        return fileList;
      }
    }
  ];
  showModal = false;
  isEditMode = false;
  total = 0;
  pageIndex = 1;
  pageSize = 10;
  listTableData: ArSysPaymentItem[] = [];
  paymentItemTableColumn = PaymentItemTableColumn;
  queryParam: any;
  companyList: string[] = [];
  companyCategoryList: BDcompanyCategory[] = [];
  selectedCompanyArea = '';
  customerCodeList: { customer_code: string; customer_name: string }[] = [];
  queryTypeList: { code: string; name: string }[] = [];
  querySubjectList: string[] = [];
  modalTypeList: { code: string; name: string }[] = [];
  accountCode50List: { acctcode: string; acctname: string }[] = [];
  taxCode50List: { acctcode: string; acctname: string }[] = [];
  costCenterList: { cost_center: string; cost_center_name: string; profit_center: string; profit_center_name: string }[] = [];
  profitCenterList: { profit_center: string; profit_center_name: string }[] = [];
  finance1PayeeList: any[] = [];
  finance2PayeeList: any[] = [];
  handlerPayeeList: any[] = [];
  paymentSubjectModuleOptions: PaymentSubjectModuleSelectOption[] = [];
  /** 新增預設：API 回傳清單的第一筆代碼 */
  defaultPaymentSubjectModule = '';
  /** 伺服器搜尋下拉：關閉前端本地過濾 */
  skipFilterOption = (): boolean => true;
  searchChange$ = new BehaviorSubject('');
  employeeInfoList: Approver[] = [];
  assignStepEmployeeLoading = false;
  listOfSelectedValue: Approver[][] = [];
  private lookupTimers: { [key: string]: any } = {};
  private readonly requiredValidator = [Validators.required];
  private readonly invoiceNameMaxLength = 256;
  private readonly paymentSubjectMaxLength = 100;

  get isTwCompanyArea(): boolean {
    return String(this.selectedCompanyArea || '').toUpperCase() === ERSConstants.Area.TW;
  }

  get assignStepList(): FormArray {
    return this.editForm.get('assignSteps') as FormArray;
  }

  /**
   * 注入基礎服務與權限服務
   */
  constructor(
    protected injector: Injector,
    private authService: AuthService,
  ) {
    super(injector);
  }

  /**
   * 初始化表單、權限與下拉資料
   */
  ngOnInit(): void {
    this.isSpinning = true;
    this.authService.CheckPermissionByRoleAndRedirect(['Admin', 'AR_FinanceAdmin']);
    this.getEmployeeInfo();
    this.infoForm = this.fb.group({
      company: [null],
      payment_type_code: [null],
      payment_subject: [{ value: null, disabled: true }],
    });
    this.editForm = this.fb.group({
      Id: [null],
      company: [null, [Validators.required]],
      payment_type_code: [null, [Validators.required]],
      payment_subject: [null, [Validators.required, Validators.maxLength(this.paymentSubjectMaxLength)]],
      payment_subject_module: [null, [Validators.required]],
      invoice_name: [null, [Validators.maxLength(this.invoiceNameMaxLength)]],
      gl_account: [null, [Validators.required]],
      tax_gl_account: [null],
      tax_rate: [null],
      tax_code: [null],
      assignment: [null],
      cost_center: [null],
      profit_center: [null],
      customer_code: [null],
      finance1_pic: [null, [Validators.required]],
      finance2_pic: [null],
      person_in_charge: [null],
      comments: [null],
      isenable: ['Y', [Validators.required]],
      assignSteps: this.fb.array([]),
    });
    this.assignStepList.clear();
    this.setupAssignStepEmployeeSearch();
    this.bindFormFilters();
    this.getCompanyData();
    this.loadPaymentSubjectModules();
    this.loadTypes('query', '');
    this.loadTypes('modal', '');
  }

  /**
   * 查詢區表單（對應 infoForm）
   */
  get queryForm() {
    return this.infoForm;
  }

  /**
   * 取得授權公司別清單，並另載含 area 的公司類別供 TW 稅率判斷
   */
  protected getCompanyData(): void {
    this.service.doGet(URLConst.GetArCategoryListByUserId, null).subscribe((res) => {
      if (res && res.status === 200 && res.body?.data) {
        this.companyList = res.body.data;
      } else {
        this.companyList = [];
      }
      this.loadCompanyCategoryAreas();
    });
  }

  /**
   * 載入公司類別（含 area）；ArCompanyList 僅字串無法判斷 TW
   */
  private loadCompanyCategoryAreas(): void {
    const userId = this.userInfo?.emplid || '';
    this.service.doGet(URLConst.QueryCategoryListByUserId, { userId }).subscribe({
      next: (res) => {
        this.companyCategoryList = (res?.status === 200 && res.body?.data)
          ? (res.body.data as BDcompanyCategory[])
          : [];
        if (this.showModal) {
          const company = this.editForm.controls.company.value;
          this.updateInvoiceNameValidators(company);
          this.updateTaxRateState(company);
        }
        this.isSpinning = false;
      },
      error: () => {
        this.companyCategoryList = [];
        this.isSpinning = false;
      },
    });
  }

  /**
   * 依公司別代碼解析地區（比對 companyCategory／company）
   */
  private resolveCompanyArea(company?: string): string {
    const code = String(company || '').trim();
    if (!code) {
      return '';
    }
    const hit = this.companyCategoryList.find((row) =>
      String(row.companyCategory || '').trim() === code
      || String(row.company || '').trim() === code);
    return String(hit?.area || '').trim();
  }

  /**
   * 載入維護事項客製模組下拉（後端全量回傳；預設取清單第一筆）
   */
  loadPaymentSubjectModules(): void {
    this.service.doGet(URLConst.GetArSysPaymentItemSubjectModules, {}).subscribe({
      next: (res) => {
        const list: PaymentSubjectModuleSelectOption[] = (res?.body?.data ?? []).map((o: any) => ({
          value: o.code,
          label: o.label || `${o.code}:${o.name || ''}`,
        })).filter((o: PaymentSubjectModuleSelectOption) => !!o.value);
        this.paymentSubjectModuleOptions = list;
        this.defaultPaymentSubjectModule = list[0]?.value || '';
        if (!this.editForm.controls.payment_subject_module.value && this.defaultPaymentSubjectModule) {
          this.editForm.controls.payment_subject_module.setValue(this.defaultPaymentSubjectModule);
        }
      },
      error: () => {
        this.paymentSubjectModuleOptions = [];
        this.defaultPaymentSubjectModule = '';
      }
    });
  }

  /**
   * 綁定查詢／編輯表單欄位連動（類別→事項、公司→科目／中心／客戶）
   */
  bindFormFilters(): void {
    this.infoForm.controls.company.valueChanges.subscribe(() => {
      this.infoForm.controls.payment_type_code.setValue(null, { emitEvent: false });
      this.infoForm.controls.payment_subject.setValue(null, { emitEvent: false });
      this.infoForm.controls.payment_subject.disable({ emitEvent: false });
      this.querySubjectList = [];
      this.loadTypes('query', '');
    });
    this.infoForm.controls.payment_type_code.valueChanges.subscribe(code => {
      this.infoForm.controls.payment_subject.setValue(null, { emitEvent: false });
      if (!code) {
        this.infoForm.controls.payment_subject.disable({ emitEvent: false });
        this.querySubjectList = [];
        return;
      }
      this.infoForm.controls.payment_subject.enable({ emitEvent: false });
      this.loadSubjects(this.infoForm.controls.company.value, code, '');
    });
    this.editForm.controls.company.valueChanges.subscribe(company => {
      if (!this.isEditMode) {
        this.editForm.controls.tax_rate.setValue(null, { emitEvent: false });
      }
      this.updateInvoiceNameValidators(company);
      this.updateTaxRateState(company);
      if (!this.isEditMode) {
        this.editForm.controls.payment_type_code.setValue(null, { emitEvent: false });
        this.editForm.controls.payment_subject.setValue(null, { emitEvent: false });
        this.editForm.controls.gl_account.setValue(null, { emitEvent: false });
        this.editForm.controls.tax_gl_account.setValue(null, { emitEvent: false });
        this.editForm.controls.cost_center.setValue(null, { emitEvent: false });
        this.editForm.controls.profit_center.setValue(null, { emitEvent: false });
        this.editForm.controls.customer_code.setValue(null, { emitEvent: false });
      }
      this.loadAccountCodes(company, '', 'both');
      this.loadCostCenters(company, '');
      this.loadProfitCenters(company, '');
      this.loadCustomers(company, '');
    });
    this.editForm.controls.tax_gl_account.valueChanges.subscribe(() => {
      this.updateTaxRateState(this.editForm.controls.company.value);
    });
    this.editForm.controls.cost_center.valueChanges.subscribe(kostl => {
      if (this.isEditMode) {
        return;
      }
      const matched = this.costCenterList.find(o => o.cost_center === kostl);
      if (matched?.profit_center) {
        this.editForm.controls.profit_center.setValue(matched.profit_center, { emitEvent: false });
        this.mergeProfitOption(matched.profit_center, matched.profit_center_name);
      }
    });
  }

  /**
   * 載入繳款類別下拉
   */
  loadTypes(target: 'query' | 'modal', keyword: string = ''): void {
    this.service.doGet(URLConst.GetArSysPaymentItemTypes, { keyword: keyword || '' }).subscribe({
      next: (res) => {
        const list = (res?.body?.data ?? []).map((o: any) => ({
          code: o.payment_type_code,
          name: o.payment_type_name || o.payment_type_name_zhtw || o.payment_type_code,
        }));
        if (target === 'query') {
          this.queryTypeList = this.mergeTypeOption(list, this.infoForm.controls.payment_type_code.value, this.queryTypeList);
        } else {
          this.modalTypeList = this.mergeTypeOption(list, this.editForm.controls.payment_type_code.value, this.modalTypeList);
        }
      },
      error: () => {
        if (target === 'query') this.queryTypeList = [];
        else {
          this.modalTypeList = [];
        }
      }
    });
  }

  /**
   * 載入繳款事項下拉（須先選類別）
   */
  loadSubjects(company: string, paymentTypeCode: string, keyword: string = ''): void {
    if (!paymentTypeCode) {
      this.querySubjectList = [];
      return;
    }
    this.service.doGet(URLConst.GetArSysPaymentItemSubjects, {
      company: company || '',
      paymentTypeCode,
      keyword: keyword || ''
    }).subscribe({
      next: (res) => {
        const list: string[] = res?.body?.data ?? [];
        const current = this.infoForm.controls.payment_subject.value;
        this.querySubjectList = current && !list.includes(current) ? [current, ...list] : list;
      },
      error: () => {
        this.querySubjectList = [];
      }
    });
  }

  /**
   * 載入會計／稅金科目下拉
   */
  loadAccountCodes(company: string, keyword: string, target: 'gl' | 'tax' | 'both'): void {
    if (!company) {
      this.accountCode50List = [];
      this.taxCode50List = [];
      return;
    }
    this.service.doGet(URLConst.GetArSysPaymentItemAccounts, { company, keyword: keyword || '' }).subscribe({
      next: (res) => {
        const codes = (res?.body?.data ?? [])
          .map((o: any) => ({ acctcode: o.gl_account, acctname: o.invoice_name || '' }))
          .filter((x: { acctcode: string }) => !!x.acctcode);
        if (target === 'gl' || target === 'both') {
          this.accountCode50List = this.mergeAccountOption(codes, this.editForm.controls.gl_account.value, this.accountCode50List);
        }
        if (target === 'tax' || target === 'both') {
          this.taxCode50List = this.mergeAccountOption(codes, this.editForm.controls.tax_gl_account.value, this.taxCode50List);
        }
      }
    });
  }

  /**
   * 載入成本中心下拉
   */
  loadCostCenters(company: string, keyword: string = ''): void {
    if (!company) {
      this.costCenterList = [];
      return;
    }
    this.service.doGet(URLConst.GetArSysPaymentItemCostCenters, { company, keyword: keyword || '' }).subscribe({
      next: (res) => {
        const mapped: { cost_center: string; cost_center_name: string; profit_center: string; profit_center_name: string }[] =
          (res?.body?.data ?? []).map((o: any) => ({
            cost_center: o.cost_center,
            cost_center_name: o.cost_center_name || '',
            profit_center: (o.profit_center || '').toString().toUpperCase(),
            profit_center_name: o.profit_center_name || '',
          })).filter((o: { cost_center: string }) => !!o.cost_center);
        const rows = this.distinctBy(mapped, o => (o.cost_center || '').toUpperCase());
        const currentKostl = this.editForm.controls.cost_center.value;
        if (currentKostl && !rows.some((o: { cost_center: string }) => o.cost_center === currentKostl)) {
          const exist = this.costCenterList.find(o => o.cost_center === currentKostl);
          rows.unshift(exist || { cost_center: currentKostl, cost_center_name: '', profit_center: '', profit_center_name: '' });
        }
        this.costCenterList = rows;
      },
      error: () => {
        this.costCenterList = [];
      }
    });
  }

  /**
   * 載入利潤中心下拉
   */
  loadProfitCenters(company: string, keyword: string = ''): void {
    if (!company) {
      this.profitCenterList = [];
      return;
    }
    this.service.doGet(URLConst.GetArSysPaymentItemProfitCenters, { company, keyword: keyword || '' }).subscribe({
      next: (res) => {
        const mapped: { profit_center: string; profit_center_name: string }[] =
          (res?.body?.data ?? []).map((o: any) => ({
            profit_center: (o.profit_center || '').toString().toUpperCase(),
            profit_center_name: o.profit_center_name || '',
          })).filter((o: { profit_center: string }) => !!o.profit_center);
        const rows = this.distinctBy(mapped, o => o.profit_center);
        const currentPrctr = (this.editForm.controls.profit_center.value || '').toString().toUpperCase();
        if (currentPrctr && !rows.some((o: { profit_center: string }) => o.profit_center === currentPrctr)) {
          const exist = this.profitCenterList.find(o => o.profit_center === currentPrctr);
          rows.unshift(exist || { profit_center: currentPrctr, profit_center_name: '' });
        }
        this.profitCenterList = rows;
      },
      error: () => {
        this.profitCenterList = [];
      }
    });
  }

  /**
   * 載入客戶代碼下拉
   */
  loadCustomers(company: string, keyword: string = ''): void {
    if (!company) {
      this.customerCodeList = [];
      return;
    }
    this.service.doGet(URLConst.GetArSysPaymentItemCustomers, { company, keyword: keyword || '' }).subscribe({
      next: (res) => {
        const mapped: { customer_code: string; customer_name: string }[] =
          (res?.body?.data ?? []).map((o: any) => ({
            customer_code: o.customer_code,
            customer_name: o.customer_name || '',
          })).filter((o: { customer_code: string }) => !!o.customer_code);
        this.customerCodeList = this.mergeCustomerOption(
          mapped,
          this.editForm.controls.customer_code.value,
          this.customerCodeList
        );
      },
      error: () => {
        this.customerCodeList = [];
      }
    });
  }

  /**
   * 查詢區繳款類別關鍵字搜尋
   */
  onQueryTypeSearch(keyword: string): void {
    this.debounceLookup('queryType', () => this.loadTypes('query', this.stripLookupKeyword(keyword)));
  }

  /**
   * 查詢區繳款事項關鍵字搜尋
   */
  onQuerySubjectSearch(keyword: string): void {
    this.debounceLookup('querySubject', () =>
      this.loadSubjects(this.infoForm.controls.company.value, this.infoForm.controls.payment_type_code.value, this.stripLookupKeyword(keyword)));
  }

  /**
   * 彈窗繳款類別關鍵字搜尋
   */
  onModalTypeSearch(keyword: string): void {
    this.debounceLookup('modalType', () => this.loadTypes('modal', this.stripLookupKeyword(keyword)));
  }

  /**
   * 會計科目關鍵字搜尋
   */
  onGlAccountSearch(keyword: string): void {
    this.debounceLookup('gl', () => this.loadAccountCodes(this.editForm.controls.company.value, this.stripLookupKeyword(keyword), 'gl'));
  }

  /**
   * 稅金科目關鍵字搜尋
   */
  onTaxAccountSearch(keyword: string): void {
    this.debounceLookup('tax', () => this.loadAccountCodes(this.editForm.controls.company.value, this.stripLookupKeyword(keyword), 'tax'));
  }

  /**
   * 成本中心關鍵字搜尋
   */
  onCostCenterSearch(keyword: string): void {
    this.debounceLookup('cost', () => this.loadCostCenters(this.editForm.controls.company.value, this.stripLookupKeyword(keyword)));
  }

  /**
   * 利潤中心關鍵字搜尋
   */
  onProfitCenterSearch(keyword: string): void {
    this.debounceLookup('profit', () => this.loadProfitCenters(this.editForm.controls.company.value, this.stripLookupKeyword(keyword)));
  }

  /**
   * 客戶代碼關鍵字搜尋
   */
  onCustomerSearch(keyword: string): void {
    this.debounceLookup('customer', () => this.loadCustomers(this.editForm.controls.company.value, this.stripLookupKeyword(keyword)));
  }

  /**
   * 組下拉顯示文字（代碼 : 名稱）
   */
  lookupLabel(code: string, name: string): string {
    if (!code) {
      return '';
    }
    if (!name) {
      return code;
    }
    return code + ' : ' + name;
  }

  /**
   * 點擊查詢（重置分頁）
   */
  search(): void {
    this.queryResultWithParam(true);
  }

  /**
   * 分頁頁碼變更
   */
  pageIndexChange(index: number): void {
    this.pageIndex = index;
    this.queryResultWithParam();
  }

  /**
   * 分頁每頁筆數變更
   */
  pageSizeChange(size: number): void {
    this.pageSize = size;
    this.pageIndex = 1;
    this.queryResultWithParam();
  }

  /**
   * 依查詢條件呼叫列表 API
   */
  queryResultWithParam(initial: boolean = false): void {
    this.isSpinning = true;
    this.isQueryLoading = true;
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
    }
    const paramValue = this.infoForm.getRawValue();
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        company: paramValue.company || '',
        payment_type_code: paramValue.payment_type_code || '',
        payment_subject: paramValue.payment_subject || '',
        companyList: paramValue.company ? [paramValue.company] : this.companyList.filter(o => o != ''),
      }
    };
    this.service.Post(URLConst.QueryArSysPaymentItemList, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        this.listTableData = (res.body.data || []).map((o: any) => ({
          ...o,
          payment_subject_module_text: o.payment_subject_module_text || o.payment_subject_module || '',
          sop_filename: o.sop_filename || o.sopFilename || '',
          isenable: (o.isenable || 'Y').toString().toUpperCase(),
          assignSteps: o.assignSteps || [],
        }));
        this.showTable = true;
      } else {
        this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      }
      this.isQueryLoading = false;
      this.isSpinning = false;
    });
  }

  /**
   * 開啟新增彈窗
   */
  create(): void {
    this.isEditMode = false;
    this.clearSop = false;
    this.pendingSopFile = null;
    this.sopFileList = [];
    this.sopUrl = '';
    this.customerCodeList = [];
    this.editForm.reset({ isenable: 'Y', payment_subject_module: this.defaultPaymentSubjectModule });
    this.resetAssignSteps();
    this.editForm.controls.company.enable();
    this.editForm.controls.payment_type_code.enable();
    this.editForm.controls.payment_subject.enable();
    this.loadTypes('modal', '');
    this.updateInvoiceNameValidators(this.editForm.controls.company.value);
    this.updateTaxRateState(this.editForm.controls.company.value);
    this.showModal = true;
  }

  /**
   * 開啟編輯彈窗並帶入列資料
   */
  edit(data: ArSysPaymentItem): void {
    this.isEditMode = true;
    this.clearSop = false;
    this.pendingSopFile = null;
    this.sopFileList = [];
    this.loadAccountCodes(data.company, data.gl_account || '', 'gl');
    this.loadAccountCodes(data.company, data.tax_gl_account || '', 'tax');
    this.loadCostCenters(data.company, data.cost_center || '');
    this.loadProfitCenters(data.company, data.profit_center || '');
    this.loadCustomers(data.company, data.customer_code || '');
    this.loadTypes('modal', data.payment_type_code || '');
    this.editForm.reset({
      Id: data.id || data.Id,
      company: data.company,
      payment_type_code: data.payment_type_code,
      payment_subject: data.payment_subject,
      payment_subject_module: data.payment_subject_module || this.defaultPaymentSubjectModule,
      invoice_name: data.invoice_name,
      gl_account: data.gl_account,
      tax_gl_account: data.tax_gl_account,
      tax_rate: data.tax_rate,
      tax_code: data.tax_code,
      assignment: data.assignment,
      cost_center: data.cost_center,
      profit_center: data.profit_center,
      customer_code: data.customer_code,
      finance1_pic: this.splitEmplids(data.finance1_pic),
      finance2_pic: this.splitEmplids(data.finance2_pic),
      person_in_charge: this.splitEmplids(data.person_in_charge),
      comments: data.comments,
      isenable: (data.isenable || 'Y').toUpperCase(),
    });
    this.getAssignSteps(data);
    this.seedPayeeOptions(data);
    this.editForm.controls.company.disable();
    this.editForm.controls.payment_type_code.disable();
    this.editForm.controls.payment_subject.disable();
    this.sopUrl = '';
    const sopName = data.sop_filename || data.sopFilename;
    if (sopName) {
      this.sopFileList = [{ uid: 'exist', name: sopName, status: 'done' } as NzUploadFile];
      this.loadSopUrl(data.id || data.Id);
    }
    this.updateInvoiceNameValidators(data.company);
    this.updateTaxRateState(data.company);
    this.showModal = true;
  }

  /**
   * 列表 SOP 檔名開新分頁
   */
  openListSop(data: { id?: string; Id?: string }, event: Event): void {
    event.preventDefault();
    const id = data.id || data.Id;
    if (!id) {
      return;
    }
    this.service.doGet(URLConst.GetArSysPaymentItemSopUrl, { id }).subscribe({
      next: (res) => {
        const url = res?.body?.status == 1 ? res.body.data : '';
        if (!url) {
          return;
        }
        window.open(this.commonSrv.changeDomain(url), '_blank', 'noopener');
      }
    });
  }

  /**
   * 取得既有 SOP 的檔案連結
   */
  private loadSopUrl(id: string): void {
    if (!id) {
      return;
    }
    this.service.doGet(URLConst.GetArSysPaymentItemSopUrl, { id }).subscribe({
      next: (res) => {
        const url = res?.body?.status == 1 ? res.body.data : '';
        if (url && !this.pendingSopFile && !this.clearSop) {
          this.sopUrl = this.commonSrv.changeDomain(url);
        }
      },
      error: () => {
        this.sopUrl = '';
      }
    });
  }

  /**
   * 軟刪除指定繳款事項
   */
  delete(id: any): void {
    this.isQueryLoading = true;
    this.service.Delete(URLConst.DeleteArSysPaymentItem, { Id: id }).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('operate-successfully'));
          this.queryResultWithParam();
        } else {
          this.message.error(this.formatFailedMessage('operate-failed', res.body.message));
        }
      } else {
        this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      }
      this.isQueryLoading = false;
    });
  }

  /**
   * 確認新增／編輯存檔（有 SOP 時再呼叫上傳 API）
   */
  handleOk(): void {
    const assignSteps = this.editForm.controls.assignSteps.value;
    const isDuplicate = lodashUniqWith(
      assignSteps,
      (a: AssignStep, b: AssignStep) =>
        !lodashIsEmpty(a?.name)
        && !lodashIsEmpty(b?.name)
        && a.name === b.name
        && a.order === b.order
    ).length !== assignSteps.length;
    if (isDuplicate) {
      this.message.error(this.translate.instant('assign-step-duplicate'));
      return;
    }

    if (!this.editForm.valid) {
      Object.values(this.editForm.controls).forEach(ctrl => {
        if (ctrl.invalid) {
        ctrl.markAsDirty();
          ctrl.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.assignStepList.controls.forEach((stepCtrl) => {
        if (stepCtrl.invalid && stepCtrl instanceof FormGroup) {
          Object.keys(stepCtrl.controls).forEach((field) => {
            const fieldCtrl = stepCtrl.get(field);
            if (fieldCtrl?.invalid) {
              fieldCtrl.markAsDirty();
              fieldCtrl.updateValueAndValidity({ onlySelf: true });
            }
          });
        }
      });
      this.message.error(this.translate.instant('fill-in-form'));
      return;
    }
    this.isSaveLoading = true;
    const raw = this.editForm.getRawValue();
    const payload = this.buildSavePayload(raw);
    const url = this.isEditMode ? URLConst.EditArSysPaymentItem : URLConst.AddArSysPaymentItem;
    this.service.Post(url, payload).subscribe((res) => {
      if (res && res.status === 200 && res.body != null && res.body.status == 1) {
        const recordId = this.isEditMode ? raw.Id : res.body.data;
        if (this.pendingSopFile && recordId) {
          this.uploadSopFile(recordId);
          return;
        }
        this.finishSaveSuccess();
        return;
      }
      if (res && res.status === 200 && res.body != null) {
        this.message.error(this.formatFailedMessage('save-failed', res.body.message));
      } else {
        this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      }
    this.isSaveLoading = false;
    });
  }

  /**
   * 組新增／編輯 API 請求 payload
   */
  private buildSavePayload(raw: any): Record<string, unknown> {
    const payload: Record<string, unknown> = {
      company: raw.company || '',
      payment_type_code: raw.payment_type_code || '',
      payment_subject: raw.payment_subject || '',
      payment_subject_module: raw.payment_subject_module || '',
      invoice_name: raw.invoice_name || '',
      gl_account: raw.gl_account || '',
      tax_gl_account: raw.tax_gl_account || '',
      tax_rate: this.isTwCompanyArea ? 0.05 : (raw.tax_rate ?? null),
      tax_code: raw.tax_code || '',
      assignment: raw.assignment || '',
      cost_center: raw.cost_center || '',
      profit_center: raw.profit_center || '',
      customer_code: raw.customer_code || '',
      finance1_pic: this.joinEmplids(raw.finance1_pic),
      finance2_pic: this.joinEmplids(raw.finance2_pic),
      person_in_charge: this.joinEmplids(raw.person_in_charge),
      comments: raw.comments || '',
      isenable: (raw.isenable || 'Y').toString().toUpperCase(),
      clear_sop: this.clearSop,
      assignSteps: this.checkAssignSteps(raw.assignSteps),
    };
    if (this.isEditMode && raw.Id) {
      payload.Id = raw.Id;
    }
    return payload;
  }

  /**
   * 存檔成功後上傳 SOP 檔案
   */
  private uploadSopFile(recordId: string): void {
    const formData = new FormData();
    formData.append('Id', recordId);
    formData.append('sopFile', this.pendingSopFile as File, this.pendingSopFile?.name || '');
    this.service.Post(URLConst.UploadArSysPaymentItemSop, formData).subscribe((res) => {
      if (res && res.status === 200 && res.body != null && res.body.status == 1) {
        this.finishSaveSuccess();
        return;
      }
      if (res && res.status === 200 && res.body != null) {
        this.message.error(this.formatFailedMessage('save-failed', res.body.message));
      } else {
        this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      }
      this.isSaveLoading = false;
    });
  }

  /**
   * 存檔成功後關閉彈窗並刷新列表
   */
  private finishSaveSuccess(): void {
    this.message.success(this.translate.instant('save-successfully'));
    this.showModal = false;
    this.queryResultWithParam(true);
    this.isSaveLoading = false;
  }

  /**
   * 取消新增／編輯彈窗
   */
  handleCancel(): void {
    this.showModal = false;
    this.isEditMode = false;
    this.pendingSopFile = null;
  }

  /**
   * 依目前查詢條件下載 Excel
   */
  DownloadFile(): void {
    if (!this.queryParam) {
      this.queryResultWithParam(true);
    }
    this.service.doPost(URLConst.DownloadArSysPaymentItem, this.queryParam, true).subscribe((res) => {
      this.commonSrv.downloadFlow(res, this.getExcelFileName(false));
    });
  }

  /**
   * 前端產生大量上傳 Excel 範本並下載（含一列範例）
   */
  downloadTemplate(): void {
    const workbook = new ExcelJS.Workbook();
    const sheet = workbook.addWorksheet('sheet');
    const header = this.getExcelHeaders();
    sheet.addRow(header);
    sheet.getRow(1).font = { bold: true };
    sheet.addRow(this.getExcelSampleRow());
    workbook.xlsx.writeBuffer().then(buffer => {
      const blob = new Blob([buffer], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
      saveAs(blob, this.getExcelFileName(true));
    });
  }

  /**
   * 取得 Excel 檔名（固定英文，不隨語系）
   */
  private getExcelFileName(_isTemplate?: boolean): string {
    return 'PaymentItem.xlsx';
  }

  /**
   * 取得 Excel 標題列（多語，欄位順序與後端一致）
   */
  private getExcelHeaders(): string[] {
    return [
      this.translate.instant('company'),
      this.translate.instant('ar-sys-payment-item.payment-type'),
      this.translate.instant('ar-sys-payment-item.payment-subject'),
      this.translate.instant('ar-sys-payment-item.payment-subject-module'),
      this.translate.instant('ar-sys-payment-item.invoice-name'),
      this.translate.instant('ar-sys-payment-item.gl-account'),
      this.translate.instant('ar-sys-payment-item.tax-gl-account'),
      this.translate.instant('ar-sys-payment-item.tax-code'),
      this.translate.instant('ar-sys-payment-item.assignment'),
      this.translate.instant('ar-sys-payment-item.cost-center'),
      this.translate.instant('ar-sys-payment-item.profit-center'),
      this.translate.instant('ar-sys-payment-item.customer-code'),
      this.translate.instant('ar-sys-payment-item.finance1'),
      this.translate.instant('ar-sys-payment-item.finance2'),
      this.translate.instant('ar-sys-payment-item.person-in-charge'),
      this.translate.instant('ar-sys-payment-item.comments'),
      this.translate.instant('ar-sys-payment-item.isenable'),
    ];
  }

  /**
   * 大量上傳範本範例列（固定內容，不隨語系；模組代碼取下拉第一筆）
   */
  private getExcelSampleRow(): string[] {
    const moduleCode = this.paymentSubjectModuleOptions[0]?.value
      || this.defaultPaymentSubjectModule
      || '';
    return [
      'WHQ',
      'AR01',
      'SAMPLE01',
      moduleCode,
      '發票品名範例',
      '50000000',
      '21700000',
      'P0',
      'TASK01',
      'HQ1000',
      'ABC123',
      '000096A606',
      '11109073;K24020138',
      '11109073',
      '11109073',
      '填單提示範例',
      'Y',
    ];
  }

  /**
   * 開啟大量上傳彈窗
   */
  UploadFile(): void {
    this.batchUploadList = [];
    this.batchUploadModal = true;
  }

  /**
   * 大量上傳 beforeUpload：僅允許單一 Excel
   */
  beforeUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      const upload = !(this.batchUploadList.length > 0);
      if (!upload) this.message.error(this.translate.instant('upload-single-remind'));
      observer.next(upload);
      observer.complete();
    });
  };

  /**
   * 本機檔補 blob 網址，檔名才是可點開的連結
   */
  private assignLocalFileUrl(file: NzUploadFile): void {
    if (file.url && file.url !== '...') {
      return;
    }
    const raw = file.originFileObj || (file as unknown as File);
    if (!raw) {
      return;
    }
    if (!file.originFileObj) {
      file.originFileObj = raw as File;
    }
    file.url = URL.createObjectURL(raw);
  }

  /**
   * 大量上傳檔案清單變更
   */
  handleFileChange(info: NzUploadChangeParam): void {
    let fileList = [...info.fileList];
    fileList = fileList.map(file => {
      file.status = 'done';
      this.assignLocalFileUrl(file);
      return file;
    });
    this.batchUploadList = fileList;
  }

  /**
   * SOP 顯示檔名（待上傳或既有檔）
   */
  get sopDisplayName(): string {
    if (this.pendingSopFile?.name) {
      return this.pendingSopFile.name;
    }
    const first = this.sopFileList[0];
    return first?.name || '';
  }

  /**
   * SOP beforeUpload：攔截上傳並暫存本機檔案（存檔後再送 API）
   */
  beforeSopUpload = (file: NzUploadFile): boolean => {
    if (this.sopDisplayName) {
      this.message.error(this.translate.instant('upload-single-remind'));
      return false;
    }
    const raw: File = (file.originFileObj as File) || (file as unknown as File);
    const fileName = raw?.name || file.name || '';
    this.pendingSopFile = raw;
    this.clearSop = false;
    this.sopUrl = '';
    this.sopFileList = [{
      uid: file.uid || fileName,
      name: fileName,
      status: 'done',
      originFileObj: raw
    } as NzUploadFile];
    return false;
  };

  /**
   * 下載尚未存檔的 SOP（直接用本機檔案）
   */
  downloadPendingSop(event?: Event): void {
    event?.preventDefault();
    const first = this.sopFileList[0];
    if (first) {
      this.handlePreview(first);
    }
  }

  /**
   * 清除 SOP（編輯時標記 clear_sop）
   */
  removeSop(event?: Event): void {
    event?.preventDefault();
    event?.stopPropagation();
    this.pendingSopFile = null;
    this.clearSop = true;
    this.sopFileList = [];
    this.sopUrl = '';
  }

  /**
   * 預覽／下載大量上傳暫存檔
   */
  handlePreview = async (file: NzUploadFile): Promise<void> => {
    const raw = file.originFileObj;
    if (!raw) {
      return;
    }
    const objectUrl = URL.createObjectURL(raw);
    const a = document.createElement('a');
    document.body.appendChild(a);
    a.setAttribute('style', 'display:none');
    a.setAttribute('href', objectUrl);
    a.setAttribute('download', file.name);
    a.click();
    URL.revokeObjectURL(objectUrl);
  };

  /**
   * 送出大量上傳 Excel
   */
  handleBatchUpload(): void {
    this.addloading = true;
    const formData = new FormData();
    this.batchUploadList.forEach((file: any) => {
      formData.append('excelFile', file.originFileObj);
    });
    this.service.Post(URLConst.UploadArSysPaymentItem, formData).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('operate-successfully'));
          this.queryResultWithParam(true);
    this.batchUploadModal = false;
        } else {
          this.message.error(this.formatFailedMessage('operate-failed', res.body.message), { nzDuration: 8000 });
        }
      } else {
        this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      }
      this.addloading = false;
    });
  }

  /**
   * 組合失敗訊息（標題與明細分行）
   */
  private formatFailedMessage(prefixKey: string, detail: string | null): string {
    const prefix = this.translate.instant(prefixKey);
    if (!detail) {
      return prefix;
    }
    return `${prefix}\n${detail}`;
  }

  /**
   * 財務1工號關鍵字搜尋
   */
  onFinance1Search(keyword: string): void {
    if (keyword) this.getPayeeList(keyword, 'finance1');
  }

  /**
   * 財務2工號關鍵字搜尋
   */
  onFinance2Search(keyword: string): void {
    if (keyword) this.getPayeeList(keyword, 'finance2');
  }

  /**
   * 承辦人工號關鍵字搜尋
   */
  onHandlerSearch(keyword: string): void {
    if (keyword) this.getPayeeList(keyword, 'handler');
  }

  /**
   * 依關鍵字查詢在職人員並寫入對應下拉
   */
  getPayeeList(keyword: string, target: 'finance1' | 'finance2' | 'handler'): void {
    if (!keyword) {
      return;
    }
    this.service.doPost(URLConst.GetPayeeInfo + `?keyword=${keyword}`, null).subscribe({
      next: (res) => {
        const list = (res?.data ?? []).map((o: any) => ({
          payeeid: o.payeeid,
          payeename: o.payeename,
          payeename_EN: o.payeename_EN,
        }));
        if (target === 'finance1') this.finance1PayeeList = list;
        else if (target === 'finance2') this.finance2PayeeList = list;
        else this.handlerPayeeList = list;
      },
      error: () => {
        if (target === 'finance1') this.finance1PayeeList = [];
        else if (target === 'finance2') this.finance2PayeeList = [];
        else this.handlerPayeeList = [];
      }
    });
  }

  /**
   * 將分號分隔工號字串轉為陣列
   */
  private splitEmplids(value: string | null | undefined): string[] {
    if (!value) {
      return [];
    }
    return value.split(';').map(x => x.trim()).filter(x => !!x);
  }

  /**
   * 將工號陣列（或字串）合併為分號分隔字串
   */
  private joinEmplids(value: string[] | string): string {
    if (Array.isArray(value)) {
      return value.filter(x => !!x).join(';');
    }
    return value || '';
  }

  /**
   * 依公司別地區更新發票品名驗證（TW 必填、最長 256）
   */
  private updateInvoiceNameValidators(company?: string): void {
    const area = this.resolveCompanyArea(company);
    this.selectedCompanyArea = area;
    const ctrl = this.editForm.controls.invoice_name;
    const validators = [Validators.maxLength(this.invoiceNameMaxLength)];
    if (String(area || '').toUpperCase() === ERSConstants.Area.TW) {
      validators.push(Validators.required);
    }
    ctrl.setValidators(validators);
    ctrl.updateValueAndValidity({ emitEvent: false });
  }

  /**
   * 稅率：TW 新增自動帶 0.05 且唯讀；編輯帶出 DB 值仍唯讀；非 TW 有稅金科目時必填且 0～1
   */
  private updateTaxRateState(company?: string): void {
    const area = this.resolveCompanyArea(company);
    this.selectedCompanyArea = area;
    const ctrl = this.editForm.controls.tax_rate;
    const hasTaxGl = !!this.editForm.controls.tax_gl_account.value;
    const isTw = String(area || '').toUpperCase() === ERSConstants.Area.TW;

    if (isTw) {
      // 新增選 TW 才自動帶 0.05；編輯保留 DB 帶回的值
      if (!this.isEditMode) {
        ctrl.setValue(0.05, { emitEvent: false });
      }
      ctrl.clearValidators();
      ctrl.disable({ emitEvent: false });
      ctrl.updateValueAndValidity({ emitEvent: false });
      return;
    }

    ctrl.enable({ emitEvent: false });
    const validators = [Validators.min(0), Validators.max(1)];
    if (hasTaxGl) {
      validators.push(Validators.required);
    }
    ctrl.setValidators(validators);
    ctrl.updateValueAndValidity({ emitEvent: false });
  }

  /**
   * 稅率欄是否必填（非 TW 且有稅金科目）
   */
  get isTaxRateRequired(): boolean {
    if (this.isTwCompanyArea) {
      return false;
    }
    return !!this.editForm?.controls?.tax_gl_account?.value;
  }

  /**
   * 人員下拉顯示名稱（優先英文）
   */
  formatPayeeName(p: { payeename?: string; payeename_EN?: string }): string {
    if (!p) {
      return '';
    }
    const english = lodashTrim(p.payeename_EN);
    if (!lodashIsEmpty(english)) {
      return english;
    }
    return lodashTrim(p.payeename) || '';
  }

  /**
   * 編輯時以查詢結果的工號／姓名種子下拉選項
   */
  private seedPayeeOptions(data: ArSysPaymentItem): void {
    const toOptions = (idsRaw?: string, namesRaw?: string) => {
      const ids = this.splitEmplids(idsRaw);
      const names = this.splitEmplids(namesRaw);
      return ids.map((id, index) => ({
        payeeid: id,
        payeename: names[index] || '',
        payeename_EN: names[index] || '',
      }));
    };
    this.finance1PayeeList = toOptions(data.finance1_pic, data.finance1_pic_name);
    this.finance2PayeeList = toOptions(data.finance2_pic, data.finance2_pic_name);
    this.handlerPayeeList = toOptions(data.person_in_charge, data.person_in_charge_name);
  }

  /**
   * 下拉搜尋防抖
   */
  private debounceLookup(key: string, action: () => void): void {
    if (this.lookupTimers[key]) {
      clearTimeout(this.lookupTimers[key]);
    }
    this.lookupTimers[key] = setTimeout(() => action(), 300);
  }

  /**
   * 從「代碼 : 名稱」顯示字串抽出關鍵字（代碼段）
   */
  private stripLookupKeyword(keyword: string): string {
    if (!keyword) {
      return '';
    }
    const idx = keyword.indexOf(' : ');
    if (idx > 0) {
      return keyword.substring(0, idx).trim();
    }
    return keyword.trim();
  }

  /**
   * 依 key 去重保留首次出現
   */
  private distinctBy<T>(list: T[], keyFn: (item: T) => string): T[] {
    const seen = new Set<string>();
    const result: T[] = [];
    list.forEach(item => {
      const key = keyFn(item);
      if (!key || seen.has(key)) {
        return;
      }
      seen.add(key);
      result.push(item);
    });
    return result;
  }

  /**
   * 合併目前選中的繳款類別進下拉清單（避免搜尋後消失）
   */
  private mergeTypeOption(
    list: { code: string; name: string }[],
    current: string,
    previous: { code: string; name: string }[]
  ): { code: string; name: string }[] {
    if (!current || list.some(o => o.code === current)) {
      return list;
    }
    const exist = previous.find(o => o.code === current);
    return [exist || { code: current, name: current }, ...list];
  }

  /**
   * 合併目前選中的會計科目進下拉清單
   */
  private mergeAccountOption(
    list: { acctcode: string; acctname: string }[],
    current: string,
    previous: { acctcode: string; acctname: string }[]
  ): { acctcode: string; acctname: string }[] {
    if (!current || list.some(o => o.acctcode === current)) {
      return list;
    }
    const exist = previous.find(o => o.acctcode === current);
    return [exist || { acctcode: current, acctname: '' }, ...list];
  }

  /**
   * 合併目前選中的客戶代碼進下拉清單
   */
  private mergeCustomerOption(
    list: { customer_code: string; customer_name: string }[],
    current: string,
    previous: { customer_code: string; customer_name: string }[]
  ): { customer_code: string; customer_name: string }[] {
    if (!current || list.some(o => o.customer_code === current)) {
      return list;
    }
    const exist = previous.find(o => o.customer_code === current);
    return [exist || { customer_code: current, customer_name: '' }, ...list];
  }

  /**
   * 將利潤中心代碼併入下拉（成本中心連動時用）
   */
  private mergeProfitOption(code: string, name: string): void {
    if (!code) {
      return;
    }
    if (this.profitCenterList.some(o => o.profit_center === code)) {
      return;
    }
    this.profitCenterList = [{ profit_center: code, profit_center_name: name || '' }, ...this.profitCenterList];
  }

  /**
   * 加簽員工搜尋（至少 3 字）
   */
  onAssignStepSearch(value: string): void {
    this.assignStepEmployeeLoading = true;
    this.searchChange$.next(value);
  }

  /**
   * 訂閱加簽員工遠端搜尋
   */
  private setupAssignStepEmployeeSearch(): void {
    const getEmployeeInfoList = (keyword: string) =>
      this.service
        .doGet(URLConst.QueryEmployeeInfos + `?keyword=${keyword}`, null)
        .pipe(
          catchError((err) => {
            console.log(err);
            throw err;
          }),
          map((res: any) => res.body.data),
          map((list: Approver[]) => list.map((item: any) => ({
            emplid: item.emplid,
            name: item.name,
            nameA: item.nameA,
            display: lodashIsEmpty(lodashTrim(item.nameA)) ? item.name : item.nameA,
          } as Approver))),
        );

    const employeeInfoList$: Observable<Approver[]> = this.searchChange$
      .asObservable()
      .pipe(
        filter((keyword: string) => !lodashIsEmpty(lodashTrim(keyword)) && keyword.length >= 3),
        debounceTime(300),
        switchMap(getEmployeeInfoList)
      );

    employeeInfoList$.subscribe(data => {
      this.employeeInfoList = data;
      this.assignStepEmployeeLoading = false;
    });
  }

  /**
   * 重置加簽（預設無資料列）
   */
  private resetAssignSteps(): void {
    this.assignStepList.clear();
    this.listOfSelectedValue = [];
  }

  /**
   * 由列表資料回填加簽步驟
   */
  private getAssignSteps(item: ArSysPaymentItem): void {
    this.resetAssignSteps();
    if (lodashIsEmpty(item.assignSteps)) {
      return;
    }

    const sortedSteps = [...(item.assignSteps || [])].sort((a, b) => {
      const orderA = Number(a?.order ?? 0);
      const orderB = Number(b?.order ?? 0);
      if (orderA !== orderB) {
        return orderA - orderB;
      }
      return String(a?.name ?? '').localeCompare(String(b?.name ?? ''));
    });
    sortedSteps.forEach((step, index) => {
      step.approverList = lodashMap(step.approverList, (o) => ({
        emplid: o.emplid,
        name: o.name,
        nameA: o.nameA,
        display: lodashIsEmpty(lodashTrim(o.nameA)) ? o.name : o.nameA,
      } as Approver));
      this.assignStepList.push(this.createStepForm(step, index));
    });
  }

  /**
   * 新增一列加簽
   */
  onAddAssignStep(): void {
    this.assignStepList.push(this.createStepForm());
  }

  /**
   * 刪除指定加簽列
   */
  onDeleteAssignStep(index: number): void {
    this.assignStepList.removeAt(index);
    this.listOfSelectedValue.splice(index, 1);
  }

  /**
   * 建立加簽 FormGroup
   */
  createStepForm(step?: AssignStep, index?: number): FormGroup {
    if (!lodashIsEmpty(step?.approverList) && index != null) {
      this.listOfSelectedValue[index] = step.approverList;
    }

    let defaultOrder: number | null = this.assignStepList.length + 1;
    if (step?.order != null) {
      defaultOrder = step.order;
    }

    return this.fb.group({
      name: [step?.name ?? null, this.requiredValidator],
      order: [defaultOrder, this.requiredValidator],
      approverList: [lodashIsEmpty(step?.approverList) ? null : [...step.approverList], this.requiredValidator],
    }, { validators: [formAtLeastRequiredCheckValidator()] });
  }

  compareAssignApproverFn = (o1: Approver, o2: Approver): boolean => !!o1 && !!o2 && o1.emplid === o2.emplid;

  /**
   * 送出前過濾空白加簽列
   */
  checkAssignSteps(assignSteps: AssignStep[]): AssignStep[] {
    if (!assignSteps?.length) {
      return [];
    }
    return assignSteps.filter(step =>
      !lodashIsEmpty(step?.name)
      || !lodashIsEmpty(step?.approverList)
      || step?.order != null
    );
  }
}
