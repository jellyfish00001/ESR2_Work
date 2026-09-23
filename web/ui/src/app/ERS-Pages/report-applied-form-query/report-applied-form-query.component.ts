
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormControl, UntypedFormBuilder, UntypedFormControl, UntypedFormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { AuthService } from 'src/app/shared/service/auth.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { FormDetail } from './classes/data-item';
import { format } from 'date-fns';
import { ActivatedRoute, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { DetailTableColumn } from './classes/table-column';
import { LocalDateTimeService } from 'src/app/shared/service/localDateTime.service';
import { dateToString2, formatDateOnly } from 'src/app/shared/service/date';
import { statusList,UserstatusList} from 'src/app/shared/constants/formData.constans';
import { finalize } from 'rxjs/operators';

@Component({
  standalone: false,
  selector: 'app-report-applied-form-query',
  templateUrl: './report-applied-form-query.component.html',
  styleUrls: ['./report-applied-form-query.component.scss']
})
export class ReportAppliedFormQueryComponent implements OnInit {

  readonly tagColors = RNO_STATUS_TAG_COLORS;
  readonly financeRoles = ['Admin', 'Finance', 'FinanceAdmin'];


  screenHeight: any;
  screenWidth: any;
  queryForm: UntypedFormGroup;
  companyList: any[] = [];
  stateFilterOptions: any[] = [];
  statusDisplayMap: Record<string, string> = {};
  voucherTypeList: any[] = [];
  formTypeList: any[] = [];
  formCodeNameMap: { [key: string]: string } = {};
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

  selectedExpenseType: string[] = []; // 儲存多選的 formname 過濾值
  allData: FormDetail[] = []; // 儲存所有未過濾的數據
  selectedFilters = {
    scenarioTypeName: [],
    rdate: [],
    vendorCodeName: []
  };
  scenarioTypeQueryNames: string[] = [];
  userTimeZone: string = '';
  isDownloading = false;
  checkboxPaper = [
    { label: 'Necessary', value: 'Y' },
    { label: 'Unnecessary', value: 'N' }
  ];

  checkboxByPass = [
    { label: 'Y', value: 'Y' },
    { label: 'N', value: 'N' }
  ];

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
    private cdr: ChangeDetectorRef,
    private localDateTimeService: LocalDateTimeService,
  ) { }

  ngOnInit(): void {
    this.isSpinning = true;
    this.getEmployeeInfo();
    this.initTableColumns();
    this.formInitial();
    this.getCompanyData();
    this.getFormCodeList();
    this.queryForm.valueChanges.subscribe(value => {
      this.showTable = false;
    });

    // 监听 rno 输入，输入时清空 startDate 和 endDate
    this.queryForm?.get('rno')?.valueChanges.subscribe(val => {
      if (val && val.length > 0) {
        this.queryForm.get('startDate')?.setValue(null);
        this.queryForm.get('endDate')?.setValue(null);
        // 如果是 Admin/Finance/FinanceAdmin 权限，清除其他筛选条件
        this.authService.CheckPermissionByRole(this.financeRoles).subscribe(hasPermission => {
          if (hasPermission) {
            // 清除所有条件，只保留 rno
            Object.keys(this.queryForm.controls).forEach(key => {
              if (key !== 'rno') {
                this.queryForm.get(key)?.setValue(Array.isArray(this.queryForm.get(key)?.value) ? [] : null);
              }
            });
          }
        });
      }
    });

    // 监听语言切换，刷新多语言内容
    this.translate.onLangChange.subscribe(() => {
      this.initTableColumns();
      this.initStatusDisplayMap();
      this.formInitial();
      this.getFormCodeList();
      this.dataInit(); // 重新初始化數據以更新翻譯
      this.cdr.detectChanges();
    });

    // 监听 formType 的变化
    this.onFormTypeChange();

    this.userTimeZone = this.localDateTimeService.getUTCOffset();
    console.log('用戶當前:', this.userTimeZone);
  }
  // 获取状态多语言label
  getStatusLabel(status: string): string {
    const mapped = this.statusDisplayMap[status];
    if (mapped) {
      return mapped;
    }
    const translated = this.translate.instant(status);
    return translated && translated !== status ? translated : status;
  }

  private initStatusDisplayMap(): void {
    this.statusDisplayMap = statusList.reduce((acc, item) => {
      acc[item.value] = this.translate.instant(item.label);
      return acc;
    }, {} as Record<string, string>);
  }

    // 表头初始化方法
  initTableColumns() {
    this.detailListTableColumn = DetailTableColumn;
  }

  formInitial(): void {
    this.dataInit();
    this.initStatusDisplayMap();
    this.queryForm = this.fb.group({
      startDate: [null, [this.startDateValidator]],
      endDate: [null, [this.endDateValidator]],
      rno: [null],
      applicantEmplid: [{ value: null, disabled: true }],
      state: [[]],
      voucherType: [[]],
      formType: [[]],
      companyCode: [[]],
      senarioname: [null],
      paper: [[]],
      isBypass: [[]],
    });
    let today = new Date();
    let year = new Date(today.getFullYear(), 0, 1, 0, 0, 0, 0);
    let end = new Date(today.getFullYear(), today.getMonth(), today.getDate(), 23, 59, 59, 999);
    this.queryForm.controls.startDate.setValue(year);
    this.queryForm.controls.endDate.setValue(end);
    this.queryForm.controls.applicantEmplid.setValue(this.userInfo?.emplid);
    // 預設以一般使用者狀態選項顯示，待權限確認後再切換
    this.setStateOptionsByRole(false);
    this.authService.CheckPermissionByRole(this.financeRoles).subscribe(hasPermission => {
      this.isFin = hasPermission;
      if (hasPermission && this.queryForm.controls.applicantEmplid.disabled) { this.queryForm.controls.applicantEmplid.enable(); }
      this.setStateOptionsByRole(hasPermission);
    });

    // startDate 值變更時自動調整時間為 00:00:00
    this.queryForm.controls.startDate.valueChanges.subscribe((value: Date) => {
      if (value) {
        const fixedStart = new Date(value); // 確定用戶選的日期
        fixedStart.setHours(0, 0, 0, 0); // 將時間固定為 00:00:00
        this.queryForm.controls.startDate.setValue(fixedStart, { emitEvent: false });
      }
    });

    // endDate 值變更時自動調整時間為 23:59:59
    this.queryForm.controls.endDate.valueChanges.subscribe((value: Date) => {
      if (value) {
        const fixedEnd = new Date(value); // 確定用戶選的日期
        fixedEnd.setHours(23, 59, 59, 999); // 將時間固定為 23:59:59
        this.queryForm.controls.endDate.setValue(fixedEnd, { emitEvent: false });
      }
    });
  }
  /**
   * 重置查詢條件
   */
  ResetQueryParams(): void {
    this.isSpinning = true;
    this.scenarioTypeQueryNames = [];
    this.selectedFilters.scenarioTypeName = [];
    this.formInitial();
    this.showTable = false;
    this.queryResultWithParam(true); // 新增：重置后刷新数据
    this.isSpinning = false;
  }
  /**
   * 初始化狀態數據（多語言）使用 formData.constans
   */
  dataInit(): void {
    this.formTypeList = this.formTypeList.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));
    this.checkboxPaper = this.checkboxPaper.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));
  }

  private setStateOptionsByRole(hasPermission: boolean): void {
    const sourceList = hasPermission ? statusList : UserstatusList;
    this.stateFilterOptions = sourceList.map(item => ({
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
  /**
   * 表單驗證提示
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
  /**
   * 取用戶信息
   */
  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) {
      this.userInfo = { emplid: localStorage.getItem('userId') }
    }
  }

  // 保留本地过滤：rdate/vendorCodeName 等当前页筛选
  applyFilter() {
    this.detailTableData = this.allData.filter(item => {
      const rdateFilter = !this.selectedFilters.rdate.length ||
        this.selectedFilters.rdate.includes(item.rdate);

      const vendorCodeNameFilter = !this.selectedFilters.vendorCodeName.length ||
        this.selectedFilters.vendorCodeName.includes(item.vendorCodeName);

      return rdateFilter && vendorCodeNameFilter;
    });

    this.detailTableData = [...this.detailTableData];
  }

  /**
   * 过滤器变更处理
   */
  onFilterChange(values: any[], columnKey: string) {
    const normalizedValues = Array.isArray(values)
      ? values
      : (values == null ? [] : [values]);
    this.selectedFilters[columnKey] = normalizedValues;

    // 「費用類型」篩選改為後端查詢，且不刷新篩選選單
    if (columnKey === 'scenarioTypeName') {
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
      this.queryResultWithParam(true, false);
      return;
    }

    if (normalizedValues.length > 0) {
      this.applyFilter();
      return;
    }
    this.queryResultWithParam(true, false);
  }


  /**
   * 获取单据类型列表
   */
  getFormCodeList() {
    this.authService.CheckPermissionByRole(this.financeRoles).subscribe((hasPermission) => {
      const endpoint = hasPermission ? URLConst.GetFormNameList : URLConst.GetFormTypeByUser;
      const query = hasPermission ? null : { isSignReport: false };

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
  /**
   * 获取公司数据并合并两个来源的公司列表（共用 CommonService.getCompanyDataForQuery）
   */
  getCompanyData() {
    this.commonSrv.getCompanyDataForQuery(this.userInfo?.emplid).subscribe({
      next: (res) => {
        this.companyList = res.companyList;
        this.isSpinning = false;
      },
      error: () => {
        this.isSpinning = false;
      }
    });
  }
  /**
   * 过滤器应用
   */
  filterExpenseType = (row: any, filterValue: string): boolean => {
    return row.scenarioTypeName === filterValue;
  };
  /**
   * 主查詢按鈕：清空「報銷情景」表格篩選並重新查詢，並由後端回傳完整可篩選清單
   */
  runMainQuery(): void {
    this.scenarioTypeQueryNames = [];
    this.selectedFilters.scenarioTypeName = [];
    this.queryResultWithParam(true, true);
  }

  // 分页变更（保留「報銷情景」篩選清單與已選狀態，不重算該欄）
  pageIndexChange(value) {
    this.pageIndex = value;
    this.queryResultWithParam(false, false);
  }
  // 每页条数变更
  pageSizeChange(value) {
    this.pageSize = value;
    this.queryResultWithParam(false, false);
  }
  /**
   * 查詢結果
   */
  queryResultWithParam(initial: boolean = false, refreshScenarioTypeFilters: boolean = true) {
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
    console.log(paramValue);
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
        startdate: formatDateTime(paramValue.startDate),
        enddate: formatDateTime(paramValue.endDate),
        rno: paramValue.rno == null ? null : paramValue.rno.trim(),
        cemplid: paramValue.applicantEmplid,
        status: paramValue.state,
        category: paramValue.voucherType,
        formcode: paramValue.formType,
        company: paramValue.companyCode && paramValue.companyCode.length > 0
          ? paramValue.companyCode
          : this.companyList.map(c => c.value),
        scenarioTypeName: this.scenarioTypeQueryNames.length > 0 ? this.scenarioTypeQueryNames.join(',') : null,
        senarioname: paramValue.senarioname == null ? null : paramValue.senarioname.trim(),
        paper: paramValue.paper,
        isbypass: paramValue.isBypass
      }
    }
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryAppliedForm, this.queryParam)
      .subscribe((res) => {
        this.allData = [];
        this.detailTableData = [];
        const records = res.body?.data?.records ?? [];
        if (res.body.status == 1) {
          this.total = res.body.total ?? 0;

          if (records.length > 0) {
            if (res.body.total == 0) {
              this.message.success(this.translate.instant('noData'), { nzDuration: 6000 });
            }

            // 处理返回的数据
            this.detailTableData = records.map(o => ({
              companyCode: o.company,
              rno: o.rno,
              formTypeName: this.formCodeNameMap[o.formcode] || o.formcode,
              appliedDept: o.deptid,
              applicant: o.cemplid,
              applicantName: o.cname,
              disabled: !this.userInfo?.alluserid?.includes(o.cemplid),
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
              formcode: o.formcode,
              vendorCode: o.vendorCode,
              vendorCodeName: o.vendorCodeName,
              rdate: formatDateOnly(o.rdate),
              sellerTaxId: o.sellerTaxId
            }));

            this.allData = [...this.detailTableData];
          } else {
            this.detailTableData = [];
            this.allData = [];
          }

          // 動態更新報銷情景過濾選項
          const filterFields = ['scenarioTypeName', 'rdate', 'vendorCodeName'];
          const uniqueFilters: Record<string, any[]> = {};
          filterFields.forEach(field => {
            uniqueFilters[field] = [...new Set((this.allData || []).map(item => item[field]))];
          });
          const scenarioTypeOptionsFromServer: string[] = Array.isArray(res.body?.data?.scenarioTypeOptions)
            ? res.body.data.scenarioTypeOptions
            : [];
          const scenarioTypeOptions =
            scenarioTypeOptionsFromServer.length > 0
              ? scenarioTypeOptionsFromServer
              : uniqueFilters['scenarioTypeName'];

          const buildFiltersWithDefault = (options: any[], selected: any[]) => {
            const selectedSet = new Set((Array.isArray(selected) ? selected : []).map(v => String(v ?? '')));
            return (Array.isArray(options) ? options : []).map(value => {
              const normalized = String(value ?? '');
              return { text: value, value: value, byDefault: selectedSet.has(normalized) };
            });
          };

          this.detailListTableColumn = this.detailListTableColumn.map(column => {
            if (!filterFields.includes(column.columnKey)) {
              return column;
            }
            if (column.columnKey === 'scenarioTypeName' && !refreshScenarioTypeFilters) {
              return column;
            }
            const options = column.columnKey === 'scenarioTypeName'
              ? scenarioTypeOptions
              : uniqueFilters[column.columnKey];
            return {
              ...column,
              nzFilters: buildFiltersWithDefault(options ?? [], this.selectedFilters?.[column.columnKey] ?? []),
            };
          });
        }
        else if (res.body.status == 2) { this.message.warning(res.body.message); }
        this.showTable = true;
        this.isQueryLoading = false;
      });
  }

  /**
   * 下載報表
   */
  download() {
    // 確保 queryParam 存在
    if (this.queryParam != null) {
      this.isDownloading = true;
      this.queryParam.data.scenarioTypeName = this.scenarioTypeQueryNames.length > 0
        ? this.scenarioTypeQueryNames.join(',')
        : null;
      this.Service.doPost(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.DownloadAppliedForm,
        this.queryParam,
        true
      )
      .pipe(finalize(() => {
        this.isDownloading = false;
      }))
      .subscribe((res) => {
        this.commonSrv.downloadFlow(res, `${this.translate.instant('Report')}-${format(new Date(), 'yyyyMMdd')}.xlsx`);
      });
    }
  }

  /**
   * 編輯
   */
  editRow(item): void {
    this.isSpinning = true;
    if (!this.userInfo?.alluserid?.includes(item.applicant)) {
      this.message.error(this.translate.instant('edit-auth'));
      this.isSpinning = false;
      return;
    }
    let editStateList = ["temporary", "rejected", 'returned', 'canceled'];
    const statusText = this.getStatusLabel(item.status);
    if (editStateList.indexOf(item.status) == -1) {
      this.message.error(
        `${this.translate.instant('current-status-is')}： ${statusText},\n${this.translate.instant('state-error-to-edit')}`
      );
      this.isSpinning = false;
      return;
    }
    if (item.status == "rejected" || item.status == "returned")
      this.enterEditPage(item)
    else
      this.checkForm(item);

    this.isSpinning = false;
  }
  /**
   * 取消
  */
  cancelRow(item: any, reason: string): void {
    this.isQueryLoading = true;
    this.isSpinning = true;
    if (!this.userInfo?.alluserid?.includes(item.applicant)) {
      this.message.error(this.translate.instant('edit-auth'));
      this.isSpinning = false;
      return;
    }
    // 只传rno和reason，不传detail
    const payload = {
      rno: item.rno,
      comment: reason
    };
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.CancelSignApi, payload).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('success-to-cancel-sign'));
          this.queryResultWithParam(false, false);
        } else {
          this.message.error(res.body.message);
        }
      }
      this.isQueryLoading = false;
      this.isSpinning = false;
    });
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
    const target = item.apid ? item.apid.toLowerCase() : 'default';
    // 构造完整目标 URL
    const url = `ers/${target}?data=${encodeURIComponent(JSON.stringify(data))}&preUrl=form104`;
    window.open(url, '_blank', 'noopener');
  }
  // 取消弹窗相关变量
  cancelModalVisible = false;
  cancelReason: string = '';
  cancelRowData: any = null;
  // 取消原因输入框 formControl
  cancelForm = new UntypedFormGroup({
    cancelReason: new UntypedFormControl('')
  });
  /**
   * 打开取消原因弹窗
   */
  openCancelModal(item: any): void {
    this.cancelRowData = item;
    this.cancelReason = '';
    this.cancelForm.reset();
    this.cancelModalVisible = true;
  }
  /**
   * 弹窗点击确定
   */
  handleCancelModalOk(): void {
    const reason = this.cancelForm.get('cancelReason')?.value;
    if (!reason || reason.trim() === '') {
      this.message.warning(this.translate.instant('inputcancelReason'));
      return;
    }
    this.cancelModalVisible = false;
    this.cancelRow(this.cancelRowData, reason);
  }
  // 弹窗点击取消
  handleCancelModalCancel(): void {
    this.cancelModalVisible = false;
    this.cancelReason = '';
    this.cancelRowData = null;
  }
  /**
   * 進入編輯頁面
   */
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
      ['rq801']: 'rq804',
      ['sign-uber-fare']: 'sign-uber-fare'
    }
    let apidKey = String(item.apid).trim().toLowerCase();
    let target = urlDic[apidKey];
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

  handleCancel(data: any): void {
    if (data.formcode === 'CASH_UBER') {
      this.modal.confirm({
        nzTitle: this.translate.instant('cancel'),
        nzContent: this.translate.instant('uber-sure-to-cancel'),
        nzOnOk: () => this.openCancelModal(data)
      });
      return;
    }

    this.openCancelModal(data);
  }

}
