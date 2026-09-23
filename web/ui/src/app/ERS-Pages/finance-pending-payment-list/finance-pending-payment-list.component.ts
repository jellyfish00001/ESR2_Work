import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { TableColumnModel } from 'src/app/shared/models';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from 'src/app/shared/service/environmentconfig.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { format } from 'date-fns';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile } from 'ng-zorro-antd/upload';
import { Observable, Observer } from 'rxjs';
import { CommonService } from 'src/app/shared/service/common.service';
import { AuthService } from 'src/app/shared/service/auth.service';
import { CashPaymentDetail, CashPaymentHead } from '../finance-payment-list-maintenance/classes/data-item';
import { CashPaymentDetailColumn, CashPaymentHeadColumn } from '../finance-payment-list-maintenance/classes/table-column';
import { RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';

@Component({
  standalone: false,
  selector: 'app-finance-pending-payment-list',
  templateUrl: './finance-pending-payment-list.component.html',
  styleUrls: ['./finance-pending-payment-list.component.scss']
})
export class FinancePendingPaymentListComponent implements OnInit {
  readonly tagColors = RNO_STATUS_TAG_COLORS;
  // 获取状态多语言label
  getStatusLabel(status: string): string {
    const found = this.stateList.find(s => s.value === status);
    return found ? found.label : status;
  }
  stateList: any[] = [];
  isSpinning = false;
  screenWidth: any;
  CashPaymentHeadListData: CashPaymentHead[] = [];
  CashPaymentHeadListColumn = CashPaymentHeadColumn;
  HeadListDataTotal: number;
  DetailTotal: number;
  isQueryLoading = false;
  pageIndex: number = 1;
  pageSize: number = 10;
  ConfirmChecked = false;
  selectSaveConfirmRno = new Set<string>();
  indeterminate = false;
  indeterminateDetail = false;
  showModal = false;
  queryForm: UntypedFormGroup;
  QueryDetailListTableColumn: TableColumnModel[];
  approveRemark = '';
  showDetailTable = false;
  detailTableData: any[] = [];
  DetailListTableColumn = CashPaymentDetailColumn;
  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private EnvironmentconfigService: EnvironmentconfigService,
    public translate: TranslateService,
    private modal: NzModalService,
    private crypto: CryptoService,
    private router: Router,
    private message: NzMessageService,
    private commonSrv: CommonService,
    private authService: AuthService,
  ) { }

  ngOnInit(): void {
    this.authService.CheckPermissionByRoleAndRedirect(['Admin', 'FinanceAdmin', 'Finance']); //'fin'
    this.screenWidth = window.innerWidth < 580 ? window.innerWidth * 0.9 + 'px' : '580px';
    this.isSpinning = true;
    this.queryForm = this.fb.group({
      company: ['', [Validators.required]],
      sysno: [null],
      bank: [null],
      cuser: [null],
      paymentdate: [null],
      identification: [null],
    });
    this.QueryHeadList(true);
    this.translate.onLangChange.subscribe(() => {
      this.dataInit();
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
  ChangeApplication(item) {
    this.pageIndex = 1;
    this.pageSize = 10;
    this.indeterminate = false;
    this.selectSaveConfirmRno.clear();
  }

  onItemChecked(sysno: string, checked: boolean): void {
    this.updateCheckedSet(sysno, checked);
    this.refreshCheckedStatus();
  }
  updateCheckedSet(sysno: string, checked: boolean): void {
    if (checked) {
      this.selectSaveConfirmRno.add(sysno);
    } else {
      this.selectSaveConfirmRno.delete(sysno);
    }
  }
  refreshCheckedStatus(): void {
    this.ConfirmChecked = this.CashPaymentHeadListData.every(({ sysNo }) => this.selectSaveConfirmRno.has(sysNo));
    this.indeterminate = this.CashPaymentHeadListData.some(({ sysNo }) => this.selectSaveConfirmRno.has(sysNo)) && !this.ConfirmChecked;
  }
  onAllChecked(checked: boolean): void {
    this.CashPaymentHeadListData.forEach(({ sysNo }) => this.updateCheckedSet(sysNo, checked));
    this.refreshCheckedStatus();
  }
  onCurrentPageDataChange(CashPaymentHeadListData: CashPaymentHead[]): void {
    this.CashPaymentHeadListData = CashPaymentHeadListData;
    this.refreshCheckedStatus();
  }
  pageIndexChange(value) {
    this.pageIndex = value;
    this.QueryHeadList();
  }
  pageSizeChange(value) {
    this.pageSize = value;
    this.QueryHeadList();
  }
  QueryHeadList(initial: boolean = false): void {
    this.isQueryLoading = true;
    var queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize
    }
    if (initial) {
      queryParam.pageIndex = 1;
      queryParam.pageSize = 10;
    }
    this.Service.Post(URLConst.QueryPageCurrentApproverPaymentList, queryParam).subscribe((res) => {
      this.CashPaymentHeadListData = [];
      if (res && res.status === 200 && res.body != null) {
        this.HeadListDataTotal = res.body.total;
        if (res.body.total == 0) {
          this.message.success(this.translate.instant('noData'), { nzDuration: 6000 });
        } else {
          res.body.data?.map(i => {
            this.CashPaymentHeadListData.push({
              company: i.company,
              sysNo: i.sysNo,
              sysItem: i.sysItem,
              bank: i.bank,
              paymentDate: i.paymentDate ? format(new Date(i.paymentDate), "yyyy/MM/dd") : "",
              amt: i.amt,
              paymentRecipient: i.paymentRecipient, // 付款对象
              cuser: i.cuser,
              cdate: i.cdate ? format(new Date(i.cdate), "yyyy/MM/dd HH:mm:ss") : "",
              identification: i.identification,
              paymentStatus: i.paymentStatus,
              paymentDocNo: i.paymentDocNo,
              status: i.status, // 状态
              statusLabel: this.getStatusLabel(i.status), // 多语言状态
              assignedEmplid: i.assignedEmplid,
              assignedName: i.assignedName,
              approverEmplid: i.approverEmplid,
              approverName: i.approverName,
              approverDate: i.approverDate ? format(new Date(i.approverDate), "yyyy/MM/dd") : undefined,
              approverRemark: i.approverRemark
            });
          });
        }
        this.CashPaymentHeadListData = [...this.CashPaymentHeadListData];
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    }, (error) => {
      // 捕获 HTTP 403 错误
      if (error && error.status === 403) {
        this.message.error(this.translate.instant('system.permission-denied'), { nzDuration: 6000 });
      } else {
        this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
      }
      this.isSpinning = false;
      this.isQueryLoading = false;
    });
  };
  onViewDetail(data: any) {
    const headSysno = data.sysNo;
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryPaymentDetailReport + `?headSysno=${encodeURIComponent(headSysno)}`,
      null // 明确传 null 作为第二个参数
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body) {
        let result: CashPaymentDetail[] = [];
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
      } else {
        this.detailTableData = [];
        this.showDetailTable = false;
      }
    });
  };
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
  };
  handleCancel(): void {
    this.showModal = false;
  }
  DownloadSysno(item) {
    let fileName = item.bank + this.translate.instant('petty-cash-payment-list') + '.xlsx';
    this.Service.Download(URLConst.DownloadSysnoPayment, item, fileName);
  }
  DownloadNo(item) {
    this.Service.Download(URLConst.DownloadNoPayment, item, `${item.no}.xlsx`);
  }
  ApproveSelect(): void {
    this.isQueryLoading = true;
    this.showDetailTable = false;
    var queryParam = { sysNo: Array.from(this.selectSaveConfirmRno), approveRemark: this.approveRemark };
    this.Service.Post(URLConst.ApprovePaymentList, queryParam).subscribe((res) => {
      if (res && res.status === 200) {
        if (res.body.status == 1) {
          this.message.success(res.body.message, { nzDuration: 5000 });
          this.selectSaveConfirmRno.clear(); // 清空已选中
          this.approveRemark = ''; // 清空簽核意見
          this.refreshCheckedStatus(); // 刷新勾选状态
          this.QueryHeadList();
        } else {
          this.message.error(res.body.message, { nzDuration: 5000 });
        }
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    });
  }
  RejectSelect(): void {
    if (!this.approveRemark || this.approveRemark.trim() === '') {
      this.message.warning(this.translate.instant('RejectRequired'), { nzDuration: 5000 });
      return;
    }
    this.isSpinning = true;
    this.showDetailTable = false;
    var queryParam = { sysNo: Array.from(this.selectSaveConfirmRno), approveRemark: this.approveRemark };
    this.Service.Post(URLConst.RejectPaymentList, queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(res.body.message, { nzDuration: 5000 });
          this.selectSaveConfirmRno.clear(); // 清空已选中
          this.approveRemark = ''; // 清空簽核意見
          this.refreshCheckedStatus(); // 刷新勾选状态
          this.QueryHeadList();
        }
        else {
          this.message.error(res.body.message, { nzDuration: 5000 });
        }
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    });
  }
}
