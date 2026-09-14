import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from 'src/app/shared/service/environmentconfig.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { format } from 'date-fns';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile } from 'ng-zorro-antd/upload';
import { Observable, Observer } from 'rxjs';
import { CommonService } from 'src/app/shared/service/common.service';
import { AuthService } from 'src/app/shared/service/auth.service';
import { CashPaymentDetail, CashPaymentHead } from './classes/data-item';
import { CashPaymentDetailColumn, CashPaymentHeadColumn } from './classes/table-column';
import { RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';

@Component({
  standalone: false,
  selector: 'app-finance-payment-list-maintenance',
  templateUrl: './finance-payment-list-maintenance.component.html',
  styleUrls: ['./finance-payment-list-maintenance.component.scss']
})
export class FinancePaymentListMaintenanceComponent implements OnInit {
  readonly tagColors = RNO_STATUS_TAG_COLORS;
  isSpinning = false;
  radioValue = 'A'
  // 获取状态多语言label
  getStatusLabel(status: string): string {
    const found = this.stateList.find(s => s.value === status);
    return found ? found.label : status;
  }
  // 在類別中新增一個變數來記錄當前查看的 headSysno
  CurrentHeadSysno: string | null = null;
  stateList: any[] = [];
  screenWidth: any;
  CashPaymentHeadListData: CashPaymentHead[] = [];
  pagedDetailTableData: any[] = [];
  ConfirmDetailTotal: number;
  DetailTotal: number;
  CashPaymentHeadListColumn = CashPaymentHeadColumn;
  isQueryLoading = false;
  pageIndex: number = 1;
  pageSize: number = 10;
  pageDetailIndex: number = 1;
  pageDetailSize: number = 10;
  ConfirmChecked = false;
  selectSaveConfirmRno = new Set<string>();
  indeterminate = false;
  indeterminateDetail = false;
  showModal = false;
  queryCompanyList: any[] = [];
  companyList: any[] = [];
  uploadForm: UntypedFormGroup;
  queryForm: UntypedFormGroup;
  banks: any[] = [];
  DetailListTableColumn = CashPaymentDetailColumn;
  DetailTableData: CashPaymentDetail[] = [];
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
  };
  attachmentList = [];
  sampleName: string = this.translate.instant('payment-upload-sample');
  sampleUrl: string = "../../../assets/file/payment.xlsx";
  showDetailTable = false;
  detailTableData: any[] = [];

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
    private cdr: ChangeDetectorRef,
  ) { }

  ngOnInit(): void {
    this.dataInit();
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
    this.uploadForm = this.fb.group({
      company: [null, [Validators.required]],
      paymentdate: [null],
      identification: [null, [Validators.required]],
      attachmentList: [null, [Validators.required]]
    })
    this.QueryHeadList(true);
    this.getCompanyData();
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
  handleOk(): void {
    if (this.uploadForm.controls.company.value == null || this.uploadForm.controls.company.value == '') {
      this.message.warning('company must select!', { nzDuration: 5000 });
      return;
    }
    if (this.uploadForm.controls.identification.value == null || this.uploadForm.controls.identification.value == '') {
      this.message.warning('identification must input!', { nzDuration: 5000 });
      return;
    }
    if (this.attachmentList.length == 0) {
      this.message.warning('file must upload!', { nzDuration: 5000 });
      return;
    }
    const formData = new FormData();
    formData.append("company", this.uploadForm.controls.company.value);
    formData.append("paymentdate", this.uploadForm.controls.paymentdate.value ? format(new Date(this.uploadForm.controls.paymentdate.value), 'yyyy/MM/dd') : '');
    formData.append("identification", this.uploadForm.controls.identification.value);
    formData.append(this.attachmentList[0].uid, this.attachmentList[0].originFileObj);
    this.Service.Post(URLConst.GeneratePaymentList, formData).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status != 1) {
          let errorMessage = res.body.message;
          const formattedMessage = errorMessage.replace(/\n/g, '<br>');
          this.modal.error({
            nzTitle: this.translate.instant('operate-failed'),
            nzContent: `<p>${formattedMessage}</p>`
          });
        } else {
          this.showModal = false;
          this.modal.success({
            nzTitle: this.translate.instant('operate-successfully'),
            nzContent: `<p>Request NO: ${res.body.data}</p>`,
            nzOnOk: () => this.QueryHeadList(true)
          });
        }
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    });
  }

  beforeAttachUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      let upload = this.attachmentList.length > 0;
      if (upload) {
        this.message.error(this.translate.instant('can-upload-only-one-item'));
      }
      observer.next(!upload);
      observer.complete();
    });
  };
  handleAttachChange(info: NzUploadChangeParam): void {
    let attachList = [...info.fileList];
    if (attachList.length > 1) return;
    attachList = attachList.map(file => {
      file.status = "done";
      file.url = !file.url ? '...' : file.url;
      return file;
    });
    this.uploadForm.controls.attachmentList.setValue(attachList);
    this.attachmentList = [...attachList];
  }

  pageIndexChangeDetail(value) {
    this.pageIndex = value;
    this.QueryDetailList();
  }
  pageSizeChangeDetail(value) {
    this.pageSize = value;
    this.QueryDetailList();
  }

  QueryDetailList(): void {
    if (this.queryForm.controls.company.value == null) {
      this.message.warning('company must select!', { nzDuration: 5000 });
      return;
    }
    this.isQueryLoading = true;
    var queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        companyList: this.queryForm.controls.company.value == '' ? this.companyList.filter(o => o != '') : [this.queryForm.controls.company.value],
        paymentdate: this.queryForm.controls.paymentdate.value,
        sysno: this.queryForm.controls.sysno.value,
        bank: this.queryForm.controls.bank.value,
        cuser: this.queryForm.controls.cuser.value,
        identification: this.queryForm.controls.identification.value,
      }
    }
  }

  ChangeBank() {
    this.GetBanksData(this.queryForm.controls.company.value);
  }
  GetBanksData(company: string) {
    if (company == null || company == '') { return; }
    this.Service.doGet(URLConst.GetBanks + `?company=${company}`, null).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.banks = res.body.data;
          if (!this.banks.includes(this.queryForm.controls.bank.value))
            this.queryForm.controls.bank.setValue('');
        }
        else { this.message.error(res.body.message, { nzDuration: 6000 }); }
      }
      else { this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 }); }
      this.isSpinning = false;
    });
  }

  ChangeApplication(item) {
    this.radioValue = item;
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
  //Head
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
  //Detail

pageDetailIndexChange(value: number) {
  this.pageDetailIndex = value;
  this.updatePagedDetailTableData();
}
pageDetailSizeChange(value: number) {
  this.pageDetailSize = value;
  this.pageDetailIndex = 1;
  this.updatePagedDetailTableData();
}
updatePagedDetailTableData(): void {
  const start = (this.pageDetailIndex - 1) * this.pageDetailSize;
  const end = start + this.pageDetailSize;
  this.pagedDetailTableData = this.detailTableData.slice(start, end);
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
    this.Service.Post(URLConst.GetPageTemporaryList, queryParam).subscribe((res) => {
      this.CashPaymentHeadListData = [];
      if (res && res.status === 200 && res.body != null) {
        this.ConfirmDetailTotal = res.body.total;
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
  }
  onViewDetail(data: any) {
    let headSysno = data.sysNo;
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
  handleCancel(): void {
    this.showModal = false;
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
  DownloadSysno(item) {
    this.Service.Download(URLConst.DownloadNoPayment, item, `${item.sysNo}.xlsx`);
  }
  DownloadBnakNo(item) {
    let fileName = item.bank + this.translate.instant('petty-cash-payment-list') + '.xlsx';
    this.Service.Download(URLConst.DownloadSysnoPayment, item, fileName);
  }
  deleteRow(value: string): void {
    this.isSpinning = true;
    this.detailTableData = []
    this.cdr.detectChanges();
    var queryParam = [value];
    this.DeleteConfirmList(queryParam);
  }
  SaveSelect(): void {
    this.isQueryLoading = true;
    var queryParam = Array.from(this.selectSaveConfirmRno);
    this.Service.Post(URLConst.SubmitPaymentList, queryParam).subscribe((res) => {
      if (res && res.status === 200) {
        if (res.body.status != 1) {
          this.message.error(res.body.message, { nzDuration: 5000 });
        } else {
          this.message.success(this.translate.instant('save-successfully'), { nzDuration: 5000 });
          // 清空下方明細表格
          this.detailTableData = [];
          this.showDetailTable = false;
          this.CurrentHeadSysno = null;
          // 清空勾选集合并刷新勾选状态
          this.selectSaveConfirmRno.clear();
          this.refreshCheckedStatus();
        }
        this.QueryHeadList();
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    });
  }
  deleteSelect(): void {
    this.isSpinning = true;
    this.detailTableData = []
    this.cdr.detectChanges();
    this.DeleteConfirmList(Array.from(this.selectSaveConfirmRno));
  }
  DeleteConfirmList(queryParam: string[]) {
    this.Service.Delete(URLConst.DeletePaymentList, queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('tips-delete-success'), { nzDuration: 5000 });
          queryParam.map((o) => {
            this.CashPaymentHeadListData = this.CashPaymentHeadListData.filter(i => i.sysNo != o);
          });
        }
        else {
          this.message.error(res.body.message, { nzDuration: 5000 });
        }
        this.CashPaymentHeadListData = [...this.CashPaymentHeadListData];
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    });
  }
  addItem(): void {
    this.uploadForm.reset();
    this.attachmentList = [];
    this.showModal = true;
  }
  getCompanyData() {
    this.commonSrv.getAuthCompanys().subscribe(res => {
      this.companyList = res;
      this.isSpinning = false;
    });
  }

  /**
   * 檔案預覽（圖片或 PDF）
   */
  handlePreview = async (file: NzUploadFile): Promise<void> => {

      const objectUrl = URL.createObjectURL(file.originFileObj);
      const a = document.createElement('a');
      document.body.appendChild(a);
      a.setAttribute('style', 'display:none');
      a.setAttribute('href', objectUrl);
      a.setAttribute('download', file.name);
      a.click();
      URL.revokeObjectURL(objectUrl);

  };

}


export interface DetailForm {
  no: string;
  sysno: string;
  cuser: string;
  amt: string;
  bank: string;
  payment: string;
  company: string;
  identification: string;
}
