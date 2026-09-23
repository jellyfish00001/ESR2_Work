import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { BehaviorSubject, Observable } from 'rxjs';
import { catchError, debounceTime, filter, map, switchMap } from 'rxjs/operators';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { Approver } from 'src/app/shared/models/assign-step';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { CommonService } from 'src/app/shared/service/common.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { AuthService } from 'src/app/shared/service/auth.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { DetailForm, HeadForm } from './classes/data-item';
import { format } from 'date-fns';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { HeadTableColumn, DetailTableColumn } from './classes/table-column';
import { CashCarry_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item';
import { cashcarryStatus, formTypeList } from 'src/app/shared/constants/formData.constans';
import { ERSConstants } from 'src/app/common/constant';

@Component({
  standalone: false,
  selector: 'app-finance-pending-account-list',
  templateUrl: './finance-pending-account-list.component.html',
  styleUrls: ['./finance-pending-account-list.component.scss']
})
export class FinancePendingAccountListComponent implements OnInit {
  readonly tagColors = CashCarry_TAG_COLORS;
  isSpinning = false;
  queryForm: UntypedFormGroup;
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      postingdate: this.translate.instant('can-not-be-future-date'),
      startdate: this.translate.instant('can-not-later-than-end-date'),
      enddate: this.translate.instant('can-not-earlier-than-start-date'),
    }
  };
  companyList: any[] = [];
  bankList: any[] = [];
  formInfoList: any[] = [];
  formTypeList: any[] = [];
  expensecodeList: any[] = [];
  invTypeList: any[] = [];
  stateList: any[] = [];
  QueryHeadTableData: HeadForm[] = [];
  detailTableData: DetailForm[] = [];
  detailListTableColumn = HeadTableColumn;
  QueryDetailListTableColumn = DetailTableColumn;
  approveRemark = '';
  isQueryLoading = false;
  selectedRno = new Set<string>();
  userInfo: any;
  isFin: boolean = false;
  //详情页开关
  showDetailTable = false;
  pageIndex: number = 1;
  pageSize: number = 10;
  isPaginationEnabled: boolean = false;
  detailPageIndex = 1;
  detailPageSize = 10;
  detailTotal: any;
  queryParam: any;
  total: any;
  showTable = false;
  isAllChecked: boolean = false;
  indeterminate: boolean = false;

  // 表格欄位篩选状态（用于回填 radiobox 显示）
  selectedFilters = {
    scenarioTypeName: [] as any[],
    paper: null as string | null,
    isBypass: null as string | null
  };
  // 纸本需求和ByPass筛选选项
  checkboxPaper = [
    { label: 'Necessary', value: 'Y' },
    { label: 'Unnecessary', value: 'N' }
  ];
  checkboxByPass = [
    { label: 'Y', value: 'Y' },
    { label: 'N', value: 'N' }
  ];

  private translateCheckboxPaper() {
    this.checkboxPaper = this.checkboxPaper.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));
  }

  private translateCheckboxByPass() {
    this.checkboxByPass = this.checkboxByPass.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));
  }

  // 「報銷情景」改為後端查詢條件
  scenarioTypeQueryNames: string[] = [];

  // For remote employee search (like form101)
  searchChange$ = new BehaviorSubject('');
  employeeInfoList: Approver[] = [];
  isLoading = false;

  /**
   * 查詢按鈕：清空「報銷情景」並重建篩選清單
   */
  runMainQuery(): void {
    this.scenarioTypeQueryNames = [];
    this.selectedFilters.scenarioTypeName = [];
    this.queryResultWithParam(true, true);
  }

  onFilterChange(values: any[], columnKey: string) {
    if (columnKey !== 'scenarioTypeName') {
      return;
    }
    const normalizedValues = Array.isArray(values)
      ? values
      : (values == null ? [] : [values]);

    this.selectedFilters[columnKey] = normalizedValues;

    const splitNames = normalizedValues
      .map((v: any) => String(v ?? ''))
      .reduce((acc: string[], current: string) => {
        const names = current
          .split(',')
          .map((name: string) => name.trim())
          .filter((name: string) => !!name);
        return acc.concat(names);
      }, []);
    const selectedExpenseNames = splitNames.filter((name: string, idx: number, arr: string[]) => arr.indexOf(name) === idx);
    this.scenarioTypeQueryNames = selectedExpenseNames;
    // 重查第 1 頁，但不重建「報銷情景」篩選清單（維持既有選項與選取狀態）
    this.queryResultWithParam(true, false);
  }

  constructor(
    private fb: UntypedFormBuilder,
    public translate: TranslateService,
    public commonSrv: CommonService,
    private Service: WebApiService,
    private message: NzMessageService,
    private authService: AuthService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private crypto: CryptoService,
  ) { }

  /**
   * Remote search for employee info (like form101)
   */
  ngOnInit(): void {
    this.translateCheckboxPaper();
    this.translateCheckboxByPass();
    // --- Remote search logic for signAccount field ---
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

    this.authService.CheckPermissionByRoleAndRedirect(['Admin', 'FinanceAdmin', 'Finance']); //'fin'
    this.getEmployeeInfo();
    this.formInitial();
    this.GetExpenseList();
    this.getFormCodeList();

    // 分页开关初始化
    const savedPageSize = localStorage.getItem('accountListPagination');
    if (savedPageSize) {
      this.pageSize = Number(savedPageSize);
      this.isPaginationEnabled = this.pageSize === 9999;
    } else {
      this.pageSize = 10;
      this.isPaginationEnabled = false;
    }

    this.queryForm.valueChanges.subscribe(value => {
    });
    this.queryResultWithParam(true, true);

    this.stateList = cashcarryStatus;
  }

  onSearch(value: string): void {
    this.searchChange$.next(value);
  }

  public compareFn(o1: Approver, o2: Approver): boolean {
    return !!o1 && !!o2 && o1.emplid === o2.emplid;
  }

  selectedUser(event: Approver) {
    this.queryForm.patchValue({ signAccount: event });
  }
    togglePagination() {
      this.isSpinning = true; // 全页面 loading
      if (!this.isPaginationEnabled) {
        this.isPaginationEnabled = true;
        this.pageIndex = 1;
        this.pageSize = 9999;
        localStorage.setItem('accountListPagination', '9999');
      } else {
        this.isPaginationEnabled = false;
        this.pageIndex = 1;
        this.pageSize = 10;
        localStorage.setItem('accountListPagination', '10');
      }
      this.queryResultWithParam(false, false);
    }
  /**
   * 表单初始化
   */
  formInitial(): void {
    if (this.companyList.length > 0)
      this.companyList = [];
    this.queryForm = this.fb.group({
      companyCode: [this.companyList],
      signAccount: [null],
      postingDateForm: [null],
      postingDateUpTo: [null],
      banks: [this.bankList],
      formType: [this.formTypeList],
      expcode: [null],
      invoiceType: [null],
      rno: [null],
      paper: [[]],
      isByPass: [[]]
    });
  }

  /**
   * 公司数据
   */
  getCompanyData() {
        this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetPendingCompany, { userId: this.userInfo?.emplid,type:"PostReview"}).subscribe((res) => {
          if (res && res.status === 200 && res.body != null) {
            this.companyList = res.body.data || [];
            this.getInvTypeList(this.companyList);
            this.isSpinning = false;
          }
        });
  }


  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    this.getCompanyData();
  }

  /**
   * 報銷類型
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
   * 發票類型
   */
  getInvTypeList(companyCodes: string[]) {
    this.invTypeList = [];
    // 如果没有传公司列表，则取所有公司
    let codes = companyCodes && companyCodes.length > 0
      ? companyCodes
      : (this.companyList || []).map(item => item.company).filter(c => !!c);
    if (!codes || codes.length === 0) {
      return;
    }
    // 修正为 company=A&company=B 方式
    const params = codes.map(c => 'company=' + encodeURIComponent(c)).join('&');
    this.Service.doGet(URLConst.GetAllInvTypesByCompany + '?' + params, null).subscribe((res) => {
      if (res && res.status === 200) {
        this.invTypeList = res.body.data;
      }
      else { this.message.error(res.message); }
      this.isSpinning = false;
    });
  }
  //根据公司别得到不同的银行
  companyCategoryChange(companyCode: string) {
    this.bankList = [];
    // 重置银行表单控件的值
    this.queryForm.patchValue({ banks: null });

    if (companyCode) {
      this.getBankList(companyCode);
    }
    // 清空当前发票类型列表
    this.invTypeList = [];
    // 重置发票类型表单控件的值
    this.queryForm.patchValue({ invoiceType: null });

    // 支持多公司别
    if (companyCode) {
      this.getInvTypeList([companyCode]);
    }
  }
  /**
 * 獲取銀行列表
 */
  getBankList(companyCode: string) {
    // 如果沒有選擇公司，直接返回
    if (!companyCode) {
      return;
    }
    // 從listForm獲取
    this.Service.doGet(
      URLConst.GetBankList +
      `?company=${companyCode}`,
      null
    ).subscribe((res) => {
      if (res && res.status === 200) {
        this.bankList = res.body.data;
      } else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
      this.isSpinning = false;
    });
  }

  /**
   * 表單類型
   */
  getFormCodeList() {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetFormNameList,
      null
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          // 假设res.body.data为 [{formname: '一般费用', formcode: 'CASH_1'}, ...]
          this.formTypeList = res.body.data.map(item => ({
            label: item.formname,
            value: item.formcode,
            checked: false
          }));
          // 同步到表单控件
          if (this.queryForm && this.queryForm.controls.formType) {
            this.queryForm.controls.formType.setValue([]);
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
   * 同意
   */
  ApproveSelect(): void {
    if (this.isQueryLoading) {
      return;
    }
    this.isQueryLoading = true;
    var queryParam = { rnoList: Array.from(this.selectedRno), approveRemark: this.approveRemark, signType: ERSConstants.FlowStep.PostReview };
    this.Service.Post(URLConst.ApproveAccountList, queryParam).subscribe({
      next: (res) => {
        if (res && res.status === 200) {
          if (res.body.status == 1) {
            this.message.success(res.body.message, { nzDuration: 5000 });
            this.approveRemark = ''; // 清空簽核意見
            this.queryResultWithParam(false, false);
          } else {
            this.message.error(res.body.message, { nzDuration: 5000 });
          }
        }
        this.isSpinning = false;
        this.isQueryLoading = false;
      },
      error: (error) => {
        console.error('审批失败:', error);
        this.message.error(this.translate.instant('approve-failed') || '审批失败');
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    });
  }
  /**
   * 駁回
   */
  RejectSelect(): void {
    if (this.isQueryLoading) {
      return;
    }
    if (!this.approveRemark || this.approveRemark.trim() === '') {
      this.message.warning(this.translate.instant('RejectRequired'), { nzDuration: 5000 });
      return;
    }
    this.isSpinning = true;
    this.isQueryLoading = true;
    var queryParam = { rnoList: Array.from(this.selectedRno), approveRemark: this.approveRemark };
    this.Service.Post(URLConst.RejectAccountList, queryParam).subscribe({
      next: (res) => {
        if (res && res.status === 200 && res.body != null) {
          if (res.body.status == 1) {
            this.message.success(res.body.message, { nzDuration: 5000 });
            this.approveRemark = ''; // 清空簽核意見
            this.queryResultWithParam(false, false);
          }
          else {
            this.message.error(res.body.message, { nzDuration: 5000 });
          }
        }
        this.isSpinning = false;
        this.isQueryLoading = false;
      },
      error: (error) => {
        console.error('驳回失败:', error);
        this.message.error(this.translate.instant('reject-failed') || '驳回失败');
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    });
  }
  /**
   * 查询参数
   */
  queryResultWithParam(initial: boolean = false, refreshExpenseTypeFilters: boolean = true) {
    if (!this.queryForm.valid) {
      Object.values(this.queryForm.controls).forEach(control => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('exist-invalid-field'));
      return;
    }
    this.isQueryLoading = true;
    this.showDetailTable = false;
    let paramValue = this.queryForm.getRawValue();
    if (initial) {
      this.pageIndex = 1;
    }
    // 保持pageSize由localStorage和分页开关控制，不在此处重置
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        userId: this.userInfo?.emplid,
        expcode: paramValue.expcode || [],
        voucherType: paramValue.invoiceType || [],
        formcode: Array.isArray(paramValue.formType) ? paramValue.formType.map(o => o.value || o) : [],
        company: (() => {
          if (Array.isArray(paramValue.companyCode) && paramValue.companyCode.length > 0) {
            return paramValue.companyCode;
          }
          if (typeof paramValue.companyCode === 'string' && paramValue.companyCode.trim() !== '') {
            return [paramValue.companyCode];
          }
          return this.companyList
            .map(item => item.company)
            .filter(company => typeof company === 'string' && company.trim() !== '');
        })(),
        bank: Array.isArray(paramValue.bank) ? paramValue.bank.map(o => o.value || o) : [],
        signAccount: paramValue.signAccount?.emplid || paramValue.signAccount || null,
        startdate: paramValue.postingDateForm,
        enddate: paramValue.postingDateUpTo,
        rno: paramValue.rno,
        signType: ERSConstants.FlowStep.PostReview,
        scenarioTypeName: this.scenarioTypeQueryNames.length > 0 ? this.scenarioTypeQueryNames.join(',') : null,
        requirespaperattachment: Array.isArray(paramValue.paper) ? paramValue.paper[0] : paramValue.paper,
        isByPass: Array.isArray(paramValue.isByPass) ? paramValue.isByPass[0] : paramValue.isByPass
      }
    }
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryAccountHeadReport, this.queryParam).subscribe((res) => {

      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: HeadForm[] = [];
        const headPayload = res.body.data as { records?: any[]; scenarioTypeOptions?: string[]; Records?: any[]; ScenarioTypeOptions?: string[] };
        const recordRows = headPayload?.records ?? headPayload?.Records ?? [];
        recordRows.forEach((o) => {
          result.push({
            sysno: o.sysno,
            amt: o.amt,
            bank: o.bank,
            payment: o.payment ? format(new Date(o.payment), 'yyyy-MM-dd') : '',
            postdate: o.postdate ? format(new Date(o.postdate), 'yyyy-MM-dd') : '',
            cuser: o.cuser,
            company: o.company,
            rno: o.rno,
            formType: o.formType,
            invoiceType: o.voucherType,
            scenarioTypeName: o.scenarioTypeName,
            paymethod: o.paymethod,
            actualAmount: o.actualAmount,
            curr: o.curr,
            paycurrency: o.paycurrency,
            accountant: o.accountant,
            signaccount: o.entryAct,
            payeeId: o.payeeId, // 收款人ID
            payeename: o.payeename, // 收款人姓名
            pemplid: o.pemplid, // 员工ID
            accountname: o.accountName, // 账户名称
            appliedDate: o.appliedDate ? format(new Date(o.appliedDate), 'yyyy-MM-dd HH:mm:ss') : '', // 申请日期
            applicant: o.applicant, // 申请人ID
            applicantName: o.applicantName, // 申请人姓名
            docno: o.docNo, // 单据号
            paymentStatus: o.paymentStatus, // 支付状态
            status: o.status, // 状态
            apid: o.apid, // 页面ID
          });
        });
        this.QueryHeadTableData = result;

        const buildFiltersWithDefault = (options: any[], selected: any[]) => {
          const selectedSet = new Set((Array.isArray(selected) ? selected : []).map(v => String(v ?? '')));
          return (Array.isArray(options) ? options : []).map(value => {
            const normalized = String(value ?? '');
            return { text: value, value: value, byDefault: selectedSet.has(normalized) };
          });
        };

        const scenarioTypeOptionsFromServer: string[] = Array.isArray(headPayload?.scenarioTypeOptions)
          ? headPayload.scenarioTypeOptions
          : (Array.isArray(headPayload?.ScenarioTypeOptions) ? headPayload.ScenarioTypeOptions : []);
        const scenarioTypeOptions = scenarioTypeOptionsFromServer.length > 0
          ? scenarioTypeOptionsFromServer
          : [...new Set((result || []).map(item => item?.scenarioTypeName).filter(v => v != null && String(v).trim() !== ''))];

        this.detailListTableColumn = this.detailListTableColumn.map(column => {
          if (column.columnKey !== 'scenarioTypeName') return column;
          if (!refreshExpenseTypeFilters) return column;
          return {
            ...column,
            nzFilters: buildFiltersWithDefault(scenarioTypeOptions, this.selectedFilters?.scenarioTypeName ?? []),
          };
        });

        // 查询成功后清空选中项，并刷新checkbox状态
        this.selectedRno = new Set<string>();
        this.refreshCheckedStatus();
        this.showTable = true;
        this.isQueryLoading = false;
        this.isSpinning=false;
      }
    });
  }
  /**
   * 页数变化
   */
  pageIndexChange(value) {
    this.pageIndex = value;
    this.isSpinning = true; // 全页面 loading
    this.queryResultWithParam(false, false);
  }
  pageSizeChange(value) {
    this.pageSize = value;
    this.isSpinning = true; // 全页面 loading
    if (this.pageSize !== 9999) {
      this.isPaginationEnabled = false;
      localStorage.setItem('accountListPagination', value.toString());
    }
    this.queryResultWithParam(false, false);
  }
  onDetailPageIndexChange(page: number): void {
    this.detailPageIndex = page;
    this.onViewDetail();
  }
  onDetailPageSizeChange(size: number): void {
    this.detailPageSize = size;
    this.detailPageIndex = 1;
    this.onViewDetail();
  }
  /**
   * 查看明细
   */
  onViewDetail() {
    // 获取所有被勾选的sysno
    if (this.selectedRno.size === 0) {
      this.detailTableData = [];
      this.detailTotal = 0;
      this.showDetailTable = false;
      return;
    }
    const rnos: string[] = [...this.selectedRno];
    // 明细表分页参数应使用 detailPageIndex 和 detailPageSize
    const detailParam = {
      pageIndex: this.detailPageIndex,
      pageSize: this.detailPageSize,
      RnoList: rnos
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryAccountDetailReport,
      detailParam
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.detailTotal = res.body.total;
        let result: DetailForm[] = [];
        if (!!res.body.data) {
          res.body.data?.map(o => {
            result.push({
              rNo: o.rNo, // 申请单号
              docNo: o.docNo, // 传票号
              documentDate: o.documentDate == null ? null : format(new Date(o.documentDate), 'yyyy/MM/dd'), // 单据日期
              postingDate: o.postingDate == null ? null : format(new Date(o.postingDate), 'yyyy/MM/dd'), // 过账日期
              companyCode: o.companyCode, // 公司代码
              currencyKey: o.currencyKey, // 货币键
              exchangeRate: o.exchangeRate, // 汇率
              reference: o.reference, // 参考
              documentHeaderText: o.documentHeaderText, // 单据抬头文本
              documentType: o.documentType, // 单据类型
              postingKey: o.postingKey, // 过账码
              accountNumber: o.accountNumber, // 科目编号（总账/客户/供应商）
              specialGLIndicator: o.specialGLIndicator, // 特别总账标识
              amountInDocCurrency: o.amountInDocCurrency, // 单据货币金额（含税金额）
              amountInLocalCurrency: o.amountInLocalCurrency, // 本位货币金额（含税金额）
              paymentTerm: o.paymentTerm, // 付款条件
              paymentMethod: o.paymentMethod, // 付款方式
              baselineDate: o.baselineDate == null ? null : format(new Date(o.baselineDate), 'yyyy/MM/dd'), // 基准日期
              taxCode: o.taxCode, // 税码
              taxBaseAmount: o.taxBaseAmount, // 税基金额
              lcTaxBaseAmount: o.lcTaxBaseAmount, // 本位货币税基金额
              withholdingTaxType: o.withholdingTaxType, // 扣缴税类型
              withholdingTaxCode: o.withholdingTaxCode, // 扣缴税代码
              withholdingTaxBaseAmount: o.withholdingTaxBaseAmount, // 扣缴税基金额
              withholdingTaxAmount: o.withholdingTaxAmount, // 扣缴税金额
              costCenter: o.costCenter, // 成本中心
              order: o.order, // 订单
              lineText: o.lineText, // 行项目文本
              assignmentNumber: o.assignmentNumber, // 分配编号
              profitCenter: o.profitCenter, // 利润中心
              partnerProfitCenter: o.partnerProfitCenter, // 合作方利润中心
              customerCode: o.customerCode, // 客户代码（如：账单方）
              plant: o.plant, // 工厂
              businessType: o.businessType, // 业务类型
              endCustomer: o.endCustomer, // 最终客户
              materialDivision: o.materialDivision, // 物料领域
              salesDivision: o.salesDivision, // 销售部门
              reference1: o.reference1, // 参考1
              reference2: o.reference2, // 参考2
              reference3: o.reference3, // 参考3
              unifyCode: o.unifyCode, // 统一代码
              certificate: o.certificate // 证书
            });
          });
        }
        this.detailTableData = result;
        this.detailTotal = res.body.total || result.length;
        this.isQueryLoading = false;
        this.showDetailTable = true;
      } else {
        this.detailTableData = [];
        this.detailTotal = 0;
        this.showDetailTable = false;
      }
    });
  }
  /**
   * 校验表单数据
   */
  checkForm(item) {
    if (!item || !item.rno) {
      // 如果数据无效，则弹出错误提示
      this.message.error(this.translate.instant('invalid-data'));
      return;
    }
    // 构建加密后的 rno 数据
    const data = {
      rno: this.crypto.encrypt(item.rno), // 使用加密工具处理 rno
    };
    // 动态确定目标页面路径
    const target = item.apid ? item.apid.toLowerCase() : 'default';
    // 构造完整目标 URL
    const url = `ers/${target}?data=${encodeURIComponent(JSON.stringify(data))}&preUrl=form104`;

    window.open(url, '_blank', 'noopener');
  }
  //更新选择
  updateCheckedSet(rno: string, checked: boolean): void {
    if (checked) {
      this.selectedRno.add(rno);
    } else {
      this.selectedRno.delete(rno);
    }
  }
  //单选
  onItemChecked(rno: string, checked: boolean): void {
    this.updateCheckedSet(rno, checked);
    this.refreshCheckedStatus();
    this.onViewDetail();
  }
  //刷新check样式
  refreshCheckedStatus(): void {
    this.isAllChecked = this.QueryHeadTableData.every(({ rno }) => this.selectedRno.has(rno));
    this.indeterminate = this.QueryHeadTableData.some(({ rno }) => this.selectedRno.has(rno)) && !this.isAllChecked;
  }
  //全选
  onAllChecked(checked: boolean): void {
    this.isAllChecked = checked;
    this.QueryHeadTableData.forEach(({ rno }) => this.updateCheckedSet(rno, checked));
    this.refreshCheckedStatus();
    this.onViewDetail(); // 勾选全选时也刷新明细表
  }
  // 当前页数变化
  onCurrentPageDataChange(data: HeadForm[]): void {
    this.QueryHeadTableData = data;
    this.refreshCheckedStatus();
  }

  /**
   * 下載入帳明細 Excel（依勾選單據）
   */
  downloadDetail(): void {
    if (this.selectedRno.size === 0) {
      this.message.warning(this.translate.instant('please-select-at-least-one-item'));
      return;
    }
    const detailParam = {
      pageIndex: 1,
      pageSize: 10,
      RnoList: Array.from(this.selectedRno)
    };
    this.Service.doPost(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.DownloadAccountDetailReport,
      detailParam,
      true
    ).subscribe((res) => {
      this.commonSrv.downloadFlow(res, `${this.translate.instant('AccountDetailReport')}-${format(new Date(), 'yyyyMMdd')}.xlsx`);
    });
  }


}
