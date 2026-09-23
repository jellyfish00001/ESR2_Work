import { Component, OnInit } from '@angular/core';
import { FormControl, UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { AuthService } from 'src/app/shared/service/auth.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { TableColumnModel } from 'src/app/shared/models';
import { SignFormDetail } from './classes/data-item';
import { format } from 'date-fns';
import { ActivatedRoute, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { DetailTableColumn } from './classes/table-column';
import { statusList, UserstatusList, voucherTypeListForQuery } from 'src/app/shared/constants/formData.constans';
import { finalize } from 'rxjs/operators';
import { forkJoin, of } from 'rxjs';
import { catchError, map } from 'rxjs/operators';

@Component({
  standalone: false,
  selector: 'app-report-signed-form-query',
  templateUrl: './report-signed-form-query.component.html',
  styleUrls: ['./report-signed-form-query.component.scss']
})

export class ReportSignedFormQueryComponent implements OnInit {
  DetailTableColumn: TableColumnModel[] = [];
  readonly tagColors = RNO_STATUS_TAG_COLORS;
  readonly financeRoles = ['Admin', 'Finance', 'FinanceAdmin'];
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
  formCodeNameMap: { [key: string]: string } = {};
  detailListTableColumn = DetailTableColumn;
  detailTableData: SignFormDetail[] = [];
  isSpinning = false;
  queryParam: any;
  userInfo: any;
  total: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  showTable = false;
  isQueryLoading = false;
  isFin: boolean = false;
  isDownloading = false;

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
  ) { }

  ngOnInit(): void {
    this.isSpinning = true;
    this.getEmployeeInfo();
    this.formInitial();
    this.loadCompanyDataByRole();
    this.getFormCodeList();
    this.queryForm.valueChanges.subscribe(value => {
      this.showTable = false;
    });
    // 监听 rno 输入，输入时清空所有条件只保留 rno（Admin/Finance/FinanceAdmin 权限）
    this.queryForm?.get('rno')?.valueChanges.subscribe(val => {
      if (val && val.length > 0) {
        this.authService.CheckPermissionByRole(this.financeRoles).subscribe(hasPermission => {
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
    });

    // 监听 formType 的变化
    this.onFormTypeChange();
  }

  formInitial(): void {
    this.dataInit();
    this.queryForm = this.fb.group({
      startDate: [null, [this.startDateValidator]],
      endDate: [null, [this.endDateValidator]],
      rno: [null],
      applicantEmplid: [null],
      approverEmplid: [{ value: null, disabled: true }],
      state: [[]],
      voucherType: [[]],
      formType: [[]],
      companyCode: [[]],
    });
    let today = new Date();
    let year = new Date(`${today.getFullYear()}-01-01T00:00:00`);
    let end = new Date(today.getFullYear(), today.getMonth(), today.getDate(), 23, 59, 59, 999);
    this.queryForm.controls.startDate.setValue(year);
    this.queryForm.controls.endDate.setValue(end);
    this.queryForm.controls.approverEmplid.setValue(this.userInfo?.emplid);
    this.setStateOptionsByRole(false);
    this.authService.CheckPermissionByRole(this.financeRoles).subscribe(hasPermission => {
      this.isFin = hasPermission;
      if (hasPermission && this.queryForm.controls.approverEmplid.disabled) { this.queryForm.controls.approverEmplid.enable(); }
      this.setStateOptionsByRole(hasPermission);

    });
  }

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
    this.voucherTypeList = voucherTypeListForQuery.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));
  }

  private setStateOptionsByRole(hasPermission: boolean): void {
    const sourceList = hasPermission ? statusList : UserstatusList;
    this.stateList = sourceList.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));

    const selectedValues = this.queryForm?.get('state')?.value;
    if (!Array.isArray(selectedValues) || selectedValues.length === 0) {
      return;
    }

    const allowedValues = new Set(sourceList.map(item => item.value));
    const nextValues = selectedValues.filter(value => allowedValues.has(value));
    if (nextValues.length !== selectedValues.length) {
      this.queryForm.get('state')?.setValue(nextValues);
    }
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-future-date'),
      sdate: this.translate.instant('can-not-later-than-end-date'),
      edate: this.translate.instant('can-not-earlier-than-start-date'),
    }
  };


  startDateValidator = (control: FormControl): { [s: string]: boolean } => {
    if (!!control.value) {
      if (control.value > new Date())
        return { date: true, error: true };
      if (!!this.queryForm.controls.endDate.value && new Date(control.value).setHours(0, 0, 0, 0) > (new Date(this.queryForm.controls.endDate.value)).setHours(0, 0, 0, 0))
        return { sdate: true, error: true };
      if (!this.queryForm.controls.endDate.pristine) {
        this.queryForm.controls.endDate!.markAsPristine();
        this.queryForm.controls.endDate!.updateValueAndValidity();
      }
    }
  };

  endDateValidator = (control: FormControl): { [s: string]: boolean } => {
    if (!!control.value) {
      // 只校验 endDate < startDate
      if (!!this.queryForm.controls.startDate.value &&
        new Date(control.value).setHours(0, 0, 0, 0) < new Date(this.queryForm.controls.startDate.value).setHours(0, 0, 0, 0)) {
        return { enddate: true, error: true };
      }
      if (!this.queryForm.controls.startDate.pristine) {
        this.queryForm.controls.startDate!.markAsPristine();
        this.queryForm.controls.startDate!.updateValueAndValidity();
      }
    }
  };

  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) {
      this.userInfo = { emplid: localStorage.getItem('userId') }
    }
  }

  getFormCodeList() {
    this.authService.CheckPermissionByRole(this.financeRoles).subscribe((hasPermission) => {
      const endpoint = hasPermission ? URLConst.GetFormNameList : URLConst.GetFormTypeByUser;
      const query = hasPermission ? null : { isSignReport: true };

      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + endpoint,
        query
      ).subscribe((res) => {
        if (res && res.status === 200 && !!res.body) {
          if (res.body.status == 1) {
            this.bindFormTypeData(res.body.data || []);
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
    });
  }

  private bindFormTypeData(data: any[]): void {
    this.formTypeList = data.map(item => ({
      label: item.formname,
      value: item.formcode,
      checked: false
    }));

    this.formCodeNameMap = {};
    data.forEach(item => {
      this.formCodeNameMap[item.formcode] = item.formname;
    });
  }

  private getCompanyDataList$() {
    return this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSignedCompany,
      null
    ).pipe(
      map((res: any) => {
        if (res && res.status === 200 && !!res.body && res.body.status === 1) {
          return (Array.isArray(res.body.data) ? res.body.data : []).filter((company: string) => !!company);
        }
        return [];
      }),
      catchError(() => of([]))
    );
  }


//登录人权限下的公司别
  private getCompanyData2List$() {
    return this.commonSrv.getCompanyDataForQuery(this.userInfo?.emplid).pipe(
      map((res: any) => {
        const list = Array.isArray(res?.companyList) ? res.companyList : [];
        return list
          .map((item: any) => item?.value ?? item)
          .filter((company: string) => !!company);
      }),
      catchError(() => of([]))
    );
  }

  private setCompanyList(companies: string[]) {
    this.companyList = (companies || []).map((company: string) => ({ label: company, value: company }));
  }

  loadCompanyDataByRole() {
    this.authService.CheckPermissionByRole(this.financeRoles).subscribe(hasPermission => {
      if (!hasPermission) {
        this.getCompanyDataList$().subscribe((list) => {
          this.setCompanyList(list || []);
          this.isSpinning = false;
        });
        return;
      }

      forkJoin([this.getCompanyDataList$(), this.getCompanyData2List$()]).subscribe(([list1, list2]) => {
        const dedup = Array.from(new Set([...(list1 || []), ...(list2 || [])]));
        this.setCompanyList(dedup);
        this.isSpinning = false;
      });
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
    let paramValue = this.queryForm.getRawValue();
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
    }
    // 优化日期格式，避免时区偏移，统一转为字符串
    const formatDateTime = (d: Date) => d ? format(d, "yyyy-MM-dd'T'HH:mm:ss") : null;
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        sdate: formatDateTime(paramValue.startDate),
        edate: formatDateTime(paramValue.endDate),
        rno: paramValue.rno == null ? null : paramValue.rno.trim(),
        cuser: paramValue.applicantEmplid,
        aemplid: paramValue.approverEmplid,
        status: paramValue.state,
        category: paramValue.voucherType,
        formcode: paramValue.formType,
        company: paramValue.companyCode && paramValue.companyCode.length > 0
          ? paramValue.companyCode
          : this.companyList.map(c => c.value),
      }
    }
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QuerySignedForm, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: SignFormDetail[] = [];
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
            appliedDate: o.strCdate,
            scenarioTypeName: o.scenarioTypeName,
            dept: o.expdeptid,
            curr: o.currency,
            actualAmount: o.actamt ? o.actamt.toLocaleString() : '',
            step: o.status === 'pending_approval'|| o.status === 'returned'
              ? (o.stepname ? `${o.stepname}:${this.getStatusLabel(o.status)}` : this.getStatusLabel(o.status))
              : this.getStatusLabel(o.status),
            payment:
              o.payment == null ? null : format(new Date(o.payment), 'yyyy/MM/dd'),
            apid: o.apid,
            status: o.status,
            payeename: o.payeename,
            payeeId: o.payeeId,
            documentNo: o.documentNo,
            postStatus: o.postStatus,
            sellerTaxId: o.sellerTaxId,
          });
        });
        this.detailTableData = result;
        this.showTable = true;
        this.isQueryLoading = false;
      }
    });
  }

  download() {
    if (this.queryParam != null) {
      this.isDownloading = true;
      this.Service.doPost(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.DownloadSignedForm, this.queryParam, true)
        .pipe(finalize(() => { this.isDownloading = false; }))
        .subscribe((res) => {
          this.commonSrv.downloadFlow(res, `${this.translate.instant('SignedReport')}-${format(new Date(), 'yyyyMMdd')}.xlsx`);
        });
    }
  }



  editRow(item): void {
    this.isSpinning = true;
    if (!this.userInfo?.alluserid?.includes(item.applicant)) {
      this.message.error(this.translate.instant('no-auth'));
      this.isSpinning = false;
      return;
    }
    let editStateList = ["temporary", "rejected", "canceled"];
    if (editStateList.indexOf(item.status) == -1) {
      this.message.error(this.translate.instant('state-error-to-edit'));
      this.isSpinning = false;
      return;
    }
    if (item.status == "rejected") this.enterEditPage(item)
    else this.checkForm(item);
    this.isSpinning = false;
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
      ['rq804']: 'rq801',
    }
    let target = urlDic[item.apid.toLowerCase()];
    const url = this.router.serializeUrl(
      this.router.createUrlTree([`ers/${target}`], { queryParams: { data: JSON.stringify(data), preUrl: 'form104' } })
    );
    window.open(`${url}`, '_blank', 'noopener');
  }

  onFormTypeChange(): void {
    this.queryForm.get('formType')?.valueChanges.subscribe((selectedValues: string[]) => {
      // 检查是否选中了 'CASH_X'
      const isCashXSelected = selectedValues.includes('CASH_X');

      // 找到 columnKey 为 'dept' 的栏位并修改 title
      this.detailListTableColumn.forEach(column => {
        if (column.columnKey === 'dept') {
          column.title = isCashXSelected
            ? 'Decision-making department' // 被选中时的标题
            : 'col.expense-attribution-department'; // 恢复默认标题
        }
      });
    });
  }

}
