import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import {
  UntypedFormBuilder,
  UntypedFormControl,
  UntypedFormGroup,
  Validators,
} from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import {
  NzShowUploadList,
  NzUploadChangeParam,
  NzUploadFile,
  UploadFilter,
} from 'ng-zorro-antd/upload';
import { ExceptionDetail, ExpenseInfo } from './classes/data-item';
import { ExpenseTableColumn, DetailTableColumn } from './classes/table-column';
import { format } from 'date-fns';
import { Guid } from 'guid-typescript';
import { BehaviorSubject, catchError, debounceTime, filter, firstValueFrom, map, Observable, Observer, switchMap } from 'rxjs';
import { CommonService } from 'src/app/shared/service/common.service';
import { FormatService } from 'src/app/shared/service/format.service';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { HttpParams } from '@angular/common/http';
import { Approver } from 'src/app/shared/models/assign-step';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { ERSConstants } from 'src/app/common/constant';
import { AuthService } from 'src/app/shared/service/auth.service';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item'
import { AddInvoicesComponent } from 'src/app/ERS-Pages/add-invoices/add-invoices.component';
import { InvoicesModalComponent } from 'src/app/ERS-Pages/_components/invoices-modal/invoices-modal.component';
import { InvoiceDataService } from '../add-invoices/classes/invoice-data.service';
import { dateToString2, convertToAsiaTime, formatDateOnly } from 'src/app/shared/service/date';
import { OverdueChargeAgainstDetail } from '../rq101/classes/data-item';
import { chargeAgainstTableColumn } from '../rq101/classes/table-column';
import Decimal from 'decimal.js';
import { SignPreviewList } from '../_components/sign-preview/classes/data-item';
import { SignPreviewTemplateComponent } from '../_components/sign-preview/sign-preview.component';
@Component({
  standalone: false,
  selector: 'app-rq201',
  templateUrl: './rq201.component.html',
  styleUrls: ['./rq201.component.scss'],
})
export class RQ201Component implements OnInit, OnDestroy {
  @ViewChild('addInvoicesRef') addInvoicesComponent: AddInvoicesComponent;
  @ViewChild('invoicesModalRef') invoicesModal: InvoicesModalComponent;
  @ViewChild('signPreviewComp') signPreviewComp!: SignPreviewTemplateComponent;
  navigationSubscription;
  //#region 参数
  nzFilterOption = (input, option) => {
    // 模糊匹配目標：nickname 或 name
    const matchItem = this.customerList.find((o) => {
      return (
        o.name.toLowerCase().includes(input.toLowerCase()) || // 匹配 name
        o.nickname.toLowerCase().includes(input.toLowerCase()) // 匹配 nickname
      );
    });

    // 如果找到了匹配項目，則進入返回條件
    if (matchItem) {



      // 判斷選項的 nzValue 是否匹配 nickname 或 name 的模糊查詢
      return (
        option.nzValue.toLowerCase() === matchItem.nickname.toLowerCase()
      );
    }

    return false; // 沒有找到匹配項目，返回 false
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
  customerList: any[] = [];
  originCustomerList: any[] = [];
  curr: string;
  costdeptid: any = { deptId: null, deptName: null, deptLabel: null };
  isaccount: boolean = false;
  showModal: boolean = false;
  exceptionModal: boolean = false;
  tipModal: boolean = false;
  vcfTipModel: boolean = false;
  isSaveLoading: boolean = false;
  detailListTableColumn = DetailTableColumn;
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
  /** 不含稅金額：優先明細；無則 TW 依報銷情景可抵扣時 5%*/
  getDetailPriceExcludingTax(data: ExpenseInfo): number {
    if (data?.exclusiveTaxAmt != null && this.selectedArea !== ERSConstants.Area.VN) return data.exclusiveTaxAmt;
    const amount1 = new Decimal(data?.appliedAmount ?? 0);
    const isNtd = (data?.curr ?? '').toString().toUpperCase() === 'NTD';
    const decimals = isNtd ? 0 : 2;
    if (this.selectedArea === 'TW') {
      // 若明細未帶 senarioid（listForm 未包含該欄位），fallback 使用目前選取的報銷情景 senarioInfo
      const senarioId = (data as any)?.senarioid ?? this.senarioInfo?.id;
      const scene = this.sceneList?.find((s: any) => s.id === senarioId) ?? this.senarioInfo;
      if (scene?.isvatdeductable) {
        return amount1.div(1.05).toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP).toNumber();
      }
      return amount1.toNumber();
    }
    // 非 TW：以表單「申請金額」為不含稅金額
    const applied = data?.appliedAmount ?? 0;
    if (applied != null && applied !== 0 && this.selectedArea !== ERSConstants.Area.VN) return Number(applied);
    const inv = data?.invoiceDetailList?.length === 1 ? data.invoiceDetailList[0] : null;
    if (inv != null) {
      const amt = inv.amount ?? (inv.oamount != null && inv.taxamount != null ? (Number(inv.oamount) - Number(inv.taxamount)) : null);
      if (amt != null) return Number(amt);
    }
    return amount1.toNumber();
  }
  /** 稅額：TW 才用「申請金額 - 稅前金額」推導；非 TW 直接取發票稅額（不另外計算） */
  getDetailTaxAmount(data: ExpenseInfo): number {
    const amount1 = new Decimal(data?.appliedAmount ?? 0);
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
  /**
   * 存 DB 的明細稅額：
   * TW 維持「申請金額 - 不含稅金額」；
   * 非 TW 若對應單張發票，依申請金額占該發票含稅總額比例分攤發票稅額，避免部分請款時出現負值。
   */
  getPersistedDetailTaxAmount(data: ExpenseInfo, detailExclusiveTaxAmt?: number): number {
    const amount1 = new Decimal(data?.appliedAmount ?? 0);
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
  /** 明細表「不含稅金額」「稅額」顯示格式：NTD 為整數，非 NTD 為有小數最多兩位*/
  getDetailTaxNumberFormat(data: ExpenseInfo): string {
    const curr = (data?.curr ?? '').toString().toUpperCase();
    return curr === 'NTD' ? '1.0-0' : '1.0-2';
  }
  /** 彈窗申請金額/異常金額欄位小數位數：僅 TW 地區且幣別 NTD 時為 0（四捨五入到整數），否則為 2（保留兩位小數） */
  get expenseAmtFractionDigits(): number {
    const area = this.selectedArea ?? '';
    const curr = (this.listForm?.controls?.curr?.value ?? '').toString().toUpperCase();
    const isVNAndVND = area === ERSConstants.Area.VN && curr === 'VND';
    return ((area === 'TW' && curr === 'NTD') || isVNAndVND) ? 0 : 2;
  }
  totalDetailTableData: any[] = [];
  detailTableData: ExceptionDetail[] = [];
  detailTableShowData: ExceptionDetail[] = [];
  listTableData: ExpenseInfo[] = [];
  listOfAction = ['Delete'];
  selectedRno: string = null;
  advanceRemindCompany: string = '';
  vcfcodeShowGroup: string = '';
  vcfcodeSampleUrl: string = '';
  showChargeAgainst: boolean = false;
  overdueTableColumn = chargeAgainstTableColumn;
  chargeAgainstTableData: OverdueChargeAgainstDetail[] = [];
  chargeAgainstShowTableData: OverdueChargeAgainstDetail[] = [];
  keyId: number = 0;
  uid: number = 0;
  exInfo: any[] = [];
  exWarning: string[] = [];
  exTip: string = '';
  exTotalWarning: any[] = [];
  tipAffordParty = '';
  isSpinning = false;
  isAllUpload = true;
  canConfirm = this.translate.instant('confirm');
  exchangeRate = 1;
  totalFileList: NzUploadFile[] = [];
  fileList: any[] = [];
  attachmentList: NzUploadFile[] = [];
  previewImage: string | undefined = '';
  previewVisible = false;
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
  };
  isFirstLoading: boolean = true;
  frameSrc: SafeResourceUrl;
  drawerVisible: boolean = false;
  applicantInfo: any;
  userInfo: any;
  userIdList: string[] = [];
  cuser: string;
  taxRate: number = 0.25;
  //#endregion
  paymentWayList: any[] = [];
  searchChange$ = new BehaviorSubject('');
  employeeInfoList: Approver[] = [];
  isLoading = false;
  selectedArea: string = '';
  selectedVatrate: number = 0;
  onSearch(value: string): void {
    this.searchChange$.next(value);
  }
  showTypeHostObj = false;
  selectedCompanySap: string = '';
  formCustomerName: string = '';
  authCashReceiver: boolean = false;
  applicantCompany: string = '';
  showDuplicateExpenseModal: boolean = false;
  duplicateExpenseDigest: string = '';
  digestTips: string = this.translate.instant('digestLimitedTips');
  dupExpenseMsg: string = '';
  action: string = '';
  canSave = true;
  checkInvMsg: string = '';
  senarioInfo: any;
  unCheckBankCompanyLs: string[] = [];
  isReturned: boolean = false;
  isrequiresattachment: boolean = false;
  isrequiresinvoice: boolean = false;
  isrequirespaperattachment: boolean = false;
  fileCategory: string = '';
  fileRequstTips: string = '';
  descriptionNotice: string = '';
  sceneList: any[] = [];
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
    public formatService: FormatService,
    private router: Router,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
    public domSanitizer: DomSanitizer,
    private invoiceDataService: InvoiceDataService,
  ) {
    this.navigationSubscription = this.router.events.subscribe((event: any) => {
      if (event instanceof NavigationEnd) {
        this.dataInitial();
      }
    });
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
              phone: item.phone,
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

  async ngOnInit() {
    this.isSpinning = true;
    this.isFirstLoading = false;
    this.screenWidth =
      window.innerWidth < 680 ? window.innerWidth * 0.9 + 50 + 'px' : '680px';
    this.headForm = this.fb.group({
      emplid: [{ value: null, disabled: true }],
      applicantName: [{ value: null, disabled: true }],
      dept: [{ value: null, disabled: true }],
      rno: [{ value: null, disabled: true }],
      payee: [{ value: null, disabled: false }],
      payeeName: [{ value: null, disabled: true }],
      ext: [{ value: null, disabled: false }],
      applicationReason: [null],
      projectCode: [null],
      companyCode: [null, [Validators.required]],
      appliedTotal: [{ value: 0, disabled: true }],
      individualTax: [{ value: 0, disabled: true }],
      actualTotal: [{ value: 0, disabled: true }],
      totalAmount: [{ value: 0, disabled: true }],
      paymentWay: [null, [Validators.required]],
      selectedUser: [null, [Validators.required]],
      borrowedAmount: [{ value: 0, disabled: true }],
      status: [{ value: null, disabled: true }]
    });
    this.listForm = this.fb.group({
      advanceRno: [null],
      advanceAmount: [null],
      advanceCurrency: [null],
      feeDate: [null, [this.dateValidator]],
      expenseAttribDept: [null, [Validators.required]],
      curr: [null, [Validators.required]],
      appliedAmount: [null, [Validators.required]],
      toLocalCurrAmount: [null],
      exchangeRate: [null],
      entertainObject: [null, [Validators.required]],
      inputEntertainObject: [null],
      entertainDate: [null, [this.dateValidator2]],
      accompany: [null, [Validators.required]],
      digest: [null, [Validators.required]],
      remark: [null],
      invoiceTotalAmount: [null],
      disabled: [false],
      id: [this.keyId],
      invoiceDetailList: [[]],
      banquetTimespan: [null],
      seq: [null]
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
      index: [0],
      toLocalTaxLoss: [0],
      affordPartyValue: [null],
      exTips: [null],
    });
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
    this.commonSrv.GetValueByKey('NeedExpandByInvoices').subscribe((result) => {
      this.CompanysCanExpandByInvoices = result;
    });
    let unCheckBankCompany = await this.commonSrv.getNoNeedCheckBankCompany();
    this.unCheckBankCompanyLs = unCheckBankCompany?.body?.data?.split(',') || [];
    let costDeptInfo = await this.getGetCostDeptid(this.userInfo?.deptid, this.userInfo?.company);
    this.userInfo.costdeptid = costDeptInfo?.body?.data;

    this.getRnoInfo();
    this.getCategoryList(this.userInfo?.emplid);
    this.getCurrency();
    this.authService.CheckPermissionByRole([ERSConstants.AuthRole.CashReceiver]).subscribe(hasPermission => {
      this.authCashReceiver = hasPermission;
      this.getPaymentList();
    });
  }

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
            createDate:
              o.cdate == null ? null : format(new Date(o.cdate), 'yyyy/MM/dd'),
            updateUser: o.muser,
            updateDate:
              o.mdate == null ? null : format(new Date(o.mdate), 'yyyy/MM/dd'),
            disabled: false,
          });
        });
        this.taxRate = result[0]?.taxRate;
      }
    });
  }
  async columnSubscribe() {
    this.headForm.controls.payee.valueChanges.subscribe((value) => {
      if (
        !!value &&
        this.headForm.controls.payee.enabled &&
        !this.isSpinning
      ) {

        this.isSpinning = true;
        this.commonSrv.getEmployeeInfoById(value).subscribe(async (res) => {
          this.applicantInfo = res;
          this.payeeInfo = res;
          this.commonSrv.getCompanyList(value).toPromise().then(
            (data) => {
              this.payeeCompanyList = data
            });
          let costDeptInfo = await this.getGetCostDeptid(this.applicantInfo?.deptid, this.applicantInfo?.company);
          if (costDeptInfo) this.applicantInfo.costdeptid = costDeptInfo?.body?.data;
          this.costdeptid.deptId = this.applicantInfo.costdeptid;
          this.getEmployeeInfo();

          this.isSpinning = false;
          if (this.headForm.controls.emplid.value !== value && this.unCheckBankCompanyLs && this.headForm.controls.companyCode.value && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1) {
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
    this.headForm.controls.companyCode.valueChanges.subscribe(async (value) => {

      if (!!value && this.headForm.controls.companyCode.enabled) {
        if (this.unCheckBankCompanyLs && this.unCheckBankCompanyLs.indexOf(value) === -1 && this.headForm.controls.payee.value && this.headForm.controls.emplid.value && this.headForm.controls.emplid.value !== this.headForm.controls.payee.value) {
          if (!this.payeeInfo?.isaccount) {
            this.checkPayeePass = false;
          } else {
            this.checkPayeePass = true;
          }
          if (!this.checkPayeePass) {
            this.message.error(this.translate.instant('tips.illegal-payee'));
          }
        }
        this.headForm.controls.projectCode.reset();
        // 获取公司相关信息
        this.selectedArea = this.companyList.find((o) => o.companyCategory == value)?.area || '';
        this.selectedVatrate = this.companyList.find((o) => o.companyCategory == value)?.incomeTaxRate || 0;
        this.selectedCompanySap = this.companyList.find((o) => o.companyCategory == value)?.companySap || '';
        this.curr = this.companyList.find((o) => o.companyCategory == value)?.baseCurrency || '';
        // 获取部门列表并设置默认值
        if (this.costdeptid.deptId) {
          await this.getDeptList(this.costdeptid.deptId);
        } else {
          // 如果没有costdeptid，尝试用当前申请人部门
          await this.getDeptList(this.headForm.controls.dept.value);
        }
        await this.getAllCustomerList();
        await this.getTaxRate(value);
        await this.getScene();
        await this.getChargeAgainstTableData();
      }
    });
    this.detailForm.get('amount').valueChanges.subscribe((value) => {
      this.detailForm.controls.taxLoss.setValue(
        (value * this.exchangeRate * this.taxRate).toFixed(2)
      );
    });
    this.listForm.get('curr').valueChanges.subscribe((value) => {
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
            this.message.error(res.message, { nzDuration: 6000 });
            this.exchangeRate = 0;
          }
          this.afterChangeCurr(value);
        });
      } else if (value == this.curr) {
        this.exchangeRate = 1;
        this.afterChangeCurr(value);
      }

    });
    this.listForm.controls.entertainObject.valueChanges.subscribe((value) => {
      this.hostObjChange();
    });
  }

  ngOnDestroy() {
    if (this.navigationSubscription) {
      this.navigationSubscription.unsubscribe();
    }
  }

  dataInitial(): void {
    if (!this.isFirstLoading) {
      this.companyList = [];
      this.projectCodeList = [];
      this.currList = [];
      this.deptList = [];
      this.curr = null;
      this.costdeptid = { deptId: null, deptName: null, deptLabel: null };
      this.isaccount = false;
      this.showModal = false;
      this.exceptionModal = false;
      this.tipModal = false;
      this.isSaveLoading = false;
      this.totalDetailTableData = [];
      this.detailTableData = [];
      this.detailTableShowData = [];
      this.listTableData = [];
      this.keyId = 0;
      this.uid = 0;
      this.exInfo = [];
      this.exWarning = [];
      this.exTip = '';
      this.exTotalWarning = [];
      this.tipAffordParty = '';
      this.isSpinning = false;
      this.isAllUpload = true;
      this.canConfirm = this.translate.instant('confirm');
      this.exchangeRate = 1;
      this.totalFileList = [];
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
      this.ngOnInit();
    }
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-future-date'),
    },
  };

  dateValidator = (control: UntypedFormControl): { [s: string]: boolean } => {
    if (!control.value) {
      return { error: true, required: true };
    } else if (control.value > new Date()) {
      return { date: true, error: true };
    }
  };

  dateValidator2 = (control: UntypedFormControl): { [s: string]: boolean } => {
    if (!control.value) {
      return { error: true, required: true };
    } else if (control.value > new Date() && this.selectedArea != "TW") {
      return { date: true, error: true };
    }
  };
  afterChangeCurr(value): void {
    // 不再同步將幣別寫回發票清單，僅重新計算稅額與異常提示
    if (this.detailTableData.length > 0) {
      this.detailTableData.map((o) => {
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
            o.invoiceNo == null ? this.translate.instant('null') : o.invoiceNo,
            o.amount?.toLocaleString(),
            o.curr,
            o.reason,
            baseCurrencyTaxLoss?.toLocaleString(),
            o.affordParty
          );
        }
      });
    }
  }

  /** 明細有發票內容時，幣別欄位唯讀（新增/編輯彈窗皆適用） */
  get isCurrencyReadOnly(): boolean {
    const list = this.listForm?.get('invoiceDetailList')?.value;
    return Array.isArray(list) && list.length > 0;
  }

  getRnoInfo() {
    this.actRoute.queryParams.subscribe((res) => {
      if (this.isSpinning) {
        if (res && res.data && JSON.parse(res.data)) {
          let data = JSON.parse(res.data);
          if (!!data.rno) {
            let rno: string = this.crypto.decrypt(data.rno);
            this.headForm.controls.rno.setValue(rno);
            // 获取单据信息
            if (!data.user) {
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
          }
        } else {
          this.columnSubscribe();
          //预设收款人为申请人工号
          this.headForm.controls.emplid.setValue(this.userInfo?.emplid);
          let defaultUser: Approver = { emplid: this.userInfo?.emplid, name: this.userInfo?.cname, nameA: this.userInfo?.ename, display: this.userInfo?.ename };
          this.employeeInfoList.push(defaultUser);
          this.headForm.controls.selectedUser.setValue(this.employeeInfoList[0]);
          this.headForm.controls.ext.setValue(this.userInfo?.phone);
          this.getEmployeeInfo();
        }
      }
    });
  }

  async assembleFromData(value) {
    console.log("assembleFromData", value);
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
      };
      this.headForm.controls.borrowedAmount.setValue(headData.amount);
      this.headForm.controls.paymentWay.setValue(headData.paymentway);
      this.headForm.controls.ext.setValue(headData.ext);
      this.headForm.controls.applicationReason.setValue(headData?.applicationReason ?? '');
      this.headForm.controls.companyCode.setValue(headData.company);

      this.headForm.controls.emplid.setValue(headData?.cuser); //申请人
      this.headForm.controls.applicantName.setValue(headData?.cname); //申请人姓名
      this.headForm.controls.dept.setValue(headData?.deptid); //申请人部门

      let defaultUser: Approver = { emplid: headData?.payeeId, name: headData?.payeename, nameA: null, display: headData?.payeename };
      this.employeeInfoList.push(defaultUser);
      this.headForm.controls.selectedUser.setValue(this.employeeInfoList[0]);
      this.headForm.controls.payee.setValue(headData?.payeeId);
      await this.commonSrv.getCompanyList(headData?.payeeId).toPromise().then(
        (data) => {
          this.payeeCompanyList = data
        });
      this.headForm.controls.payeeName.setValue(headData?.payeename); //申请人姓名
      this.curr = headData?.currency;
      this.selectedCompanySap = headData?.companysap;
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
      let exInfoList: any = [];
      let invoiceFileList: any = [];
      listData.map((o) => {
        let selfTaxAmt = 0;
        o.invList
          .filter((i) => i.undertaker == 'self')
          .map((i) => {
            selfTaxAmt += i.taxloss;
          });

        let detailList = o.invList.map((i) => {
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

        // 折算本位幣依幣別取整
        const baseAmt = this.formatService.roundMoneyByCurrency(Number(o.baseamt), this.curr);
        this.listTableData.push({
          seq: o.seq,
          advanceRno: o.advancerno,
          advanceAmount: o.advanceamount,
          advanceCurrency: o.advancecurrency,
          feeDate: formatDateOnly(o.rdate),
          curr: o.currency,
          appliedAmount: o.amount1,
          toLocalCurrAmount: baseAmt,
          exchangeRate: o.rate,
          expenseAttribDept: o.deptid,
          entertainObject: o.object,
          accompany: o.keep,
          remark: o.remarks,
          invoiceTotalAmount: o.amount2,
          entertainDate: dateToString2(convertToAsiaTime(new Date(o.hospdate), false)),
          id: o.seq,
          disabled: false,
          selfTaxAmt: selfTaxAmt,
          actualAmt: o.amount,
          unifyCode: o.unifycode,
          inputEntertainObject: o.object,
          invoiceDetailList: detailList,
          expenseAmt: o.expenseAmt,
          digest: o.summary,
          banquetTimespan: o.flag?.toString(),
          scenarioTypeName: o.senarioname,
          senarioid: o.senarioid,
          taxexpense: o.taxexpense,
          exclusiveTaxAmt: o.exclusiveTaxAmt,
        });
        exInfoList = exInfoList.concat(o.invList);
        invoiceFileList = invoiceFileList.concat(o.fileList);
      });
      this.getChargeAgainstTableData(true);//加載完明細後再獲取預支金信息進行比對
      exInfoList.map((o) => {
        if (o.expcode != null && o.expcode != '') {
          this.exTotalWarning.push(o.expcode);
        }
        this.totalDetailTableData.push({
          seq: o.seq,
          invoiceCode: o.invcode,
          invoiceNo: o.invno,
          amount: o.amount,
          taxLoss: o.taxloss,
          curr: o.curr,
          affordParty:
            o.undertaker == 'self'
              ? this.translate.instant('individual-afford')
              : o.undertaker == 'company'
                ? this.translate.instant('company-afford')
                : '',
          disabled: o.abnormal == 'N',
          id: o.seq,
          index: o.item,
          uid: o.item,
          exTips: o.expcode,
          toLocalTaxLoss: o.taxloss,
          affordPartyValue: o.undertaker,
          reason: o.reason,
          invdate: dateToString2(convertToAsiaTime(convertToAsiaTime(new Date(o.invdate), false), false)),
          taxamount: o.taxamount,
          oamount: o.oamount,
          invstat: o.invstat,
          abnormalamount: o.abnormalamount,
          paymentName: o.paymentName,
          paymentNo: o.paymentNo,
          collectionName: o.collectionName,
          collectionNo: o.collectionNo,
          expdesc: o.expdesc,
          expcode: o.expcode,
          invdesc: o.invdesc,
          invtype: o.invtype,
          invoiceid: o.invoiceid,
          invabnormalreason: o.invabnormalreason,
          fileurl: o.fileurl,
          invoiceSource: o.source,
          invtypecode: o.invtypecode,
          expenseAmt: 0,
        });
      });
      // 组装文件
      invoiceFileList.map((o) => {
        this.totalFileList.push({
          id: o.seq,
          uid: o.item.toString(),
          name: o.filename,
          filename: o.tofn,
          status: 'done',
          url: this.commonSrv.changeDomain(o.url),
          upload: true,
          type: o.filetype,
          invoiceno: o.invoiceno,
          category: o.category,
        });
      });
      attachmentList.map((o) => {
        this.attachmentList.push({
          uid: o.item.toString(),
          name: o.filename,
          filename: o.tofn,
          status: 'done',
          url: this.commonSrv.changeDomain(o.url),
          type: o.filetype,
        });
      });
      this.keyId = this.listTableData.sort((a, b) => b.id - a.id)[0].id;
      // 重新編排 seq 順序並同步發票
      let totalInvoiceList: any[] = [];
      this.listTableData.forEach(detail => {
        totalInvoiceList = totalInvoiceList.concat(detail.invoiceDetailList || []);
      });
      this.commonSrv.reorderSeq('seq', this.listTableData, null, totalInvoiceList);
      if (this.totalDetailTableData.length > 0)
        this.uid = this.totalDetailTableData.sort(
          (a, b) => b.index - a.index
        )[0].index; // uid与index共用this.uid

      if (this.listTableData.length > 0) {
        this.headForm.controls.emplid.disable({ emitEvent: false });
        this.headForm.controls.companyCode.disable({ emitEvent: false });
      }
      this.listTableData = this.listTableData.sort((a, b) => a.id - b.id);
      this.listTableData = [...this.listTableData];
      this.attachmentList = [...this.attachmentList];
      this.setDetailTableShowData();
    }
    this.totalFileList.map(async (o) => {
      o.originFileObj = await this.commonSrv.getFileData(
        o.url,
        o.filename,
        o.type
      );
    });
    this.attachmentList.map(async (o) => {
      o.originFileObj = await this.commonSrv.getFileData(
        o.url,
        o.filename,
        o.type
      );
    });
    //加载完表单栏位内容后再打开栏位监听，以免原有的值被监听栏位逻辑覆盖
    this.columnSubscribe();
    //这里为了触发获取公司别列表
    this.getCategoryList(this.headForm.controls.payee.value);
    if (this.costdeptid.deptId) this.getDeptList(this.costdeptid.deptId);
    this.getAllCustomerList(false);
    //報銷情景
    this.getScene();
  }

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

  getEmployeeInfo() {
    if (!this.applicantInfo) {
      this.applicantInfo = this.userInfo;
    }
    this.userIdList = this.commonSrv.getUserInfo?.proxylist ?? [];
    if (this.userIdList.indexOf(this.applicantInfo.emplid) == -1) {
      this.userIdList.push(this.applicantInfo.emplid);
    }
    if (!this.headForm.controls.rno.value) {
      this.headForm.controls.emplid.setValue(this.userInfo.emplid);
      this.headForm.controls.applicantName.setValue(this.userInfo.cname);
      this.headForm.controls.dept.setValue(this.userInfo.deptid);
    }

    this.costdeptid.deptId = this.applicantInfo.costdeptid;
    this.isaccount = this.applicantInfo.isaccount;
    if (!this.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      return;
    }
    this.resetFormData(true); // 首次加載頁面
  }

  getCompanyData() {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.GetCompanyByArea,
      null
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.companyList = this.commonSrv.excludeWHKHFromFormCompanyList(res.body.data || []);
          if (
            !this.companyList.includes(this.headForm.controls.companyCode.value)
          )
            this.headForm.controls.companyCode.setValue('');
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

  getDeptList(value) {
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }
    // 只在有 value 时查询
    if (value && value.length > 0) {
      const params = {
        deptid: value,
        company: this.headForm?.controls?.companyCode?.value ?? this.applicantInfo?.company ?? this.userInfo?.company,
      };
      // 每次搜索前清空部门列表
      this.deptList = [];
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetDeptList,
        params
      ).subscribe((res) => {
        if (res && res.status === 200) {
          this.deptList = res.body.map((item) => ({
            deptId: item.deptid,
            deptName: item.descr,
            deptLabel: `${item.deptid} : ${item.descr}`,
          }));
          // 自动选中第一项（可根据弹窗状态控制）
          if (this.deptList.length > 0) {
            this.listForm.controls.expenseAttribDept.setValue(this.deptList[0].deptId);
            if (value == this.applicantInfo?.costdeptid && !this.costdeptid?.deptLabel) {
              this.costdeptid = this.deptList[0];
            }
          }
        } else {
          this.message.error(res.message, { nzDuration: 6000 });
        }
      });
    }
  }

  resetFormData(first: boolean = false) {
    let deptId = null;
    // 借鉴RQ101的方式，根据当前公司获取部门列表
    if (this.costdeptid.deptId && this.headForm.controls.companyCode.value) {
      // 调用getDeptList获取最新的部门列表
      this.getDeptList(this.costdeptid.deptId);
    } else {
      this.deptList = [];
      this.deptList.push(this.costdeptid);
    }

    deptId = this.costdeptid.deptId;

    if (first) {
      this.listForm.controls.expenseAttribDept.setValue(deptId);
      this.listForm.controls.curr.setValue(this.curr);
      this.detailForm.controls.curr.setValue(this.curr);
    } else {
      this.keyId++;
      this.listForm.reset({
        disabled: false,
        id: this.keyId,
        curr: this.curr,
        expenseAttribDept: deptId,
      });
      this.detailForm.reset({
        disabled: false,
        id: this.keyId,
        curr: this.curr,
      });
    }
  }


  getAllCustomerList(isNewForm: boolean = true) {
    this.customerList = [];
    this.originCustomerList = [];
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.GetAllCustomerName,
      { company: this.headForm.controls.companyCode.value }
    ).subscribe((res) => {
      if (res && res.status === 200) {
        const uniqueCustomerList = res.body.reduce((acc, current) => {
          const duplicate = acc.find((item) => item.name.toLowerCase() === current.name.toLowerCase());
          if (!duplicate) {
            acc.push(current);
          }
          return acc;
        }, []);

        this.customerList = uniqueCustomerList;
        this.originCustomerList = uniqueCustomerList;

        if (this.selectedArea !== ERSConstants.Area.CN) {
          this.customerList.unshift({ nickname: 'Other', name: 'Other' });
        }
      } else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }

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
      this.isSpinning = false;
    });
  }

  ////////带选择框表
  checked = false;
  addloading = false;
  editloading = false;
  deleteloading = false;
  indeterminate = false;
  listOfCurrentPageData: ExpenseInfo[] = [];
  setOfCheckedId = new Set<number>();
  updateCheckedSet(id: number, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(id);
    } else {
      this.setOfCheckedId.delete(id);
    }
  }

  onCurrentPageDataChange(listOfCurrentPageData: ExpenseInfo[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }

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

  onItemChecked(id: number, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
  }

  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData
      .filter(({ disabled }) => !disabled)
      .forEach(({ id }) => this.updateCheckedSet(id, checked));
    this.refreshCheckedStatus();
  }

  addItem(): void {
    this.addloading = true;
    if (!this.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), {
        nzDuration: 6000,
      });
      this.addloading = false;
      return;
    }
    this.detailTableData = [];
    this.setDetailTableShowData();
    this.resetFormData();
    this.isAllUpload = true;
    this.fileList = [];
    this.showModal = true;
  }
  checkInvoiceDetail(id: number): void {
    let rowFormData = this.listTableData.filter((d) => d.id == id)[0];
    this.totalFileList
      .filter((o) => o.id == id && o.url == '...' && !o.preview)
      .map(
        async (o) =>
          (o.preview = await this.commonSrv.getPicBase64(o.originFileObj!))
      );
    rowFormData.invoiceDetailList.forEach(item => {
      item.scenarioTypeName = this.translate.instant('entertainment-expenses');
    });
    this.fileList = rowFormData.invoiceDetailList;

  }

  editRow(id: number): void {
    this.editloading = true;
    this.detailTableData = [];
    let rowFormData = this.listTableData.filter((d) => d.id == id)[0];
    this.formCustomerName = rowFormData.entertainObject;
    let rowdetailData = this.totalDetailTableData.filter((d) => d.id == id);
    this.listForm.reset(rowFormData);
    this.deptList = [];
    this.deptList.push({
      deptId: rowFormData.expenseAttribDept,
      deptName: '',
      deptLabel: rowFormData.expenseAttribDept,
    });
    this.detailTableData = rowdetailData;
    this.setDetailTableShowData();
    this.fileList = this.totalFileList.filter((o) => o.id == id);
    this.showModal = true;
    this.editloading = false;
  }

  deleteRow(id: number = -1): void {
    this.deleteloading = true;
    if (id == -1) {
      //多选操作
      this.totalFileList = this.totalFileList.filter((o) =>
        this.setOfCheckedId.has(o.id)
      );
      this.totalDetailTableData = this.totalDetailTableData.filter(
        (o) => !this.setOfCheckedId.has(o.id)
      );
      this.listTableData = this.listTableData.filter(
        (d) => !this.setOfCheckedId.has(d.id)
      );
      this.setOfCheckedId.clear();
    } else {
      this.totalFileList = this.totalFileList.filter((o) => o.id == id);
      this.totalDetailTableData = this.totalDetailTableData.filter(
        (o) => o.id != id
      );
      this.listTableData = this.listTableData.filter((d) => d.id != id);
      this.setOfCheckedId.delete(id);
    }
    // 重新編排 seq 順序並同步發票
    let totalInvoiceList: any[] = [];
    this.listTableData.forEach(detail => {
      totalInvoiceList = totalInvoiceList.concat(detail.invoiceDetailList || []);
    });
    this.commonSrv.reorderSeq('seq', this.listTableData, null, totalInvoiceList);
    this.setStatistic();
    this.deleteloading = false;
  }

  async handleOk() {
    this.isSpinning = true;
    this.isSaveLoading = true;
    // 新增校验：WTX公司+现金+金额>100禁止新增
    const company = this.headForm?.controls?.companyCode?.value;
    const payWay = this.headForm?.controls?.paymentWay?.value;
    const validamount = this.headForm?.controls?.appliedAmount?.value;
    const exchangeRate = this.exchangeRate || 1;
    const validbaseAmt = validamount * exchangeRate;
    if (company === 'WTX' && payWay === '8' && validbaseAmt > 100) {
      this.message.error(this.translate.instant('WTX-cash-payment-limit'), { nzDuration: 6000 });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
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

    if (this.selectedArea === ERSConstants.Area.TW) {
      if (this.detailTableData.length > 1) {
        this.message.error(this.translate.instant('only-select-one-invoice'), {
          nzDuration: 6000,
        });
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }
    }

    if (this.detailTableData.length == 0 && this.fileList.length == 0) {
      this.message.error(this.translate.instant('add-invoice-required'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    let amount = this.listForm.controls.appliedAmount.value;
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
    this.detailTableData.map((o) => {
      invoiceExAmount += Number(o.oamount);
      totalExAmount += Number(o.oamount);
    });
    if (invoiceExAmount > 0) {
      if (
        Number(Number(totalExAmount * this.exchangeRate).toFixed(2)) <
        Number(Number(amount * this.exchangeRate).toFixed(2))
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
    } else {
      if (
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

    let sceneInfo = this.sceneList?.find(s => s.category === 'default-entertainment-A1');
    let res = await this.getSenarioById(sceneInfo?.id);
    let sceneExtra = res?.body.data;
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

    this.setListTableData();
  }

  setListTableData(): void {
    this.listForm.controls.invoiceDetailList.setValue(this.detailTableData)
    let amount = this.listForm.controls.appliedAmount.value;
    this.listForm.controls.exchangeRate.setValue(this.exchangeRate);
    const toLocalRaw = amount * this.exchangeRate;
    // 折算本位幣依幣別取整：NTD 整數，外幣兩位小數
    const toLocalCurrValue = this.formatService.roundMoneyByCurrency(toLocalRaw, this.curr);
    this.listForm.controls.toLocalCurrAmount.setValue(toLocalCurrValue);

    // 计算发票总金额
    let invoiceTotal = 0;
    this.detailTableData
      .map((item) => (invoiceTotal += Number(item.oamount)));
    this.listForm.controls.invoiceTotalAmount.setValue(invoiceTotal);

    let feeType = typeof this.listForm.controls.feeDate.value;
    let enType = typeof this.listForm.controls.entertainDate.value;
    if (this.listForm.controls.feeDate.value != null && feeType != 'string') {
      let feeDate =
        this.listForm.controls.feeDate.value == null
          ? null
          : format(this.listForm.controls.feeDate.value, 'yyyy/MM/dd');
      this.listForm.controls.feeDate.setValue(feeDate);
    }
    if (
      this.listForm.controls.entertainDate.value != null &&
      enType != 'string'
    ) {
      let entertainDate =
        this.listForm.controls.entertainDate.value == null
          ? null
          : format(this.listForm.controls.entertainDate.value, 'yyyy/MM/dd');
      this.listForm.controls.entertainDate.setValue(entertainDate);
    }

    let rowId = this.listForm.controls.id.value;
    const existingItem = this.listTableData.find(o => o.id === rowId);
    this.listTableData = this.listTableData.filter((o) => o.id != rowId);
    let data = this.listForm.getRawValue();
    //選other時代表是user手動輸入的招待對象
    let entertainObject = this.listForm.controls.entertainObject.value !== 'Other' ? this.listForm.controls.entertainObject.value : this.listForm.controls.inputEntertainObject.value;
    data['entertainObject'] = entertainObject;

    // 新增設置 seq；編輯，保留原有 seq
    if (!existingItem) {
      // 新增
      data['seq'] = this.listTableData.length + 1;
    } else {
      // 編輯
      data['seq'] = existingItem.seq || this.listTableData.length + 1;
    }
    //明细的发票seq与明细seq绑定
    data.invoiceDetailList?.forEach(i => {
      i.seq = data['seq'];
    });
    // listForm 未包含 senarioid，保存時補上：編輯沿用舊列、新增使用目前選取情景 senarioInfo
    data['senarioid'] = existingItem?.senarioid ?? this.senarioInfo?.id ?? data['senarioid'];
    // 计算amount2
    let selfAmt = 0;
    this.detailTableData.forEach((f) => {
      if (f.affordPartyValue == 'self') {
        selfAmt += Number(this.taxRate * this.exchangeRate * data.appliedAmount);
      }
      f.taxLoss = f.expdesc ? Number((this.taxRate * data.appliedAmount).toFixed(2)) : 0;
    });
    data['selfTaxAmt'] = Number(selfAmt.toFixed(2));
    let actualAmt = Number(
      (this.listForm.controls.toLocalCurrAmount.value - selfAmt).toFixed(2)
    );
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
    data['digest'] = this.listForm.controls.digest.value
    data['taxexpense'] = this.getDetailTaxAmount(data);
    data['exclusiveTaxAmt'] = this.getDetailPriceExcludingTax(data);

    console.log('data', data);

    //VN单据根据多张发票拆line显示
    if (this.CompanysCanExpandByInvoices.indexOf(this.headForm.controls.companyCode.value) > -1) {
      if (data.invoiceDetailList?.length > 1) {
        let id = data.id;
        let seq = data.seq;
        let appliedAmount = data.appliedAmount;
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
          newData.id = id;
          newData.seq = seq;
          newInv.seq = seq;
          newInv.id = id;
          newData.invoiceDetailList = [newInv];
          id++;
          seq++;
          newData.appliedAmount = appliedAmount >= item.amount ? item.amount : appliedAmount;
          newData.toLocalCurrAmount = newData.appliedAmount * this.exchangeRate;
          newData['actualAmt'] = Number(newData.appliedAmount.toFixed(2));
          // 編輯/新增時寫入明細稅額與不含稅金額（僅編輯會重算；此為使用者確認當下之計算）
          newData['taxexpense'] = this.getDetailTaxAmount(newData);
          newData['exclusiveTaxAmt'] = newData.appliedAmount;
          newData.invoiceTotalAmount = item.amount;
          appliedAmount = (appliedAmount - item.amount) > 0 ? (appliedAmount - item.amount) : 0;
          newData.feeDate = item.invdate ? item.invdate : newData.feeDate;
          newData.entertainDate = item.invdate ? item.invdate : newData.entertainDate;

          if (advanceData) {
            let actualAmtDec = newData.actualAmt ?? 0;
            // 計算該明細使用的預支金金額：取實報金額與未沖賬金額的較小值
            const advanceAmountDec = actualAmtDec > notChargeAmtDec ? notChargeAmtDec : actualAmtDec;
            newData['advanceAmount'] = Number(advanceAmountDec.toFixed(2));
            newData['advanceCurrency'] = advanceData?.currency || null;
            notChargeAmtDec = (notChargeAmtDec - actualAmtDec) > 0 ? (notChargeAmtDec - actualAmtDec) : 0;
          }

          this.listTableData.push(newData);
        });
      } else {
        this.listTableData.push(data);
      }
    } else {
      this.listTableData.push(data);
    }

    //检查明细报销金额是0的提示
    if (this.listTableData.filter(x => x.appliedAmount === 0).length > 0) {
      this.message.warning(this.translate.instant('InvalidExpenseAmt'), {
        nzDuration: 6000,
      });
    }

    // 重新編排 seq 順序並同步發票
    let totalInvoiceList: any[] = [];
    this.listTableData.forEach(detail => {
      totalInvoiceList = totalInvoiceList.concat(detail.invoiceDetailList || []);
    });
    this.commonSrv.reorderSeq('seq', this.listTableData, null, totalInvoiceList);
    this.listTableData = [...this.listTableData]; // 刷新表格

    // 编辑模式下，覆盖前数据
    if (this.totalFileList.length > 0)
      this.totalFileList = this.totalFileList.filter((o) => o.id != rowId);
    if (this.fileList.length > 0)
      this.totalFileList = this.fileList.concat(this.totalFileList);

    if (this.totalDetailTableData.length > 0)
      this.totalDetailTableData = this.totalDetailTableData.filter(
        (o) => o.id != rowId
      );
    if (this.detailTableData.length > 0)
      this.totalDetailTableData = this.detailTableData.concat(
        this.totalDetailTableData
      );
    this.setStatistic();
    this.showModal = false;
    this.isSaveLoading = false;
    this.addloading = false;
    this.editloading = false;
    this.isSpinning = false;
  }

  async setStatistic() {
    let appliedTotal = 0;
    let selfTax = 0;
    if (this.listTableData.length > 0) {
      this.headForm.controls.emplid.disable({ emitEvent: false });
      this.headForm.controls.companyCode.disable({ emitEvent: false });
    } else {
      this.headForm.controls.emplid.enable({ emitEvent: false });
      this.headForm.controls.companyCode.enable({ emitEvent: false });
    }
    this.listTableData.map((o) => {
      // TW 地區明細的 toLocalCurrAmount 已為整數，加總時直接使用
      appliedTotal += Number(o.toLocalCurrAmount);
      o.invoiceDetailList.map((e) => {
        e.expenseAmt = o.appliedAmount;
        if (!o.disabled) {
          e.taxLoss = e.expdesc ? Number(
            (e.oamount * this.taxRate).toFixed(2)
          ) : 0;
          const toLocalTaxLossRaw = (e.taxLoss || 0) * (o.exchangeRate || this.exchangeRate || 1);
          e.toLocalTaxLoss = this.formatService.roundMoneyByCurrency(toLocalTaxLossRaw, this.curr);
          const baseCurrencyTaxLoss = e.toLocalTaxLoss;
          e.exTips = e.expdesc ? this.commonSrv.FormatString(
            this.translate.instant('manual-exception-warning-sample'),
            e.invoiceNo == null ? this.translate.instant('null') : e.invoiceNo,
            e.oamount.toLocaleString(),
            o.curr,
            e.expdesc,
            baseCurrencyTaxLoss.toLocaleString(),
            e.affordParty
          ) : null;
        }
      });
      o.invoiceDetailList
        .filter((o) => o.affordPartyValue == 'self')
        .map((e) => (selfTax += Number(e.amount * this.taxRate)));
    });

    // 單據金額：幣別 NTD 時四捨五入取整（0 位小數）
    const roundDocAmt = (v: number) => this.formatService.roundMoneyByCurrency(v, this.curr);
    this.headForm.controls.appliedTotal.setValue(
      roundDocAmt(appliedTotal)
    );
    this.headForm.controls.totalAmount.setValue(
      roundDocAmt(appliedTotal)
    );
    this.headForm.controls.individualTax.setValue(
      roundDocAmt(selfTax)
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
        detailsBorrowedAmt += Number(o.toLocalCurrAmount);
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
    this.headForm.controls.borrowedAmount.setValue(roundDocAmt(notChargeAgainstAmt));
    const individualTax = Number(this.headForm.controls.individualTax.value) || 0;
    const borrowedAmount = Number(this.headForm.controls.borrowedAmount.value) || 0;
    let actualTotal = appliedTotal - selfTax - borrowedAmt;
    this.headForm.controls.actualTotal.setValue(
      actualTotal > 0 ? roundDocAmt(actualTotal) : 0
    );
    // 异常提示：
    this.exTotalWarning = [];
    let idx = 0;
    this.totalDetailTableData.map((o) => {
      if (!!o.exTips || !o.disabled) {
        this.exTotalWarning.push(++idx + '. ' + o.exTips);
      }
    });

    //WTX的单据检查费用归属部门，如果是C开头的，则projectcode必填
    if (this.headForm.controls.companyCode.value === ERSConstants.CompanyList.WTX) {
      let projectCodeRequired = false;
      this.listTableData.forEach((o) => {
        if (o.expenseAttribDept?.toUpperCase().startsWith('C')) {
          projectCodeRequired = true;
          return;
        }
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

    if (this.selectedArea === ERSConstants.Area.TW) {
      await this.checkDuplicateExpenseBeforeSubmit();
    }
    await this.checkInvocie();
  }

  handleCancel(): void {
    this.showModal = false;
    this.addloading = false;
    this.editloading = false;
  }

  addExceptionItem(): void {
    this.detailForm.reset({
      disabled: false,
      id: this.listForm.controls.id.value,
      index: ++this.uid,
      curr: this.listForm.controls.curr.value,
    });
    this.exceptionModal = true;
  }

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
    if (this.detailForm.controls.amount.value == 0) {
      this.message.error(this.translate.instant('ex-amount-zero-error'), {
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
    let item = this.detailForm.getRawValue();
    item['oamount'] = item.amount;
    this.detailTableData.push(item);
    this.setDetailTableShowData();
    this.isSaveLoading = false;
    this.exceptionModal = false;
  }

  handleExCancel(): void {
    this.exceptionModal = false;
  }

  deleteExRow(item: any): void {
    if (this.detailTableShowData.length === 1) {
      this.message.warning(this.translate.instant('delete-warning'));
      return;
    }
    let id = item.invoiceid;
    this.detailTableData = this.detailTableData.filter((d) => d.invoiceid != id);
    this.setDetailTableShowData();
  }

  uploadInvoice(): void {
    this.isSaveLoading = true;
    this.isSpinning = true;
    const formData = new FormData();
    this.fileList
      .filter((o) => !o.upload)
      .forEach((file: any) => {
        formData.append(file.uid, file.originFileObj);
      });
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.PostFileToRead,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200) {
        this.exInfo = res.body.list; // 读出来的发票信息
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
            o.url = !o.url ? '...' : o.url;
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
      file.uid = (++this.uid).toString();
      let uploadedFile;
      if (this.showModal)
        uploadedFile = this.fileList.filter(
          (o) => o.originFileObj.name == file.name
        );
      else
        uploadedFile = this.attachmentList.filter(
          (o) => o.originFileObj.name == file.name
        );
      let upload = uploadedFile.length == 0;
      if (!upload)
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('has-been-uploaded-that'),
            uploadedFile[0].originFileObj.name,
            uploadedFile[0].name
          ),
          { nzDuration: 6000 }
        );
      observer.next(upload);
      observer.complete();
    });
  };


  removeFile = (file: NzUploadFile) => {
    return new Observable((observer: Observer<boolean>) => {
      this.detailTableData = this.detailTableData.filter(
        (o) => o.uid != file.uid
      );
      this.setDetailTableShowData();
      observer.next(true);
      observer.complete();
    });
  };

  handleChange(info: NzUploadChangeParam): void {
    let fileList = [...info.fileList];
    fileList = fileList.map((file) => {
      file.status = 'done';
      if (!file.url) file.url = '...';
      if (this.showModal) {
        file.id = this.listForm.controls.id.value;
        file.upload = file.upload ? true : false;
        file.url = file.upload ? (!file.url ? '...' : file.url) : null;
      }
      return file;
    });
    if (this.showModal) {
      this.exWarning = [];
      this.fileList = fileList;
      this.isAllUpload = this.fileList.filter((o) => !o.upload).length == 0;
    } else this.attachmentList = fileList;
  }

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

  addInvoice(value): void {
    this.detailTableData = [];
    this.fileList = [];
    let amount = 0;
    //新增逻辑 当选择一张发票时，自动带出宴请日期，并判断 是否为工作日
    if (value.length == 1) {
      if (this.headForm.controls.companyCode.value != null) {
        if (value[0].invdate)
          this.isWeekday(value[0]?.invdate.toString(), this.headForm.controls.companyCode.value)
      }
    }
    value.forEach((o) => {
      let item = o;
      if (o.oamount != null && o.oamount !== undefined && o.oamount !== '') {
        amount += o.oamount;
      }
      item['uid'] = (++this.uid).toString();
      item['index'] = this.uid.toString();
      this.detailTableData.push(item);
      if (this.selectedInvs.find((inv) => inv.id === o.id) == null) {
        this.selectedInvs.push({ id: o.id, amount: o.amount, taxamount: o.taxamount, oamount: o.oamount });
      }
      this.fileList.push(o);
    });
    if (value != null && value.length > 0) {
      if (value[0].curr != null && value[0].curr !== undefined && value[0].curr !== '') {
        this.listForm.controls.curr.setValue(value[0].curr);
      }
      if (value[0].invdate != null && value[0].invdate !== undefined && value[0].invdate !== '') {
        this.listForm.controls.feeDate.setValue(value[0].invdate);
        this.listForm.controls.entertainDate.setValue(value[0].invdate);
      }
      if (typeof amount === 'number' && !isNaN(amount)) {
        this.listForm.controls.appliedAmount.setValue(amount);
      }
      //台灣區，若發票起訖地和摘要有值的話需帶回來並放到費用摘要欄位
      if (this.selectedArea === ERSConstants.Area.TW) {
        let digest = '';
        const start = value[0].startstation?.trim();
        const end = value[0].endstation?.trim();
        const remark = value[0].remarks?.trim();
        const routeParts: string[] = [];
        if (start) routeParts.push(start);
        if (end) routeParts.push(end);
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
    }
    this.listForm.controls.invoiceDetailList.setValue(this.detailTableData);
    this.setDetailTableShowData();
    this.isAllUpload = true;
  }

  saveExInfo() {
    //删除无法请款的文件及item
    let cannotExpenseUid = this.exInfo
      .filter((o) => !o.paymentStat)
      .map((o) => o.item);
    if (cannotExpenseUid.length > 0) {
      this.fileList = this.fileList.filter(
        (o) => cannotExpenseUid.indexOf(Number(o.uid)) == -1
      );
    }
    this.exInfo = this.exInfo.filter((o) => o.paymentStat);
    if (this.exInfo.length > 0) {
      let rowId = this.listForm.controls.id.value;
      this.exInfo.forEach((item) => {
        this.detailTableData.push({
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
          invtype: item['invtype'],
          invoiceid: null,
          invabnormalreason: null,
          fileurl: null,
          invoiceSource: item['source'],
          invtypecode: item['invtypecode'],
          expenseAmt: item['amount'],
          scenarioTypeName: item['scenarioTypeName'],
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

  setDetailTableShowData() {
    this.detailTableShowData = [...this.detailTableData]; // 刷新表格
  }

  handleTipCancel(): void {
    this.exInfo = [];
    this.fileList = this.fileList.filter((o) => o.upload);
    this.detailTableData = this.detailTableData.filter(
      (o) =>
        !o.disabled ||
        this.fileList.map((t) => t.uid).indexOf(o.uid.toString()) != -1
    );
    this.setDetailTableShowData();
    this.tipModal = false;
  }

  checkParam(action: string): boolean {
    if (!this.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    if (!this.headForm.valid) {
      Object.values(this.headForm.controls).forEach((control) => {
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

    // 紙本附件 & 佐證文件
    // 提交时检查
    if (action == 'submit') {
      if (!this.attachmentList.length && this.isrequiresattachment) {
        this.message.error(this.translate.instant('upload-attachment-required'), {
          nzDuration: 6000,
        });
        this.isSpinning = false;
        this.isSaveLoading = false;
        return false;
      }
    }


    return true;
  }
  handleVcfTipClose() {
    this.isSaveLoading = false;
    this.isSpinning = false;
    this.vcfTipModel = false;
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
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SubmitRq201,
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
            this.router.navigate(['/ers/rq201']);
          }), // reset form data
        });
      } else
        this.message.error(
          this.translate.instant('submit-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error')),
          { nzDuration: 6000 }
        );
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
  async submit(type: string): Promise<void> {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.checkParam('submit')) return;

    if (!this.checkPayeePass) {
      this.message.error(this.translate.instant('tips.illegal-payee'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    // 先校验判断是否是WTX（此公司的vendercode从vcf抓取），判断收款人是否存在vcfcode
    // 如果支付方式是现金，不需要做以下判断
    if (this.headForm.controls.paymentWay.value != '8') {
      const isValid = await this.checkVcfcodeSubmit();
      if (!isValid) {
        this.isSaveLoading = false;
        this.vcfTipModel = true;
        return;
      }
    }
    // 新增校验：WTX公司+现金+金额>100禁止新增
    const isValidLimit = await this.checkcashLimit();
    if (!isValidLimit) {
      this.message.error(this.translate.instant('WTX-cash-payment-limit'), { nzDuration: 6000 });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    //检查当前收款人变更时是否有当前公司别权限
    if (this.headForm.controls.payee.value !== this.headForm.controls.emplid.value) {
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

    let formData = this.SetParam();
    if (type == "PreviewApprovalProcess") {
      formData.append('formCode', "CASH_2");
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
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SubmitRq201,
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
              this.router.navigate(['/ers/rq201']);
            }), // reset form data
          });
        } else
          this.message.error(
            this.translate.instant('submit-failed') +
            (res.status === 200
              ? res.body.message
              : this.translate.instant('server-error')),
            { nzDuration: 6000 }
          );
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

  save(): void {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.checkParam('save')) return;

    if (!this.checkPayeePass) {
      this.message.error(this.translate.instant('tips.illegal-payee'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    let formData = this.SetParam();
    //暫存表單
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SaveRq201,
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

  SetParam(): FormData {
    const formData = new FormData();
    //#region 组装数据
    let rno = this.headForm.controls.rno.value;
    let headData = {
      rno: rno,
      cname: this.headForm.controls.applicantName.value,
      deptid: this.headForm.controls.dept.value,
      ext: this.headForm.controls.ext.value,
      company: this.headForm.controls.companyCode.value,
      projectcode: this.headForm.controls.projectCode.value,
      currency: this.companyList.find(x => x.companyCategory === this.headForm.controls.companyCode.value)?.baseCurrency,
      payeeId: this.headForm.controls.payee.value,
      payeename: this.headForm.controls.payeeName.value,
      paymentway: this.headForm.controls.paymentWay.value,
      applicationReason: this.headForm.controls.applicationReason.value,
      companySap: this.selectedCompanySap,
      requestAmount: Number(this.headForm.controls.appliedTotal.value),
      deductionAmount: Number(this.headForm.controls.individualTax.value),
      actualamount: Number(this.headForm.controls.actualTotal.value),
      status: this.headForm.controls.status.value,
    };
    formData.append('head', JSON.stringify(headData));

    let totalTaxLoss = 0;
    let listData = this.listTableData.map((o) => {
      let detailTaxLoss = 0;
      o.invoiceDetailList.map((x) => {
        detailTaxLoss += x.expdesc ? this.exchangeRate * this.taxRate * o.appliedAmount : 0;
      });
      totalTaxLoss += detailTaxLoss;
      // 折算本位幣依幣別取整：NTD 整數、外幣兩位小數
      const baseamt = this.formatService.roundMoneyByCurrency(Number(o.toLocalCurrAmount), this.curr);
      const isNtd = (o.curr ?? '').toString().toUpperCase() === 'NTD';
      const decimals = isNtd ? 0 : 2;
      let detailExclusiveTaxAmt: number;
      if (o.exclusiveTaxAmt != null) {
        detailExclusiveTaxAmt = o.exclusiveTaxAmt;
      } else if (this.selectedArea === ERSConstants.Area.TW) {
        const scene = this.sceneList?.find((s: any) => s.id === o.senarioid);
        if (scene?.isvatdeductable) {
          const amount1 = new Decimal(o.appliedAmount ?? 0);
          detailExclusiveTaxAmt = amount1.div(1.05).toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP).toNumber();
        } else {
          detailExclusiveTaxAmt = o.appliedAmount ?? 0;
        }
      } else {
        const inv = o.invoiceDetailList?.length === 1 ? o.invoiceDetailList[0] : null;
        if (inv) {
          detailExclusiveTaxAmt = inv.amount != null ? Number(inv.amount) : (inv.oamount != null && inv.taxamount != null ? Number(inv.oamount) - Number(inv.taxamount) : o.appliedAmount ?? 0);
        } else {
          detailExclusiveTaxAmt = o.appliedAmount ?? 0;
        }
      }
      const detailTaxexpense = this.getPersistedDetailTaxAmount(o, detailExclusiveTaxAmt);
      return {
        advancerno: o.advanceRno,
        advanceamount: o.advanceAmount,
        advancecurrency: o.advanceCurrency,
        rno: rno,
        seq: o.seq,
        rdate: o.feeDate,
        deptid: o.expenseAttribDept,
        currency: o.curr,
        amount1: o.appliedAmount,
        baseamt,
        rate: o.exchangeRate,
        //選other時代表是user手動輸入的招待對象
        object: o.entertainObject !== 'Other' ? o.entertainObject : o.inputEntertainObject,
        hospdate: o.entertainDate,
        keep: o.accompany,
        remarks: o.remark,
        summary: o.digest,
        basecurr: this.curr,
        amount2: o.invoiceTotalAmount,
        amount: o.actualAmt,
        senarioid: '',
        taxexpense: detailTaxexpense,
        exclusiveTaxAmt: detailExclusiveTaxAmt,
        taxloss: totalTaxLoss, //当前这笔报销的总税损
        expDigest: this.duplicateExpenseDigest ? ((this.dupExpenseMsg ?? '') + (this.checkInvMsg ?? '') + this.commonSrv.FormatString(this.translate.instant('dupExpenseTips'), this.duplicateExpenseDigest)) : null,
        flag: this.selectedArea === ERSConstants.Area.TW ? Number(o.banquetTimespan) : 0,
        projectcode: this.headForm.controls.projectCode.value,
        payeeId: this.headForm.controls.payee.value,
        payeename: this.headForm.controls.payeeName.value,
      };
    });
    formData.append('detail', JSON.stringify(listData));

    let totalInvoiceList = [];
    this.listTableData.forEach(o => {
      o.invoiceDetailList.map(x => {
        totalInvoiceList.push(x);
      })
    });
    let detailData = totalInvoiceList.map((o) => {
      return {
        seq: o.seq,
        item: Number(o.index),
        invcode: o.invoiceCode,
        invno: o.invoiceNo,
        invtypecode: o.invtypecode,
        amount: o.amount,
        taxloss: Number(o.taxLoss ?? 0),
        curr: o.curr,
        undertaker: o.affordPartyValue,
        invdate: o.invdate,
        taxamount: o.taxamount,
        oamount: o.oamount,
        invstat: o.invstat,
        abnormalamount: o.abnormalamount,
        paymentName: o.paymentName,
        paymentNo: o.paymentNo,
        collectionName: o.collectionName,
        collectionNo: o.collectionNo,
        expdesc: o.expdesc,
        expcode: o.exTips,
        invdesc: o.invdesc,
        invtype: o.invtype,
        reason: o.reason,
        abnormal: o.disabled ? 'N' : 'Y',
        invoiceid: o.invoiceid,
        invabnormalreason: o.invabnormalreason,
        sellerTaxId: o.collectionNo,
        filepath: o.filepath,
        source: o.source,
      };
    });
    formData.append('inv', JSON.stringify(detailData));

    let invoiceFileData = this.totalFileList.map((o) => {
      return {
        rno: rno,
        seq: o.seq,
        item: Number(o.uid),
        filetype: o.type,
        filename: o.name,
        ishead: 'N',
        key: Guid.create().toString(),
      };
    });
    let indx = 0;
    let attachmentData = this.attachmentList.map((o) => {
      return {
        rno: rno,
        seq: 0,
        item: indx++,
        filetype: o.type,
        filename: o.name,
        ishead: 'Y',
        status: 'F',
        key: o.uid,
      };
    });
    formData.append('file', JSON.stringify(attachmentData));

    let amountData = {
      rno: rno,
      currency: this.companyList.find(x => x.companyCategory === this.headForm.controls.companyCode.value)?.baseCurrency,
      amount: Number(this.headForm.controls.appliedTotal.value),
      actamt: Number(this.headForm.controls.actualTotal.value),
      taxloss: totalTaxLoss,
    };
    formData.append('amount', JSON.stringify(amountData));

    this.attachmentList.forEach((file: any) => {
      formData.append(file.uid, file.originFileObj);
    });
    //#endregion
    return formData;
  }
  /**
 * 检查该收款人是否有vcfcode
 */
  async checkVcfcodeSubmit() {
    if (this.headForm.controls.paymentWay.value != '8') {
      const [vendercodeByVcf, vcfIsExit] = await Promise.all([
        firstValueFrom(this.commonSrv.CheckAppconfigByCompany('getVendorCodeByVcf', this.headForm.controls.companyCode.value)),
        firstValueFrom(this.VcfCodeIsExit(this.headForm.controls.companyCode.value, this.headForm.controls.payee.value))
      ]);
      if (vendercodeByVcf && !vcfIsExit) {
        await this.getVCFMaintainGroup(this.headForm.controls.companyCode.value);
        return false;
      }
    }
    return true;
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
  async checkcashLimit() {
    // 新增校驗：WTX公司+现金+金额>100禁止新增
    const company = this.headForm?.controls?.companyCode?.value;
    const payWay = this.headForm?.controls?.paymentWay?.value;
    const validamount = this.headForm?.controls?.actualTotal?.value;
    const exchangeRate = this.exchangeRate || 1;
    const validbaseAmt = validamount * exchangeRate;
    if (company === 'WTX' && payWay === '8' && validbaseAmt > 100) {

      return false;
    }
    else { return true; }
  }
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
          if (o.value === 'T' && !this.headForm.controls.paymentWay.value && !this.headForm.controls.rno.value) {
            this.headForm.controls.paymentWay.setValue(o.value);
          }
        })
        // 只有 companyCode 不为 'WTX' 且没有权限时才过滤掉 value 为 '8'
        const companyCode = this.headForm.controls.companyCode.value;
        if (!this.authCashReceiver && companyCode !== 'WTX') {
          this.paymentWayList = this.paymentWayList.filter(o => o.value !== '8');
        }
      }
    });
  }

  async getGetCostDeptid(deptid: string, company: string): Promise<any> {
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

  getCategoryList(userId: string) {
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
                return a.primary === true ? -1 : 1;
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
            if ((this.companyList.length === 1 || this.companyList[0].primary) && !this.headForm.controls.rno.value && !this.headForm.controls.companyCode.value) {
              this.curr = '';
              this.selectedArea = '';
              this.selectedVatrate = 0;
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

  compareFn = (o1: Approver, o2: Approver): boolean => o1 && o2 && o1.emplid === o2.emplid && o1.name === o2.name && o1.nameA === o2.nameA && o1.display === o2.display;

  selectedUser(event: any) {
    this.isSpinning = false;
    this.headForm.controls.payee.setValue(event?.emplid);
    this.headForm.controls.payeeName.setValue(event?.name);
    this.resetFormData();
  }

  hostObjChange() {
    if (this.selectedArea !== ERSConstants.Area.CN && this.listForm.controls.entertainObject.value) {
      //表单的客户名称不在列表中，则归属Other，并把表单的客户名称放到输入框
      if (!this.customerList.find(x => x.nickname === this.listForm.controls.entertainObject.value)) {

        this.listForm.controls.inputEntertainObject.setValue(this.formCustomerName);
        this.listForm.controls.entertainObject.setValue('Other');
        this.showTypeHostObj = true;
      }
    }
    if (this.listForm.controls.entertainObject.value === 'Other') {
      this.showTypeHostObj = true;
    } else {
      this.showTypeHostObj = false;
      this.listForm.controls.inputEntertainObject.setValue('');
    }
    // 动态设置验证器
    if (this.showTypeHostObj) {
      this.listForm.controls.inputEntertainObject.setValidators([Validators.required]);
    } else {
      this.listForm.controls.inputEntertainObject.clearValidators();
    }
    // 更新验证器状态
    this.listForm.controls.inputEntertainObject.updateValueAndValidity({ onlySelf: true });
  }

  getApplyCompany(userId: string) {
    if (!userId) {
      return;
    }
    let companyList: any[] = [];
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryCategoryListByUserId, { userId: userId }).subscribe((res) => {
        if (res && res.status === 200 && res.body != null) {
          this.companyList = this.commonSrv.excludeWHKHFromFormCompanyList(res.body.data || [] as BDcompanyCategory[]);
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
      let deptId = null;
      // 借鉴RQ101的方式，根据当前公司获取部门列表
      if (this.costdeptid.deptId && this.headForm.controls.companyCode.value) {
        // 调用getDeptList获取最新的部门列表
        this.getDeptList(this.costdeptid.deptId);
      } else {
        this.deptList = [];
        this.deptList.push(this.costdeptid);
      }

      deptId = this.costdeptid.deptId;


      this.keyId++;
      this.listForm.reset({
        disabled: false,
        id: this.keyId,
        curr: this.curr,
        expenseAttribDept: deptId,
        advanceRno: advanceFormData.advanceFundRno,
      });
      this.detailForm.reset({
        disabled: false,
        id: this.keyId,
        curr: this.curr
      });

      this.listForm.controls.advanceRno.disable({ emitEvent: false });
    }
    this.showChargeAgainst = false;
    this.showModal = true;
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
   * 取得待沖抵資料（charge against）
   */
  getChargeAgainstTableData(check: boolean = false) {
    this.Service.Post(
      URLConst.GetDefferredData + `/${this.userInfo?.emplid}` + `/${this.headForm.controls.companyCode.value}` + '/default-entertainment-A1',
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
  checkDuplicateExpenseDigest() {
    if (!(this.duplicateExpenseDigest || '').trim()) {
      this.message.error(this.translate.instant('fill-in-form'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    this.showDuplicateExpenseModal = false;
    if (this.action === 'save') {
      this.save();
    } else {
      this.submit("submit");
    }
  }

  async checkDuplicateExpenseBeforeSubmit() {
    //检查是否有重复开单
    let detailDtos = this.listTableData.map((o) => {
      return {
        keep: null,
        rdate: o.feeDate,
        expcode: null,
        amount1: o.appliedAmount,
        formcode: ERSConstants.FormCode.CASH_2,
        company: this.headForm.controls.companyCode.value,
        rno: this.headForm.controls.rno.value || null,
        payeeid: this.headForm.controls.emplid.value,
        costdeptid: o.expenseAttribDept,
        collectionNo: this.totalDetailTableData[0]?.collectionNo,
      }
    });
    this.dupExpenseMsg = '';
    let checkRes = await this.commonSrv.getDuplicateFormInfo(detailDtos);
    if (checkRes.body.data) {
      let idx = 1;
      this.listTableData.forEach((o) => {
        checkRes.body.data.some(d => {
          if (formatDateOnly(d.rdate) == o.feeDate && d.amount1 == o.appliedAmount) {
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

  checkBeforeSaveAndSubmit(action: string) {
    this.action = action;
    if (this.dupExpenseMsg || this.checkInvMsg) {
      this.showDuplicateExpenseModal = true;
    } else {
      if (action === 'save') {
        this.save();
      } else if (action === 'PreviewApprovalProcess') {
        this.submit("PreviewApprovalProcess");
      }
      else {
        this.submit("submit");
      }
    }
  }

  showAddInvliceModalNew() {
    this.addInvoicesComponent.showAddInvoiceModal(); // 调用子组件方法
  }
  onInvoiceAdded(Id: any) {
    // 再调用另一个子组件的方法
    this.invoicesModal.addInvoiceToSelect(Id);
  }

  async checkInvocie() {
    this.checkInvMsg = '';
    if (this.selectedArea === ERSConstants.Area.TW) {
      let invs = [];
      this.listTableData.map((o) => {
        invs = o.invoiceDetailList.map((i) => {
          return {
            invno: i.invoiceNo,
            costDept: o.expenseAttribDept,
            projectCode: this.headForm.controls.projectCode.value,
          }
        });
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

  onExpenseSenarioChange(value): void {
    if ((this.headForm.controls.companyCode.value === 'WHQ' || this.headForm.controls.companyCode.value === 'WIH') && !!value) {
      //添加发票时，台湾发票需要根据报销情景的是否为VAT，来决定是否带出税额，税率相关栏位
      this.senarioInfo = value;
    }
  }

  getScene() {
    if (!this.headForm.controls.companyCode.value) {
      return;
    }
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioByExpenseCode,
      { Companycategory: this.headForm.controls.companyCode.value, Category: ERSConstants.SenarioCategory.Entertainment }
    ).subscribe(async (res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          let allSceneList = res.body.data;
          this.sceneList = res.body.data;
          if (allSceneList) {
            this.onExpenseSenarioChange(allSceneList[0]);
            // 附件或佐證文件必傳檢核
            this.isrequiresattachment = allSceneList.some(item => item.requiresattachment === true);
            this.isrequiresinvoice = allSceneList.some(item => item.requiresinvoice === true);
            this.isrequirespaperattachment = allSceneList.some(item => item.requirespaperattachment === true);

            // 佐證文件格式 & 提示文字
            this.fileCategory = allSceneList[0]?.requiresattachment === true ? (allSceneList[0].attachmentname?.replace(/\bbpm/gi, '')) : '';
            this.fileRequstTips = allSceneList[0]?.attachmentnotice;

            // 摘要提示
            this.descriptionNotice = allSceneList[0]?.descriptionnotice || '';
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

  formatter = (value: number | null | undefined): string => {
    if (value !== undefined && value !== null) {
      return value.toLocaleString();
    }
  };

  /**
   * 获取宴客日期是否为工作日
   */
  isWeekday(banquetDate: string, company: string) {
    const queryParam = {
      banquetDate: banquetDate,
      company: company
    };
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.isWeekday,
      queryParam
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {

        if (res.body.data === true) {
          this.listForm.controls.banquetTimespan.setValue("1");
        } else {
          this.listForm.controls.banquetTimespan.setValue("0");
        }
      } else
        this.message.error(
          this.translate.instant('save-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error'))
        );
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

  DownloadInvs() {
    let totalDetailTableData = [];
    this.listTableData.map((o) => {
      o.invoiceDetailList.map((i) => {
        i.scenarioTypeName = this.sceneList.find(x => x.category === 'default-entertainment-A1')?.senarioname;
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
      const scene = this.sceneList.find(s => s.id === item.id);
      this.uploadOtherTips = scene?.attachmentnotice || '';
      return scene?.attachmentnotice?.length > 0;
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
            if (notChargeAmtDec < x.toLocalCurrAmount) {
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
