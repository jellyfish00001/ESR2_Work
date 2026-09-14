import { Component, OnInit, ViewChild, ChangeDetectorRef } from '@angular/core';
import { FormControl, UntypedFormBuilder, UntypedFormControl, UntypedFormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { AuthService } from 'src/app/shared/service/auth.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, UploadFilter } from 'ng-zorro-antd/upload';
import { TableColumnModel } from 'src/app/shared/models';
import { ExceptionDetail } from './classes/data-item';
import { format } from 'date-fns';
import { DetailTableColumn } from './classes/table-column'
import { Guid } from 'guid-typescript';
import { Observable, Observer } from 'rxjs';
import { ActivatedRoute, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { statusList } from 'src/app/shared/constants/formData.constans';

@Component({
  standalone: false,
  selector: 'app-form105',
  templateUrl: './form105.component.html',
  styleUrls: ['./form105.component.scss']
})

export class FORM105Component implements OnInit {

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
  voucherTypeList: any[] = [];
  formTypeList: any[] = [];
  detailListTableColumn = DetailTableColumn;
  detailTableData: ExceptionDetail[] = [];
  isSpinning = false;
  queryParam: any;
  userInfo: any;
  total: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  showTable = false;
  isQueryLoading = false;
  totalFileList: any[] = [];
  fileList: any[] = [];
  isFin: boolean = false;
  formCodeNameMap: { [key: string]: string } = {};

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private authService: AuthService,
    private modal: NzModalService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    private router: Router,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
    private commonSrv: CommonService,
    private cdr: ChangeDetectorRef

  ) { }

  ngOnInit(): void {
    this.isSpinning = true;
    this.getEmployeeInfo();
    this.formInitial();
    this.getFormCodeList();
    this.getCompanyData();
    this.queryForm.valueChanges.subscribe(value => {
      this.showTable = false;
    });

    // 监听 rno 输入，输入时清空所有条件只保留 rno（Admin/Finance/FinanceAdmin 权限）
    this.queryForm?.get('rno')?.valueChanges.subscribe(val => {
      if (val && val.length > 0) {
        this.authService.CheckPermissionByRole(['Admin', 'Finance', 'FinanceAdmin']).subscribe(hasPermission => {
          if (hasPermission) {
            Object.keys(this.queryForm.controls).forEach(key => {
              if (key !== 'rno') {
                this.queryForm.get(key)?.setValue(Array.isArray(this.queryForm.get(key)?.value) ? [] : null);
              }
            });
          } else {
            this.queryForm.get('startDate')?.setValue(null);
            this.queryForm.get('endDate')?.setValue(null);
          }
        });
      }
    });

    // 监听语言切换，刷新多语言内容
    this.translate.onLangChange.subscribe(() => {
      this.formInitial();
      this.getFormCodeList();
      this.dataInit();
      this.cdr.detectChanges();
    });
  }
/**
 * 初始化表单
 */
  formInitial(): void {
    this.dataInit();
    this.queryForm = this.fb.group({
      startDate: [null, [this.startDateValidator]],
      endDate: [null, [this.endDateValidator]],
      rno: [null],
      applicantEmplid: [{ value: null, disabled: true }],
      state: [[]],
      voucherType: [[]],
      formType: [[]],
      companyCode: [[]],
    });
    let today = new Date();
    let year = new Date(`${today.getFullYear()}-01-01`);
    this.queryForm.controls.startDate.setValue(year);
    this.queryForm.controls.endDate.setValue(today);
    this.queryForm.controls.applicantEmplid.setValue(this.userInfo?.emplid);
    this.authService.CheckPermissionByRole(['Admin','Finance', 'FinanceAdmin']).subscribe(hasPermission => {
      this.isFin = hasPermission;
      if (hasPermission && this.queryForm.controls.applicantEmplid.disabled) { this.queryForm.controls.applicantEmplid.enable(); }
    });
  }
  /**
   * 重置查询参数
   */
  ResetQueryParams(): void {
    this.isSpinning = true;
    this.formInitial();
    this.showTable = false;
    this.isSpinning = false;
  }
  /**
   * 初始化狀態數據（多語言）使用 formData.constans
   */
  dataInit(): void {
    this.stateList = statusList.map(item => ({
      label: this.translate.instant(item.label),
      value: item.value
    }));
  }
/**
 * 表单验证提示
 */
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-future-date'),
      startdate: this.translate.instant('can-not-later-than-end-date'),
      enddate: this.translate.instant('can-not-earlier-than-start-date'),
    }
  };
/**
 * 开始日期验证
 */
  startDateValidator = (control: FormControl): { [s: string]: boolean } => {
    if (!!control.value) {
      if (control.value > new Date())
        return { date: true, error: true };
      if (!!this.queryForm.controls.endDate.value && new Date(control.value).setHours(0, 0, 0, 0) > (new Date(this.queryForm.controls.endDate.value)).setHours(0, 0, 0, 0))
        return { startdate: true, error: true };
      if (!this.queryForm.controls.endDate.pristine) {
        this.queryForm.controls.endDate!.markAsPristine();
        this.queryForm.controls.endDate!.updateValueAndValidity();
      }
    }
  };
  /**
   * 结束日期验证
   */
  endDateValidator = (control: FormControl): { [s: string]: boolean } => {
    if (!!control.value) {
      if (control.value > new Date())
        return { date: true, error: true };
      if (!!this.queryForm.controls.startDate.value && new Date(control.value).setHours(0, 0, 0, 0) < (new Date(this.queryForm.controls.startDate.value)).setHours(0, 0, 0, 0))
        return { enddate: true, error: true };
      if (!this.queryForm.controls.startDate.pristine) {
        this.queryForm.controls.startDate!.markAsPristine();
        this.queryForm.controls.startDate!.updateValueAndValidity();;
      }
    }
  };
/**
 * 获取员工信息
 */
  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) {
      this.userInfo = { emplid: localStorage.getItem('userId') }
    }
  }
  /**
   * 获取表单代码列表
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
            value: item.formcode
          }));
          // 构建formCodeNameMap
          this.formCodeNameMap = {};
          res.body.data.forEach(item => {
            this.formCodeNameMap[item.formcode] = item.formname;
          });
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
   * 获取公司数据并合并两个来源的公司列表（共用 CommonService.getCompanyDataForQuery）
   */
  getCompanyData() {
    this.commonSrv.getCompanyDataForQuery(this.userInfo?.emplid).subscribe({
      next: (res) => {
        this.companyList = res.companyList;
        if (this.queryForm?.controls?.companyCode) {
          this.queryForm.controls.companyCode.setValue(res.defaultCompany ? [res.defaultCompany] : []);
        }
        this.isSpinning = false;
      },
      error: () => {
        this.isSpinning = false;
      }
    });
  }
  /**
   * 页码变化
   */
  pageIndexChange(value) {
    this.pageIndex = value;
    this.queryResultWithParam();
  }
  /**
   * 页大小变化
   */
  pageSizeChange(value) {
    this.pageSize = value;
    this.queryResultWithParam();
  }
  /**
   * 查询结果参数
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
    let paramValue = this.queryForm.getRawValue();
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        startdate: paramValue.startDate,
        enddate: paramValue.endDate,
        rno: paramValue.rno == null ? null : paramValue.rno.trim(),
        cemplid: paramValue.applicantEmplid,
        status: (paramValue.state && paramValue.state.length > 0) ? paramValue.state : this.stateList.map((s: any) => s.value),
        category: (paramValue.voucherType && paramValue.voucherType.length > 0) ? paramValue.voucherType : this.voucherTypeList.map((v: any) => v.value),
        formcode: (paramValue.formType && paramValue.formType.length > 0) ? paramValue.formType : this.formTypeList.map((f: any) => f.value),
        company: (paramValue.companyCode && paramValue.companyCode.length > 0)
          ? paramValue.companyCode
          : this.companyList.map((c: any) => c.value),
      }
    }
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryPaperForm, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: ExceptionDetail[] = [];
        res.body.data?.map(o => {
          result.push({
            companyCode: o.company,
            rno: o.rno,
            formTypeName: this.formCodeNameMap[o.formcode] || o.formcode,
            appliedDept: o.deptid,
            applicant: o.cemplid,
            applicantName: o.cname,
            disabled: false,
            id: 0,
            appliedDate: !o.cdate ? null : format(new Date(o.cdate), "yyyy/MM/dd"),
            scenarioTypeName: o.scenarioTypeName,
            dept: o.expdeptid,
            curr: o.currency,
            actualAmount: o.actamt,
            step: o.stepname,
            paymentDate: o.paymentdate,
            apid: o.apid,
            status: o.status,
            invoiceDetailList: o.invlist || [],

          });
        });
        this.detailTableData = result;
        this.showTable = true;
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.isQueryLoading = false;
    });
  }
/**
 * 查看发票明细
 */
  checkInvoiceDetail(id: number): void {
    let rowData = this.detailTableData.filter((o) => o.id == id);
    if (rowData.length > 0) this.fileList = rowData[0].invoiceDetailList;
  }
/**
 * 下载
 */
  download() {
    if (this.queryParam != null) {
      this.Service.doPost(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.DownloadPaperForm, this.queryParam, true).subscribe((res) => {
        this.commonSrv.downloadFlow(res, `${this.translate.instant('Report')}-${format(new Date(), 'yyyyMMdd')}.xlsx`);
      });
    }
  }

  /**
   * 编辑行
   */

  /**
   * 取消行
   */
  cancelRow(item): void {

  }
  /**
   * 打开图片文件
   */
  openPicFile(preview: any, name: any): void {
    const img = new window.Image();
    img.src = preview;
    const newWin = window.open('');
    newWin.document.write(img.outerHTML);
    newWin.document.title = name;
    newWin.document.close();
  }

  /**
   * 检查表单
   */

  /**
   * 查看发票明细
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


}
