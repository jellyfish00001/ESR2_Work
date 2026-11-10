
import { UserService } from 'src/app/shared/service/user.service';
import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { UntypedFormBuilder, UntypedFormControl, UntypedFormGroup, Validators, } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, UploadFilter, } from 'ng-zorro-antd/upload';
import { OverdueChargeAgainstDetail, ExceptionDetail, GeneralExpenseInfo, } from './classes/data-item';
import {
  DetailTableColumn,
  ExpenseTableColumn,
  OvertimeMealExpenseTableColumn,
  DriveFuelExpenseTableColumn,
  chargeAgainstTableColumn,
} from './classes/table-column';
import { format } from 'date-fns';
import { Guid } from 'guid-typescript';
import { BehaviorSubject, ConnectableObservable, firstValueFrom, Observable, Observer, Subject } from 'rxjs';
import { CommonService } from 'src/app/shared/service/common.service';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { catchError, debounceTime, filter, map, switchMap } from 'rxjs/operators';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { Approver } from 'src/app/shared/models/assign-step';
import { ERSConstants } from 'src/app/common/constant';
import { HttpParams } from '@angular/common/http';
import { AuthService } from 'src/app/shared/service/auth.service';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item'
import { AddInvoicesComponent } from 'src/app/ERS-Pages/add-invoices/add-invoices.component';
import { InvoicesModalComponent } from 'src/app/ERS-Pages/_components/invoices-modal/invoices-modal.component';
import { TransactionModalComponent } from './classes/uberModelHTML';
import { InvoiceDataService } from "src/app/ERS-Pages/add-invoices/classes/invoice-data.service";
import { dateToString2, convertToAsiaTime, formatDateOnly } from 'src/app/shared/service/date';
import Decimal from 'decimal.js';
import { FormatService } from '../../shared/service/format.service'
import { SignPreviewList } from '../_components/sign-preview/classes/data-item';
import { SignPreviewTemplateComponent } from '../_components/sign-preview/sign-preview.component';

@Component({
  standalone: false,
  selector: 'app-rq101',
  templateUrl: './rq101.component.html',
  styleUrls: ['./rq101.component.scss'],
})
export class RQ101Component implements OnInit, OnDestroy {
  /**
   * 千分位格式化与解析，供HTML绑定
   */
  formatter: (value: number | string) => string;
  parser: (value: string) => number | null;
  @ViewChild('addInvoicesRef') addInvoicesComponent: AddInvoicesComponent;
  @ViewChild('invoicesModalRef') invoicesModal: InvoicesModalComponent;
  @ViewChild('signPreviewComp') signPreviewComp!: SignPreviewTemplateComponent;
  navigationSubscription;

  nzFilterOption = (input, option) => {
    if (option.nzLabel.toLowerCase().indexOf(input.toLowerCase()) >= 0) {
      return true;
    }
    let data = this.sceneList.filter((o) => o.id == option.nzValue)[0];
    let keyword = data?.keyword;
    if (!!keyword && keyword.toLowerCase().indexOf(input.toLowerCase()) >= 0) {
      return true;
    }
    let senarioname = data?.senarioname;
    if (!!senarioname && senarioname.toLowerCase().indexOf(input.toLowerCase()) >= 0) {
      return true;
    }
    return false;
  };
  screenWidth: any;
  radioParam1 = 'self-' + this.translate.instant('individual-afford');
  radioParam2 = 'company-' + this.translate.instant('company-afford');
  headForm: UntypedFormGroup;
  listForm: UntypedFormGroup;
  detailForm: UntypedFormGroup;
  companyList = [] as BDcompanyCategory[];
  projectCodeList: any[] = [];
  currList: any[] = [];
  deptList: any[] = [];
  sceneList: any[] = [];
  allSceneList: any[] = [];
  advanceSceneList: any[] = [];
  cityList: any[] = [];
  carTypeList: any[] = [];
  queryParam: any;
  curr: string;
  costdeptid: string;
  isaccount: boolean = false;
  showModal: boolean = false;
  exceptionModal: boolean = false;
  tipModal: boolean = false;
  batchUploadModal: boolean = false;
  isSaveLoading: boolean = false;
  vcfTipModel: boolean = false;
  detailListTableColumn = DetailTableColumn;
  // OvertimeMealExpenseTableColumn、DriveFuelExpenseTableColumn
  listTableColumn = ExpenseTableColumn;
  // 依 selectedArea 條件過濾實際要顯示明細欄位（TW 隱藏 expenseAmt、actualAmt）
  get visibleListTableColumn() {
    const hiddenColumnKeys: string[] = [];
    if (this.selectedArea === 'TW') {
      hiddenColumnKeys.push('expenseAmt', 'actualAmt');
    }
    if (hiddenColumnKeys.length === 0) return this.listTableColumn;
    return this.listTableColumn.filter(
      (col) => !hiddenColumnKeys.includes(col.columnKey)
    );
  }
  /** TW 時是否隱藏「含稅總金額」欄位（不含稅、稅額在 TW 改為明細來源故仍顯示） */
  get showInvoiceTaxColumns(): boolean {
    return this.selectedArea !== 'TW';
  }
  /** 不含稅金額：統一使用明細 exclusiveTaxAmt；若無則 TW 且報銷情景可抵扣稅金時 5%（amount1/1.05），否則 TW 用 amount1，非 TW 用發票 */
  getDetailPriceExcludingTax(data: GeneralExpenseInfo): number {
    if (data?.exclusiveTaxAmt != null && this.selectedArea !== ERSConstants.Area.VN) return data.exclusiveTaxAmt;
    const amount1 = new Decimal(data?.expenseAmt ?? 0);
    const isNtd = (data?.curr ?? '').toString().toUpperCase() === 'NTD';
    const decimals = isNtd ? 0 : 2;
    if (this.selectedArea === 'TW') {
      const sceneExtra = this.sceneExtraArr.find(s => s.id === data?.scene);
      if (sceneExtra?.isvatdeductable) {
        return amount1.div(1.05).toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP).toNumber();
      }
      return amount1.toNumber();
    }
    const inv = data?.invoiceDetailList?.length === 1 ? data.invoiceDetailList[0] : null;
    if (inv != null) {
      const amt = inv.amount ?? (inv.oamount != null && inv.taxamount != null ? (Number(inv.oamount) - Number(inv.taxamount)) : null);
      return amt != null ? Number(amt) : amount1.toNumber();
    }
    return amount1.toNumber();
  }
  /** 稅額：TW 才用「申請金額 - 稅前金額」推導；非 TW 直接取發票稅額（不另外計算） */
  getDetailTaxAmount(data: GeneralExpenseInfo): number {
    const amount1 = new Decimal(data?.expenseAmt ?? 0);
    const curr = (data?.curr ?? '').toString().toUpperCase();
    const decimals = (curr === 'NTD' || curr === 'VND') ? 0 : 2;

    // 非 TW：稅金直接取發票稅額，不做「含稅-未稅」計算
    if (this.selectedArea !== 'TW') {
      const inv = data?.invoiceDetailList?.length === 1 ? data.invoiceDetailList[0] : null;
      const tax = inv?.taxamount;
      return new Decimal(tax ?? 0)
        .toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP)
        .toNumber();
    }

    // TW：依需求 稅額 = 申請金額(amount1) - 稅前金額(excludingTaxAmt)
    // 優先使用明細欄位 exclusiveTaxAmt；若無則使用既有的不含稅金額推導結果（與畫面顯示一致）
    const excludingTaxAmt = data?.exclusiveTaxAmt != null
      ? Number(data.exclusiveTaxAmt)
      : Number(this.getDetailPriceExcludingTax(data));

    return amount1
      .minus(new Decimal(excludingTaxAmt ?? 0))
      .toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP)
      .toNumber();
  }
  // 畫面顯示與存 DB 的稅額規則不同。
  // 這裡只處理送後端的 taxexpense：
  // TW 維持「申請金額 - 不含稅金額」；
  // 非 TW 則依本次申請金額占整張發票含稅總額的比例分攤發票稅額。
  getPersistedDetailTaxAmount(data: GeneralExpenseInfo, detailExclusiveTaxAmt?: number): number {
    const amount1 = new Decimal(data?.expenseAmt ?? 0);
    const curr = (data?.curr ?? '').toString().toUpperCase();
    const decimals = (curr === 'NTD' || curr === 'VND') ? 0 : 2;

    if (this.selectedArea !== ERSConstants.Area.TW) {
      const inv = data?.invoiceDetailList?.length === 1 ? data.invoiceDetailList[0] : null;
      const invoiceTotal = new Decimal(inv?.oamount ?? 0);
      const invoiceTax = new Decimal(inv?.taxamount ?? 0);

      if (inv && !invoiceTotal.isZero()) {
        return amount1
          .times(invoiceTax)
          .div(invoiceTotal)
          .toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP)
          .toNumber();
      }

      return 0;
    }

    const excludingTaxAmt = detailExclusiveTaxAmt != null
      ? Number(detailExclusiveTaxAmt)
      : Number(this.getDetailPriceExcludingTax(data));

    return amount1
      .minus(new Decimal(excludingTaxAmt ?? 0))
      .toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP)
      .toNumber();
  }
  private allocateAmountByPercent(
    total: number,
    rows: Array<{ percent: number }>,
    currency: string
  ): number[] {
    const normalizedTotal = Number(total ?? 0);
    if (!rows?.length) return [];

    let allocated = 0;
    return rows.map((row, idx) => {
      const isLast = idx === rows.length - 1;
      // 前面依百分比分攤，最後一筆用總額扣已分攤值補差額，避免四捨五入後總和不等於原值
      const value = isLast
        ? this.formatService.roundMoneyByCurrency(normalizedTotal - allocated, currency)
        : this.formatService.roundMoneyByCurrency(
          normalizedTotal * Number(row?.percent ?? 0) * 0.01,
          currency
        );
      allocated += value;
      return value;
    });
  }

  private buildDeptAllocationFromRows(
    rows: Array<{ deptId: string; percent: number }>,
    amount: number,
    amountCurrency: string,
    baseAmount: number,
    baseCurrency: string,
    deductableTaxAmount: number,
    baseDeductableTaxAmount: number,
    taxLoss: number,
    baseTaxLoss: number,
  ) {
    const normalizedRows = (rows || []).map(row => ({
      deptId: row?.deptId,
      percent: Number(row?.percent ?? 0),
    }));
    const amountAllocations = this.allocateAmountByPercent(amount, normalizedRows, amountCurrency);
    const baseAmountAllocations = this.allocateAmountByPercent(baseAmount, normalizedRows, baseCurrency);
    const taxAllocations = this.allocateAmountByPercent(deductableTaxAmount, normalizedRows, amountCurrency);
    const baseTaxAllocations = this.allocateAmountByPercent(baseDeductableTaxAmount, normalizedRows, baseCurrency);
    const taxLossAllocations = this.allocateAmountByPercent(taxLoss, normalizedRows, amountCurrency);
    const baseTaxLossAllocations = this.allocateAmountByPercent(baseTaxLoss, normalizedRows, baseCurrency);

    // dept JSON 會直接送到後端解析，因此 amount/baseamount/可扣抵稅額/稅損都在這裡一次分攤完成。
    return {
      attribDept: normalizedRows.map(row => row.deptId).join(','),
      attribDeptList: normalizedRows.map((row, idx) => ({
        deptId: row.deptId,
        percent: row.percent,
        amount: amountAllocations[idx] ?? 0,
        baseamount: baseAmountAllocations[idx] ?? 0,
        DeductableTaxAmount: taxAllocations[idx] ?? 0,
        BasedeductableTaxAmount: baseTaxAllocations[idx] ?? 0,
        TaxLoss: taxLossAllocations[idx] ?? 0,
        BaseTaxLoss: baseTaxLossAllocations[idx] ?? 0,
      }))
    };
  }

  // 取得當前明細「個人承擔」稅損總額，供 detail 與 dept 分攤共用。
  private getDetailTaxLossTotals(
    invoiceDetailList: any[],
    expenseAmount: number,
    exchangeRate: number,
    documentCurrency: string,
    baseCurrency: string,
  ) {
    const selfItems = (invoiceDetailList || []).filter((item) => item?.affordPartyValue === 'self');
    let taxLoss = 0;

    // 單張發票部分報銷時，taxloss 也要依本次報銷金額占整張發票含稅總額的比例縮減。
    if (selfItems.length === 1 && (invoiceDetailList || []).length === 1) {
      const item = selfItems[0];
      const invoiceTotal = new Decimal(item?.oamount ?? 0);
      const invoiceTaxLoss = new Decimal(item?.taxLoss ?? item?.taxloss ?? 0);
      const appliedAmount = new Decimal(expenseAmount ?? 0);

      if (!invoiceTotal.isZero()) {
        taxLoss = appliedAmount
          .times(invoiceTaxLoss)
          .div(invoiceTotal)
          .toDecimalPlaces(
            this.formatService.isNTDOrVND(documentCurrency) ? 0 : 2,
            Decimal.ROUND_HALF_UP
          )
          .toNumber();
      }
    } else {
      selfItems.forEach((item) => {
        taxLoss += Number(item?.taxLoss ?? item?.taxloss ?? 0);
      });
      taxLoss = this.formatService.roundMoneyByCurrency(taxLoss, documentCurrency);
    }

    return {
      taxLoss,
      baseTaxLoss: this.formatService.roundMoneyByCurrency(
        Number(taxLoss ?? 0) * Number(exchangeRate || 1),
        baseCurrency,
      ),
    };
  }

  private buildDeptAllocationFromControls(
    amount: number,
    amountCurrency: string,
    baseAmount: number,
    baseCurrency: string,
    deductableTaxAmount: number,
    baseDeductableTaxAmount: number,
    taxLoss: number,
    baseTaxLoss: number,
  ) {
    // 將畫面上的部門與百分比轉成統一格式，再交給共用分攤邏輯處理
    const rows = this.attribDeptListControl.map((control) => ({
      deptId: this.listForm.get(control.deptIdControl).value,
      percent: this.listForm.get(control.percentControl).value,
    }));
    return this.buildDeptAllocationFromRows(
      rows,
      amount,
      amountCurrency,
      baseAmount,
      baseCurrency,
      deductableTaxAmount,
      baseDeductableTaxAmount,
      taxLoss,
      baseTaxLoss,
    );
  }
  /** 彈窗報銷金額欄位小數位數：僅 TW 地區且幣別 NTD 時為 0（四捨五入到整數），否則為 2（保留兩位小數） */
  get expenseAmtFractionDigits(): number {
    const area = this.selectedArea ?? '';
    const curr = (this.listForm?.controls?.curr?.value ?? '').toString().toUpperCase();
    const isTwAndNtd = area === 'TW' && curr === 'NTD';
    const isVNAndVND = area === ERSConstants.Area.VN && curr === 'VND';
    const digits = (isTwAndNtd || isVNAndVND) ? 0 : 2;
    return digits;
  }
  /** 明細表「不含稅金額」「稅額」顯示用 number 格式：NTD 為整數 '1.0-0'，非 NTD 為有小數再顯示最多兩位 '1.0-2' */
  getDetailTaxNumberFormat(data: GeneralExpenseInfo): string {
    const curr = (data?.curr ?? '').toString().toUpperCase();
    return curr === 'NTD' ? '1.0-0' : '1.0-2';
  }
  totalInvoiceDetailList: any[] = [];
  detailTableShowData: ExceptionDetail[] = [];
  listTableData: GeneralExpenseInfo[] = [];
  listOfAction = ['Delete'];
  keyId: number = 0;
  exInfo: any[] = [];
  exWarning: string[] = [];
  exTip: string = '';
  exTotalWarning: any[] = [];
  tipAffordParty = '';
  isSpinning = false;
  isAllUpload = true;
  canConfirm = this.translate.instant('confirm');
  exchangeRate = 1;
  fileList: any[] = [];
  attachList: NzUploadFile[] = [];
  attachmentList: NzUploadFile[] = [];
  batchUploadList: NzUploadFile[] = [];
  previewImage: string | undefined = '';
  previewVisible = false;
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
  };
  showPicList: boolean = false;
  isFirstLoading: boolean = true;
  frameSrc: SafeResourceUrl;
  drawerVisible: boolean = false;
  showChargeAgainst: boolean = false;
  overdueTableColumn = chargeAgainstTableColumn;
  chargeAgainstTableData: OverdueChargeAgainstDetail[] = [];
  chargeAgainstShowTableData: OverdueChargeAgainstDetail[] = [];
  selectedRno: string = null;
  canUpload = true;
  type: string = null;
  sampleUrl: string = null;
  sampleName: string = null;
  applicantInfo: any;
  userInfo: any;
  sceneKeyword: string = '';
  getPJCodeTerms = new Subject<string>();
  attribDeptListControl: Array<{
    index: number;
    deptIdControl: string;
    percentControl: string;
  }> = [];
  userIdList: string[] = [];
  expname: string = '';
  cuser: string;
  taxRate: number = 0.25;
  paymentWayList: any[] = [];
  searchChange$ = new BehaviorSubject('');
  isLoading = false;
  employeeInfoList: Approver[] = [];

  onSearch(value: string): void {
    this.searchChange$.next(value);
  }
  markAbnormalIdx: number = -1;
  requirePaperInvoice: boolean = false;
  selectedArea: string = '';
  selectedVatrate: number = 0;
  selectedCompanySap: string = '';
  pageIndex: number = 1;
  pageSize: number = 10;
  selectedSceneData: any = null;
  descriptionNotice: string = '';
  attachmentNotice: string = '';
  attachmentNoticeForWHQ: string = '';
  attachmentNoticeForWHQListTemp: [number, string][] = [];
  attachmentNoticeForWHQList: [number, string][] = [];
  sceneExtraArr: any[] = [];
  advanceRemindCompany: string = '';
  authCashReceiver: boolean = false;
  applicantCompany: string = '';
  showDuplicateExpenseModal: boolean = false;
  duplicateExpenseDigest: string = '';
  digestTips: string = this.translate.instant('digestLimitedTips');
  dupExpenseMsg: string = '';
  action: string = '';
  expensecodeList: any[] = [];
  canSave = true;
  checkInvMsg: string = '';
  vcfcodeShowGroup: string = '';
  useMile: boolean = false;
  selectedScenario: any;
  isAreaTW: boolean = false;
  Client: string = '';
  detailNoNeedUploadFile: boolean = false;
  vcfcodeSampleUrl: string = '';

  // 是否紙本上傳
  requirePaperAttach: boolean = false;

  // 是否附件上傳
  requiresattachment: boolean = false;
  isReturned: boolean = false;
  unCheckBankCompanyLs: string[] = [];
  selectedInvs: any[] = [];
  signPreviewModal: boolean = false;
  signPreviewList: SignPreviewList[] = [];
  checkPayeePass = true;
  payeeInfo: any;
  CompanysCanExpandByInvoices: string = '';
  payeeCompanyList: any[] = [];

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private authService: AuthService,
    private modal: NzModalService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    public commonSrv: CommonService,
    private router: Router,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
    public domSanitizer: DomSanitizer,
    public UserService: UserService,
    private invoiceDataService: InvoiceDataService,
    public formatService: FormatService,
  ) {
    this.dynamicFormatter = this.dynamicFormatter.bind(this);
    // 绑定formatter和parser，供HTML使用
    this.formatter = (value: number | string) => this.formatService.formatThousandAmount(value, this.selectedArea);
    this.parser = (value: string) => this.formatService.parseThousandAmount(value);
    /**
     * 获取员工信息列表
     */
    const getEmployeeInfoList = (keyword: string): Observable<any> =>
      this.Service
        .doGet(URLConst.QueryEmployeeInfos + `?keyword=${keyword}`, null)
        .pipe(
          catchError((err, caught) => {
            console.log(err);
            throw err;
          }),
          map((res: any) => res.body.data),
          map((list: Approver[]) => list.map((item: any) => {
            return {
              emplid: item.emplid,
              name: item.name,
              nameA: item.nameA,
              display: lodashIsEmpty(lodashTrim(item.nameA)) ? item.name : item.nameA,
              deptid: item.deptid
            } as Approver;
          })
          ),
        );

    const employeeInfoList$: Observable<Approver[]> = this.searchChange$
      .asObservable()
      .pipe(
        filter((keyword: string) => !lodashIsEmpty(lodashTrim(keyword)) && keyword.length >= 2),
        debounceTime(300),
        switchMap(getEmployeeInfoList)
      );

    employeeInfoList$.subscribe(data => {
      this.employeeInfoList = data;
      this.isLoading = false;
    });

    this.navigationSubscription = this.router.events.subscribe((event: any) => {
      if (event instanceof NavigationEnd) {
        this.dataInitial();
      }
    });
  }
  /**
   * Lifecycle: 初始化元件，建立表單並載入初始資料
   */
  async ngOnInit() {
    this.Client = ''; // 客戶端預設空值
    this.isSpinning = true;
    this.isFirstLoading = false;
    this.screenWidth =
      window.innerWidth < 580 ? window.innerWidth * 0.9 + 'px' : '580px';
    this.headForm = this.fb.group({
      applicantEmplid: [{ value: null, disabled: true }],
      applicantName: [{ value: null, disabled: true }],
      applicantDept: [{ value: null, disabled: true }], //申请人部门
      emplid: [null, [Validators.required]],
      selectedUser: [null, [Validators.required]],
      dept: [{ value: null, disabled: true }],
      rno: [{ value: null, disabled: true }],
      payee: [{ value: null, disabled: true }],
      paymentWay: [null, [Validators.required]],
      ext: [{ value: null, disabled: false }],
      applicationReason: [null],
      projectCode: [null],
      companyCode: [null, [Validators.required]],
      appliedTotal: [{ value: 0, disabled: true }],
      individualTax: [{ value: 0, disabled: true }],
      actualTotal: [{ value: 0, disabled: true }],
      totalAmount: [{ value: 0, disabled: true }],
      borrowedAmount: [{ value: 0, disabled: true }],
      status: [{ value: null, disabled: true }]
    });
    this.listForm = this.fb.group({
      advanceRno: [null],
      advanceAmount: [null],
      advanceCurrency: [null],
      scenarioTypeName: [null],
      attribDept: [null],
      attribDeptList: [[]],
      startingPlace: [null],
      cityOnBusiness: [null],
      feeDate: [null],
      carType: [null],
      carTypeName: [null],
      kil: [null],
      digest: [null],
      startingTime: [null],
      backTime: [null],
      curr: [null],
      expenseAmt: [null],
      exchangeRate: [null],
      toLocalAmt: [null],
      attachList: [[]],
      fileList: [[]],
      invoiceDetailList: [[]],
      fileCategory: [null],
      fileRequstTips: [null],
      scene: [null],
      id: [this.keyId],
      disabled: [false],
      senarioid: [null],
      requireAttachment: [false],
      seq: [{ value: null, disabled: true }],
      remarks: [null, [Validators.maxLength(1000)]]
    });
    this.detailForm = this.fb.group({
      invoiceCode: [null],
      invoiceNo: [null],
      amount: [0, [Validators.required]],
      curr: [{ value: null, disabled: true }],
      reason: [null, [Validators.required]],
      taxLoss: [{ value: 0, disabled: true }],
      affordParty: [null, [Validators.required]],
      disabled: [false],
      id: [this.keyId],
      index: [null],
      toLocalTaxLoss: [0],
      affordPartyValue: [null],
      exTips: [null],
    });
    this.commonSrv.GetValueByKey('NeedExpandByInvoices').subscribe((result) => {
      this.CompanysCanExpandByInvoices = result;
    });
    // 轮询等待 userInfo
    let tryCount = 0;
    while (!this.commonSrv.getUserInfo && tryCount < 20) {
      await new Promise(res => setTimeout(res, 200));
      tryCount++;
    }
    this.userInfo = this.commonSrv.getUserInfo;
    this.getApplyCompany(this.userInfo?.emplid);
    if (!this.userInfo) {
      this.message.error(
        'Can not get user information. Please refresh the page...',
        { nzDuration: 6000 }
      );
    }
    let res = await this.GetAdvanceRemindCompanyInfo();
    this.advanceRemindCompany = res?.body?.data
    let unCheckBankCompany = await this.commonSrv.getNoNeedCheckBankCompany();
    this.unCheckBankCompanyLs = unCheckBankCompany?.body?.data?.split(',') || [];
    let costDeptInfo = await this.getGetCostDeptid(this.userInfo?.deptid, this.userInfo?.company);
    this.userInfo.costdeptid = costDeptInfo?.body?.data;
    this.getApplicant();
    this.getRnoInfo();
    this.getCurrency();


    this.getPJCodeTerms.pipe(debounceTime(1000)).subscribe((term) => {
      this.getProjectCode(term);
    });

    this.authService.CheckPermissionByRole([ERSConstants.AuthRole.CashReceiver]).subscribe(hasPermission => {
      this.authCashReceiver = hasPermission;
      this.getPaymentList();
    });
    // 监听某个控件的值变化
    this.headForm.get('companyCode')?.valueChanges.subscribe(async (value) => {
      if (!value) {
        return;
      }

      try {
        await this.commonSrv.CheckAppconfigByCompany('AreaTW', value).subscribe((result) => {
          this.isAreaTW = result;
        });
        await this.commonSrv.CheckAppconfigByCompany('detailNoNeedUploadFile', value).subscribe((result) => {
          this.detailNoNeedUploadFile = result;
        });
        return;
      }
      catch (error) {
        this.message.error(this.translate.instant('error')); return;
      }
    });

    this.getCategoryList(this.userInfo?.emplid);
    this.GetExpenseList();
  }

  /**
   * 取得申請人資訊並填入表單欄位
   */
  getApplicant() {
    this.headForm.controls.applicantEmplid.setValue(this.userInfo?.emplid); //申请人
    this.headForm.controls.applicantName.setValue(this.userInfo?.cname); //申请人姓名
    this.headForm.controls.applicantDept.setValue(this.userInfo?.deptid); //申请人部门
  }
  /**
   * 依公司取得稅率資訊並設定 taxRate
   */
  getTaxRate(value) {
    const queryParam = {
      pageIndex: 1,
      pageSize: 10,
      data: [value],
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.OperateBd008,
      queryParam
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        let result: any[] = [];
        res.body.data?.map((o) => {
          result.push({
            id: o.id,
            companyCode: o.company,
            company: o.companycode,
            sapCompanyCode: o.companysap,
            companyDesc: o.companydesc,
            abbr: o.stwit,
            curr: o.basecurr,
            taxpayerNo: o.identificationcode,
            taxRate: o.incomeTaxRate,
            area: o.area,
            timezone: o.timezone,
            timezoneName: null,
            creator: o.cuser,
            createDate: o.cdate ? format(new Date(o.cdate), 'yyyy/MM/dd') : null,
            updateUser: o.muser,
            updateDate: o.mdate ? format(new Date(o.mdate), 'yyyy/MM/dd') : null,
            disabled: false,
          });
        });
        this.taxRate = result[0]?.taxRate;
      }
    });
  }
  /**
   * Lifecycle: 元件銷毀時清理訂閱
   */
  ngOnDestroy() {
    if (this.navigationSubscription) {
      this.navigationSubscription.unsubscribe();
    }
  }
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-future-date'),
    },
  };
  /**
   * 綁定與處理多個表單控件的變更事件 (valueChanges)
   */
  async columnValueChange() {

    this.headForm.controls.emplid.valueChanges.subscribe((value) => {
      if (
        !!value &&
        this.headForm.controls.emplid.enabled &&
        !this.isSpinning
      ) {
        this.isSpinning = true;
        this.commonSrv.getEmployeeInfoById(value).subscribe(async (res) => {

          this.commonSrv.getCompanyList(value).toPromise().then(
            (data) => {
              this.payeeCompanyList = data
            });
          this.payeeInfo = res;
          this.applicantInfo = res;
          let costDeptInfo = await this.getGetCostDeptid(res?.deptid, res?.company);
          if (costDeptInfo) this.applicantInfo.costdeptid = costDeptInfo?.body?.data;
          this.getEmployeeInfo();
          this.isSpinning = false;
          if (this.headForm.controls.applicantEmplid.value !== value && this.unCheckBankCompanyLs && this.headForm.controls.companyCode.value && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1) {
            if (!this.payeeInfo.isaccount) {
              this.checkPayeePass = false;
            } else {
              this.checkPayeePass = true;
            }
            if (!this.checkPayeePass) {
              this.message.error(this.translate.instant('tips.illegal-payee'));
            }
          }
        });
      }
    });

    this.headForm.controls.companyCode.valueChanges.subscribe((value) => {

      if (!!value && this.headForm.controls.companyCode.enabled) {
        if (this.unCheckBankCompanyLs && this.unCheckBankCompanyLs.indexOf(value) === -1 && this.headForm.controls.emplid.value && this.headForm.controls.applicantEmplid.value && this.headForm.controls.applicantEmplid.value !== this.headForm.controls.emplid.value) {
          if (!this.payeeInfo?.isaccount) {
            this.checkPayeePass = false;
          } else {
            this.checkPayeePass = true;
          }
          if (!this.checkPayeePass) {
            this.message.error(this.translate.instant('tips.illegal-payee'));
          }
        }
        if (!!this.headForm.controls.projectCode.value) {
          this.headForm.controls.projectCode.reset();
        }
        this.getSceneList();
        this.getTaxRate(value);

        this.selectedArea = this.companyList.find((o) => o.companyCategory == value)?.area;
        this.selectedVatrate = this.companyList.find((o) => o.companyCategory == value)?.incomeTaxRate;
        this.selectedCompanySap = this.companyList.find((o) => o.companyCategory == value)?.companySap;
        this.curr = this.companyList.find((o) => o.companyCategory == value)?.baseCurrency;
        this.getChargeAgainstTableData();

        this.commonSrv.CheckAppconfigByCompany('use_mile', value).subscribe((result) => {
          this.useMile = result;
          if (this.type === 'drive') {
            this.refreshDriveTableColumns();
          }
        });
      }
    });

    this.detailForm.get('amount').valueChanges.subscribe((value) => {
      this.detailForm.controls.taxLoss.setValue(
        Number((value * this.exchangeRate * this.taxRate).toFixed(2))
      );
    });

    this.listForm.get('curr').valueChanges.subscribe((value) => {
      if (!this.isSaveLoading) {
        if (!!value && value != this.curr && this.curr) {
          //获取汇率
          const params = {
            ccurfrom: value,
            ccurto: this.curr,
          };
          this.Service.doGet(
            this.EnvironmentconfigService.authConfig.ersUrl +
            URLConst.GetExchangeRate,
            params
          ).subscribe((res) => {
            if (res && res.status === 200) {
              this.exchangeRate = res.body;
            } else {
              this.exchangeRate = 0;
            }
            this.afterChangeCurr(value);
          });
        } else if (value == this.curr) {
          this.exchangeRate = 1;
          this.afterChangeCurr(value);
        }
      }
    });

    //这里绑定的是scenario的Id
    this.listForm.controls.scene.valueChanges.subscribe(async (value) => {
      if (!this.isSaveLoading) {
        if (value != null) {
          let selectedScene = this.allSceneList.filter((o) => o.id == value)[0];
          if (!selectedScene) {
            selectedScene = this.advanceSceneList.filter((o) => o.id == value)[0];
          }
          this.listForm.controls.senarioid.setValue(selectedScene?.id);
          const res = await this.getSenarioById(selectedScene?.id);//this.sceneList.filter((o) => o.expensecode == value)[0];
          let sceneData: any = res?.body?.data;
          if (this.sceneExtraArr.filter(x => x.id === sceneData?.id).length === 0) {
            this.sceneExtraArr.push(sceneData);
          }
          this.selectedSceneData = sceneData;
          this.descriptionNotice = sceneData?.descriptionnotice;
          this.attachmentNotice = sceneData?.attachmentnotice;

          // WHQ特殊邏輯,选择报销情景时，将该值赋给临时变量，用于附件上传提示显示
          if (this.selectedArea === ERSConstants.Area.TW && sceneData?.attachmentnotice) {
            this.attachmentNoticeForWHQ = sceneData?.attachmentnotice;
          }


          this.expname = sceneData?.expensecode ? this.getExpenseCategoryLocalizedName(sceneData.expensecode) : ''; // 费用类别
          let typeToNum = !this.type
            ? null
            : this.type == 'default'
              ? 0
              : this.type == 'overtimeMeal'
                ? 1
                : 2;
          if (!sceneData) {
            this.message.error(
              this.translate.instant(
                'Invalid data, please contact the administrator.'
              ),
              { nzDuration: 6000 }
            );
            this.listForm.controls.scene.reset();
          } else if (
            (this.listTableData.length > 1 ||
              (this.listTableData.length == 1 && this.addloading)) &&
            !!this.type &&
            typeToNum != sceneData.extraformcode
          ) {
            this.message.error(
              this.commonSrv.FormatString(this.translate.instant('tips.only-one-type-expense'), sceneData.senarioname),
              { nzDuration: 6000 });
            this.listForm.controls.scene.reset();
          } else {
            this.listForm.controls.scenarioTypeName.setValue(sceneData.senarioname);
            let type = sceneData.extraformcode;
            switch (type) {
              case 0: {
                this.type = 'default';
                this.listTableColumn = ExpenseTableColumn;
                if (!this.listForm.controls.curr.enabled)
                  this.listForm.controls.curr.enable({ emitEvent: false });
                if (!this.listForm.controls.expenseAmt.enabled)
                  this.listForm.controls.expenseAmt.enable({
                    emitEvent: false,
                  });
                break;
              }
              case 1: {
                this.type = 'overtimeMeal';
                this.listTableColumn = OvertimeMealExpenseTableColumn;
                this.sampleUrl =
                  '../../../assets/file/overtimemeal-sample.xlsx';
                this.sampleName = this.translate.instant(
                  'sample.overtime-meal'
                );
                if (this.cityList.length == 0) this.getCityList();
                if (!!this.listForm.controls.curr.value) {
                  this.listForm.controls.curr.reset();
                }
                if (!this.listForm.controls.curr.disabled) {
                  this.listForm.controls.curr.disable({ emitEvent: false });
                }
                if (!this.listForm.controls.expenseAmt.disabled)
                  this.listForm.controls.expenseAmt.disable({
                    emitEvent: false,
                  });
                if (!this.listForm.controls.attachList.value)
                  this.listForm.controls.attachList.reset([]);
                if (!this.listForm.controls.fileList.value)
                  this.listForm.controls.fileList.reset([]);
                if (!this.listForm.controls.invoiceDetailList.value)
                  this.listForm.controls.invoiceDetailList.reset([]);
                break;
              }
              case 2: {
                this.type = 'drive';
                this.refreshDriveTableColumns();
                this.sampleUrl = '../../../assets/file/selfdrive-sample.xlsx';
                this.sampleName = this.translate.instant('sample.drive');
                if (this.carTypeList.length == 0) this.getCarType();
                if (this.listForm.controls.curr.value != this.curr) {
                  this.listForm.controls.curr.setValue(this.curr);
                }
                if (!this.listForm.controls.curr.disabled) {
                  this.listForm.controls.curr.disable({ emitEvent: false });

                }
                if (!this.listForm.controls.expenseAmt.disabled)
                  this.listForm.controls.expenseAmt.disable({
                    emitEvent: false,
                  });
                if (!this.listForm.controls.attachList.value)
                  this.listForm.controls.attachList.reset([]);
                if (!this.listForm.controls.fileList.value)
                  this.listForm.controls.fileList.reset([]);
                if (!this.listForm.controls.invoiceDetailList.value)
                  this.listForm.controls.invoiceDetailList.reset([]);
                break;
              }
              case 3: {
                this.type = null;
                this.listForm.controls.scene.reset();
                this.message.warning(this.translate.instant('senario-extraformcode-module-third'), { nzDuration: 6000 });
                break;
              }
              default:
                this.type = null;
                this.listForm.controls.scene.reset();
                this.message.error(
                  'Invalid data, please contact the administrator.',
                  { nzDuration: 6000 }
                );
                break;
            }
            this.sceneKeyword = sceneData.keyword;
            if (sceneData.attachmentname) {
              this.listForm.controls.fileCategory.setValue(sceneData.attachmentname);
            } else {
              this.listForm.controls.fileCategory.reset();
            }
            this.listForm.controls.fileRequstTips.setValue(
              sceneData.attachmentnotice//filepoints
            );
            this.listForm.controls.requireAttachment.setValue(
              sceneData.requirespaperattachment
            )
            if (sceneData.requiresinvoice) {
              this.listForm
                .get('invoiceDetailList')!
                .setValidators(Validators.required);
              this.listForm.get('invoiceDetailList')!.markAsDirty();
            } else {
              this.listForm.get('invoiceDetailList')!.clearValidators();
              this.listForm.get('invoiceDetailList')!.markAsPristine();
            }
            //*費用情景若設定需繳交紙本附件，則提示「需繳交紙本附件」
            let scene = this.allSceneList?.find(s => s.id === this.listForm.controls.scene.value);
            if (scene) {
              // 紙本
              if (scene?.requirespaperattachment) {
                // 發票類型有包含電子發票
                if (scene.invtypecode?.split(',').includes('INV014')) {
                  this.requirePaperAttach = false;
                } else {
                  this.requirePaperAttach = true;
                }
              } else {
                this.requirePaperAttach = false;
              }
              // 附件 & 佐證文件
              if (scene?.requiresattachment) {
                this.requiresattachment = true;
              } else {
                this.requiresattachment = false;
              }
            }
            this.listForm.get('attachList')!.updateValueAndValidity();
            this.listForm.get('invoiceDetailList')!.updateValueAndValidity();
            this.requirePaperInvoiceTips();
          }
          //报销情景传给新增发票页面判断栏位显示
          this.onExpenseSenarioChange(this.allSceneList?.find(s => s.id === this.listForm.controls.scene.value));
        } else {
          this.expname = '';
          this.listForm.controls.fileCategory.reset();
          this.listForm.controls.fileRequstTips.reset();
        }
      }
    });

    this.listForm.controls.carType.valueChanges.subscribe((value) => {
      if (!this.isSaveLoading && this.type == 'drive') {
        if (!!value && !!this.listForm.controls.kil.value) {
          let amount = this.carTypeList.filter((o) => o.type == value)[0]
            ?.amount;
          if (!!amount)
            this.listForm.controls.expenseAmt.setValue(
              Number((this.listForm.controls.kil.value * amount).toFixed(2))
            );
        } else if (!!this.listForm.controls.expenseAmt.value)
          this.listForm.controls.expenseAmt.reset();
      }
    });

    this.listForm.controls.kil.valueChanges.subscribe((value) => {
      if (!this.isSaveLoading && this.type == 'drive') {
        if (!!value && !!this.listForm.controls.carType.value) {
          let amount = this.carTypeList.filter(
            (o) => o.type == this.listForm.controls.carType.value
          )[0]?.amount;
          if (!!amount)
            this.listForm.controls.expenseAmt.setValue(
              Number((value * amount).toFixed(2))
            );
        } else if (!!this.listForm.controls.expenseAmt.value)
          this.listForm.controls.expenseAmt.reset();
      }
    });

    this.listForm.controls.cityOnBusiness.valueChanges.subscribe((value) => {
      if (!this.isSaveLoading && this.type == 'overtimeMeal') {
        if (
          !!value &&
          !!this.listForm.controls.startingTime.value &&
          !!this.listForm.controls.backTime.value
        )
          this.getOverMealExpenseAmt();
        else {
          if (!!this.listForm.controls.curr.value) {
            this.listForm.controls.curr.reset();

          }
          if (!!this.listForm.controls.expenseAmt.value)
            this.listForm.controls.expenseAmt.reset();
        }
      }
    });

    this.listForm.controls.startingTime.valueChanges.subscribe((value) => {
      if (!this.isSaveLoading && this.type == 'overtimeMeal') {
        if (!!value && !!this.listForm.controls.backTime.value) {
          if (value > this.listForm.controls.backTime.value) {
            this.message.error(
              this.translate.instant('tips.starttime-later-than-backtime'),
              { nzDuration: 6000 }
            );
            if (!!this.listForm.controls.curr.value) {
              this.listForm.controls.curr.reset();

            }
            if (!!this.listForm.controls.expenseAmt.value)
              this.listForm.controls.expenseAmt.reset();
          } else if (!!this.listForm.controls.cityOnBusiness.value)
            this.getOverMealExpenseAmt();
        } else {
          if (!!this.listForm.controls.curr.value) {
            this.listForm.controls.curr.reset();

          }
          if (!!this.listForm.controls.expenseAmt.value)
            this.listForm.controls.expenseAmt.reset();
        }
      }
    });

    this.listForm.controls.backTime.valueChanges.subscribe((value) => {
      if (!this.isSaveLoading && this.type == 'overtimeMeal') {
        if (!!value && !!this.listForm.controls.startingTime.value) {
          if (this.listForm.controls.startingTime.value > value) {
            this.message.error(
              this.translate.instant('tips.starttime-later-than-backtime'),
              { nzDuration: 6000 }
            );
            if (!!this.listForm.controls.curr.value) {
              this.listForm.controls.curr.reset();

            }
            if (!!this.listForm.controls.expenseAmt.value)
              this.listForm.controls.expenseAmt.reset();
          } else if (!!this.listForm.controls.cityOnBusiness.value)
            this.getOverMealExpenseAmt();
        } else {
          if (!!this.listForm.controls.curr.value) {
            this.listForm.controls.curr.reset();

          }
          if (!!this.listForm.controls.expenseAmt.value)
            this.listForm.controls.expenseAmt.reset();
        }
      }
    });
  }
  /**
   * 更新Table標題，英里 & 公里
   */
  private refreshDriveTableColumns(): void {
    this.listTableColumn = DriveFuelExpenseTableColumn.map((column) => {
      const nextColumn = { ...column };
      if (nextColumn.columnKey === 'kil') {
        nextColumn.title = this.useMile ? 'Mile' : 'kil';
      }
      return nextColumn;
    });
  }
  /**
   * 初始化畫面資料（Data initial）
   */
  dataInitial(): void {
    if (!this.isFirstLoading) {
      this.companyList = [];
      this.projectCodeList = [];
      this.currList = [];
      this.carTypeList = [];
      this.deptList = [];
      this.sceneList = [];
      this.curr = null;
      this.costdeptid = null;
      this.isaccount = false;
      this.showModal = false;
      this.exceptionModal = false;
      this.tipModal = false;
      this.isSaveLoading = false;
      this.detailTableShowData = [];
      this.listTableData = [];
      this.keyId = 0;
      this.exInfo = [];
      this.exWarning = [];
      this.exTip = '';
      this.exTotalWarning = [];
      this.tipAffordParty = '';
      this.isSpinning = false;
      this.isAllUpload = true;
      this.canConfirm = this.translate.instant('confirm');
      this.exchangeRate = 1;
      this.fileList = [];
      this.attachmentList = [];
      this.previewImage = '';
      this.previewVisible = false;
      this.checked = false;
      this.addloading = false;
      this.editloading = false;
      this.deleteloading = false;
      this.indeterminate = false;
      this.listOfCurrentPageData = [];
      this.setOfCheckedId = new Set<number>();
      this.showPicList = false;
      this.ngOnInit();
    }
  }
  /**
   * 驗證日期：檢查是否為未來日期或空值
   */
  dateValidator = (control: UntypedFormControl): { [s: string]: boolean } => {
    if (!control.value) {
      return { error: true, required: true };
    } else if (control.value > new Date()) {
      return { date: true, error: true };
    }
  };
  /**
   * 幣別變更後處理（重新計算本位幣等）
   */
  afterChangeCurr(value): void {
    let detailTableData = this.listForm.controls.invoiceDetailList.value;
    let expenseAmt = this.listForm.controls.expenseAmt.value;
    // 不再同步將幣別寫回發票清單，僅重新計算稅額與異常提示
    if (!!detailTableData && detailTableData.length > 0) {
      detailTableData.map((o) => {
        if (!o.disabled) {
          o.taxLoss = o.expdesc ? Number(
            (o.amount * this.taxRate).toFixed(2)
          ) : 0;
          o.toLocalTaxLoss = o.taxLoss;
          const baseCurrencyTaxLossRaw = (o.taxLoss || 0) * (this.exchangeRate || 1);
          // 如果是台幣四捨五入整數
          const baseCurrencyTaxLoss = /^(NTD)$/i.test(this.curr || '')
            ? Math.round(baseCurrencyTaxLossRaw)
            : Number(baseCurrencyTaxLossRaw.toFixed(2));
          o.exTips = this.commonSrv.FormatString(
            this.translate.instant('manual-exception-warning-sample'),
            o.invoiceNo || this.translate.instant('null'),
            o.amount.toLocaleString(),
            o.curr,
            o.expdesc,
            baseCurrencyTaxLoss.toLocaleString(),
            o.affordParty
          );
        }
      });
    }
  }
  /**
   * 取得 RNO 相關資訊，處理路由 query params
   */
  getRnoInfo() {
    this.actRoute.queryParams.subscribe((res) => {
      if (res && res.data && JSON.parse(res.data)) {
        let data = JSON.parse(res.data);

        if (!!data.rno) {
          let rno: string = this.crypto.decrypt(data.rno);
          this.headForm.controls.rno.setValue(rno);
          // 获取单据信息
          this.Service.Post(
            this.EnvironmentconfigService.authConfig.ersUrl +
            URLConst.GetFormData,
            { rno: rno }
          ).subscribe((res) => {
            if (res != null && res.status === 200 && !!res.body) {
              if (res.body.status == 1) {
                this.isSpinning = true;
                this.assembleFromData(res.body.data);
                this.isSpinning = false;
              } else {
                this.message.error(res.body.message, { nzDuration: 6000 });
              }
            } else {
              this.message.error(
                res.message ?? this.translate.instant('server-error'),
                { nzDuration: 6000 }
              );
            }
          });
        }
      } else {
        this.columnValueChange();
        //预设收款人为申请人工号
        this.isSpinning = false;
        let defaultUser: Approver = { emplid: this.userInfo?.emplid, name: this.userInfo?.cname, nameA: this.userInfo?.ename, display: this.userInfo?.ename };
        this.employeeInfoList.push(defaultUser);
        this.headForm.controls.selectedUser.setValue(this.employeeInfoList[0]);
        this.headForm.controls.ext.setValue(this.userInfo?.phone);
        this.getEmployeeInfo();
      }
    });
  }
  /**
   * 根據後端回傳的資料組裝表單與明細（head、detail、attachments）
   */
  async assembleFromData(value) {
    let headData = value.head;
    let listData = value.detail;
    let attachmentList = value.file;
    let summaryAtmData = value.amount;
    if (headData != null) {
      if (!['temporary', 'rejected', 'canceled'].includes(headData.status)) {
        this.canSave = false;
      }
      if (headData.status == 'returned') {
        this.isReturned = true;
        this.headForm.get('ext').disable();
        this.headForm.controls.status.setValue(headData.status);
      }
      this.applicantInfo = {
        company: headData.company,
        emplid: headData.payeeId,
        deptid: headData.deptid,
        cname: headData.payeename,
        phone: headData.ext,
        curr: headData.currency,
        costdeptid: headData.costdeptid,
        isaccount: true,
      };
      this.cuser = headData.cuser;
      this.getEmployeeInfo();
      if (headData.projectcode != null) {
        this.projectCodeList.push(headData.projectcode);
        this.headForm.controls.projectCode.setValue(headData.projectcode);
      }
      this.headForm.controls.borrowedAmount.setValue(headData.amount);
      this.headForm.controls.paymentWay.setValue(headData.paymentway);
      this.headForm.controls.ext.setValue(headData.ext);
      this.headForm.controls.applicationReason.setValue(
        headData?.applicationReason ?? ''
      );
      this.headForm.controls.companyCode.setValue(headData.company);
      this.headForm.controls.rno.setValue(headData.rno);
      this.headForm.controls.emplid.setValue(headData?.payeeId);
      await this.commonSrv.getCompanyList(headData?.payeeId).toPromise().then(
        (data) => {
          this.payeeCompanyList = data
        });
      let defaultUser: Approver = { emplid: headData?.payeeId, name: headData?.payeename, nameA: null, display: headData?.payeename };
      this.employeeInfoList.push(defaultUser);
      this.headForm.controls.selectedUser.setValue(this.employeeInfoList[0]);
      this.headForm.controls.payee.setValue(headData?.payeename);

      this.headForm.controls.applicantEmplid.setValue(headData?.cuser); //申请人
      this.headForm.controls.applicantName.setValue(headData?.cname); //申请人姓名
      this.headForm.controls.applicantDept.setValue(headData?.deptid); //申请人部门
      this.headForm.controls.dept.setValue(headData?.deptid);
      this.curr = headData?.currency;
      this.selectedCompanySap = headData?.companysap;
      // jeff 修改後端接取 app 有Json無法分析 暫時改為前端直傳 Web
      this.Client = "Web";
    }
    if (summaryAtmData != null) {
      this.headForm.controls.appliedTotal.setValue(summaryAtmData.amount);
      this.headForm.controls.actualTotal.setValue(summaryAtmData.actamt);
      this.headForm.controls.totalAmount.setValue(summaryAtmData.actamt);
      this.headForm.controls.individualTax.setValue(
        Number((summaryAtmData.amount - summaryAtmData.actamt).toFixed(2))
      );
    }

    if (listData != null) {
      if (['temporary'].includes(headData.status)) {
        listData.map(async (o) => {
          //绑定明细的附件提示
          this.attachmentNoticeForWHQ = '';
          const res = await this.getSenarioById(o?.senarioid);//this.sceneList.filter((o) => o.expensecode == value)[0];
          let sceneData: any = res?.body?.data;
          // WHQ特殊邏輯,选择报销情景时，将该值赋给临时变量，用于附件上传提示显示
          if (this.selectedArea === ERSConstants.Area.TW && sceneData?.attachmentnotice) {
            this.attachmentNoticeForWHQ = sceneData?.attachmentnotice;
          }
          if (this.attachmentNoticeForWHQ) {
            this.attachmentNoticeForWHQListTemp.push(
              [o.id, this.attachmentNoticeForWHQ]
            );
          }
          if (this.attachmentNoticeForWHQListTemp.length > 0) {
            this.deduplication();
          }
        });
      }

      listData.map((o) => {
        let fileList = o.fileList
          .filter((f) => f.ishead == 'N' && f.status != 'F')
          .sort((a, b) => b.item - a.item)
          .map((f) => {
            const fileObj = {
              id: o.seq, // 檔案的 id 應該對應到明細的 id，這樣 reorderSeq 才能正確匹配
              seq: f.seq, // 保留原始的 seq
              uid: f.invoiceid,
              name: f.filename,
              filename: f.tofn,
              status: 'done',
              url: this.commonSrv.changeDomain(f.url),
              type: f.filetype,
              originFileObj: null,
              upload: true,
              invoiceid: f.invoiceid,
              invno: f.invoiceno,
              category: f.category,
              path: f.path, // 保存 path 資訊
              tofn: f.tofn, // 保存 tofn 資訊
            };
            return fileObj;
          });
        let attachList = o.fileList
          .filter((f) => f.ishead == 'N' && f.status == 'F')
          .sort((a, b) => b.item - a.item)
          .map((f) => {
            const fileObj = {
              id: o.seq, // 檔案的 id 應該對應到明細的 id，這樣 reorderSeq 才能正確匹配
              seq: f.seq, // 保留原始的 seq
              uid: Guid.create().toString(),
              name: f.filename,
              filename: f.tofn,
              status: 'done',
              url: this.commonSrv.changeDomain(f.url),
              type: f.filetype,
              category: f.category,
              source: '',
              originFileObj: null,
              path: f.path, // 保存 path 資訊
              tofn: f.tofn, // 保存 tofn 資訊
              cdate: f.cdate, // 保存創建時間，供 file-list-modal 顯示
            };
            return fileObj;
          });
        let selfTaxAmt = 0;
        let detailList = o.invList.map((i) => {
          if (i.expcode != null && i.expcode != '') {
            this.exTotalWarning.push(i.expcode);
          }
          if (i.undertaker == 'self') {
            selfTaxAmt += i.taxloss;
          }
          return {
            invoiceCode: i.invcode,
            invoiceNo: i.invno,
            amount: i.amount,
            taxLoss: i.taxloss,
            curr: i.curr,
            affordParty:
              i.undertaker == 'self'
                ? this.translate.instant('individual-afford')
                : i.undertaker == 'company'
                  ? this.translate.instant('company-afford')
                  : '',
            disabled: i.abnormal == 'N',
            id: i.seq,
            index: i.item,
            uid: i.invoiceid,
            exTips: i.expcode,
            toLocalTaxLoss: i.taxloss,
            affordPartyValue: i.undertaker,
            reason: i.expdesc,
            invdate: dateToString2(convertToAsiaTime(convertToAsiaTime(new Date(i.invdate), false), false)),
            taxamount: i.taxamount,
            oamount: i.oamount,
            invstat: i.invstat,
            abnormalamount: i.abnormalamount,
            paymentName: i.paymentName,
            paymentNo: i.paymentNo,
            collectionName: i.collectionName,
            collectionNo: i.collectionNo,
            expdesc: i.expdesc,
            expcode: i.expcode,
            invdesc: i.invdesc,
            invtype: i.invtype,
            invoiceid: i.invoiceid,
            invabnormalreason: i.invabnormalreason,
            fileurl: i.fileurl,
            invtypecode: i.invtypecode,
            invcode: i.invcode,
            invno: i.invno,
            invtypename: i.invtypename,
            rno: i.rno,
            ocrid: i.ocrid,
            existpool: i.existpool
          };
        });
        const detailTaxLossTotals = this.getDetailTaxLossTotals(
          detailList,
          Number(o.amount1 ?? 0),
          Number(o.rate ?? 1),
          o.currency,
          this.curr,
        );
        const deptAllocation = this.buildDeptAllocationFromRows(
          o.deptList || [],
          Number(o.amount1 ?? 0),
          o.currency,
          Number(o.baseamt ?? 0),
          this.curr,
          Number(o.taxexpense ?? 0),
          this.formatService.roundMoneyByCurrency(
            Number(o.taxexpense ?? 0) * Number(o.rate ?? 1),
            this.curr,
          ),
          Number(detailTaxLossTotals.taxLoss ?? 0),
          Number(detailTaxLossTotals.baseTaxLoss ?? 0),
        );
        this.listTableData.push({
          seq: o.seq,
          advanceRno: o.advancerno,
          advanceAmount: o.advanceamount,
          advanceCurrency: o.advancecurrency,
          scene: o.senarioid,
          scenarioTypeName: o.senarioname,
          attribDept: deptAllocation.attribDept,
          attribDeptList: deptAllocation.attribDeptList,
          startingPlace: o.location,
          cityOnBusiness: o.city,
          feeDate: formatDateOnly(o.rdate),
          carType: o.cartype,
          carTypeName: null,
          kil: o.journey,
          digest: o.summary,
          startingTime: format(new Date(o.gotime), 'HH:mm'),
          backTime: format(new Date(o.backtime), 'HH:mm'),
          curr: o.currency,
          expenseAmt: o.amount1,
          exchangeRate: o.rate,
          toLocalAmt: (() => {
            const isNtd = (o.currency ?? '').toString().toUpperCase() === 'NTD';
            return isNtd ? Math.round(o.baseamt) : o.baseamt;
          })(),
          attachList: attachList,
          fileList: fileList,
          invoiceDetailList: detailList,
          fileCategory: attachList[0]?.category || null,
          id: o.seq,
          disabled: false,
          selfTaxAmt: selfTaxAmt,
          actualAmt: o.amount,
          whiteRemark: '',
          taxexpense: o.taxexpense,
          exclusiveTaxAmt: o.exclusiveTaxAmt,
          senarioid: o.senarioid,
          remarks: o.remarks,
        });
      });
      this.getChargeAgainstTableData(true);//加載完明細後再獲取預支金信息進行比對
      // 组装文件
      attachmentList.map((o) => {
        this.attachmentList.push({
          uid: Guid.create().toString(),
          name: o.filename,
          filename: o.tofn,
          status: 'done',
          url: this.commonSrv.changeDomain(o.url),
          type: o.filetype,
        });
      });
      this.keyId = this.listTableData.sort((a, b) => b.id - a.id)[0].id;
      // 載入單據時依後端 seq 排序顯示，不呼叫 reorderSeq，以保持 seq 與各欄位與 DB 一致
      this.listTableData = this.listTableData.sort((a, b) => (a.seq || 0) - (b.seq || 0));

      if (this.listTableData.length > 0) {
        this.headForm.controls.emplid.disable({ emitEvent: false });
        this.headForm.controls.selectedUser.disable({ emitEvent: false });
        this.headForm.controls.companyCode.disable({ emitEvent: false });
      }
      this.listTableData = [...this.listTableData];
      this.attachmentList = [...this.attachmentList];
      this.setDetailTableShowData();
    }
    this.isSpinning = false;
    this.listTableData.map((f) => {
      f.fileList.map(async (o) => {
        o.originFileObj = await this.commonSrv.getFileData(
          o.url,
          o.filename,
          o.type
        );
      });
      f.attachList.map(async (o) => {
        o.originFileObj = await this.commonSrv.getFileData(
          o.url,
          o.filename,
          o.type
        );
      });
    });
    this.attachmentList.map(async (o) => {
      o.originFileObj = await this.commonSrv.getFileData(
        o.url,
        o.filename,
        o.type
      );
    });
    this.getSceneList();
    //加载完表单栏位内容后再打开栏位监听，以免原有的值被监听栏位逻辑覆盖
    this.columnValueChange();
  }
  /**
   * 新增/移除費用歸屬部門控制項
   */
  handleDeptAdd(index: number = -1): void {
    let idx =
      this.attribDeptListControl.length > 0
        ? this.attribDeptListControl[this.attribDeptListControl.length - 1]
          .index + 1
        : 0;
    if (index != -1) idx = index;
    //TODO:增加判断是否已存在该控制器
    this.attribDeptListControl.push({
      index: idx,
      deptIdControl: `attrib_dept${idx}`,
      percentControl: `attrib_percent${idx}`,
    });
    this.listForm.addControl(
      `attrib_dept${idx}`,
      new UntypedFormControl(null, Validators.required)
    );
    this.listForm.addControl(
      `attrib_percent${idx}`,
      new UntypedFormControl(null, Validators.required)
    );
  }

  handleDeptPop(control: any): void {
    this.listForm.removeControl(control.percentControl);
    this.attribDeptListControl = this.attribDeptListControl.filter(
      (o) => o.index != control.index
    );
  }
  /**
   * 檔案預覽（圖片或 PDF）
   */
  handlePreview = async (file: NzUploadFile): Promise<void> => {
    if (file.type.indexOf('image') !== -1) {
      if (!file.preview && file.url == '...') {
        file.preview = await this.commonSrv.getPicBase64(file.originFileObj!);
      }
      this.previewImage = file.url == '...' ? file.preview : file.url;
      this.previewVisible = true;
    } else if (file.type.indexOf('application/pdf') !== -1) {
      file.safeUrl = this.commonSrv.getFileUrl(file.originFileObj);
      this.frameSrc = file.safeUrl;
      this.drawerVisible = true;
    } else {
      const objectUrl = URL.createObjectURL(file.originFileObj);
      const a = document.createElement('a');
      document.body.appendChild(a);
      a.setAttribute('style', 'display:none');
      a.setAttribute('href', objectUrl);
      a.setAttribute('download', file.name);
      a.click();
      URL.revokeObjectURL(objectUrl);
    }
  };
  /**
   * 檔案上傳前過濾（驗證類型）
   */
  filters: UploadFilter[] = [
    {
      name: 'type',
      fn: (fileList: NzUploadFile[]) => {
        const filterFiles = fileList.filter(
          (w) =>
            ~['image/jpeg'].indexOf(w.type) ||
            ~['image/png'].indexOf(w.type) ||
            ~['image/bmp'].indexOf(w.type) ||
            ~['application/pdf'].indexOf(w.type)
        );
        if (filterFiles.length !== fileList.length) {
          this.message.error(this.translate.instant('file-format-erro-inv'), {
            nzDuration: 6000,
          });
          return filterFiles;
        }
        return fileList;
      },
    },
  ];
  /**
   * Excel 檔案上傳前過濾
   */
  excelFilters: UploadFilter[] = [
    {
      name: 'type',
      fn: (fileList: NzUploadFile[]) => {
        const filterFiles = fileList.filter(
          (w) =>
            ~['application/vnd.ms-excel'].indexOf(w.type) ||
            ~[
              'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
            ].indexOf(w.type)
        );
        if (filterFiles.length !== fileList.length) {
          this.message.error(this.translate.instant('file-format-erro-excel'), {
            nzDuration: 6000,
          });
          return filterFiles;
        }
        return fileList;
      },
    },
  ];
  /**
   * 取得使用者資訊並初始化相關欄位
   */
  getEmployeeInfo() {
    if (!this.applicantInfo) {
      this.applicantInfo = this.userInfo;
    }
    this.isaccount = this.applicantInfo?.isaccount;
    this.userIdList = this.commonSrv.getUserInfo?.proxylist ?? [];
    if (this.userIdList.indexOf(this.applicantInfo.emplid) == -1) {
      this.userIdList.push(this.applicantInfo.emplid);
    }
    if (this.headForm.controls.selectedUser.value) {
      this.headForm.controls.dept.setValue(this.applicantInfo.deptid);
    }
    if (!this.headForm.controls.rno.value) {
      this.headForm.controls.applicantEmplid.setValue(this.userInfo?.emplid); //申请人
      this.headForm.controls.applicantName.setValue(this.userInfo?.cname); //申请人姓名
      this.headForm.controls.applicantDept.setValue(this.userInfo?.deptid); //申请人部门
    }
    this.costdeptid = this.applicantInfo.costdeptid;
    if (!this.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      return;
    }
  }
  /**
   * 輸入專案代碼 (PJ Code) 觸發事件
   */
  inputProjectCode(value) {
    this.getPJCodeTerms.next(value);
  }
  //TODO:优化分隔符隐患
  /**
   * 取得專案代碼 (PJ Code)
   */
  getProjectCode(value) {
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }
    if (value.length > 0) {
      const params = {
        code: value,
        company: this.headForm.controls.companyCode.value,
      };
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl +
        URLConst.GetProjectCode,
        params
      ).subscribe((res) => {
        if (res && res.status === 200) {
          this.projectCodeList = res.body.map(
            (item) => `${item.code}-${item.description}`
          );
        } else {
          this.message.error(res.message, { nzDuration: 6000 });
        }
      });
    } else this.projectCodeList = [];
  }
  /**
   * 取得部門清單
   */
  async getDeptList(value) {
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }
    if (value) {
      const params = {
        deptid: value,
        company: this.headForm.controls.companyCode.value,
      };
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetDeptList,
        params
      ).toPromise().then(((res) => {
        if (res && res.status === 200) {
          this.deptList = res.body.map(
            (item) => `${item.deptid} : ${item.descr}`
          );
          if (!this.showModal) {
            this.listForm.controls.attribDept.setValue(
              this.deptList[0]?.split(' : ')[0]
            );
          }
        } else {
          this.message.error(res.message, { nzDuration: 6000 });
        }
      }));
    } else this.deptList = [];
  }
  /**
   * 取得待沖抵資料（charge against）
   */
  getChargeAgainstTableData(check: boolean = false) {
    this.Service.Post(
      URLConst.GetDefferredData + `/${this.userInfo?.emplid}` + `/${this.headForm.controls.companyCode.value}`,
      null
    ).subscribe((res) => {
      this.chargeAgainstTableData = [];
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          res.body.data?.map((o) => {
            this.chargeAgainstTableData.push({
              companyCode: o.company,
              applicantName: o.cname,
              applicantId: o.cuser,
              payeeName: o.payeename,
              payeeId: o.payeeid,
              advanceFundRno: o.rno,
              digest: o.remark,
              appliedAmt: o.amount,
              notChargeAgainstAmt: o.actamt,
              openDays: o.opendays,
              delayTimes: o.delay,
              sceneCode: o.expcode,
              scenarioTypeName: this.commonSrv.resolveScenarioTypeName(o),
              file: o.file,
              disabled: false,
              senarioid: o.senarioid,
              currency: o.currency,
            });
          });
          if (this.chargeAgainstTableData.length > 0) {
            this.chargeAgainstTableData = [...this.chargeAgainstTableData];
            if (!this.headForm.controls.rno.value) {
              this.showChargeAgainstModal();
            }
          }
          if (check) {
            this.checkDetailAdvanceAmount();
          }
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
      this.isSpinning = false;
    });
  }
  /**
   * 顯示沖抵彈窗並處理選擇
   */
  showChargeAgainstModal(manualClick: boolean = false) {
    if (!this.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), {
        nzDuration: 6000,
      });
      return;
    }
    let rnoList = this.listTableData.map((o) => {
      return o.advanceRno;
    });
    this.chargeAgainstTableData.map((o) => {
      o.disabled =
        o.companyCode !== this.headForm.controls.companyCode.value ||
        rnoList.indexOf(o.advanceFundRno) !== -1;
    });
    this.chargeAgainstShowTableData = this.chargeAgainstTableData;
    this.selectedRno = null;
    if (this.chargeAgainstTableData.length > 0) {
      this.showChargeAgainst = true;
    } else {
      if (this.advanceRemindCompany.indexOf(this.headForm.controls.companyCode.value) !== -1 || manualClick) {
        this.message.info(this.translate.instant('no-advance-detail'));
      }
    }
  }
  /**
   * 選擇 RNO 後的處理
   */
  selectRnoOnChange(rno: string, value) {
    if (value) {
      if (rno != this.selectedRno) this.selectedRno = rno;
    } else {
      if (rno == this.selectedRno) this.selectedRno = null;
    }
  }
  /**
   * 新增沖抵項目
   */
  addChargeAgainstItem(): void {
    this.addloading = true;
    if (this.selectedRno == null) {
      this.message.error(this.translate.instant('select-one-item'), {
        nzDuration: 6000,
      });
      this.addloading = false;
      return;
    }
    let advanceFormData = this.chargeAgainstTableData.filter(
      (o) => o.advanceFundRno == this.selectedRno
    )[0];
    if (!!advanceFormData) {
      let sceneData = this.allSceneList.filter(
        (o) => o.senarioname == advanceFormData.scenarioTypeName && o.category === 'reimbursement'
      )[0];
      if (!sceneData) {
        this.message.error(this.translate.instant('tips.scene-not-existed'), {
          nzDuration: 6000,
        });
        this.addloading = false;
        return;
      }
      this.resetlistFormData(advanceFormData);
      this.attachList = advanceFormData.file.map((o) => {
        return {
          id: this.listForm.controls.id.value,
          uid: Guid.create().toString(),
          name: o.filename,
          filename: o.tofn,
          status: 'done',
          url: o.url,
          type: o.filetype,
          category: o.category,
          originFileObj: null,
        };
      });
      this.attachList.map(async (o) => {
        o.originFileObj = await this.commonSrv.getFileData(
          o.url,
          o.filename,
          o.type
        );
      });
      this.listForm.controls.attachList.setValue(this.attachList);
      this.listForm.controls.advanceRno.disable({ emitEvent: false });
      this.listForm.controls.scene.disable({ emitEvent: false });
      this.listForm.controls.digest.disable({ emitEvent: false });
    }
    this.showChargeAgainst = false;
    this.requirePaperInvoiceTips();
    this.sceneList = this.allSceneList.sort((a, b) => a.expensecode.localeCompare(b.expensecode));//.filter(x => x.category === 'reimbursement' || x.category === 'advance');
    this.showModal = true;
  }
  /**
   * 取得情境清單（Senario）
   */
  getSceneList(keyword: string = '') {
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }
    this.listForm.controls.scenarioid?.setValue(''); //清空报销情境ID
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioByExpenseCode,
      { Companycategory: this.headForm.controls.companyCode.value, Keyword: keyword || '' }
    ).subscribe(async (res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.allSceneList = res.body.data;
          if (this.listTableData.length > 0) {
            let sceneData = this.allSceneList.filter(
              (o) => o.id == this.listTableData[0].scene
            )[0];
            let res = await this.getSenarioById(sceneData?.id);
            let sceneExtra = res?.body.data;
            if (this.sceneExtraArr.filter(x => x.id === sceneExtra?.id).length === 0) {
              this.sceneExtraArr.push(sceneExtra);
            }
            if (!!sceneExtra) {
              if (sceneExtra.extraformcode == 0) {
                this.type = 'default';
                this.listTableColumn = ExpenseTableColumn;
              } else if (sceneExtra.extraformcode == 1) {
                this.type = 'overtimeMeal';
                this.listTableColumn = OvertimeMealExpenseTableColumn;
              } else {
                this.type = 'drive';
                this.getCarType();
                this.refreshDriveTableColumns();
              }
            } else
              this.message.error(this.translate.instant('tips-scene-invalid'), {
                nzDuration: 6000,
              });
          }
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }
  /**
   * 取得城市清單
   */
  getCityList() {
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCityList,
      { company: this.headForm.controls.companyCode.value }
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.cityList = res.body.data;
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }
  /**
   * 取得車型清單
   */
  getCarType() {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCarTypeList,
      { company: this.headForm.controls.companyCode.value }
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.carTypeList = res.body.data;
          if (this.listTableData.length > 0) {
            this.listTableData
              .filter((o) => o.carTypeName == null)
              .map((o) => {
                o.carTypeName = this.carTypeList.filter(
                  (f) => f.type == o.carType
                )[0]?.name;
              });
          }
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }
  /**
   * 取得幣別清單
   */
  getCurrency() {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.GetCurrencyList,
      null
    ).subscribe((res) => {
      if (res && res.status === 200) {
        this.currList = res.body.map((item) => item.currency);
      } else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }
  /**
   * 計算超時餐費
   */
  getOverMealExpenseAmt() {
    if (this.isSaveLoading) return;
    if (
      this.listForm.controls.startingTime.value >
      this.listForm.controls.backTime.value
    ) {
      this.message.error(
        this.translate.instant('tips.starttime-later-than-backtime'),
        { nzDuration: 6000 }
      );
      if (!!this.listForm.controls.curr.value)
        this.listForm.controls.curr.reset();
      if (!!this.listForm.controls.expenseAmt.value)
        this.listForm.controls.expenseAmt.reset();
      return;
    }
    let gotimeDate = format(
      this.listForm.controls.startingTime.value,
      'yyyy-MM-dd'
    );
    let gotimespan = format(
      this.listForm.controls.startingTime.value,
      'HH:mm:ss'
    );
    let gotime = gotimeDate + 'T' + gotimespan;
    let backtimeDate = format(
      this.listForm.controls.backTime.value,
      'yyyy-MM-dd'
    );
    let backtimespan = format(
      this.listForm.controls.backTime.value,
      'HH:mm:ss'
    );
    let backtime = backtimeDate + 'T' + backtimespan;
    let param = {
      city: this.listForm.controls.cityOnBusiness.value,
      gotime: gotime,
      backtime: backtime,
      company: this.headForm.controls.companyCode.value,
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.GetOverMealExpenseAmt,
      param
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.listForm.controls.curr.setValue(res.body.data.currency);
          this.listForm.controls.expenseAmt.setValue(res.body.data.amount);
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }

  ////////带选择框表
  checked = false;
  addloading = false;
  editloading = false;
  deleteloading = false;
  indeterminate = false;
  listOfCurrentPageData: GeneralExpenseInfo[] = [];
  setOfCheckedId = new Set<number>();
  /**
 * 處理明細表格勾選邏輯
 */
  updateCheckedSet(id: number, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(id);
    } else {
      this.setOfCheckedId.delete(id);
    }
  }
  // 當前頁面資料變更
  onCurrentPageDataChange(listOfCurrentPageData: GeneralExpenseInfo[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }
  // 刷新勾選狀態
  refreshCheckedStatus(): void {
    const listOfEnabledData = this.listOfCurrentPageData.filter(
      ({ disabled }) => !disabled
    );
    this.checked = listOfEnabledData.every(({ id }) =>
      this.setOfCheckedId.has(id)
    );
    this.indeterminate =
      listOfEnabledData.some(({ id }) => this.setOfCheckedId.has(id)) &&
      !this.checked;
  }
  // 單選
  onItemChecked(id: number, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
  }
  // 全選
  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData
      .filter(({ disabled }) => !disabled)
      .forEach(({ id }) => this.updateCheckedSet(id, checked));
    this.refreshCheckedStatus();
  }
  /**
   * 重設新增明細表單
   */
  async resetlistFormData(customData: any = null) {
    this.keyId++;
    this.expname = '';
    this.attribDeptListControl.map((o) => {
      this.listForm.removeControl(o.deptIdControl);
      this.listForm.removeControl(o.percentControl);
    });
    this.attribDeptListControl = [];
    this.handleDeptAdd();
    this.sceneKeyword = '';
    let deptId = null;
    await this.getDeptList(this.costdeptid);
    deptId = this.costdeptid;
    if (!!customData) {
      let advanceFormData = this.chargeAgainstTableData.filter(
        (o) => o.advanceFundRno == this.selectedRno
      )[0];
      let sceneData = this.allSceneList.filter(
        (o) => o.senarioname == advanceFormData.scenarioTypeName && o.category === 'reimbursement'
      )[0];
      this.listForm.reset({
        attrib_dept0: deptId,
        attrib_percent0: 100,
        id: this.keyId,
        curr: this.curr,
        advanceRno: this.selectedRno,
        advanceAmount: null, // 預支金金額將在 setListTableData() 中計算
        advanceCurrency: null, // 預支金幣別將在 setListTableData() 中設置
        scene: sceneData.id,
        senarioid: sceneData?.id,
        digest: customData.digest,
        attribDeptList: [],
        attachList: [],
        fileList: [],
        invoiceDetailList: [],
        disabled: false,
      });
    } else {
      this.listForm.reset({
        attrib_dept0: deptId,
        attrib_percent0: 100,
        id: this.keyId,
        curr: this.curr,
        advanceAmount: null,
        advanceCurrency: null,
        attribDeptList: [],
        attachList: [],
        fileList: [],
        invoiceDetailList: [],
        disabled: false,
      });
    }
    this.setDetailTableShowData();
    this.isAllUpload = true;
    this.canUpload = false;
    this.fileList = [];
    this.attachList = [];
    this.totalInvoiceDetailList = [];
    if (this.listTableData.length > 0) {
      this.listTableData
        .map((o) => {
          return o.invoiceDetailList;
        })
        .forEach(
          (o) =>
          (this.totalInvoiceDetailList =
            this.totalInvoiceDetailList.concat(o))
        );
    }
  }
  /**
   * 新增明細（彈窗）
   */
  addItem(): void {
    this.addloading = true;
    if (!this.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), {
        nzDuration: 6000,
      });
      this.addloading = false;
      return;
    }
    this.resetlistFormData();
    this.listForm.controls.advanceRno.enable({ emitEvent: false });
    this.listForm.controls.scene.enable({ emitEvent: false });
    this.listForm.controls.digest.enable({ emitEvent: false });
    this.selectedRno = null;
    this.requirePaperInvoiceTips();

    // 判斷是顯示英里
    this.commonSrv.CheckAppconfigByCompany('use_mile', this.headForm.controls.companyCode.value).subscribe((result) => {
      this.useMile = result;
      if (this.type === 'drive') {
        this.refreshDriveTableColumns();
      }
    });

    let deptIdList: string[] = [];
    this.deptList.map((o) => {
      deptIdList.push(o.split(' : ')[0])
    });
    this.attribDeptListControl.map((o) => {
      if (deptIdList.indexOf(this.listForm.get(o.deptIdControl).value) === -1) {
        this.listForm.get(o.deptIdControl).setValue(null);
      }
    });

    this.sceneList = this.allSceneList.filter(x => x.category === 'reimbursement' && x.extraformcode != 3).sort((a, b) => a.expensecode.localeCompare(b.expensecode));
    this.showModal = true;
  }
  // 查看發票明細
  checkInvoiceDetail(id: number): void {
    if (this.listTableData.filter((o) => o.id == id).length > 0) {
      let rowData = this.listTableData.filter((o) => o.id == id);
      rowData[0].invoiceDetailList.forEach(item => {
        item.scenarioTypeName = rowData[0].scenarioTypeName;
      });
      setTimeout(() => {
        rowData[0].invoiceDetailList.forEach(item => {
          item.scenarioTypeName = rowData[0].scenarioTypeName;
        });
        this.fileList = rowData[0].invoiceDetailList;
        this.showPicList = true;
      });
    }
  }
  // 查看附件明細
  checkAttachDetail(id: number): void {
    const matchedDetail = this.listTableData.find((o) => o.id === id);
    if (matchedDetail && matchedDetail.attachList && matchedDetail.attachList.length > 0) {
      this.attachList = matchedDetail.attachList;
    } else {
      this.attachList = [];
    }
  }
  /**
   * 編輯指定列
   */
  editRow(id: number): void {
    this.editloading = true;
    let rowFormData = this.listTableData.filter((d) => d.id == id)[0];
    if (rowFormData != null) {

      // 清空attribController 并根据list数据重新添加
      this.attribDeptListControl.map((o) => {
        this.listForm.removeControl(o.deptIdControl);
        this.listForm.removeControl(o.percentControl);
      });
      this.attribDeptListControl = [];
      let idx = 0;
      rowFormData.attribDeptList.map((o) => {
        this.handleDeptAdd(idx);
        rowFormData[`attrib_dept${idx}`] = o.deptId;
        rowFormData[`attrib_percent${idx}`] = o.percent;
        this.deptList.push(o.deptId);
        idx++;
      });
      this.totalInvoiceDetailList = [];
      if (this.listTableData.length > 0) {
        this.listTableData
          .map((o) => {
            return o.invoiceDetailList;
          })
          .forEach(
            (i) =>
            (this.totalInvoiceDetailList =
              this.totalInvoiceDetailList.concat(i))
          );
      }
      this.listForm.reset(rowFormData);
      this.listForm.controls.startingTime.setValue(
        new Date(
          rowFormData.startingTime == null
            ? null
            : new Date().toLocaleDateString() + ' ' + rowFormData.startingTime
        )
      );
      this.listForm.controls.backTime.setValue(
        new Date(
          rowFormData.backTime == null
            ? null
            : new Date().toLocaleDateString() + ' ' + rowFormData.backTime
        )
      );
      this.setDetailTableShowData();
      this.fileList = rowFormData.fileList;
      this.attachList = rowFormData.attachList;

      this.canUpload = false;
      this.requirePaperInvoiceTips();
      this.sceneList = [];
      this.sceneList = this.allSceneList.filter(x => x.category === 'reimbursement').sort((a, b) => a.expensecode.localeCompare(b.expensecode));
      let sceneData = this.allSceneList.find(x => x.id === rowFormData.scene);
      if (sceneData.category === 'advance') {
        this.listForm.controls.scene.disable({ emitEvent: false });
        this.sceneList.push(sceneData);
      } else {
        this.listForm.controls.scene.enable({ emitEvent: false });
      }
      this.showModal = true;
    }
    this.editloading = false;
  }

  /**
   * WHQ文件上傳提示去重
   */
  deduplication(): void {
    this.attachmentNoticeForWHQList = this.attachmentNoticeForWHQListTemp.filter(
      (item, index, self) =>
        self.findIndex(t => t[1] === item[1]) === index
    );
  }
  /**
   * 刪除指定列
   */
  deleteRow(id: number = -1): void {
    this.deleteloading = true;
    if (id == -1) {
      //多选操作
      this.listTableData = this.listTableData.filter(
        (d) => !this.setOfCheckedId.has(d.id)
      );
      this.setOfCheckedId.clear();
    } else {
      this.listTableData = this.listTableData.filter((d) => d.id != id);
      this.setOfCheckedId.delete(id);
    }
    // 上傳附件提示依明細 id 綁定刪除明細後須一併移除對應提示（含批次刪除）
    if (this.selectedArea === ERSConstants.Area.TW) {
      const validDetailIds = new Set(this.listTableData.map((d) => d.id));
      this.attachmentNoticeForWHQListTemp = this.attachmentNoticeForWHQListTemp.filter(
        (item) => validDetailIds.has(item[0])
      );
      this.deduplication();
    }
    // 重新編排 seq 順序並同步檔案和發票
    let totalFileList: any[] = [];
    let totalAttachList: any[] = [];
    let totalInvoiceList: any[] = [];
    this.listTableData.forEach(detail => {
      totalFileList = totalFileList.concat(detail.fileList || []);
      totalAttachList = totalAttachList.concat(detail.attachList || []);
      totalInvoiceList = totalInvoiceList.concat(detail.invoiceDetailList || []);
    });
    const allFileList = totalFileList.concat(totalAttachList);
    this.commonSrv.reorderSeq('seq', this.listTableData, allFileList, totalInvoiceList);
    //*費用情景若設定需繳交紙本附件，則提示「需繳交紙本附件」
    this.requirePaperAttach = false;
    this.requiresattachment = false;
    this.listTableData.forEach(async (o) => {
      let scene = o.scenarioTypeName;
      let sceneInfo = this.allSceneList.filter((s) => s.senarioname === scene)[0];
      if (!sceneInfo) {
        sceneInfo = this.advanceSceneList.filter((o) => o.senarioname == scene)[0];
      }
      let res = await this.getSenarioById(sceneInfo?.id);
      let sceneExtra = res?.body.data;
      if (this.sceneExtraArr.filter(x => x.id === sceneExtra?.id).length === 0) {
        this.sceneExtraArr.push(sceneExtra);
      }
      if (sceneExtra?.requiresattachment) {
        this.requiresattachment = true;
      }
      if (sceneExtra?.requirespaperattachment) {
        if (sceneExtra.invtypecode?.split(',').includes('INV014')) {
          this.requirePaperAttach = false;
        } else {
          this.requirePaperAttach = true;
        }
        return;
      }
    });
    this.setStatistic();
    this.deleteloading = false;
  }
  /**
   * 設定 listForm 的欄位驗證器
   */
  setValidatorOfListForm(): void {
    let fileRequired = this.listForm.controls.invoiceDetailList.validator != null;
    let attachRequired = this.listForm.controls.attachList.validator != null;
    Object.values(this.listForm.controls).forEach((control) => {
      control.clearValidators();
      control.updateValueAndValidity({ onlySelf: true });
    });
    let exceptList = [
      'exchangeRate',
      'toLocalAmt',
      'attribDept',
      'scenarioTypeName',
      'carTypeName',
      'percent',
      'advanceRno',
      'advanceAmount',
      'selfTaxAmt',
      'actualAmt',
      'remarks',
    ];
    let columnsList = this.listTableColumn
      .filter((o) => exceptList.indexOf(o.columnKey) == -1)
      .map((o) => o.columnKey);
    columnsList.push('scene');
    if (this.type == 'drive') {
      columnsList.push('carType');
    }
    if (fileRequired) {
      columnsList.push('invoiceDetailList');
    }
    if (attachRequired) {
      columnsList.push('attachList');
    }
    columnsList.map((o) => {
      if (o == 'feeDate') {
        this.listForm.get(o)!.setValidators(this.dateValidator);
      } else {
        this.listForm.get(o)!.setValidators(Validators.required);
      }
      this.listForm.get(o)!.markAsDirty();
      this.listForm.get(o)!.updateValueAndValidity();
    });
  }
  /**
   * 處理確認按鈕（Ok）
   */
  async handleOk() {
    this.isSpinning = true;
    this.isSaveLoading = true;
    // 新增校驗：WTX公司+现金+金额>100禁止新增
    const company = this.headForm?.controls?.companyCode?.value;
    const payWay = this.headForm?.controls?.paymentWay?.value;
    const validamount = this.listForm?.controls?.expenseAmt?.value;

    const exchangeRate = this.exchangeRate || 1;
    const validbaseAmt = validamount * exchangeRate;
    if (company === 'WTX' && payWay === '8' && validbaseAmt > 100) {
      this.message.error(this.translate.instant('WTX-cash-payment-limit'), { nzDuration: 6000 });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    if (this.selectedArea === ERSConstants.Area.TW) {
      if (this.listForm.controls.invoiceDetailList.value.length > 1) {
        this.message.error(this.translate.instant('only-select-one-invoice'), {
          nzDuration: 6000,
        });
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }
    }
    if ((this.listForm.controls.digest.value || '').length > 38) {
      this.message.error(this.translate.instant('digestLimitedTips'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }


    //check invoice curr and expense curr
    let sameCurr = true;
    this.listForm.controls.invoiceDetailList.value?.forEach(element => {
      if (element.curr !== this.listForm.controls.curr.value) {
        sameCurr = false;
        return;
      }
    });
    if (!sameCurr) {
      this.message.error(this.translate.instant('curr-inconsistent2'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    let sceneInfo = this.allSceneList?.find(s => s.id === this.listForm.controls.scene.value);
    let res = await this.getSenarioById(sceneInfo?.id);
    let sceneExtra = res?.body.data;
    let sameInvType = true;
    this.listForm.controls.invoiceDetailList.value?.forEach(element => {
      //异常发票不需要检查发票类型
      if (sceneExtra?.invtypecode && !element.expdesc) {
        let invtypecodeLs = sceneInfo.invtypecode.split(',');
        if (invtypecodeLs.indexOf(element.invtypecode) === -1) {
          sameInvType = false;
          return;
        }
      }
    });
    if (!sameInvType) {
      this.message.error(this.translate.instant('different_invoice_type'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }


    if (this.selectedArea === ERSConstants.Area.TW) {
      if (!sceneExtra?.isvatdeductable) {
        this.listForm.controls.invoiceDetailList.value.forEach(o => {
          o.amount = o.oamount;//税后金额清空
          o.taxamount = 0;//税额清空
        });
      } else {
        let incomeTaxRate = this.companyList.find(x => x.companyCategory === this.headForm.controls.companyCode.value)?.incomeTaxRate;
        if (incomeTaxRate && incomeTaxRate > 0) {
          this.listForm.controls.invoiceDetailList.value.forEach(o => {
            let selectedInv = this.selectedInvs.find(s => s.id === o.id);
            o.amount = Math.round((selectedInv?.oamount / (1 + incomeTaxRate)));
            o.taxamount = selectedInv?.oamount - o.amount;
          });
        }
      }
    }

    if (this.canUpload) {
      this.message.error(this.translate.instant('not-complete-upload'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    if (this.fileList.filter((o) => !o.upload).length > 0) {
      this.message.error(this.translate.instant('upload-invoice-required'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    if (this.type == 'drive') {
      let checkStartPlaceOK = true;
      this.listForm.controls.invoiceDetailList.value.forEach(e => {
        if (e.startingPlace && e.startingPlace !== this.listForm.controls.startingPlace.value) {
          checkStartPlaceOK = false;
        }
      });
      if (!checkStartPlaceOK) {
        this.message.error(this.translate.instant('tips.startplace-not-same'), {
          nzDuration: 6000,
        });
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }
    }
    this.listForm.controls.fileList.setValue(this.fileList);
    this.setValidatorOfListForm(); // 设置验证逻辑
    if (!this.listForm.valid) {
      Object.values(this.listForm.controls).forEach((control) => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('fill-in-form'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    let checkDept = true
    this.attribDeptListControl.map((o) => {
      if (!this.listForm.get(o.deptIdControl).value) {
        checkDept = false;
        return;
      }
    });
    if (!checkDept) {
      this.message.error(this.translate.instant('fill-in-form'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    if (
      this.listForm.controls.startingTime.value >
      this.listForm.controls.backTime.value
    ) {
      this.message.error(
        this.translate.instant('tips.starttime-later-than-backtime'),
        { nzDuration: 6000 }
      );
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    let percent = 0;
    this.attribDeptListControl.map((o) => {
      percent += this.listForm.get(o.percentControl).value;
    });
    if (percent != 100) {
      this.message.error(this.translate.instant('tips.percent-not-full'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    let amount = this.listForm.controls.expenseAmt.value;
    if (amount == 0) {
      this.message.error(this.translate.instant('amount-zero-error'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    let totalExAmount = 0;
    let invoiceExAmount = 0;
    let idx = 0; // 排序文件-item

    this.listForm.controls.fileList.value.map((o) => {
      o.index = null;
    });
    let detailTableData = this.listForm.controls.invoiceDetailList.value;
    detailTableData.map((o) => {
      o.index = ++idx;
      if (o.disabled) {
        invoiceExAmount += Number(o.oamount);
        totalExAmount += Number(o.oamount);
        const matchedFile = this.listForm.controls.fileList.value.find(
          (f) => o.uid == f.uid
        );
        if (matchedFile) matchedFile.index = idx;
      } else totalExAmount += Number(o.amount);
    });
    this.listForm.controls.fileList.value
      .filter((o) => o.index == null)
      .map((o) => {
        o.index = ++idx;
      });
    idx = 1;
    this.listForm.controls.attachList.value.map((o) => {
      o.index = idx++;
      o.category = sceneInfo?.attachmentname

    });

    // 檢測 附件&佐證文件 是否有資料
    if (this.requiresattachment) {
      const selectedCompany = this.companyList.find(company => company.company === this.headForm.controls.companyCode.value);
      // 若公司地區為 MX 或 TW 忽略
      if (![ERSConstants.Area.MX, ERSConstants.Area.TW].includes(selectedCompany?.area)) {
        // 檢查附件是否有資料
        const attachList = this.listForm.controls.attachList.value;
        if (!attachList?.length) {
          this.message.error(this.translate.instant('required-for-attachment'), {
            nzDuration: 6000,
          });
          this.isSpinning = false;
          this.isSaveLoading = false;
          return;
        }
      }
    }

    if (invoiceExAmount > 0) {
      if (
        Number(Number(totalExAmount).toFixed(2)) <
        Number(Number(amount).toFixed(2))
      ) {
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('amount-error-ex-ap'),
            amount.toLocaleString(),
            totalExAmount.toLocaleString()
          ),
          { nzDuration: 6000 }
        );
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }
    } else if (
      totalExAmount != 0 &&
      Number(Number(totalExAmount).toFixed(2)) !=
      Number(Number(amount).toFixed(2))
    ) {
      this.message.error(
        this.commonSrv.FormatString(
          this.translate.instant('amount-not-equal-ex-ap'),
          totalExAmount.toLocaleString(),
          amount.toLocaleString()
        ),
        { nzDuration: 6000 }
      );
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    if (this.listForm.controls.remarks.value?.length > 1000) {
      this.message.error(
        this.translate.instant('remarksLimit1000'),
        { nzDuration: 6000 }
      );
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    this.setListTableData();
  }
  // 關閉提示
  handleVcfTipClose() {
    this.isSaveLoading = false;
    this.isSpinning = false;
    this.vcfTipModel = false;
  }
  /** 取消按鈕 */
  setListTableData(): void {
    let amount = this.listForm.controls.expenseAmt.value;
    this.listForm.controls.exchangeRate.setValue(this.exchangeRate);
    const toLocalRaw = amount * this.exchangeRate;
    // TW 地區：折算本位幣四捨五入到整數；非 TW 保留兩位小數
    const toLocalAmtValue = this.selectedArea === 'TW'
      ? Math.round(toLocalRaw)
      : Number(toLocalRaw.toFixed(2));
    this.listForm.controls.toLocalAmt.setValue(toLocalAmtValue);
    // 转换日期
    let feeType = typeof this.listForm.controls.feeDate.value;
    if (this.listForm.controls.feeDate.value != null && feeType != 'string') {
      let feeDate =
        this.listForm.controls.feeDate.value == null
          ? null
          : format(this.listForm.controls.feeDate.value, 'yyyy/MM/dd');
      this.listForm.controls.feeDate.setValue(feeDate);
    }
    let rowId = this.listForm.controls.id.value;
    const existingItem = this.listTableData.find(o => o.id === rowId);

    this.listTableData = this.listTableData.filter((o) => o.id != rowId);
    let data = this.listForm.getRawValue();
    const sceneDataForRow = this.allSceneList.find((x) => x.id === data.scene);
    data.scenarioTypeName = sceneDataForRow?.senarioname ?? data.scenarioTypeName;

    // 新增設置 seq；編輯，保留原有 seq
    if (!existingItem) {
      // 新增
      data['seq'] = this.listTableData.length + 1;
    } else {
      // 編輯
      data['seq'] = existingItem.seq || this.listTableData.length + 1;
    }


    if (
      !!this.listForm.controls.startingTime.value &&
      !!this.listForm.controls.backTime.value
    ) {
      // 转换时间格式-timepick组件不允许赋值为string类型
      data.startingTime = format(
        this.listForm.controls.startingTime.value,
        'HH:mm'
      );
      data.backTime = format(this.listForm.controls.backTime.value, 'HH:mm');
    }

    if (!!this.listForm.controls.carType.value) {
      let carTypeName = this.carTypeList.filter(
        (o) => o.type == this.listForm.controls.carType.value
      )[0].name;
      data.carTypeName = carTypeName;
    }
    // 计算amount2
    let selfAmt = 0;
    data.invoiceDetailList
      .forEach((f) => {
        const rawTaxLoss = f.expdesc ? Number((f.amount * this.taxRate).toFixed(2)) : 0;
        if (f.affordPartyValue == 'self') {
          let currentTaxLoss = rawTaxLoss;
          const invoiceTotal = Number(f.oamount ?? 0);
          const expenseAmt = Number(data.expenseAmt ?? 0);
          const documentCurrency = data.curr || f.curr;
          // 單張發票部分報銷時，cash_detail.amount 扣除的 taxloss 要先依報銷比例縮減
          if ((data.invoiceDetailList?.length ?? 0) === 1 && invoiceTotal > 0) {
            currentTaxLoss = new Decimal(expenseAmt)
              .times(rawTaxLoss)
              .div(invoiceTotal)
              .toDecimalPlaces(
                this.formatService.isNTDOrVND(documentCurrency) ? 0 : 2,
                Decimal.ROUND_HALF_UP
              )
              .toNumber();
          }

          selfAmt += this.formatService.roundMoneyByCurrency(
            currentTaxLoss * Number(this.exchangeRate || 1),
            this.curr,
          );
        }
        f.taxloss = rawTaxLoss;
        f.taxLoss = f.taxloss;
      });
    data['selfTaxAmt'] = this.formatService.roundMoneyByCurrency(selfAmt, this.curr);
    data.toLocalAmt = data.expenseAmt * this.exchangeRate;
    let actualAmt = data.toLocalAmt - selfAmt;

    // 使用 decimal.js 精準計算並設置預支金金額和幣別
    if (!!data.advanceRno) {
      const advanceData = this.chargeAgainstTableData.filter(
        (f) => f.advanceFundRno == data.advanceRno
      )[0];

      const notChargeAmtDec = new Decimal(advanceData?.notChargeAgainstAmt ?? 0);
      let actualAmtDec = new Decimal(actualAmt ?? 0);

      // 計算該明細使用的預支金金額：取實報金額與未沖賬金額的較小值
      const advanceAmountDec = Decimal.min(actualAmtDec, notChargeAmtDec);
      data['advanceAmount'] = Number(advanceAmountDec.toFixed(2));
      data['advanceCurrency'] = advanceData?.currency || null;

      // 扣減未沖賬金額後的實報金額，且不小於 0
      actualAmtDec = actualAmtDec.minus(notChargeAmtDec);
      if (actualAmtDec.isNegative()) {
        actualAmtDec = new Decimal(0);
      }
      actualAmt = actualAmtDec.toNumber();
    } else {
      data['advanceAmount'] = null;
      data['advanceCurrency'] = null;
    }
    data['actualAmt'] = Number(actualAmt.toFixed(2));
    // 編輯/新增時寫入明細稅額與不含稅金額（僅編輯會重算；此為使用者確認當下之計算）
    data['taxexpense'] = this.getDetailTaxAmount(data);
    data['exclusiveTaxAmt'] = this.getDetailPriceExcludingTax(data);
    // 送後端的 taxexpense 要用比例後的版本，避免部分請款時出現負值或與 DB 不一致
    const persistedTaxExpense = this.getPersistedDetailTaxAmount(data, data['exclusiveTaxAmt']);
    // 部門分攤除了票面稅額，也要同步帶本位幣稅額，讓後端不需要再自行重算
    const persistedBaseTaxExpense = this.formatService.roundMoneyByCurrency(
      Number(persistedTaxExpense ?? 0) * Number(this.exchangeRate ?? 1),
      this.curr,
    );
    const detailTaxLossTotals = this.getDetailTaxLossTotals(
      data.invoiceDetailList,
      Number(data.expenseAmt ?? 0),
      Number(this.exchangeRate ?? 1),
      data.curr,
      this.curr,
    );
    const deptAllocation = this.buildDeptAllocationFromControls(
      Number(data.expenseAmt ?? 0),
      data.curr,
      Number(data.toLocalAmt ?? 0),
      this.curr,
      Number(persistedTaxExpense ?? 0),
      Number(persistedBaseTaxExpense ?? 0),
      Number(detailTaxLossTotals.taxLoss ?? 0),
      Number(detailTaxLossTotals.baseTaxLoss ?? 0),
    );
    data.attribDeptList = deptAllocation.attribDeptList;
    data.attribDept = deptAllocation.attribDept;
    this.listForm.controls.attribDeptList.setValue(deptAllocation.attribDeptList);
    this.listForm.controls.attribDept.setValue(deptAllocation.attribDept);

    //VN单据根据多张发票拆line显示
    if (this.CompanysCanExpandByInvoices?.indexOf(this.headForm.controls.companyCode.value) > -1) {
      if (data.invoiceDetailList?.length > 1) {
        let id = data.id;
        let seq = data.seq;
        let expenseAmt = data.expenseAmt;
        let advanceData: any;
        let notChargeAmtDec: number;
        if (!!data.advanceRno) {
          advanceData = this.chargeAgainstTableData.filter(
            (f) => f.advanceFundRno == data.advanceRno
          )[0];
          notChargeAmtDec = advanceData?.notChargeAgainstAmt ?? 0;
        }
        data.invoiceDetailList.forEach(item => {
          // 克隆 data 对象，避免引用问题
          let newData = { ...data };
          let newInv = { ...item }
          // 将当前 item 赋值回 invoiceDetailList

          newData.id = id;
          newData.seq = seq;
          newInv.seq = seq;
          newInv.id = id;
          newData.invoiceDetailList = [newInv];
          newData.attachList.forEach(x => {
            x.seq = newData.seq;
            x.id = newData.id;
          });
          id++;
          seq++;
          newData.expenseAmt = expenseAmt >= item.amount ? item.amount : expenseAmt;
          newData.toLocalAmt = newData.expenseAmt * this.exchangeRate;
          newData['actualAmt'] = Number(newData.expenseAmt.toFixed(2));
          // 編輯/新增時寫入明細稅額與不含稅金額（僅編輯會重算；此為使用者確認當下之計算）
          newData['taxexpense'] = this.getDetailTaxAmount(newData);
          newData['exclusiveTaxAmt'] = newData.expenseAmt;
          // 拆單後每一筆都要重新依自己的申請金額比例計算存檔稅額
          const splitPersistedTaxExpense = this.getPersistedDetailTaxAmount(newData, newData['exclusiveTaxAmt']);
          const splitPersistedBaseTaxExpense = this.formatService.roundMoneyByCurrency(
            Number(splitPersistedTaxExpense ?? 0) * Number(this.exchangeRate ?? 1),
            this.curr,
          );
          const splitTaxLossTotals = this.getDetailTaxLossTotals(
            newData.invoiceDetailList,
            Number(newData.expenseAmt ?? 0),
            Number(this.exchangeRate ?? 1),
            newData.curr,
            this.curr,
          );
          expenseAmt = (expenseAmt - item.amount) > 0 ? (expenseAmt - item.amount) : 0;
          newData.feeDate = item.invdate ? item.invdate : newData.feeDate;

          if (advanceData) {
            let actualAmtDec = newData.actualAmt ?? 0;
            // 計算該明細使用的預支金金額：取實報金額與未沖賬金額的較小值
            const advanceAmountDec = actualAmtDec > notChargeAmtDec ? notChargeAmtDec : actualAmtDec;
            newData['advanceAmount'] = Number(advanceAmountDec.toFixed(2));
            newData['advanceCurrency'] = advanceData?.currency || null;
            notChargeAmtDec = (notChargeAmtDec - actualAmtDec) > 0 ? (notChargeAmtDec - actualAmtDec) : 0;
          }
          const splitDeptAllocation = this.buildDeptAllocationFromControls(
            Number(newData.expenseAmt ?? 0),
            newData.curr,
            Number(newData.toLocalAmt ?? 0),
            this.curr,
            Number(splitPersistedTaxExpense ?? 0),
            Number(splitPersistedBaseTaxExpense ?? 0),
            Number(splitTaxLossTotals.taxLoss ?? 0),
            Number(splitTaxLossTotals.baseTaxLoss ?? 0),
          );
          newData.attribDeptList = splitDeptAllocation.attribDeptList;
          newData.attribDept = splitDeptAllocation.attribDept;
          this.attribDeptListControl.map((o) => {
            // 清掉多余属性-避免编辑赋值时产生误差数据覆盖
            delete data[o.deptIdControl];
            delete data[o.percentControl];
          });


          // 将新的 data 推入 this.listTableData
          this.listTableData.push(newData);
        });
      } else {
        this.listTableData.push(data);
      }
    } else {
      this.listTableData.push(data);
    }
    this.attribDeptListControl.map((o) => {
      // 清掉多余属性-避免编辑赋值时产生误差数据覆盖
      delete data[o.deptIdControl];
      delete data[o.percentControl];
    });
    console.log('this.listTableData', this.listTableData)
    //检查明细报销金额是0的提示
    if (this.listTableData.filter(x => x.expenseAmt === 0).length > 0) {
      this.message.warning(this.translate.instant('InvalidExpenseAmt'), {
        nzDuration: 6000,
      });
    }

    // 重新編排 seq 順序並同步檔案和發票
    let totalFileList: any[] = [];
    let totalAttachList: any[] = [];
    let totalInvoiceList: any[] = [];
    this.listTableData.forEach(detail => {
      totalFileList = totalFileList.concat(detail.fileList || []);
      totalAttachList = totalAttachList.concat(detail.attachList || []);
      totalInvoiceList = totalInvoiceList.concat(detail.invoiceDetailList || []);
    });
    const allFileList = totalFileList.concat(totalAttachList);
    this.commonSrv.reorderSeq('seq', this.listTableData, allFileList, totalInvoiceList);
    this.listTableData = [...this.listTableData];
    //*費用情景若設定需繳交紙本附件，則提示「需繳交紙本附件」
    this.requirePaperAttach = false;
    this.requiresattachment = false;
    this.listTableData.forEach(async (o) => {
      let scene = o.scene;
      let sceneInfo = this.allSceneList.filter((s) => s.id === scene)[0];
      if (sceneInfo?.requiresattachment) {
        this.requiresattachment = true;
      }
      if (sceneInfo?.requirespaperattachment) {
        if (sceneInfo.invtypecode?.split(',').includes('INV014')) {
          this.requirePaperAttach = false;
        } else {
          this.requirePaperAttach = true;
        }
        return;
      }
      if (!sceneInfo) {
        sceneInfo = this.advanceSceneList.filter((o) => o.senarioname === scene)[0];
      }
      let res = await this.getSenarioById(sceneInfo?.id);
      let sceneExtra = res?.body.data;
      if (this.sceneExtraArr.filter(x => x.id === sceneExtra?.id).length === 0) {
        this.sceneExtraArr.push(sceneExtra);
      }
      if (sceneExtra?.requiresattachment) {
        this.requiresattachment = true;
        return;
      }
    });

    //WHQ上传附件提示特殊逻辑，选择报销情景时，上传附件提示会在外部显示，将选择的报销情景對應上傳附件提示添加到attachmentNoticeForWHQListTemp里,并绑定表格row的ID
    if (this.selectedArea === ERSConstants.Area.TW) {
      if (this.attachmentNoticeForWHQ != null && this.attachmentNoticeForWHQ != undefined && this.attachmentNoticeForWHQ != '') {

        // 检查并删除重复的 id 值，用于编辑功能
        this.attachmentNoticeForWHQListTemp = this.attachmentNoticeForWHQListTemp.filter(
          (item) => item[0] !== this.listForm.controls.id.value
        );

        this.attachmentNoticeForWHQListTemp.push(
          [this.listForm.controls.id.value, this.attachmentNoticeForWHQ]
        );
      }
      //去重后顯示
      this.deduplication();
      //重置报销情景對應上传附件提示
      this.attachmentNoticeForWHQ = '';
    }

    this.setStatistic();
    this.showModal = false;
    this.isSaveLoading = false;
    this.addloading = false;
    this.editloading = false;
    this.isSpinning = false;
  }
  /**
   * 設置統計數據
   */
  setStatistic(): void {
    let appliedTotal = 0;
    let selfTax = 0;
    let actualTotal = 0;
    if (this.listTableData.length > 0) {
      this.headForm.controls.emplid.disable({ emitEvent: false });
      this.headForm.controls.selectedUser.disable({ emitEvent: false });
      this.headForm.controls.companyCode.disable({ emitEvent: false });
    } else {
      this.headForm.controls.emplid.enable({ emitEvent: false });
      this.headForm.controls.selectedUser.enable({ emitEvent: false });
      this.headForm.controls.companyCode.enable({ emitEvent: false });
      this.type = null;
    }
    let totalDetailTableData = [];
    if (this.type == 'overtimeMeal' || this.type == 'drive') {
      this.listTableData.map((o) => {
        appliedTotal += this.formatService.roundMoneyByCurrency(Number(o.toLocalAmt), this.curr);//Number(o.toLocalAmt);
        totalDetailTableData = totalDetailTableData.concat(o.invoiceDetailList);
        actualTotal += o.toLocalAmt;
      });
    } else {
      this.listTableData.map((o) => {
        let sceneInfo = this.allSceneList.filter((s) => s.id === o.scene)[0];
        //碰到折让单时从总金额扣减
        if (sceneInfo.expensecode === 'EXP56') {
          appliedTotal = appliedTotal - this.formatService.roundMoneyByCurrency(Number(o.toLocalAmt), this.curr);//Number(o.toLocalAmt);
        } else {
          appliedTotal += this.formatService.roundMoneyByCurrency(Number(o.toLocalAmt), this.curr);//Number(o.toLocalAmt);
        }
        o.invoiceDetailList.map((e) => {
          e.expenseAmt = o.expenseAmt;
          if (!o.disabled) {
            const toLocalTaxLossRaw = (e.taxLoss || 0) * (o.exchangeRate || this.exchangeRate || 1);

            // 如果是台幣四捨五入整數
            e.toLocalTaxLoss = /^(NTD)$/i.test(this.curr || '')
              ? Math.round(toLocalTaxLossRaw)
              : Number(toLocalTaxLossRaw.toFixed(2));
            const baseCurrencyTaxLoss = e.toLocalTaxLoss;
            e.exTips = e.expdesc ? this.commonSrv.FormatString(
              this.translate.instant('manual-exception-warning-sample'),
              e.invoiceNo == null ? this.translate.instant('null') : e.invoiceNo,
              e.oamount.toLocaleString(),
              o.curr,
              e.expdesc,
              baseCurrencyTaxLoss?.toLocaleString(),
              e.affordParty
            ) : null;
          }

        });
        //折让单的发票不参与税额计算
        if (sceneInfo.expensecode !== 'EXP56') {
          totalDetailTableData = totalDetailTableData.concat(o.invoiceDetailList);
        }
        actualTotal += o.actualAmt;
      });
    }

    totalDetailTableData
      .filter((o) => o.affordPartyValue == 'self')
      .map((e) => {
        selfTax += Number(e.taxloss)
      });

    if (this.selectedArea == ERSConstants.Area.TW) {
      const roundedValue = Math.round(appliedTotal);
      this.headForm.controls.appliedTotal.setValue(
        roundedValue
      );

      this.headForm.controls.totalAmount.setValue(
        roundedValue
      );
    }
    else {
      this.headForm.controls.appliedTotal.setValue(
        appliedTotal
      );
      this.headForm.controls.totalAmount.setValue(
        appliedTotal
      );
    }

    this.headForm.controls.individualTax.setValue(
      selfTax
    );

    let borrowedAmt = 0;
    let rnoList = this.listTableData.map((o) => {
      return o.advanceRno;
    });

    let detailsBorrowedAmt = 0;
    let notChargeAgainstAmt = 0;
    //冲销金额加总应该从明细里的报销金额计算
    this.listTableData.map((o) => {
      if (o.advanceRno) {
        detailsBorrowedAmt += Number(o.toLocalAmt);
      }
    });
    this.chargeAgainstTableData
      .filter((o) => rnoList.indexOf(o.advanceFundRno) !== -1)
      .map((o) => (notChargeAgainstAmt += o.notChargeAgainstAmt));
    //当用了冲销的明细的金额大于预支金可冲销金额时，取预支金剩余可冲销金额
    if (detailsBorrowedAmt > notChargeAgainstAmt) {
      borrowedAmt = notChargeAgainstAmt;
    } else {
      borrowedAmt = detailsBorrowedAmt;
    }
    //20260605已向公司借支金额栏位统一显示冲销预支金的实际可冲销金额
    this.headForm.controls.borrowedAmount.setValue(notChargeAgainstAmt);
    const individualTax = Number(this.headForm.controls.individualTax.value) || 0;
    const borrowedAmount = Number(this.headForm.controls.borrowedAmount.value) || 0;
    actualTotal = appliedTotal - selfTax - borrowedAmt;
    this.headForm.controls.actualTotal.setValue(
      Math.max(0, Number(actualTotal.toFixed(2)))
    );
    // 异常提示：
    this.exTotalWarning = [];
    let idx = 0;
    totalDetailTableData.map((o) => {
      if (!!o.exTips || !o.disabled) {
        this.exTotalWarning.push(++idx + '. ' + o.exTips);
      }
    });
    //WTX的单据检查费用归属部门，如果是C开头的，则projectcode必填
    if (this.headForm.controls.companyCode.value === ERSConstants.CompanyList.WTX) {
      let projectCodeRequired = false;
      this.listTableData.forEach((o) => {
        o.attribDeptList.forEach((i) => {
          if (i.deptId?.toUpperCase().startsWith('C')) {
            projectCodeRequired = true;
            return;
          }
        });
      });
      if (projectCodeRequired) {
        this.headForm.get('projectCode').setValidators(Validators.required);
        this.headForm.get('projectCode').markAsDirty();
        this.headForm.get('projectCode').updateValueAndValidity();
      } else {
        this.headForm.get('projectCode').clearValidators();
        this.headForm.get('projectCode').updateValueAndValidity();
      }
    }

    this.checkInvocie();
  }
  // 取消按鈕
  handleCancel(): void {
    let scene = this.listTableData.filter(
      (o) => o.id == this.listForm.controls.id.value
    )[0]?.scene;
    if (scene != this.listForm.controls.scene.value) {
      this.listForm.controls.scene.setValue(scene);
    }
    this.descriptionNotice = '';
    this.attachmentNotice = '';
    if (this.headForm.controls.companyCode.value === 'WHQ' && this.attachmentNoticeForWHQ != '') {

    }
    this.showModal = false;
    this.addloading = false;
    this.editloading = false;
  }
  // 新增異常項
  addExceptionItem(): void {
    this.detailForm.reset({
      disabled: false,
      id: this.keyId,
      index: Guid.create().toString(),
      curr: this.listForm.controls.curr.value,
    });
    this.exceptionModal = true;
  }
  // 标记为异常
  markAsAbnormal(idx: number) {
    let item = this.detailTableShowData[idx];
    this.detailForm.get('invoiceCode').setValue(item.invoiceCode);
    this.detailForm.get('invoiceNo').setValue(item.invoiceNo);
    this.detailForm.get('amount').setValue(item.oamount);
    this.detailForm.get('curr').setValue(item.curr);
    this.detailForm.get('reason').setValue(item.expdesc || '');
    this.markAbnormalIdx = idx;
    this.exceptionModal = true;
  }
  // 保存异常项
  handleExOk(): void {
    this.isSaveLoading = true;
    if (!this.detailForm.valid) {
      Object.values(this.detailForm.controls).forEach((control) => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('fill-in-form'), {
        nzDuration: 6000,
      });
      this.isSaveLoading = false;
      return;
    }
    let affordParty = this.detailForm.controls.affordParty.value;
    affordParty = affordParty.split('-');
    if (affordParty.length > 1)
      this.detailForm.controls.affordParty.setValue(affordParty[1]);
    this.detailForm.controls.affordPartyValue.setValue(affordParty[0]);
    // 增加异常提示
    let detailFormData = this.detailForm.getRawValue();
    detailFormData['invoiceNo'] =
      detailFormData['invoiceNo'] == null
        ? this.translate.instant('null')
        : detailFormData['invoiceNo'];
    const baseCurrencyTaxLossRaw = (detailFormData['taxLoss'] || 0) * (this.exchangeRate || 1);
    // 如果是台幣四捨五入整數
    const baseCurrencyTaxLoss = /^(NTD)$/i.test(this.curr || '')
      ? Math.round(baseCurrencyTaxLossRaw)
      : Number(baseCurrencyTaxLossRaw.toFixed(2));
    let exTips = this.commonSrv.FormatString(
      this.translate.instant('manual-exception-warning-sample'),
      detailFormData['invoiceNo'],
      detailFormData['amount'],
      detailFormData['curr'],
      detailFormData['reason'],
      baseCurrencyTaxLoss,
      detailFormData['affordParty']
    );
    this.detailForm.controls.exTips.setValue(exTips);

    let taxLoss = this.detailForm.controls.taxLoss.value;
    this.detailForm.controls.toLocalTaxLoss.setValue(taxLoss);
    let detailTableData = this.listForm.controls.invoiceDetailList.value;
    let item = this.detailForm.getRawValue();
    item['oamount'] = item.amount;
    item.amount = item.amount - item.taxLoss;
    detailTableData[this.markAbnormalIdx].invoiceCode = item.invoiceCode;
    detailTableData[this.markAbnormalIdx].invoiceNo = item.invoiceNo;
    detailTableData[this.markAbnormalIdx].oamount = item.oamount;
    detailTableData[this.markAbnormalIdx].curr = item.curr;
    detailTableData[this.markAbnormalIdx].expdesc = item.reason;
    detailTableData[this.markAbnormalIdx].affordParty = item.affordParty;

    this.listForm.controls.invoiceDetailList.updateValueAndValidity();
    this.setDetailTableShowData();
    this.isSaveLoading = false;
    this.exceptionModal = false;
  }
  // 取消新增异常项
  handleExCancel(): void {
    this.exceptionModal = false;
  }
  // 删除异常项
  deleteExRow(item: any): void {
    if (this.detailTableShowData.length === 1) {
      this.message.warning(this.translate.instant('delete-warning'));
      return;
    }
    let uid = item.uid;
    let detailTableData = this.listForm.controls.invoiceDetailList.value;
    detailTableData = detailTableData.filter((d) => d.uid != uid);
    this.listForm.controls.invoiceDetailList.setValue(detailTableData);
    this.setDetailTableShowData();
  }
  // 保存异常发票信息
  uploadInvoice(): void {
    this.isSaveLoading = true;
    this.isSpinning = true;
    const formData = new FormData();
    const uidDictionary: { [key: string]: string } = {};
    let idx = -1;
    this.fileList
      .filter((o) => !o.upload)
      .forEach((file: any) => {
        uidDictionary[(++idx).toString()] = file.uid;
        formData.append(idx.toString(), file.originFileObj);
      });
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.PostFileToRead,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200) {
        this.exInfo = res.body.list; // 读出来的发票信息
        this.exInfo.forEach((o) => {
          o.item = uidDictionary[o.item];
        });
        this.exWarning = [];
        let exInfoWarning = this.exInfo.filter(
          (o) => o['expcode'] != '' && o['expcode'] != null
        ); // 异常发票信息
        if (this.exInfo.length > 0) {
          this.exInfo.forEach((item) => {
            // 改文件名
            item['curr'] = this.listForm.controls.curr.value; // 默认币别与所选币别一致
            var aList = document
              .getElementById('invoiceUpload')
              .getElementsByClassName('ant-upload-list-item-name');
            for (var i = 0; i < aList.length; i++) {
              let title = this.fileList.filter((o) => o.uid == item.item)[0]
                .name;
              if (aList[i].getAttribute('title') == title) {
                aList[i].innerHTML = item.invdesc;
                aList[i].setAttribute('title', item.invdesc);
              }
            }
            this.fileList.filter((o) => o.uid == item.item)[0].name =
              item.invdesc;
            this.fileList.filter((o) => o.uid == item.item)[0].filename =
              item.invdesc;
          });
          if (exInfoWarning.length > 0) {
            // 展示异常弹窗
            let canExpenseList = exInfoWarning.filter((o) => o.paymentStat); // 若异常报销发票都为无法请款发票，则先存正常及未识别出来的文件及数据
            if (canExpenseList.length == 0) {
              this.canConfirm = null;
              this.saveExInfo();
            } else this.canConfirm = this.translate.instant('confirm');

            exInfoWarning.map((o) => {
              this.exWarning.push(o['expcode']);
            });
            this.exTip =
              this.canConfirm != null
                ? this.commonSrv.FormatString(
                  this.translate.instant('exception-tip'),
                  res.body.amount
                )
                : '';
            this.tipAffordParty = '';
            this.tipModal = true;
          } else this.saveExInfo(); // 全部无异常
        } else {
          this.fileList.map((o) => {
            o.upload = true;
            o.url = o.url || '...';
          }); // 全部读不出
          this.isAllUpload = true;
        }
      } else {
        this.message.error('Failed to upload, please try it again.', {
          nzDuration: 6000,
        });
      }
      this.fileList = [...this.fileList];
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }
  //上传
  beforeUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      let uploadedFile;
      if (this.showModal) {
        uploadedFile = this.fileList.filter(
          (o) => o.originFileObj?.name == file.name
        );
      } else {
        uploadedFile = this.attachmentList.filter(
          (o) => o.originFileObj?.name == file.name
        );
      }
      let upload = uploadedFile.length == 0;
      if (!upload) {
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('has-been-uploaded-that'),
            uploadedFile[0].originFileObj?.name,
            uploadedFile[0].name
          ),
          { nzDuration: 6000 }
        );
      }
      observer.next(upload);
      observer.complete();
    });
  };
  // 附件上传前校验
  beforeAttachUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      let upload = !(this.batchUploadList.length > 0 && this.batchUploadModal);
      if (!upload) {
        this.message.error(this.translate.instant('can-upload-only-one-item'), {
          nzDuration: 6000,
        });
      } else {
        let uploadedFile;
        if (!this.batchUploadModal)
          uploadedFile = this.attachList.filter(
            (o) => o.originFileObj.name == file.name
          );
        else
          uploadedFile = this.batchUploadList.filter(
            (o) => o.originFileObj.name == file.name
          );
        upload = uploadedFile.length == 0;
        if (!upload) {
          this.message.error(
            this.commonSrv.FormatString(
              this.translate.instant('has-been-uploaded-that'),
              uploadedFile[0].originFileObj.name,
              uploadedFile[0].name
            ),
            { nzDuration: 6000 }
          );
        }
      }
      observer.next(upload);
      observer.complete();
    });
  };
  // 删除已上传文件
  removeFile = (file: NzUploadFile) => {
    return new Observable((observer: Observer<boolean>) => {
      let detailTableData = this.listForm.controls.invoiceDetailList.value;
      detailTableData = detailTableData.filter((o) => o.uid != file.uid);
      this.listForm.controls.invoiceDetailList.setValue(detailTableData);
      this.setDetailTableShowData();
      observer.next(true);
      observer.complete();
    });
  };
  // 删除已上传附件
  removeAttach = (file: NzUploadFile) => {
    return new Observable((observer: Observer<boolean>) => {
      this.listForm.controls.attachList.setValue(this.attachList);
      observer.next(true);
      observer.complete();
    });
  };
  // 附件上传
  handleAttachChange(info: NzUploadChangeParam): void {
    let attachList = [...info.fileList];
    attachList = attachList.map((file) => {
      file.status = 'done';
      file.url = file.url || '...';
      if (!this.batchUploadModal) {
        file.id = this.listForm.controls.id.value;
        file.source = 'upload';
        file.category = this.listForm.controls.fileCategory.value;
        // 確保新上傳的檔案有 tofn
        if (!file.tofn) {
          file.tofn = file.filename || file.name;
        }
      }
      return file;
    });
    if (!this.batchUploadModal) {
      this.attachList = attachList;
      this.listForm.controls.attachList.setValue(this.attachList);
      this.canUpload = false;
    } else this.batchUploadList = attachList;
  }
  // 上传文件
  handleChange(info: NzUploadChangeParam): void {
    let fileList = [...info.fileList];
    fileList = fileList.map((file) => {
      file.status = 'done';
      if (!file.url) file.url = '...';
      if (this.showModal) {
        file.id = this.listForm.controls.id.value;
        file.upload = !!file.upload;
        file.url = file.upload ? (file.url || '...') : null;
      }
      return file;
    });
    if (this.showModal) {
      this.exWarning = [];
      this.fileList = fileList;
      this.isAllUpload = this.fileList.filter((o) => !o.upload).length == 0;
    } else this.attachmentList = fileList;
    this.canUpload = false;
  }
  // 批量上传
  clickBatchUpload(): void {
    if (this.userInfo.isMobile) {
      this.message.info(this.translate.instant('only-pc'), {
        nzDuration: 6000,
      });
      return;
    }
    if (this.type == null) {
      this.message.error(this.translate.instant('tips.select-expense-scene'), {
        nzDuration: 6000,
      });
      return;
    }
    this.batchUploadList = [];
    this.batchUploadModal = true;
  }
  // 确认批量上传
  handleBatchUpload(): void {
    this.isSaveLoading = true;
    this.isSpinning = true;
    const formData = new FormData();
    this.batchUploadList
      .filter((o) => !o.upload)
      .forEach((file: any) => {
        formData.append('excelFile', file.originFileObj);
      });
    formData.append('company', this.headForm.controls.companyCode.value);
    let url =
      this.type == 'overtimeMeal'
        ? URLConst.UploadOvertmeMeal
        : URLConst.UploadDrive;
    let sceneData = this.allSceneList.filter(
      (w) => w.id == this.listForm.controls.scene.value
    )[0];
    let selfAmt = 0;
    let data = this.listForm.getRawValue();
    data.invoiceDetailList
      .filter((f) => f.affordPartyValue == 'self')
      .forEach((f) => (selfAmt += Number(f.toLocalTaxLoss)));
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + url,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        let dataList = res.body.data?.map((o) => {
          const expenseAmt = o.amount ?? o.total;
          const curr = o.currency ?? this.curr;
          const isNtd = (curr ?? '').toString().toUpperCase() === 'NTD';
          const decimals = isNtd ? 0 : 2;
          let taxexpense: number;
          let exclusiveTaxAmt: number;
          const sceneExtra = this.sceneExtraArr.find(s => s.id === sceneData?.id);
          if (this.selectedArea === 'TW') {
            const amount1 = new Decimal(expenseAmt ?? 0);
            if (sceneExtra?.isvatdeductable) {
              exclusiveTaxAmt = amount1.div(1.05).toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP).toNumber();
              taxexpense = amount1.minus(exclusiveTaxAmt).toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP).toNumber();
            } else {
              exclusiveTaxAmt = amount1.toNumber();
              taxexpense = 0;
            }
          } else {
            exclusiveTaxAmt = expenseAmt ?? 0;
            taxexpense = 0;
          }
          return {
            advanceRno: null,
            scene: sceneData?.id,
            scenarioid: sceneData?.id,
            scenarioTypeName: sceneData?.senarioname,
            attribDept: o.deptid,
            attribDeptList: [
              {
                deptId: o.deptid,
                percent: 100,
                amount: o.amount ?? o.total,
                baseamount: o.baseamt ?? o.total,
              },
            ],
            startingPlace: o.departureplace,
            cityOnBusiness: o.businesscity,
            feeDate: format(new Date(o.cdate), 'yyyy/MM/dd'),
            carType: o.vehiclevalue,
            carTypeName: o.vehicletype,
            kil: o.kilometers,
            digest: o.summary,
            startingTime: o.departuretime ? format(new Date(o.departuretime), 'HH:mm') : null,
            backTime: o.backtime ? format(new Date(o.backtime), 'HH:mm') : null,
            curr,
            expenseAmt,
            exchangeRate: o.rate,
            toLocalAmt: o.baseamt ?? o.total,
            attachList: [],
            fileList: [],
            invoiceDetailList: [],
            fileCategory: null,
            id: ++this.keyId,
            disabled: false,
            actualAmt: (o.amount == null ? o.total : o.amount) - selfAmt, //目前一般费用报销大量上传（误餐/自驾）没有个人承担税金，实际报销金额（扣除个人承担税金）= 计算后金额
            taxexpense,
            exclusiveTaxAmt,
          };
        });
        if (dataList.length > 0) {
          this.listTableData = this.listTableData.concat(dataList);
          // 重新編排 seq 順序（批量上傳的資料沒有檔案和發票，只需重新編排明細）
          this.commonSrv.reorderSeq('seq', this.listTableData);
          this.listTableData = [...this.listTableData];
          this.setStatistic();
        }
        this.addloading = false;
        this.editloading = false;
        this.batchUploadModal = false;
        this.showModal = false;
      } else
        this.message.error(
          this.translate.instant('operate-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error')),
          { nzDuration: 6000 }
        );
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }
  // 取消批量上传
  handleTipOk(): void {
    this.isSaveLoading = true;
    if (this.tipAffordParty == '' && this.canConfirm != null) {
      this.message.error(
        this.translate.instant('afford-party-cannot-be-null'),
        { nzDuration: 6000 }
      );
      this.isSaveLoading = false;
      return;
    }
    this.saveExInfo();
    this.isSaveLoading = false;
    this.tipModal = false;
  }
  /** 确认新增发票信息 */
  async addInvoice(value) {
    let detailTableData = [];
    this.fileList = [];
    let amount = 0;
    //勾选发票时，如果已经有选了报销情境的，根据报销情境检查发票的类型，如果没选报销情境，则根据选中的发票过滤报销情境列表
    if (this.listForm.controls.scene.value) {
      //检查发票类型是否与报销情境的发票类型一致
      let sceneInfo = this.allSceneList?.find(s => s.id === this.listForm.controls.scene.value);
      let res = await this.getSenarioById(sceneInfo?.id);
      let sceneExtra = res?.body.data;
      let sameInvType = true;
      value?.forEach(element => {
        //异常发票不需要检查发票类型
        if (sceneExtra?.invtypecode && !element.expdesc) {
          let invtypecodeLs = sceneInfo.invtypecode.split(',');
          if (invtypecodeLs.indexOf(element.invtypecode) === -1) {
            sameInvType = false;
            return;
          }
        }
      });
      if (!sameInvType) {
        this.message.error(this.translate.instant('different_invoice_type'), {
          nzDuration: 6000,
        });
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }
    } else {
      let invTypes: any[] = [];
      value?.forEach(element => {
        if (!element.expdesc) {
          if (invTypes.indexOf(element.invtypecode) === -1) {
            invTypes.push(element.invtypecode);
          }
        }
      });
      //过滤已选发票的类型对应的报销情境
      this.sceneList = [];
      this.allSceneList.forEach(el => {
        if (el.category === 'reimbursement') {
          if (el?.invtypecode) {
            let invtypecodeLs = el.invtypecode.split(',');
            if (invTypes.some(i => invtypecodeLs.includes(i))) {
              this.sceneList.push(el);
            }
          } else {
            this.sceneList.push(el);
          }

        }
      });
    }

    value.forEach((o) => {
      let item = o;
      if (o.oamount != null && o.oamount !== undefined && o.oamount !== '') {
        amount += o.oamount;
      }
      if (this.selectedInvs.find((inv) => inv.id === o.id) == null) {
        this.selectedInvs.push({ id: o.id, amount: o.amount, taxamount: o.taxamount, oamount: o.oamount });
      }
      detailTableData.push(item);
      this.fileList.push({
        id: o.id,
        uid: o.invoiceid,
        url: o.fileurl,
        name: o.invtype + o.oamount,
        upload: true,
      });
    });
    if (value?.length > 0) {
      if (value[0].curr != null && value[0].curr !== undefined && value[0].curr !== '') {
        this.listForm.controls.curr.setValue(value[0].curr);
      }
      if (value[0].invdate != null && value[0].invdate !== undefined && value[0].invdate !== '') {
        this.listForm.controls.feeDate.setValue(value[0].invdate);
      }
      if (typeof amount === 'number' && !isNaN(amount)) {
        this.listForm.controls.expenseAmt.setValue(amount);
      }
      //台灣區，若發票起訖地和摘要有值的話需帶回來並放到費用摘要欄位
      if (this.selectedArea === ERSConstants.Area.TW) {
        let digest = '';
        const routeParts: string[] = [];
        //其它收据不需要带起讫地信息到摘要
        if (value[0].invtypecode !== 'INV034') {
          const start = value[0].startstation?.trim();
          const end = value[0].endstation?.trim();
          if (start) routeParts.push(start);
          if (end) routeParts.push(end);
        }
        const remark = value[0].remarks?.trim();
        // 處理起站/終站（用 - 連）
        if (routeParts.length === 2) {
          digest = routeParts.join(' - ');
        } else if (routeParts.length === 1) {
          digest = routeParts[0];  // 只有起站或只有終站
        }
        // 處理備註（用 , 接）
        if (remark) {
          const separator = digest ? ', ' : '';
          digest += separator + remark;
        }

        this.listForm.controls.digest.setValue(digest)
      }
    } else {
      if (value?.length === 0) {
        this.sceneList = this.allSceneList.filter(x => x.category === 'reimbursement');
      }
    }
    this.listForm.controls.invoiceDetailList.setValue(detailTableData);
    this.setDetailTableShowData();
    this.isAllUpload = true;
  }
  /** 保存发票信息 */
  saveExInfo() {
    //删除无法请款的文件及item
    let cannotExpenseUid = this.exInfo
      .filter((o) => !o.paymentStat)
      .map((o) => o.item);
    if (cannotExpenseUid.length > 0) {
      this.fileList = this.fileList.filter(
        (o) => cannotExpenseUid.indexOf(o.uid) == -1
      );
    }
    this.exInfo = this.exInfo.filter((o) => o.paymentStat);
    if (this.exInfo.length > 0) {
      let rowId = this.listForm.controls.id.value;
      let detailTableData = this.listForm.controls.invoiceDetailList.value;
      this.exInfo.forEach((item) => {
        detailTableData.push({
          invoiceCode: item['invcode'],
          invoiceNo: item['invno'],
          amount: item['amount'],
          taxLoss: item['taxloss'],
          curr: item['curr'],
          affordParty:
            item['expcode'] != '' && item['expcode'] != null
              ? this.tipAffordParty.split('-')[1]
              : null,
          disabled: true,
          id: rowId,
          index: item['item'],
          uid: item['item'],
          exTips: item['expcode'],
          toLocalTaxLoss: item['taxloss'],
          affordPartyValue:
            item['expcode'] != '' && item['expcode'] != null
              ? this.tipAffordParty.split('-')[0]
              : null,
          reason: item['reason'],
          invdate: item['invdate'],
          taxamount: item['taxamount'],
          oamount: item['oamount'],
          invstat: item['invstat'],
          abnormalamount: item['abnormalamount'],
          paymentName: item['paymentName'],
          paymentNo: item['paymentNo'],
          collectionName: item['collectionName'],
          collectionNo: item['collectionNo'],
          expdesc: item['expdesc'],
          expcode: item['expcode'],
          invdesc: item['invdesc'],
        });
      });
      this.setDetailTableShowData();
    }
    this.fileList.map((o) => {
      o.upload = true;
      o.url = !o.url ? '...' : o.url;
    });
    this.isAllUpload = true;
    this.fileList = [...this.fileList];
  }
  /** 设置明细表格显示数据 */
  setDetailTableShowData() {
    let detailTableData = this.listForm.controls.invoiceDetailList.value;
    this.detailTableShowData = [...detailTableData]; // 刷新表格
  }
  // 取消发票异常提示
  handleTipCancel(): void {
    this.exInfo = [];
    this.fileList = this.fileList.filter((o) => o.upload);
    let detailTableData = this.listForm.controls.invoiceDetailList.value;
    detailTableData = detailTableData.filter(
      (o) =>
        !o.disabled ||
        this.fileList.map((t) => t.uid).indexOf(o.uid.toString()) != -1
    );
    this.listForm.controls.invoiceDetailList.setValue(detailTableData);
    this.setDetailTableShowData();
    this.tipModal = false;
  }
  /** 提交前参数校验 */
  async checkParam(checkupload: boolean = true): Promise<boolean> {
    if (!this.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    if (!this.headForm.valid) {
      Object.entries(this.headForm.controls).forEach(([key, control]) => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('fill-in-form'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    if (this.listTableData.length == 0) {
      this.message.error(this.translate.instant('fill-in-detail'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }

    // 附件檢測 只有 TW & MX 需要檢測
    const selectedCompany = this.companyList.find(company => company.company === this.headForm.controls.companyCode.value);
    if (!this.attachmentList.length && [ERSConstants.Area.MX, ERSConstants.Area.TW].includes(selectedCompany?.area) && checkupload) {
      // 紙本附件 & 佐證文件
      if (this.requiresattachment) {
        this.message.error(this.translate.instant('upload-attachment-required'), {
          nzDuration: 6000,
        });
        this.isSpinning = false;
        this.isSaveLoading = false;
        return false;
      }
    }

    // 如果是 車資(計程車) 在檢查是否有 Uber 資料
    if (this.listTableData.length !== 0 && this.listTableData.some(item => item.scenarioTypeName === '車資(計程車)')) {
      const checkUber = await this.getUberData();
      if (!checkUber) {
        this.isSpinning = false;
        this.isSaveLoading = false;
        return false;
      }
      return true;
    }


    return true;
  }
  /**
   * 提交
   */
  async submit(type: string): Promise<void> {
    this.isSpinning = true;
    this.isSaveLoading = true;
    // 先校验判断是否是WTX（此公司的vendercode从vcf抓取），判断收款人是否存在vcfcode
    // 如果支付方式是现金，不需要做以下判断
    const isValid = await this.checkVcfcodeSubmit();
    if (!isValid) {
      this.isSaveLoading = false;
      this.vcfTipModel = true;
      return;
    }
    const isValidLimit = await this.checkcashLimit();
    if (!isValidLimit) {
      this.message.error(this.translate.instant('WTX-cash-payment-limit'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    const isParamValid = await this.checkParam();
    if (!isParamValid) return;

    if (!this.checkPayeePass) {
      this.message.error(this.translate.instant('tips.illegal-payee'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    //检查当前收款人变更时是否有当前公司别权限
    if (this.headForm.controls.emplid.value !== this.headForm.controls.applicantEmplid.value) {
      let mapCompany = this.payeeCompanyList.find(x => x.companyCategory === this.headForm.controls.companyCode.value);
      if (!mapCompany) {
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('differentCompanyWarning'),
            this.headForm.controls.companyCode.value
          ),
          { nzDuration: 6000 }
        );
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }
    }
    //總部單據檢查如果有折讓單時，折讓單的發票號碼要與正常報銷的對應以及金額不能大於正常報銷的金額
    if (this.selectedArea === ERSConstants.Area.TW) {
      for (const o of this.listTableData) {
        let sceneInfo = this.allSceneList.filter((s) => s.id === o.senarioid)[0];
        const isCreditNote = sceneInfo?.expensecode === 'EXP56';
        const invNo = (o?.invoiceDetailList?.[0]?.invoiceNo || '').toString().trim();
        const expenseAmt = Number(o?.invoiceDetailList?.[0]?.baseamt ?? 0);

        if (isCreditNote) {
          for (const x of this.listTableData) {
            let sceneInfo2 = this.allSceneList.filter((s) => s.id === x.senarioid)[0];
            const isNormalNote = sceneInfo2?.expensecode !== 'EXP56';
            const normalInvNo = (x?.invoiceDetailList?.[0]?.invoiceNo || '').toString().trim();
            const normalExpenseAmt = Number(x?.invoiceDetailList?.[0]?.baseamt ?? 0);
            //折让单发票号码必须与正常报销的发票号码一致
            if (isNormalNote && normalInvNo !== invNo) {
              this.message.error(
                this.commonSrv.FormatString(
                  this.translate.instant('checkInv031InvnoErr'),
                  this.headForm.controls.companyCode.value
                ),
                { nzDuration: 6000 }
              );
              this.isSpinning = false;
              this.isSaveLoading = false;
              return;
            }
            //相同发票号码时，折让单金额不能大于正常报销金额
            if (isNormalNote && normalInvNo === invNo && expenseAmt > normalExpenseAmt) {
              this.message.error(
                this.commonSrv.FormatString(
                  this.translate.instant('checkInv031AmtErr'),
                  invNo
                ),
                { nzDuration: 6000 }
              );
              this.isSpinning = false;
              this.isSaveLoading = false;
              return;
            }
          }
        }

      }
    }

    let formData = this.SetParam();
    if (type == "PreviewApprovalProcess") {
      formData.append('formCode', "CASH_1");
      // 提交表單
      this.Service.Post(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SignPreviewApi,
        formData
      ).subscribe((res) => {
        if (res && res.status === 200 && res.body.status === 1) {
          res.body.data.map(i => {
            this.signPreviewList.push({
              rno: i.rno,
              step: i.step,
              stepname: i.stepname,
              approverdeptid: i.approverdeptid,
              approveremplid: i.approveremplid,
              approvername: i.approvername,
              assignedname: i.assignedname,
              assigneddeptid: i.assigneddeptid,
              aassignedemplid: i.aassignedemplid,
              status: i.status,
              company: i.company,
              count: i.count,
              order: i.order
            })
          });
          this.signPreviewList = [...this.signPreviewList];
          this.signPreviewModal = true;
        } else {
          this.message.error(
            this.translate.instant('submit-failed') +
            (res.status === 200
              ? res.body.message
              : this.translate.instant('server-error')),
            { nzDuration: 6000 }
          );
        }
        this.isSpinning = false;
        this.isSaveLoading = false;
      }, (error) => {
        // 捕获 HTTP 403 错误
        console.error('HTTP Error:', error);
        if (error && error.status === 403) {
          this.message.error(this.translate.instant('system.permission-denied'), { nzDuration: 6000 });
        }
        else {
          this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
        }
        this.isSpinning = false;
        this.isSaveLoading = false;
      });
    } else {
      // 提交表單
      this.Service.Post(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SubmitRq101,
        formData
      ).subscribe((res) => {
        if (res && res.status === 200 && res.body.status === 1) {
          let tips = res.body.message;
          this.modal.success({
            nzTitle: this.translate.instant('submit-successfully'),
            nzContent: `<p>Request NO: ${res.body.data.rno}</p>`,
            nzOkText: this.translate.instant('createNew'),
            nzClosable: false,
            nzOnOk: () => this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
              this.router.navigate(['/ers/rq101']);
            }), // reset form data
          });
        } else {
          this.message.error(
            this.translate.instant('submit-failed') +
            (res.status === 200
              ? res.body.message
              : this.translate.instant('server-error')),
            { nzDuration: 6000 }
          );
        }
        this.isSpinning = false;
        this.isSaveLoading = false;
      }, (error) => {
        // 捕获 HTTP 403 错误
        console.error('HTTP Error:', error);
        if (error && error.status === 403) {
          this.message.error(this.translate.instant('system.permission-denied'), { nzDuration: 6000 });
        }
        else {
          this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
        }
        this.isSpinning = false;
        this.isSaveLoading = false;
      });
    }
  }
  /**
  * 提交
  */
  async submitTest(): Promise<void> {
    this.isSpinning = true;
    this.isSaveLoading = true;
    // 先校验判断是否是WTX（此公司的vendercode从vcf抓取），判断收款人是否存在vcfcode
    // 如果支付方式是现金，不需要做以下判断
    const isValid = await this.checkVcfcodeSubmit();
    if (!isValid) {
      this.isSaveLoading = false;
      this.vcfTipModel = true;
      this.message.error(this.translate.instant('vcfcodeTips'));
      return;
    }
    const isValidLimit = await this.checkcashLimit();
    if (!isValidLimit) {
      this.message.error(this.translate.instant('WTX-cash-payment-limit'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    const isParamValid = await this.checkParam();
    if (!isParamValid) return;
    let formData = this.SetParam();
    formData.append('formCode', "CASH_1");
    // 提交表單
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SignPreviewApi,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        res.body.data.map(i => {
          this.signPreviewList.push({
            rno: i.rno,
            step: i.step,
            stepname: i.stepname,
            approverdeptid: i.approverdeptid,
            approveremplid: i.approveremplid,
            approvername: i.approvername,
            assignedname: i.assignedname,
            assigneddeptid: i.assigneddeptid,
            aassignedemplid: i.aassignedemplid,
            status: i.status,
            company: i.company,
            count: i.count,
            order: i.order
          })
        });
        this.signPreviewList = [...this.signPreviewList];
        this.signPreviewModal = true;
      } else {
        this.message.error(
          this.translate.instant('submit-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error')),
          { nzDuration: 6000 }
        );
      }
      this.isSpinning = false;
      this.isSaveLoading = false;
    }, (error) => {
      // 捕获 HTTP 403 错误
      console.error('HTTP Error:', error);
      if (error && error.status === 403) {
        this.message.error(this.translate.instant('system.permission-denied'), { nzDuration: 6000 });
      }
      else {
        this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
      }
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }
  closeSignPreviewModal(): void {
    this.signPreviewModal = false;
    this.signPreviewList = [];
  }
  /**
   * 送出
   */
  async submitSign(): Promise<void> {
    this.isSpinning = true;
    this.isSaveLoading = true;
    const isSignValid = this.signPreviewComp?.prepareForSubmit();
    if (isSignValid === false) {
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    let formData = this.SetParam();
    //增加簽核流程
    formData.append('sign', JSON.stringify(this.signPreviewList));
    // 提交表單
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SubmitRq101,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        let tips = res.body.message;
        this.modal.success({
          nzTitle: this.translate.instant('submit-successfully'),
          nzContent: `<p>Request NO: ${res.body.data.rno}</p>`,
          nzOkText: this.translate.instant('createNew'),
          nzClosable: false,
          nzOnOk: () => this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
            this.router.navigate(['/ers/rq101']);
          }), // reset form data
        });
      } else {
        this.message.error(
          this.translate.instant('submit-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error')),
          { nzDuration: 6000 }
        );
      }
      this.isSpinning = false;
      this.isSaveLoading = false;
    }, (error) => {
      // 捕获 HTTP 403 错误
      console.error('HTTP Error:', error);
      if (error && error.status === 403) {
        this.message.error(this.translate.instant('system.permission-denied'), { nzDuration: 6000 });
      }
      else {
        this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
      }
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }

  /**
   * 保存
   */
  async save() {
    this.isSpinning = true;
    this.isSaveLoading = true;
    const isParamValid = await this.checkParam(false);
    if (!isParamValid) return;

    if (!this.checkPayeePass) {
      this.message.error(this.translate.instant('tips.illegal-payee'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    let formData = this.SetParam();
    //暫存表單
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SaveRq101,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        this.message.success(
          this.translate.instant('save-successfully') +
          `Request NO: ${res.body.data.rno}`
        );
        this.headForm.controls.rno.setValue(res.body.data.rno);
        if (!this.cuser) {
          this.cuser = this.userInfo?.emplid;
        }
      } else
        this.message.error(
          this.translate.instant('save-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error')),
          { nzDuration: 6000 }
        );
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }
  /**
   * 组装提交参数
   */
  SetParam(): FormData {
    const formData = new FormData();
    let rno = this.headForm.controls.rno.value;
    let actualamount = 0;
    let requestAmount = 0;
    let deductionAmount = 0;
    this.listTableData.map((o) => {
      requestAmount += o.expenseAmt;//请款总计
      actualamount += o.actualAmt;//实际报销总计
      o.invoiceDetailList.map((i) => {
        if (i.affordPartyValue == 'self') {
          deductionAmount += i.taxamount
        }
      })
    })

    const currency = this.companyList.find(x => x.companyCategory === this.headForm.controls.companyCode.value)?.baseCurrency;
    const roundMoney = (v: any) => this.formatService.roundMoneyByCurrency(Number(this.convertToDecimal(v)), currency);

    let headData = {
      rno: rno,
      cname: this.headForm.controls.applicantName.value,
      deptid: this.headForm.controls.dept.value,
      ext: this.headForm.controls.ext.value,
      company: this.headForm.controls.companyCode.value,
      projectcode: this.headForm.controls.projectCode.value,
      currency: currency,
      amount: roundMoney(this.headForm.controls.borrowedAmount.value),
      payeeId: this.headForm.controls.emplid.value,
      payeename: this.headForm.controls.payee.value,
      paymentway: this.headForm.controls.paymentWay.value,
      applicationReason: this.headForm.controls.applicationReason.value,
      companySap: this.selectedCompanySap,
      requestAmount: roundMoney(this.headForm.controls.appliedTotal.value),
      deductionAmount: roundMoney(this.headForm.controls.individualTax.value),
      actualamount: roundMoney(this.headForm.controls.actualTotal.value),
      Client: this.Client,
      status: this.headForm.controls.status.value,
    };
    formData.append('head', JSON.stringify(headData));

    let totalDetailTableData = [];
    let totalFileList = [];
    let totalAttachList = [];
    let totalTaxLoss = 0;

    let listData = this.listTableData.map((o) => {
      let sceneData = this.allSceneList.filter((i) => i.id == o.scene)[0];
      let sceneExtra = this.sceneExtraArr.find(s => s.id === sceneData.id);

      //计算TW发票税额跟不含税金额
      if (this.selectedArea === ERSConstants.Area.TW && sceneExtra?.isvatdeductable) {
        let incomeTaxRate = this.companyList.find(x => x.companyCategory === this.headForm.controls.companyCode.value)?.incomeTaxRate;
        if (incomeTaxRate && incomeTaxRate > 0) {
          o.invoiceDetailList.forEach((inv) => {

            inv.amount = Math.round((inv.oamount / (1 + incomeTaxRate)));
            inv.taxamount = inv.oamount - inv.amount;

          });
        }
      }
      //防止发票的seq丢失与明细对不上
      o.invoiceDetailList?.forEach(inv => {
        inv.seq = o.seq;
      })
      totalDetailTableData = totalDetailTableData.concat(o.invoiceDetailList);
      totalFileList = totalFileList.concat(o.fileList);
      totalAttachList = totalAttachList.concat(o.attachList);

      // 明細稅額與不含稅金額：有 rno 且已帶入則用明細值；否則 TW 一律 5% / 非 TW 用發票
      const decimals = this.formatService.isNTDOrVND(o.curr) ? 0 : 2;
      let detailExclusiveTaxAmt: number;
      if (o.exclusiveTaxAmt != null) {
        detailExclusiveTaxAmt = o.exclusiveTaxAmt;
      } else {
        if (this.selectedArea === ERSConstants.Area.TW) {
          const amount1 = new Decimal(o.expenseAmt);
          if (sceneExtra?.isvatdeductable) {
            detailExclusiveTaxAmt = amount1.div(1.05).toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP).toNumber();
          } else {
            detailExclusiveTaxAmt = amount1.toNumber();
          }
        } else {
          const inv = o.invoiceDetailList?.length === 1 ? o.invoiceDetailList[0] : null;
          if (inv) {
            detailExclusiveTaxAmt = inv.amount != null ? Number(inv.amount) : (inv.oamount != null && inv.taxamount != null ? Number(inv.oamount) - Number(inv.taxamount) : o.expenseAmt);
          } else {
            detailExclusiveTaxAmt = o.expenseAmt;
          }
        }
      }
      // payload 的 taxexpense 一律走存 DB 規則
      const detailTaxexpense = this.getPersistedDetailTaxAmount(o, detailExclusiveTaxAmt);
      const detailTaxLossTotals = this.getDetailTaxLossTotals(
        o.invoiceDetailList,
        Number(o.expenseAmt ?? 0),
        Number(o.exchangeRate || this.exchangeRate || 1),
        o.curr,
        this.curr,
      );
      totalTaxLoss += Number(detailTaxLossTotals.baseTaxLoss ?? 0);
      return {
        rno: rno,
        seq: o.seq,
        advancerno: o.advanceRno,
        advanceamount: o.advanceAmount,
        advancecurrency: o.advanceCurrency,
        expcode: sceneData.expensecode,
        expname: this.commonSrv.buildCashDetailExpenseFields(sceneData, this.selectedArea, this.expensecodeList).expname,
        senarioname: o.scenarioTypeName,
        deptList: o.attribDeptList,
        location: o.startingPlace,
        city: o.cityOnBusiness,
        rdate: o.feeDate,
        cartype: o.carType ?? 0,
        journey: o.kil,
        summary: o.digest,
        gotime: o.startingTime,
        backtime: o.backTime,
        currency: o.curr,
        basecurr: this.curr,
        amount1: Number(o.expenseAmt),
        rate: o.exchangeRate,
        baseamt: this.formatService.roundMoneyByCurrency(Number(o.toLocalAmt), this.curr),
        acctcode: sceneData?.accountcode,
        acctname: sceneData?.accountname,
        amount: this.formatService.roundMoneyByCurrency(Number(o.actualAmt), this.curr),
        taxexpense: Number(detailTaxexpense),
        exclusiveTaxAmt: Number(detailExclusiveTaxAmt),
        senarioid: o.senarioid,
        taxloss: Number(detailTaxLossTotals.baseTaxLoss ?? 0), // 当前这筆報銷的本位幣稅損
        expDigest: (this.duplicateExpenseDigest ? this.dupExpenseMsg + this.commonSrv.FormatString(this.translate.instant('dupExpenseTips'), this.duplicateExpenseDigest) : '') + (this.checkInvMsg ? this.checkInvMsg + this.translate.instant('checkPRAttach') : ''),
        projectcode: this.headForm.controls.projectCode.value,
        remarks: o.remarks,
        payeeId: this.headForm.controls.emplid.value,
        payeename: this.headForm.controls.payee.value,
      };
    });
    formData.append('detail', JSON.stringify(listData));
    let detailData = totalDetailTableData.map((o) => {
      return {
        seq: o.seq,
        item: Number(o.index),
        invcode: o.invoiceCode,
        invno: o.invoiceNo,
        amount: Number(o.amount),
        taxloss: Number(o.taxLoss),
        curr: o.curr,
        undertaker: o.affordPartyValue,
        invdate: o.invdate,
        taxamount: Number(o.taxamount),
        oamount: Number(o.oamount),
        invstat: o.invstat,
        abnormalamount: Number(o.abnormalamount),
        paymentName: o.paymentName,
        paymentNo: o.paymentNo,
        collectionName: o.collectionName,
        collectionNo: o.collectionNo,
        expdesc: o.expdesc,
        expcode: o.exTips,
        invdesc: o.invdesc,
        invtype: o.invtype,
        invtypecode: o.invtypecode,
        abnormalreason: o.expdesc,
        abnormal: o.disabled ? 'N' : 'Y',
        invoiceid: o.invoiceid,
        invabnormalreason: o.invabnormalreason,
        sellerTaxId: o.collectionNo,
        filepath: o.filepath,
        source: o.source,
      };
    });
    formData.append('inv', JSON.stringify(detailData));

    let invoiceFileData = totalFileList.map((o) => {
      return {
        rno: rno,
        seq: o.seq,
        item: o.index,
        filetype: o.type,
        filename: o.filename || o.name,
        tofn: o.tofn,
        ishead: 'N',
        key: o.uid,
        path: o.path,
      };
    });
    let attachFileData = totalAttachList.map((o) => {
      return {
        rno: rno,
        seq: o.seq,
        item: o.index,
        filetype: o.type,
        filename: o.filename || o.name,
        tofn: o.tofn,
        category: o.category,
        ishead: 'N',
        status: 'F',
        key: o.uid,
        path: o.path,
      };
    });
    let indx = 0;
    let attachmentData = this.attachmentList.map((o) => {
      return {
        rno: rno,
        seq: 0,
        item: ++indx,
        filetype: o.type,
        filename: o.filename || o.name,
        tofn: o.tofn,
        ishead: 'Y',
        status: 'F',
        key: o.uid,
      };
    });
    formData.append(
      'file',
      JSON.stringify(attachmentData.concat(attachFileData))
    );

    let amountData = {
      rno: rno,
      currency: currency,
      amount: roundMoney(this.headForm.controls.appliedTotal.value),
      actamt: roundMoney(this.headForm.controls.actualTotal.value),
      taxloss: totalTaxLoss
    };
    formData.append('amount', JSON.stringify(amountData));

    totalAttachList.forEach((file: any) => {
      formData.append(file.uid, file.originFileObj);
    });
    this.attachmentList.forEach((file: any) => {
      formData.append(file.uid, file.originFileObj);
    });
    return formData;
  }
  // 比较审批人
  compareFn = (o1: Approver, o2: Approver): boolean => o1 && o2 && o1.emplid === o2.emplid && o1.name === o2.name && o1.nameA === o2.nameA && o1.display === o2.display;
  /**
   * 选择收款人
   */
  selectedUser(event: any) {
    this.isSpinning = false;
    this.headForm.controls.emplid.setValue(event?.emplid);
    this.headForm.controls.payee.setValue(event?.name);
  }
  /**
   * 获取支付方式
   */
  getPaymentList() {
    const queryParam = {
      pageIndex: 1,
      pageSize: 10,
      data: { category: 'payment_method' },
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryDataDictionary,
      queryParam
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.paymentWayList = res.body.data;
        this.paymentWayList.map((o) => {
          if (!this.headForm.controls.rno.value) {
            this.headForm.controls.paymentWay.setValue(o.value);
          }
        });
        // 只有 companyCode 不为 US,MX 且沒有權限時才过滤掉 value 为 '8' 現金
        if (!this.authCashReceiver &&
          this.selectedArea != ERSConstants.Area.MX &&
          this.selectedArea != ERSConstants.Area.US) {
          this.paymentWayList = this.paymentWayList.filter(o => o.value !== '8');
        }
      }
    });
  }
  /**
   * 获取公司代码
   */
  getCategoryList(userId: string) {
    this.selectedArea = '';
    this.selectedVatrate = 0;
    this.companyList = [];
    const queryParam = {
      userId: userId,
    };
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryCategoryListByUserId, { userId: userId }).subscribe((res) => {
        if (res && res.status === 200 && res.body != null) {
          this.companyList = this.commonSrv.excludeWHKHFromFormCompanyList(res.body.data || [] as BDcompanyCategory[]);
          if (this.companyList.length > 0) {
            this.companyList.sort((a, b) => {
              // 按 primary 排序，true 的排在前面
              if (a.primary !== b.primary) {
                return a.primary ? -1 : 1;
              }
              // 如果 primary 相同，则按 companyCategory 排序（假设是字符串）
              if (a.companyCategory < b.companyCategory) {
                return -1;
              } else if (a.companyCategory > b.companyCategory) {
                return 1;
              }
              // 如果 primary 和 companyCategory 都相同，保持原顺序
              return 0;
            });
            //如果只有一笔或第一笔Primary是true时默认选择带入公司代码
            if ((this.companyList.length === 1 || this.companyList[0].primary) && !this.headForm.controls.rno.value) {
              this.headForm.controls.companyCode.setValue(this.companyList[0].companyCategory);
              this.curr = this.companyList[0].baseCurrency;
              this.selectedArea = this.companyList[0].area;
              this.selectedVatrate = this.companyList[0].vatrate;
              this.selectedCompanySap = this.companyList[0].companySap;
            }
            //暂存单据根据公司别带入所选区域，金额取整判断要用
            this.selectedArea = this.companyList.find((o) => o.companyCategory == this.headForm.controls.companyCode.value)?.area;
          }
        }
      });
  }

  /**
   * 更新选定的地区信息
   */
  updateSelectedArea() {
    this.selectedArea = '';
    // 清空部门列表数据，确保切换公司后显示正确的部门
    this.deptList = [];
    // 清空WHQ上傳文件提示信息
    this.attachmentNoticeForWHQList = [];
    this.attachmentNoticeForWHQListTemp = [];

    if (this.headForm.controls.companyCode.value) {
      this.companyList.forEach((o) => {
        if (o.companyCategory == this.headForm.controls.companyCode.value) {
          this.selectedArea = o.area;
          return;
        }
      });
      // 切换公司后，如果有attribDeptListControl，需要重置已选的部门值
      if (this.attribDeptListControl && this.attribDeptListControl.length > 0) {
        this.attribDeptListControl.forEach(control => {
          if (this.listForm.controls[control.deptIdControl]) {
            this.listForm.controls[control.deptIdControl].setValue(null);
          }
        });
      }

      // 根据新的公司代码获取部门列表
      if (this.costdeptid) {
        this.getDeptList(this.costdeptid);
      }

    }
  }
  /**
   * 判断是否需要显示要上缴纸质发票提示信息
   */
  requirePaperInvoiceTips() {
    this.requirePaperInvoice = false
    if (this.selectedArea === ERSConstants.Area.TW) {
      this.requirePaperInvoice = false;
    } else if (this.selectedArea === ERSConstants.Area.CN) {
      if (this.listForm.controls.invoiceDetailList.validator !== null) {
        if (this.listForm.controls.invoiceDetailList.value.length > 0) {
          this.listForm.controls.invoiceDetailList.value.forEach(e => {
            //判断选中的发票的来源，全部是发票池的就隐藏提示信息
            if (e.source !== ERSConstants.InvoiceSource.InvoicePool) {
              this.requirePaperInvoice = true;
              return;
            }
          });
        } else {
          this.requirePaperInvoice = true;
        }
      }
    }
  }
  /**
   * 根据费用代码获取场景信息，判断是否需要上缴纸质发票
   */
  getSenarioByExpenseCode(expenseCode: string) {
    // 构造 HttpParams
    let params = new HttpParams()
      .set('pageIndex', this.pageIndex.toString())
      .set('pageSize', this.pageSize.toString());
    // 展平嵌套对象
    params = params.set(`data.ExpenseCode`, expenseCode);
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioByExpenseCode, { params }
    ).subscribe((res) => {
      this.requirePaperAttach = false;
      if (res && res.status === 200 && res.body != null) {
        let senario = res.body.data;
        if (senario) {
          if (senario?.requiresinvoice === 'Y') {
            if (senario.invtypecode?.split(',').includes('INV014')) {
              this.requirePaperAttach = false;
            } else {
              this.requirePaperAttach = true;
            }
          }
        }
      }
    });
  }
  /**
   * 根据场景ID获取场景信息
   */
  async getSenarioById(id: string): Promise<any> {
    return firstValueFrom(
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioById + id,
        null
      )
    );
  }
  /**
   * 根据部门ID和公司代码获取成本中心
   */
  async getGetCostDeptid(deptid: string, company: string): Promise<any> {
    // 构造 HttpParams
    let params = new HttpParams()
      .set('deptid', deptid)
      .set('company', company);
    return firstValueFrom(
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCostDeptid + '?deptid=' + deptid + '&company=' + company,
        null
      )
    );
  }
  /**
   * WTX公司檢查vcfcode是否存在
   */
  async checkVcfcodeSubmit() {
    if (this.headForm?.controls?.paymentWay?.value != '8') {
      const [vendercodeByVcf, vcfIsExit] = await Promise.all([
        firstValueFrom(this.commonSrv.CheckAppconfigByCompany('getVendorCodeByVcf', this.headForm.controls.companyCode.value)),
        firstValueFrom(this.VcfCodeIsExit(this.headForm.controls.companyCode.value, this.headForm.controls.emplid.value))
      ]);

      if (vendercodeByVcf && !vcfIsExit) {
        await this.getVCFMaintainGroup(this.headForm.controls.companyCode.value);
        return false;
      }
    }
    return true;
  }
  /**
   * 新增校驗：WTX公司+现金+金额>100禁止新增
   */
  async checkcashLimit() {
    const company = this.headForm?.controls?.companyCode?.value;
    const payWay = this.headForm?.controls?.paymentWay?.value;
    const validamount = this.headForm?.controls?.actualTotal?.value;
    const exchangeRate = this.exchangeRate || 1;
    const validbaseAmt = validamount * exchangeRate;
    if (company === 'WTX' && payWay === '8' && validbaseAmt > 100) {
      return false;
    } else { return true; }
  }

  /**
   * WTX公司檢查vcfcode是否存在
   */
  VcfCodeIsExit(company: string, payeeId: string): Observable<boolean> {
    const url = `${this.EnvironmentconfigService.authConfig.ersUrl}${URLConst.GetVendorCodeByVcf}?company=${company}&payeeId=${payeeId}`;
    return this.Service.Post(url, null).pipe(
      map((res) => {
        if (res?.status === 200) {
          return res.body;
        } else {
          return false;
        }
      })
    );
  }
  // 获取维护vcfcode的群组
  getVCFMaintainGroup(company: string) {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetVCFCodeMaintainGroup,
      { company: company }
    ).subscribe(async (res) => {
      if (res && res.status === 200) {
        if (res.body.status == 1) {
          this.vcfcodeShowGroup = res.body.data;
          this.vcfcodeSampleUrl = res.body.message;
        } else {
          this.vcfcodeShowGroup = null;
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });

  }
  /**
   * 获取高级场景列表
   */
  getAdvanceSceneList() {
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioByExpenseCode,
      { Companycategory: this.headForm.controls.companyCode.value, Category: "reimbursement", Keyword: this.listForm.controls.scene.value || '' }
    ).subscribe(async (res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.advanceSceneList = res.body.data;
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }
  /**
   * 获取预支提醒公司信息
   */
  async GetAdvanceRemindCompanyInfo(): Promise<any> {
    return firstValueFrom(
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetAdvanceRemindCompanyInfo,
        null
      )
    );
  }
  /**
   * 输入框字符过滤
   */
  sanitizeInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const allowedChars = /^[a-zA-Z0-9!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?]*$/;
    input.value = input.value.split('').filter((char) => allowedChars.test(char)).join('');
    this.headForm.controls.ext.setValue(input.value); // 更新表单值
  }
  /**
   * 获取申请人公司信息
   */
  getApplyCompany(userId: string) {
    if (!userId) {
      return;
    }
    let companyList: any[] = [];
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryCategoryListByUserId, { userId: userId }).subscribe((res) => {
        if (res && res.status === 200 && res.body != null) {
          res.body.data?.map((o) => {
            companyList.push({
              companyCategory: o.companyCategory,
              primary: o.primary,
              baseCurrency: o.baseCurrency,
              area: o.area,
              vatrate: o.vatrate,
              companysap: o.companySap,
            });
          });
          if (companyList.length > 0) {
            companyList.forEach(element => {
              if (element.primary) {
                this.applicantCompany = element.companyCategory;
                return;
              }
            });
          }
        }
      });
  };
  // 打开新增发票模态框
  showAddInvliceModalNew() {
    this.addInvoicesComponent.showAddInvoiceModal(); // 调用子组件方法
  }
  // 子组件调用父组件的方法
  onInvoiceAdded(Id: any) {
    // 再调用另一个子组件的方法
    this.invoicesModal.addInvoiceToSelect(Id);
  }
  // 检查重复费用摘要
  checkDuplicateExpenseDigest() {
    if (!(this.duplicateExpenseDigest || '').trim()) {
      this.message.error(this.translate.instant('fill-in-form'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    //检查WTX公司选择现金支付的情况下的本位币是否超过100
    if (this.headForm.controls.companyCode.value === 'WTX' && this.headForm.controls.paymentWay.value === '8') {
      const localCurrencyAmount = this.headForm.controls.localCurrencyAmount.value;
      if (localCurrencyAmount > 100) {
        this.message.error(this.translate.instant('localCurrencyExceedsLimit'), {
          nzDuration: 6000,
        });
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }
    }

    this.showDuplicateExpenseModal = false;
    if (this.action === 'save') {
      this.save();
    } else {
      this.submit("submit");
    }
  }
  /**
   * 检查重复费用（僅在 submit 時呼叫）
   */
  async checkDuplicateExpenseBeforeSubmit() {
    // 清空之前的檢核結果
    this.dupExpenseMsg = '';
    this.duplicateExpenseDigest = '';
    //检查是否有重复开单
    console.log('this.listTableData', this.listTableData)
    let detailDtos = this.listTableData.map((o) => {
      let sceneData = this.allSceneList.filter((i) => i.id == o.scene)[0];
      return {
        rno: this.headForm.controls.rno.value,
        keep: null,
        rdate: o.feeDate,
        expcode: sceneData?.expensecode,
        amount1: o.expenseAmt,
        formcode: ERSConstants.FormCode.CASH_1,
        company: this.headForm.controls.companyCode.value,
        payeeid: this.headForm.controls.emplid.value,
        costdeptid: o.attribDeptList?.length === 1 ? o.attribDeptList[0].deptId : null,//有多个分摊部门时不检查
        collectionNo: o.invoiceDetailList[0]?.collectionNo,
      }
    });
    let checkRes = await this.commonSrv.getDuplicateFormInfo(detailDtos);
    if (checkRes.body.data) {
      let idx = 1;
      this.listTableData.forEach((o) => {
        let sceneData = this.allSceneList.filter((i) => i.id == o.scene)[0];
        sceneData?.expensecode;
        checkRes.body.data.some(d => {
          if (formatDateOnly(d.rdate) == o.feeDate && d.expcode == sceneData?.expensecode && d.amount1 == o.expenseAmt) {
            // 有重复
            this.dupExpenseMsg += this.commonSrv.FormatString(
              this.translate.instant('duplicateExpenseWarning'),
              idx,
              d.rno,
              d.cuser,
            ) + '<br>';
            return true;
          }
        });
        idx++;
      });
    }
  }
  /**
   * 保存或提交前检查是否有重复费用
   */
  async checkBeforeSaveAndSubmit(action: string) {
    this.isSpinning = true;
    this.isSaveLoading = true;
    this.action = action;

    // 只在 TW开单 時才檢核重複費用
    if (this.selectedArea === ERSConstants.Area.TW) {
      await this.checkDuplicateExpenseBeforeSubmit();

      if (this.dupExpenseMsg) {
        this.showDuplicateExpenseModal = true;
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }
    }
    // 執行保存或提交
    if (action === 'save') {
      this.save();
    } else if (action === 'PreviewApprovalProcess') {
      this.submit("PreviewApprovalProcess");
    }
    else {
      this.submit("submit");
    }
  }
  /**
   * 获取费用代码列表
   */
  GetExpenseList() {
    this.expensecodeList = [];
    this.Service.doGet(URLConst.GetExpenseList, null).subscribe((res) => {
      if (res && res.status === 200) {
        this.expensecodeList = res.body.data;
      }
      else { this.message.error(res.message); }
      this.isSpinning = false;
    });
  }
  /**
   * 根据费用代码获取本地化名称
   */
  getExpenseCategoryLocalizedName(expcode: string): string {
    const item = this.expensecodeList.find(item => item.expcode === expcode);

    if (item) {
      const localizedName = this.commonSrv.getExpenseNameByArea(this.selectedArea, item);
      return `${expcode}|${localizedName}`;
    }

    // 如果找不到匹配项，返回原始值
    return expcode;
  }
  /**
   * 查詢有無相似的Uber報銷單
   */
  getUberData(): Promise<boolean> {
    return new Promise<boolean>((resolve) => {
      this.queryParam = {
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        data: {
          // 後端改為依據傳入 rno 的明細 rdate 區間計算「近一個月」
          rno: this.headForm.controls.rno.value,
          cname: this.headForm.controls.applicantName.value,
          deptid: this.headForm.controls.dept.value,
          company: this.headForm.controls.companyCode.value,
          payeeId: this.headForm.controls.emplid.value,
          payeename: this.headForm.controls.payee.value,
          requestAmount: this.convertToDecimal(this.headForm.controls.appliedTotal.value),
          currency: this.companyList.find(x => x.companyCategory === this.headForm.controls.companyCode.value)?.baseCurrency,
        },
      };

      this.Service.Post(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetUberMonthAgo + `?checkoneMonthAgo=true`,
        this.queryParam
      ).subscribe(
        (res) => {
          if (res && res.status === 200 && res.body.status === 1) {
            const list = res.body.data;

            if (!list || list.length === 0) {
              resolve(true);
              return;
            }

            let rnoList = list
              .map((item: any) => {
                const firstDetail = item.detail?.[0];
                return {
                  id: item.head?.rno,
                  status: item.head?.status,
                  amount: item.head?.amount,
                  payeename: item.head?.payeename,
                  rdate: firstDetail?.rdate,
                  origin: firstDetail?.origin,
                  destination: firstDetail?.destination,
                };
              })
              .filter((obj: any) => !!obj.id && !!obj.status);

            const modalRef = this.modal.warning({
              nzTitle: this.translate.instant('menu.report-uber-transactional-query'),
              nzContent: TransactionModalComponent,
              nzClassName: 'custom-scroll-modal',
              nzWidth: 800,                          // 或 nzStyle: { width: '800px' }
              nzBodyStyle: {
                maxHeight: '600px',                  // body 最大高度
                overflow: 'auto',                    // 顯示 X/Y 捲軸（需要時）
                overflowX: 'auto',                   // 強制支援水平捲軸
                overflowY: 'auto'
              },
              nzOkText: this.translate.instant('submitCheck'),
              nzCancelText: this.translate.instant('cancel'),
              nzOnOk: () => resolve(true),
              nzOnCancel: () => resolve(false),
            });

            // 手动绑定数据到子组件的 rnoList
            const instance = modalRef.getContentComponent(); // 获取子组件实例
            instance.rnoList = rnoList; // 手动赋值 rnoList 数据

          } else {
            resolve(false);
          }
        },
        (err) => {
          console.log(err);
          resolve(false);
        }
      );
    });
  }
  /**
   * 根据发票号码获取前后发票号码
   */
  getPreInvnoAndAfterInvno(invno: string = '') {
    if (invno.length !== 10) return;
    let preInvno = '';
    let afterInvno = '';
    const secondChar = invno.charAt(1);
    if (/\d/.test(secondChar)) {
      //发票号码为1位字母+9位数字
      let num = Number(invno.substring(1)) - 1;
      preInvno = invno.substring(0, 1) + num.toString().padStart(9, '0');
    } else {
      //发票号码为2位字母+8位数字
      let num = Number(invno.substring(2)) + 1;
      afterInvno = invno.substring(0, 2) + num.toString().padStart(8, '0');
    }
  }
  /**
   * 检查发票是否重复
   */
  async checkInvocie() {
    this.checkInvMsg = '';
    if (this.selectedArea === ERSConstants.Area.TW) {
      let invs = [];
      this.listTableData.map((o) => {
        let sceneData = this.allSceneList.filter((i) => i.id == o.scene)[0];
        if (sceneData?.expensecode === 'EXP07' || sceneData?.expensecode === 'EXP09' || sceneData?.expensecode === 'EXP14' || sceneData?.expensecode === 'EXP16' || sceneData?.expensecode === 'EXP19') {
          invs = o.invoiceDetailList.map((i) => {
            return {
              invno: i.invoiceNo,
              costDept: o.attribDept,
              projectCode: this.headForm.controls.projectCode.value,
            }
          });
        }
      });
      if (invs) {
        let checkRes = await this.commonSrv.getInvoiceInfo(invs);
        if (checkRes.body.data) {
          let idx = 1;
          this.listTableData.map((o) => {

            o.invoiceDetailList.map((i) => {
              let mapInv = checkRes.body.data.filter(d => d.originalInvno === i.invoiceNo);
              if (mapInv?.length === 1) {
                this.checkInvMsg += this.commonSrv.FormatString(
                  this.translate.instant('checkInvnoWarning'),
                  idx,
                  mapInv[0].originalInvno,
                  mapInv[0].invno,
                  '',
                  mapInv[0].rno,
                  '',
                ) + '<br>';
                return true;
              }
              if (mapInv && mapInv.length >= 2) {
                this.checkInvMsg += this.commonSrv.FormatString(
                  this.translate.instant('checkInvnoWarning'),
                  idx,
                  mapInv[0].originalInvno,
                  mapInv[0].invno,
                  mapInv[1].invno,
                  mapInv[0].rno,
                  mapInv[1].rno,
                ) + '<br>';
                return true;
              }
            });
            idx++;
          });
        }
      }
    }

  }
  /**
   * 报销情景改变事件
   */
  onExpenseSenarioChange(value): void {
    if ((this.headForm.controls.companyCode.value === 'WHQ' || this.headForm.controls.companyCode.value === 'WIH') && !!value) {
      //添加发票时，台湾发票需要根据报销情景的是否为VAT，来决定是否带出税额，税率相关栏位
      this.selectedScenario = value;

    }
  }

  /**
   * 动态格式化函数
   */
  dynamicFormatter(value: any): string {
    if (this.selectedArea === 'TW') {
      return this.formatService.formatNumberRoundedInteger(value);
    }
    return this.formatService.formatNumber(value);
  }
  /**
   * 千分位 轉 number
   */
  convertToDecimal(value: any): number | null {
    if (!value) {
      return null; // 如果值無效，返回 null
    }

    // 如果值是字串，去掉逗號等格式符號，並嘗試將其轉為數字
    if (typeof value === 'string') {
      const numericValue = value.replace(/,/g, ''); // 去掉千分符
      const parsedValue = parseFloat(numericValue); // 將字串轉換為浮點數
      if (isNaN(parsedValue)) {
        return null; // 如果無法轉為數字，返回 null
      }
      return parsedValue;
    }

    // 如果值已經是數字型態，直接返回
    if (typeof value === 'number') {
      return value;
    }

    // 如果值是其他無效型態，返回 null
    return null;
  }
  onBlurExpenseAmt() {
    const curr = (this.listForm?.controls?.curr?.value ?? '').toString().toUpperCase();
    if (curr === 'NTD') {
      this.formatService.roundFormControlValue(this.listForm, 'expenseAmt', 0);
    }
  }
  DownloadInvs() {
    let totalDetailTableData = [];
    this.listTableData.map((o) => {
      o.invoiceDetailList.map((i) => {
        i.scenarioTypeName = this.allSceneList.find(x => x.id === o.scene)?.senarioname;
        i.rno = this.headForm.controls.rno.value;
      });
      totalDetailTableData = totalDetailTableData.concat(o.invoiceDetailList);
    });
    this.commonSrv.DownloadInvs(totalDetailTableData);
  }

  uploadOtherTips: string = ""; //上傳其他佐證提示
  get uploadOtherTipsShow(): boolean {
    if (!this.listTableData?.length) {
      this.uploadOtherTips = '';
      return false;
    }

    return this.listTableData.some(item => {
      const scene = this.allSceneList.find(s => s.id === item.senarioid);
      this.uploadOtherTips = scene?.attachmentnotice || '';
      return scene?.attachmentnotice?.length > 0;
    });
  }

  uploadOtherTypeTips: string = "";//上傳其他佐證類型
  get uploadOtherTypeTipsShow(): boolean {
    if (!this.listTableData?.length || this.selectedArea !== 'TW') {
      this.uploadOtherTypeTips = '';
      return false;
    }

    return this.listTableData.some(item => {
      const scene = this.allSceneList.find(s => s.id === item.senarioid);
      this.uploadOtherTypeTips = scene?.attachmentname || '';
      return this.uploadOtherTypeTips && scene?.requiresattachment === true;
    });
  }

  get requiresattachmentShow(): boolean { //需上傳佐證文件
    if (!this.listTableData?.length) return false;

    return this.listTableData.some(item => {
      const scene = this.allSceneList.find(s => s.id === item.senarioid);
      return scene?.requiresattachment === true;
    });
  }

  /** 明細有發票內容時，幣別欄位唯讀（新增/編輯彈窗皆適用） */
  get isCurrencyReadOnly(): boolean {
    const list = this.listForm?.get('invoiceDetailList')?.value;
    return Array.isArray(list) && list.length > 0;
  }

  get requirePaperInvoiceShow(): boolean { //需繳交紙本發票
    if (!this.listTableData?.length) return false;

    return this.listTableData.some(item => {
      const scene = this.allSceneList.find(s => s.id === item.senarioid);
      return scene?.requirespaperattachment === true;
    });
  }

  /*
  被回退的單據檢查沖銷的預支金是否有發生變化是否還能符合沖銷金額
  */
  checkDetailAdvanceAmount() {
    if (this.listTableData?.length > 0) {
      //檢查重新送出的單據沖銷預支金的金額與可沖銷金額
      let abnormalChargeAgainst = false;
      this.listTableData.forEach(x => {
        if (x.advanceRno) {
          const advanceData = this.chargeAgainstTableData.filter(
            (f) => f.advanceFundRno == x.advanceRno
          )[0];
          if (advanceData) {
            const notChargeAmtDec = advanceData?.notChargeAgainstAmt ?? 0;
            if (notChargeAmtDec < x.toLocalAmt) {
              //预支金可冲销金额小于原本单据申请的金额时，更新明细的可冲销金额
              x.advanceAmount = notChargeAmtDec;
              abnormalChargeAgainst = true;
            }
          } else {
            //明细使用的预支金单已不在可选冲销单里面,清空这笔明细的预支金内容
            x.advanceAmount = null;
            x.advanceRno = null
            abnormalChargeAgainst = true;
          }
        }
      });
      if (abnormalChargeAgainst) {
        this.setStatistic();
        this.message.warning(this.translate.instant('abnormalChargeAgainst'));
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }
    }
  }

  print() {
    this.commonSrv.print(new Set<string>([this.headForm.controls.rno.value]))
  }
}
