import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { CommonService } from 'src/app/shared/service/common.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { AuthService } from 'src/app/shared/service/auth.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { DetailForm, HeadForm } from './classes/data-item';
import { format } from 'date-fns';
import lodashOrderBy from 'lodash-es/orderBy';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { HeadTableColumn, DetailTableColumn } from './classes/table-column';
import { CashCarry_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item'

@Component({
  standalone: false,
  selector: 'app-finance-pending-account-report',
  templateUrl: './finance-pending-account-report.component.html',
  styleUrls: ['./finance-pending-account-report.component.scss']
})
export class FinancePendingAccountReportComponent implements OnInit {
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
  detailPageIndex = 1;
  detailPageSize = 10;
  detailTotal = 0;
  queryParam: any;
  total: any;
  showTable = false;
  isAllChecked: boolean = false;
  indeterminate: boolean = false;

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

  ngOnInit(): void {
    this.authService.CheckPermissionByRoleAndRedirect(['Admin', 'FinanceAdmin', 'Finance']); //'fin'
    this.getEmployeeInfo();
    this.formInitial();
    this.GetExpenseList();
    this.getInvTypeList();
    this.getFormCodeList();
    this.getBankList();
    this.queryForm.valueChanges.subscribe(value => {
    });
  }
  /**
   * 表单初始化
   */
  formInitial(): void {
    this.dataInit();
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
      invoiceType: [null]
    });
  }
  dataInit(): void {
    this.stateList = [
      {
        label: this.translate.instant('save-state'),
        value: "temporary",
        checked: false
      },
      {
        label: this.translate.instant('signing'),
        value: "pending_approval",
        checked: false
      },
      {
        label: this.translate.instant('approved'),
        value: "approved",
        checked: false
      },
      {
        label: this.translate.instant('reject'),
        value: "rejected",
        checked: false
      },
    ];
  }
  /**
   * 公司数据
   */

  getCompanyData(userId: string) {
    if (!userId) {
      return;
    }
    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryCategoryListByUserId, { userId: userId }).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.companyList = res.body.data || [] as BDcompanyCategory[];
      }
    });
  }

  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    this.getCompanyData(this.userInfo.emplid);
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
  getInvTypeList() {
    this.invTypeList = [];
    if (this.invTypeList.length == 0) {
      this.Service.doGet(URLConst.GetAllInvTypes, null).subscribe((res) => {

        if (res && res.status === 200) {
          this.invTypeList = res.body.data;
        }
        else { this.message.error(res.message); }
        this.isSpinning = false;
      });
    }
  }
  /**
   * 银行
   */
  getBankList() {
    const queryParam = {
      pageIndex: 1,
      pageSize: 10,
      data: { category: 'bank' },
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryDataDictionary,
      queryParam
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.bankList = res.body.data;
      }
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
    this.isQueryLoading = true;
    var queryParam = { rnoList: Array.from(this.selectedRno), approveRemark: this.approveRemark };
    this.Service.Post(URLConst.ApproveAccountList, queryParam).subscribe((res) => {
      if (res && res.status === 200) {
        if (res.body.status == 1) {
          this.message.success(res.body.message, { nzDuration: 5000 });
          this.queryResultWithParam();
        } else {
          this.message.error(res.body.message, { nzDuration: 5000 });
        }
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    });
  }
  /**
   * 駁回
   */
  RejectSelect(): void {
    if (!this.approveRemark || this.approveRemark.trim() === '') {
      this.message.warning(this.translate.instant('RejectRequired'), { nzDuration: 5000 });
      return;
    }
    this.isSpinning = true;
    var queryParam = { rnoList: Array.from(this.selectedRno), approveRemark: this.approveRemark };
    this.Service.Post(URLConst.RejectAccountList, queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(res.body.message, { nzDuration: 5000 });
          this.queryResultWithParam();
        }
        else {
          this.message.error(res.body.message, { nzDuration: 5000 });
        }
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    });
  }
  /**
   * 查询参数
   */
  queryResultWithParam(initial: boolean = false) {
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
      this.pageSize = 10;
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        userId: this.userInfo?.emplid,
        expcode: paramValue.expcode || [],
        voucherType: paramValue.invoiceType || [],
        formcode: Array.isArray(paramValue.formType) ? paramValue.formType.map(o => o.value || o) : [],
        company: (() => {
          if (Array.isArray(paramValue.companycode) && paramValue.companycode.length > 0) {
            return paramValue.companycode;
          }
          if (typeof paramValue.companycode === 'string' && paramValue.companycode.trim() !== '') {
            return [paramValue.companycode];
          }
          return this.companyList.map(item => item.company).filter(company => company.trim() !== '');
        })(),
        bank: Array.isArray(paramValue.bank) ? paramValue.bank.map(o => o.value || o) : [],
        signAccount: paramValue.signAccount,
        startdate: paramValue.postingDateForm,
        enddate: paramValue.postingDateUpTo
      }
    }
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryAccountHeadReport, this.queryParam).subscribe((res) => {

      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: HeadForm[] = [];
        const headPayload = res.body.data as { records?: any[]; Records?: any[] };
        const recordRows = headPayload?.records ?? headPayload?.Records ?? [];
        recordRows.forEach((o) => {
          result.push({
            sysno: o.sysno,
            amt: o.amt,
            bank: o.bank,
            payment: o.payment ? format(new Date(o.payment), 'yyyy-MM-dd') : '',
            postdate: o.postdate ? format(new Date(o.postdate), 'yyyy-MM-dd') : '', cuser: o.cuser,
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
        this.showTable = true;
        this.isQueryLoading = false;
      }
    });
  }
  /**
   * 页数变化
   */
  pageIndexChange(value) {
    this.pageIndex = value;
    this.queryResultWithParam();
  }
  pageSizeChange(value) {
    this.pageSize = value;
    this.queryResultWithParam();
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
        res.body.data = lodashOrderBy(res.body.data, ['seq', 'carryItem', 'postkey'], ['asc', 'asc', 'asc']);
        this.total = res.body.total;
        let result: DetailForm[] = [];
        if (!!res.body.data) {
          res.body.data?.map(o => {
            result.push({
              rNo: o.rNo, // 申请单号
              docNo: o.docNo, // 传票号
              documentDate: o.documentDate, // 单据日期
              postingDate: o.postingDate, // 过账日期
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
              baselineDate: o.baselineDate, // 基准日期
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
}
