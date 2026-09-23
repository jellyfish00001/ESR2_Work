import { Component, OnInit, ViewChild } from '@angular/core';
import { FormControl, UntypedFormBuilder, UntypedFormControl, UntypedFormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { AuthService } from 'src/app/shared/service/auth.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { FormDetail } from './classes/data-item';
import { DetailTableColumn } from './classes/table-column'
import { format } from 'date-fns';
import { ActivatedRoute, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { EmplidData } from '../../shared/classes/data-item'
import { UberStatusList, UBER, WitravelStatus } from 'src/app/shared/constants/formData.constans';
import { ERSConstants } from 'src/app/common/constant';
import { first, firstValueFrom, forkJoin } from 'rxjs';

@Component({
  standalone: false,
  selector: 'app-report-uber-transactional-query',
  templateUrl: './report-uber-transactional-query.component.html',
  styleUrls: ['./report-uber-transactional-query.component.scss']
})

export class ReportUberTransactionalQueryComponent implements OnInit {
  readonly tagColors = RNO_STATUS_TAG_COLORS;
  readonly financeRoles = ['Admin', 'UberAdmin'];
  screenHeight: any;
  screenWidth: any;
  queryForm: UntypedFormGroup = new UntypedFormGroup({});
  companyList: any[] = [];
  stateList: any[] = [];
  programList: any[] = [];
  detailListTableColumn = DetailTableColumn;
  detailTableData: FormDetail[] = [];
  isSpinning = false;
  queryParam: any;
  userInfo: any;
  total: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  showTable = false;
  isQueryLoading = false;
  isFin: boolean = false;

  // 需要上傳的文件
  selectedFile: File | null = null;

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

  async ngOnInit() {
    this.isSpinning = true;
    this.formInitial();
    this.getEmployeeInfo();
    // 监听 rno 输入，输入时清空所有条件只保留 rno（Admin/Finance/FinanceAdmin 权限）
    this.queryForm?.get('rno')?.valueChanges.subscribe(val => {
      if (val && val.length > 0) {
        this.queryForm.get('startDate')?.setValue(null);
        this.queryForm.get('endDate')?.setValue(null);
        this.authService.CheckPermissionByRole(this.financeRoles).subscribe(hasPermission => {
          if (hasPermission) {
            Object.keys(this.queryForm.controls).forEach(key => {
              if (key !== 'rno') {
                this.queryForm.get(key)?.setValue(Array.isArray(this.queryForm.get(key)?.value) ? [] : null);
              }
            });
          }
        });
      }
    });

    this.getCompanyData();
    let programListData = await this.getProgramList();
    this.programList = programListData?.body?.data;
    this.dataInit();
    this.queryForm.valueChanges.subscribe(value => {
      this.showTable = false;
    });

    this.isSpinning = false;
    this.authService.CheckPermissionByRole(this.financeRoles).subscribe(hasPermission => {
      this.isFin = hasPermission;
      if (hasPermission && this.queryForm.controls.applicantEmplid.disabled) { this.queryForm.controls.applicantEmplid.enable(); }
    });
  }

  // 模糊查詢申請人
  onSelectedUserChange(user: EmplidData | null): void {
    this.queryForm.controls['applicantEmplid'].setValue(user);
  }

  // 初始化表單
  formInitial(): void {
    this.queryForm = this.fb.group({
      startDate: [null, [this.startDateValidator]],
      endDate: [null, [this.endDateValidator]],
      rno: [null],
      applicantEmplid: [{ value: null, disabled: true }],
      tripId: [null],
      state: [[]],
      companyCode: [[]],
      program: [[]],
    });
    let today = new Date();
    let year = new Date(`${today.getFullYear()}-01-01T00:00:00`);
    let end = new Date(today.getFullYear(), today.getMonth(), today.getDate(), 23, 59, 59, 999);
    this.queryForm.controls.startDate.setValue(year);
    this.queryForm.controls.endDate.setValue(end);
    this.queryForm.controls.applicantEmplid.setValue(this.userInfo?.emplid);
  }

  ResetQueryParams(): void {
    this.isSpinning = true;
    this.formInitial();
    this.showTable = false;
    this.isSpinning = false;
  }

  /**
   * ERS 單據狀態
   */
  getWitravelStatusLabel(status: string): string {
    const found = WitravelStatus.find(s => s.value === status);
    return found ? this.translate.instant(found.label) : status;
    return found ? this.translate.instant(found.label) : status;
  }

  /**
   * 先查 ERS 單據狀態，查不到再改查 Witravel 狀態
   */
  resolveSignStatusLabel(status: string): string {
    const found = this.stateList.find(s => s.value === status);
    return found ? this.translate.instant(found.label) : this.getWitravelStatusLabel(status);
  }


  /**
   * 初始化狀態數據（多語言）使用 formData.constans
   */
  dataInit(): void {
    const allowedSignStatuses = ['temporary', 'pending_approval', 'approved', 'rejected', 'canceled', 'returned'];
    // this.stateList = statusList
    //   .filter(item => allowedSignStatuses.includes(item.value))
    //   .map(item => ({
    //     ...item,
    //     label: this.translate.instant(item.label)
    //   }));

    this.stateList = UberStatusList.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));


    // 搭乘方案
    const selectedValues = ["一般車資", "夜間加班", "交通車無法搭乘", "WiTravel"];
    // this.programList = UBER.filter(item => selectedValues.includes(item.value)).map(item => ({
    //   ...item,
    //   label: this.translate.instant(item.label)
    // }));
    // const allowedSignStatuses = ['temporary', 'pending_approval', 'approved', 'rejected', 'canceled', 'returned'];
    // this.stateList = statusList
    //   .filter(item => allowedSignStatuses.includes(item.value))
    //   .map(item => ({
    //     ...item,
    //     label: this.translate.instant(item.label)
    //   }));

    // uber 用單據狀態
    this.stateList.push(
      { label: this.translate.instant('unrecognized'), value: 'unrecognized', checked: false },
      { label: this.translate.instant('monthAdjustment'), value: 'monthAdjustment', checked: false }
    );

    // 搭乘方案 2026/08/20 需修改為全部方案
    // const selectedValues = ["一般車資", "夜間加班", "交通車無法搭乘"];

    this.programList = UBER.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-future-date'),
      startdate: this.translate.instant('can-not-later-than-end-date'),
      enddate: this.translate.instant('can-not-earlier-than-start-date'),
    }
  };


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

  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) {
      this.userInfo = { emplid: localStorage.getItem('userId') }
    }
    this.queryForm?.controls?.applicantEmplid?.setValue(this.userInfo?.emplid);
  }

  /**
   * 获取公司数据并合并两个来源的公司列表（共用 CommonService.getCompanyDataForQuery）
   */
  getCompanyData() {
    forkJoin([
      this.commonSrv.getUberCompanys(),
      this.commonSrv.getUberApplicationCompanys(),
    ]).subscribe(([uberCompanies, applicationCompanies]) => {
      this.companyList = Array.from(new Set([...(uberCompanies || []), ...(applicationCompanies || [])]));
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
    this.isQueryLoading = true;
    let paramValue = this.queryForm.getRawValue();
    const applicantEmplid = paramValue.applicantEmplid;
    const applicantValue = applicantEmplid == null
      ? null
      : (typeof applicantEmplid === 'string' ? applicantEmplid : applicantEmplid.emplid);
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
        startDate: formatDateTime(paramValue.startDate),
        endDate: formatDateTime(paramValue.endDate),
        tripId: paramValue.tripId == null ? null : paramValue.tripId,
        rno: paramValue.rno == null ? null : paramValue.rno.trim(),
        signStatus: paramValue.state,
        cuser: applicantValue,
        company: paramValue.companyCode && paramValue.companyCode.length > 0
          ? paramValue.companyCode
          : this.companyList,
        program: paramValue.program && paramValue.program.length > 0
          ? paramValue.program
          : this.programList.map(c => c.value),
      }
    }

    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetUberTransactional, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: FormDetail[] = [];
        res.body.data?.map(o => {
          result.push({
            tripId: o.tripId, // TripId
            transactionTimestamp: o.transactionTimestamp, // 交易时间戳
            requestDateUtc: o.requestDateUtc ? format(new Date(o.requestDateUtc), "yyyy/MM/dd") : '', // 预约日期（UTC）
            requestTimeUtc: o.requestTimeUtc, // 预约时间（UTC）
            requestDate: o.requestDate ? format(new Date(o.requestDate), "yyyy/MM/dd") : '', // 预约日期（本地）
            requestTime: o.requestTime, // 预约时间（本地）
            dropOffDateUtc: o.dropOffDateUtc ? format(new Date(o.requestDate), "yyyy/MM/dd") : '', // 下车日期（UTC）
            dropOffTimeUtc: o.dropOffTimeUtc, // 下车时间（UTC）
            dropOffDate: o.dropOffDate ? format(new Date(o.dropOffDate), "yyyy/MM/dd") : '', // 下车日期（本地）
            dropOffTime: o.dropOffTime, // 下车时间（本地）
            requestTimezoneOffsetFromUtc: o.requestTimezoneOffsetFromUtc, // 时区偏移
            firstName: o.firstName, // 名字
            lastName: o.lastName, // 姓
            email: o.email, // Email
            employeeId: o.employeeId, // EmployeeId
            service: o.service, // 服务
            city: o.city, // City
            distance: o.distance, // 距离
            duration: o.duration, // 总时间
            pickupAddress: o.pickupAddress, // PickupAddress
            dropOffAddress: o.dropOffAddress, // DropOffAddress
            expenseCode: o.expenseCode, // ExpenseCode
            expenseMemo: o.expenseMemo, // 费用备忘录
            invoices: o.invoices, // 发票
            program: o.program, // 方案
            group: o.group, // Group
            paymentMethod: o.paymentMethod, // 付款方式
            transactionType: o.transactionType, // 交易类型
            fareInLocalCurrency: o.fareInLocalCurrency, // 票价（本地币）
            taxesInLocalCurrency: o.taxesInLocalCurrency, // 税费（本地币）
            tipInLocalCurrency: o.tipInLocalCurrency, // 小费（本地币）
            transactionAmountInLocalCurrency: o.transactionAmountInLocalCurrency, // 交易金额（本地币）
            localCurrencyCode: o.localCurrencyCode, // 本地货币代码
            fareInHomeCurrency: o.fareInHomeCurrency, // 票价（本币）
            taxesInHomeCurrency: o.taxesInHomeCurrency, // 税费（本币）
            tipInHomeCurrency: o.tipInHomeCurrency, // 小费（本币）
            transactionAmountInHomeCurrency: o.transactionAmountInHomeCurrency, // 交易金额（本币）
            estimatedServiceAndTechnologyFee: o.estimatedServiceAndTechnologyFee, // 预估服务费
            rno: o.rno, // rno
            status: o.signStatus, // 狀態
            signStatus: o.signStatus != null
              ? this.resolveSignStatusLabel(o.signStatus)
              : o.signStatus, // signStatus
            fileName: o.fileName, // 文件名
            company: o.company, // 公司别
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
      this.Service.doPost(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.DownloadUberTransactional, this.queryParam, true).subscribe((res) => {
        this.commonSrv.downloadFlow(res, `${this.translate.instant('UberTransactional')}-${format(new Date(), 'yyyyMMdd')}.xlsx`);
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
    // 构造完整目标 URL
    const url = `ers/sign-uber-fare?data=${encodeURIComponent(JSON.stringify(data))}&preUrl=form104`;
    window.open(url, '_blank', 'noopener');
  }

  async getProgramList() {
    return firstValueFrom(this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetProgramList, null));
    return firstValueFrom(this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetProgramList, null));
  }
}
