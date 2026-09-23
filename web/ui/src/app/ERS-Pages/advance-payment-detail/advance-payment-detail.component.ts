import { Component, OnInit } from '@angular/core';
import { FormControl, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { AuthService } from 'src/app/shared/service/auth.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { debounceTime } from 'rxjs';
import { URLConst } from 'src/app/shared/const/url.const';
import { format } from 'date-fns';
import { TableColumnModel } from 'src/app/shared/models';
import { ChargeAgainstAdvanceFundInfo } from './classes/data-item';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { AccountingDetailTableColumn } from 'src/app/shared/components/common/CashCarrytable/classes/table-column'
import { CashCarryTableColumn, BdInfoTableColumn } from './classes/table-column';
import { convertToAsiaTime, dateToString2, formatDateOnly } from 'src/app/shared/service/date';


@Component({
  standalone: false,
  selector: 'app-advance-payment-detail',
  templateUrl: './advance-payment-detail.component.html',
  styleUrls: ['./advance-payment-detail.component.scss']
})
export class AdvancePaymentDetailComponent implements OnInit {



  isSpinning = false;
  queryParam: any;
  queryForm: UntypedFormGroup;
  listForm: UntypedFormGroup;
  queryCompanyList: any[] = [];
  isFirstLoading: boolean = true;
  showTable = false;
  isQueryLoading = false;
  userInfo: any;
  curr: string = '';
  companyList: any[] = [];
  rnoList: any[] = [];
  total: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  listTableData: ChargeAgainstAdvanceFundInfo[] = [];
  isFin: boolean = false;
  listTableColumn = BdInfoTableColumn;
  collapsedRows: boolean[] = [];
  headlListTableColumn = CashCarryTableColumn;
  detailListTableColumn = CashCarryTableColumn;

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private authService: AuthService,
    private modal: NzModalService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    private commonSrv: CommonService,
    private crypto: CryptoService,
  ) { }

  ngOnInit(): void {
    this.authService.CheckPermissionByRoleAndRedirect(['Admin', 'FinanceAdmin', 'Finance']); //'fin'
    this.isSpinning = true;
    this.isFirstLoading = false;
    this.queryForm = this.fb.group({
      companyCode: [''],
      rno: [null],
      startDate: [null, [this.startDateValidator]],
      endDate: [null, [this.endDateValidator]],
      applicantEmplid: [{ value: null, disabled: true }],
    });
    this.listForm = this.fb.group({
      id: [null],
      companyCode: [null, [Validators.required]],
      rno: [null, [Validators.required]],
      amount: [null, [Validators.required]],
      rnoKeyword: [null]
    });
    this.getEmployeeInfo();
    this.getCompanyData();
    this.queryForm.valueChanges.subscribe((value) => {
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
    this.listForm.controls.companyCode.valueChanges.subscribe((value) => {
      if (!!value) {
        if (!!this.listForm.controls.rno.value)
          this.listForm.controls.rno.reset();
        this.getRnoList('');
      }
    });

    let today = new Date();
    let year = new Date(`${today.getFullYear()}-01-01T00:00:00`);
    let end = new Date(today.getFullYear(), today.getMonth(), today.getDate(), 23, 59, 59, 999);
    this.queryForm.controls.startDate.setValue(year);
    this.queryForm.controls.endDate.setValue(end);
    this.queryForm.controls.applicantEmplid.setValue(this.userInfo?.emplid);
    this.authService.CheckPermissionByRole(['Admin', 'FinanceAdmin']).subscribe(hasPermission => {
      this.isFin = hasPermission;
      if (hasPermission && this.queryForm.controls.applicantEmplid.disabled) { this.queryForm.controls.applicantEmplid.enable(); }
    });

    this.listForm.get('rnoKeyword')?.valueChanges
      .pipe(debounceTime(300)) // 300 毫秒防抖
      .subscribe(keyword => this.getRnoList(keyword));
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-past-date'),
      overrange: this.translate.instant('can-not-earlier-a-month'),
    },
  };

  /**
 * 開始日期驗證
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
   * 日期驗證
   */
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
    this.curr = this.userInfo.curr;
  }

  getCompanyData() {
    this.commonSrv.getAuthCompanys().subscribe(res => {
      this.queryCompanyList = res;
      this.companyList = res;
      this.isSpinning = false;
    });
  }

  getRnoList(value) {
    if (!this.listForm.controls.companyCode.value)
      this.message.error(this.translate.instant('tips.select-company-first'));
    else {
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl +
        URLConst.GetAdvanceRnoList,
        {
          word: (value || '').trim(),
          company: this.listForm.controls.companyCode.value,
        }
      ).subscribe((res) => {
        if (res && res.status === 200 && !!res.body) {
          if (res.body.status == 1) {
            this.rnoList = res.body.data;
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

  queryResultWithParam(initial: boolean = false) {
    if (!this.queryForm.valid) {
      Object.values(this.queryForm.controls).forEach((control) => {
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
    let rnoList = [];
    if (paramValue.rno != null && paramValue.rno.trim() != '') {
      rnoList.push(paramValue.rno.trim());
      this.queryForm.controls.rno.reset(paramValue.rno.trim());
    } else this.queryForm.controls.rno.reset();

    // 优化日期格式，避免时区偏移，统一转为字符串
    const formatDateTime = (d: Date) => d ? format(d, "yyyy-MM-dd'T'HH:mm:ss") : null;
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        startdate: formatDateTime(paramValue.startDate),
        enddate: formatDateTime(paramValue.endDate),
        rno: paramValue.rno ?? null,
        cemplid: this.queryForm.get('applicantEmplid').value ?? null,
        company: !this.queryForm.get('companyCode').value ? this.companyList.filter(o => o != '') : [this.queryForm.get('companyCode').value],
      },
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.AdvancePaymentList,
      this.queryParam
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: ChargeAgainstAdvanceFundInfo[] = [];
        res.body.data?.map((o) => {
          result.push({
            id: o.id,
            companyCode: o.company,
            rno: o.rno,
            amount: o.amount,
            creator: o.cuser,
            createDate:
              o.cdate ? dateToString2(convertToAsiaTime(new Date(o.cdate), false)) : null,
            updateUser: o.muser,
            updateDate:
              o.mdate ? dateToString2(convertToAsiaTime(new Date(o.mdate), false)) : null,
            disabled: false,
            scenarioTypeName: o.scenarioTypeName,
            actamt: o.actamt,
            reversalDocNo: o.reversalRno,
            reversalType: o.reversalType,
            reversalAmount: o.reversalAmount,
            reversalDate: o.reversalDate,
            reversalPIC: o.reversalPIC,
            usedAdvanceDetails: o.usedAdvanceDetails,
            revsdate: o.revsdate ? dateToString2(convertToAsiaTime(new Date(o.revsdate), false)) : null,
            delaydays: o.delaydays,
            currency: o.currency,
          });
        });
        this.listTableData = result;
        this.listTableData.forEach((item, index) => {
          item.usedAdvanceDetails?.forEach(e => {
            e.strRdate = formatDateOnly(e.rdate);
            e.reversalType = e.rno?.startsWith('C') ? this.translate.instant('generalExpenses') : e.rno?.startsWith('E') ? this.translate.instant('entertainmentExpenses') : this.translate.instant('cash-return');
          });
        })
        this.showTable = true;
        this.isQueryLoading = false;
      }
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

  /**
  * 下載報表
  */
  download() {
    if (this.queryParam != null) {
      this.Service.doPost(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.DownloadAdvanceRemindCompanyInfo, this.queryParam, true).subscribe((res) => {
        this.commonSrv.downloadFlow(res, `${this.translate.instant('Report')}-${format(new Date(), 'yyyyMMdd')}.xlsx`);
      });
    }
  }

  /**
 * 檢查表單並跳轉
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
    const target = item.apid ? item.apid.toLowerCase() : 'rq404';
    // 构造完整目标 URL
    const url = `ers/${target}?data=${encodeURIComponent(JSON.stringify(data))}&preUrl=form104`;
    window.open(url, '_blank', 'noopener');
  }

  // 切换折叠状态
  toggleCollapse(rowId: string | number): void {
    this.collapsedRows[rowId] = !this.collapsedRows[rowId];
  }
}
