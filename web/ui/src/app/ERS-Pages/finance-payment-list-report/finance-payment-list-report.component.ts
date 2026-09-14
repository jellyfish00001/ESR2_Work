import { Component, OnInit, ViewChild } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { AuthService } from 'src/app/shared/service/auth.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { TableColumnModel } from 'src/app/shared/models';
import { DetailForm } from './classes/data-item';
import { format } from 'date-fns';
import { ActivatedRoute, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { HeadTableColumn, DetailTableColumn } from './classes/table-column';

@Component({
  standalone: false,
  selector: 'app-finance-payment-list-report',
  templateUrl: './finance-payment-list-report.component.html',
  styleUrls: ['./finance-payment-list-report.component.scss']
})
export class FinancePaymentListReportComponent implements OnInit {
  readonly tagColors = RNO_STATUS_TAG_COLORS;
  // 获取状态多语言label
  getStatusLabel(status: string): string {
    const found = this.stateList.find(s => s.value === status);
    return found ? found.label : status;
  }
  screenHeight: any;
  screenWidth: any;
  queryForm: UntypedFormGroup;
  companyList: any[] = [];
  stateList: any[] = [];
  invTypeList: any[] = [];
  formTypeList: any[] = [];
  formCodeNameMap: { [key: string]: string } = {};
  expensecodeList: any[] = [];
  senarioCategoryList: any[] = [];
  detailListTableColumn = HeadTableColumn;
  QueryDetailListTableColumn = DetailTableColumn;
  QueryHeadTableData: DetailForm[] = [];
  detailTableData: DetailForm[] = [];
  isSpinning = false;
  queryParam: any;
  identification: any;
  userInfo: any;
  total: any;
  DetailTotal: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  showTable = false;
  isQueryLoading = false;
  isFin: boolean = false;
  // 記錄當前查看的 headSysno
  CurrentHeadSysno: string | null = null;


  constructor(
    private fb: UntypedFormBuilder,
    public commonSrv: CommonService,
    private Service: WebApiService,
    private authService: AuthService,
    private modal: NzModalService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    private router: Router,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
  ) { }

  ngOnInit(): void {
    this.isSpinning = true;
    this.getEmployeeInfo();
    this.formInitial();
    this.getCompanyData();
    this.getFormCodeList();
    this.GetExpenseList();
    this.userInfo = this.commonSrv.getUserInfo;
    this.translate.onLangChange.subscribe(() => {
      this.dataInit();
      if (this.queryForm) {
        this.formInitial();
      }
    });
    this.queryForm?.valueChanges.subscribe(value => {
      this.showTable = false;
    });
  }
  formInitial(): void {
    this.dataInit();
    if (this.companyList.length > 0 && this.userInfo && this.userInfo.company)
      this.companyList = [] as [];
    this.queryForm = this.fb.group({
      identification: [null],
      postingdate: [null],
      expcode: [null],
      voucherType: [null],
      state: [null],
      formType: [this.formTypeList],
      companyCode: [this.companyList],
      rno: [null],
      sysNo: [null],
    });
    let today = new Date();
    let year = new Date(`${today.getFullYear()}-01-01`);
    this.queryForm.controls.identification.setValue(this.userInfo?.emplid);
    this.authService.CheckPermissionByRole(['Admin', 'FinanceAdmin']).subscribe(hasPermission => {
      this.isFin = hasPermission;
      if (hasPermission && this.queryForm.controls.identification.disabled) { this.queryForm.controls.identification.enable(); }
    });
  }

  ResetQueryParams(): void {
    this.isSpinning = true;
    this.formInitial();
    this.showTable = false;
    this.isSpinning = false;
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

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      postingdate: this.translate.instant('can-not-be-future-date'),
      startdate: this.translate.instant('can-not-later-than-end-date'),
      enddate: this.translate.instant('can-not-earlier-than-start-date'),
    }
  };


  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) {
      this.userInfo = { emplid: localStorage.getItem('userId') }
    }
  }
  /**
   * 發票類型
   */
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
    // 清空当前发票类型列表
    this.invTypeList = [];
    // 重置发票类型表单控件的值
    this.queryForm.patchValue({ invoiceType: null });

    if (companyCode) {
      this.getInvTypeList([companyCode]);
    }
  }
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
          // 构建formCodeNameMap
          this.formCodeNameMap = {};
          res.body.data.forEach(item => {
            this.formCodeNameMap[item.formcode] = item.formname;
          });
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

  getCompanyData() {
    this.commonSrv.getAuthCompanys().subscribe(res => {
      this.companyList = res;
      if (this.companyList && this.companyList.length > 0) {
        this.getInvTypeList(this.companyList);
      }
      this.isSpinning = false;
    });
  }

  pageIndexChange(value) {
    this.pageIndex = value;
    this.queryResultWithParam();
  }

  pageSizeChange(value) {
    this.pageSize = value;
    this.queryResultWithParam();
  }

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
    this.detailTableData = [];
    this.CurrentHeadSysno = null;
    let paramValue = this.queryForm.getRawValue();
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        identification: paramValue.identification,
        postingdate: paramValue.postingdate,
        expcode: paramValue.expcode || [],
        status: Array.isArray(paramValue.state) ? paramValue.state.map(o => o.value || o) : [],
        voucherType: paramValue.voucherType || [],
        formcode: Array.isArray(paramValue.formType) ? paramValue.formType.map(o => o.value || o) : [],
        company: paramValue.companyCode == '' ? this.companyList.filter(o => o != '') : [paramValue.companyCode],
        rno: paramValue.rno || null,
        sysNo: paramValue.sysNo || null,
      }
    }
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryPaymentHeadReport, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: any[] = [];
        res.body.data?.map(o => {
          result.push({
            sysno: o.sysno,
            amt: o.amt,
            bank: o.bank,
            payment: o.payment ? format(new Date(o.payment), 'yyyy-MM-dd') : '',
            postdate: o.postdate ? format(new Date(o.postdate), 'yyyy-MM-dd') : '',
            cuser: o.cuser,
            company: o.company,
            identification: o.identification,
            rno: o.rno,
            formType: this.formCodeNameMap[o.formcode] || o.formcode,
            voucherType: o.voucherType,
            scenarioTypeName: o.scenarioTypeName,
            paymethod: o.paymethod,
            actualAmount: o.actualAmount,
            curr: o.curr,
            paycurrency: o.paycurrency,
            accountant: o.accountant,
            entryAccount: o.entryAct,
            payeeId: o.payeeId, // 收款人ID
            payeename: o.payeename, // 收款人姓名
            pemplid: o.pemplid, // 员工ID
            accountname: o.accountName, // 账户名称
            appliedDate: o.appliedDate ? format(new Date(o.appliedDate), 'yyyy-MM-dd HH:mm:ss') : '', // 申请日期
            applicant: o.applicant, // 申请人ID
            applicantName: o.applicantName, // 申请人姓名
            docno: o.docNo, // 单据号
            paymentStatus: o.paymentStatus, // 支付状态
            assignedName: (o.assignedEmplid ? o.assignedEmplid : '') + '/' + (o.assignedName ? o.assignedName : ''), // 当前审批人
            approvedName: (o.approverEmplid ? o.approverEmplid : '') + '/' + (o.approverName ? o.approverName : ''), // 最终审批人
            approverRemark: o.approverRemark,
            approverDate: o.approverDate ? format(new Date(o.approverDate), 'yyyy-MM-dd HH:mm:ss') : '',
            status: o.status, // 状态
            statusLabel: this.getStatusLabel(o.status), // 多语言状态
          });
        });
        this.QueryHeadTableData = result;
        this.showTable = true;
        this.isQueryLoading = false;
      }
    });
  }

  onViewDetail(data: any) {
    const headSysno = data.sysno;
    let detailsysno;

    // 如果明細數據不是null且大於0
    if (this.detailTableData && this.detailTableData.length > 0) {
      // 取第一筆明細內容
      detailsysno = this.detailTableData[0].sysno;
    }

    // 如果點擊的是當前已顯示的明細，則關閉
    if (detailsysno === headSysno && this.showDetailTable) {
      this.showDetailTable = false;
      this.detailTableData = [];
      this.CurrentHeadSysno = null;
      return;
    }

    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryPaymentDetailReport + `?headSysno=${encodeURIComponent(headSysno)}`,
      null // 明确传 null 作为第二个参数
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body) {
        this.DetailTotal = res.body.total;
        let result: DetailForm[] = [];
        res.body.data?.map(o => {
          result.push({
            sysno: o.sysno,
            amt: o.amt,
            bank: o.bank,
            payment: o.payment ? format(new Date(o.payment), 'yyyy-MM-dd') : '',
            postdate: o.postdate ? format(new Date(o.postdate), 'yyyy-MM-dd') : '',
            cuser: o.cuser,
            company: o.company,
            identification: o.identification,
            rno: o.rno,
            formType: o.formType,
            voucherType: o.voucherType,
            scenarioTypeName: o.scenarioTypeName,
            paymethod: o.paymethod,
            actualAmount: o.actualAmount,
            curr: o.curr,
            paycurrency: o.paycurrency,
            accountant: o.accountant,
            entryAccount: o.entryAct,
            payeeId: o.payeeId, // 收款人ID
            payeename: o.payeename, // 收款人姓名
            pemplid: o.pemplid, // 员工ID
            accountname: o.accountName, // 账户名称
            appliedDate: o.appliedDate ? format(new Date(o.appliedDate), 'yyyy-MM-dd HH:mm:ss') : '', // 申请日期
            applicant: o.applicant, // 申请人ID
            applicantName: o.applicantName, // 申请人姓名
            docno: o.docno, // 单据号
            paymentStatus: o.paymentStatus, // 支付状态
            status: o.status, // 状态
            apid: o.apid // 动态页面ID

          });
        });
        this.detailTableData = result;
        this.isQueryLoading = false;
        this.showDetailTable = true;
        this.CurrentHeadSysno = headSysno;
      } else {
        this.detailTableData = [];
        this.showDetailTable = false;
        this.CurrentHeadSysno = null;
      }
    });
  }

  DownloadSysno(item: any) {
    this.Service.Download(URLConst.DownloadNoPayment, item, `${item.sysno}.xlsx`);
  }

  DownloadBnakNo(item: any) {
    this.isSpinning = true;
    this.isQueryLoading = true;
    this.Service.Post(URLConst.PrintSysnoPayment, item).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        const wind = window.open('');
        if (wind && wind.document && wind.document.body) {
          wind.document.body.innerHTML = res.body.data;
          wind.print();
        } else {
        }
      }
      this.isSpinning = false;
      this.isQueryLoading = false;
    });
  }
  showDetailTable = false;
  download() {
    if (this.queryParam != null) {
      this.Service.doPost(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.DownloadAppliedForm, this.queryParam, true).subscribe((res) => {
        this.commonSrv.downloadFlow(res, `${this.translate.instant('Report')}-${format(new Date(), 'yyyyMMdd')}.xlsx`, 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
      });
    }
  }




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

  getCategoryLocalizedName(value: string): string {
    // 查找匹配的类别项
    const item = this.senarioCategoryList.find(item => item.value === value);

    if (item) {
      // 使用 commonSrv 的多语言方法
      return this.commonSrv.getLocalizedName(
        item.name,
        item.nameZhcn,
        item.nameZhtw,
        item.nameEs,
        item.nameVn,
        item.nameCz
      );
    }

    // 如果找不到匹配项，返回原始值
    return value;
  }

  enterEditPage(item) {
    let data = { rno: this.crypto.encrypt(item.rno) };
    let urlDic = {
      ['rq104']: 'rq101',
      ['rq204']: 'rq201',
      ['rq204a']: 'rq201a',
      ['rq404']: 'rq401',
      ['rq404a']: 'rq401a',
      ['rq504']: 'rq501',
      ['rq604']: 'rq601',
      ['rq704']: 'rq701',
    }
    let target = urlDic[item.apid.toLowerCase()];
    const url = this.router.serializeUrl(
      this.router.createUrlTree([`ers/${target}`], { queryParams: { data: JSON.stringify(data), preUrl: 'form104' } })
    );
    window.open(`${url}`, '_blank', 'noopener');
  }

}
