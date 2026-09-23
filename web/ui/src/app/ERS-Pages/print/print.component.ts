import { Component, OnInit } from '@angular/core';
import { FormControl, UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { CommonService } from 'src/app/shared/service/common.service';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from 'src/app/shared/service/environmentconfig.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { format } from 'date-fns';
import { Router } from '@angular/router';
import { RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { PrintInfo } from './classes/data-item';
import { DetailTableColumn } from './classes/table-column';
import { AuthService } from 'src/app/shared/service/auth.service';
import { formTypeList, statusList } from 'src/app/shared/constants/formData.constans'
import { Workbook } from 'exceljs';
import { saveAs } from 'file-saver';
import ExcelJS from 'exceljs';
@Component({
  standalone: false,
  selector: 'app-print',
  templateUrl: './print.component.html',
  styleUrls: ['./print.component.scss']
})
export class PrintComponent implements OnInit {
  readonly tagColors = RNO_STATUS_TAG_COLORS;
  isSpinning = false;
  companyList: any[] = [];
  userInfo: any;
  queryForm: UntypedFormGroup;
  stateList: any[] = [];
  formTypeList: any[] = [];
  detailTableData: PrintInfo[] = [];
  isPaginationEnabled: boolean; // 控制分页的开关
  showTable = false;
  isQueryLoading = false;
  total: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  queryParam: any;
  detailListTableColumn = DetailTableColumn;
  setOfCheckedRno = new Set<string>();
  indeterminate = false;
  checked = false;
  isFin: boolean = false;
  formCodeNameMap: { [key: string]: string } = {};
  curFormType: string = "";

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    private crypto: CryptoService,
    private commonSrv: CommonService,
    private router: Router,
    private authService: AuthService,
  ) { }
  /**
   * 表單自動提示訊息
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
   * 組件初始化
   */
  ngOnInit(): void {
    this.isSpinning = true;
    this.isPaginationEnabled = localStorage.getItem('printPagination') === '9999' ? true : false;
    const savedPageSize = localStorage.getItem('printPagination') ? localStorage.getItem('printPagination') : 10;
    if (savedPageSize) {
      this.pageSize = Number(savedPageSize); // 转换为数字并赋值
    }
    this.getEmployeeInfo();
    this.formInitial();
    this.getCompanyData();
    this.getFormCodeList();
    this.queryForm.valueChanges.subscribe(value => {
      this.showTable = false;
    });
    // 监听语言切换，刷新多语言内容
    this.translate.onLangChange.subscribe(() => {
      this.getFormCodeList();
      this.dataInit();
    });

    // 监听 rno 输入，输入时清空 startDate 和 endDate
    this.queryForm?.get('rno')?.valueChanges.subscribe(val => {
      if (val && val.length > 0) {
        this.queryForm.get('startDate')?.setValue(null);
        this.queryForm.get('endDate')?.setValue(null);
        // 如果是 Admin/Finance/FinanceAdmin 权限，清除其他筛选条件
        this.authService.CheckPermissionByRole(['Admin', 'Finance', 'FinanceAdmin']).subscribe(hasPermission => {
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

    this.curFormType = this.queryForm?.get('formType')?.value || "";
    this.queryForm?.get('formType')?.valueChanges.subscribe(value => {
      // 只要有變化，就直接把值 assign 給 curFormType
      this.curFormType = value.join(',');
    });
  }

  //下載廠商與總務報銷的報銷描述
  downloadReimDesc() {
    this.isSpinning = true;
    this.isQueryLoading = true;
    this.Service.Post(URLConst.GetReimbursementDescription, Array.from(this.setOfCheckedRno)).subscribe((res) => {
      if (res?.status === 200 && res.body != null) {
        this.DownloadCash5ReimDesc(res.body.data)
      }
      else if (res.body.message) {
        this.message.error(res.body.message);
      }

      this.isSpinning = false;
      this.isQueryLoading = false;
    });
  }

  //把報銷描述轉成excel並下載
  async DownloadCash5ReimDesc(fileList: any[]) {
    fileList.sort((a, b) => {
      if (a.rno < b.rno) return -1;
      if (a.rno > b.rno) return 1;
      return a.seq - b.seq;
    });
    console.log("fileList: ", fileList)

    let headerKeys: string[] = [
      'Seq', 'rno', 'reimbursement-scene', 'expense-category', 'accounting-subject', 'col.expense-attribution-department', 'digest', 'vendor-unifyCode', 'reportNumber', 'taxInvoiceOrVoucherNumber', 'paymentOrInvoiceOrVoucherDate', 'importTaxOrOtherFees', 'tradePromotionFee', 'businessTax', 'totalTaxAndFees', 'taxbase', 'currency', 'col.tax-rate', 'Assignment', 'project-code', 'col.conversion-to-local-currency',
    ];
    // 多语言转换
    const title = headerKeys.map(key => this.translate.instant(key));

    const workbook = new ExcelJS.Workbook();
    const sheet = workbook.addWorksheet('Reimbursement Description');

    sheet.addRow(title);

    if (fileList.length > 0) {
      let seq = 1
      fileList.forEach(item => {
        sheet.addRow([
          seq,
          item.rno,
          item.senarioname,
          item.expcode,
          item.acctcode,
          item.deptid,
          item.summary,
          item.unifycode,
          item.requestrno,
          item.invoice,
          item.rdate?.substring(0, 10),
          item.importtax,
          item.tradePromotionFee,
          item.taxexpense,
          item.amount1,
          item.taxbaseamount,
          item.currency,
          item.rate,
          item.assignment,
          item.projectcode,
          item.baseamt
        ]);
        seq++;
      });
    }

    let totalBaseAmt = 0;
    fileList.forEach(item => {
      totalBaseAmt += Number(item.oamount) || 0;
    });

    sheet.getCell((fileList.length + 6), 8).value = fileList.length + this.translate.instant("items");
    sheet.getCell((fileList.length + 6), 8).alignment = { vertical: 'middle', horizontal: 'center' };

    await workbook.xlsx.writeBuffer().then(buffer => {
      const blob = new Blob([buffer], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
      saveAs(blob, 'Report-' + format(new Date(), 'yyyyMMdd') + '.xlsx');
    }).catch(err => console.error('Error writing excel export', err));

    this.isSpinning = false;
    this.isQueryLoading = false;
  }

  /**
   * 列印選定的單據
   */
  print() {
    this.isSpinning = true;
    this.isQueryLoading = true;
    // Open popup within user click context to avoid browser popup blocking.
    const wind = window.open('', '_blank');
    if (!wind) {
      this.message.error('无法打开打印窗口，请检查浏览器弹窗设置');
      this.isSpinning = false;
      this.isQueryLoading = false;
      return;
    }

    wind.document.open();
    wind.document.write(`<!doctype html>
<html>
<head>
  <meta charset="utf-8">
  <title>Loading...</title>
  <style>
    body {
      margin: 0;
      min-height: 100vh;
      display: flex;
      align-items: center;
      justify-content: center;
      background: #fafafa;
      color: #333;
      font-family: "Segoe UI", "Microsoft JhengHei", sans-serif;
    }
    .print-loading {
      display: flex;
      align-items: center;
      gap: 12px;
      font-size: 16px;
    }
    .spinner {
      width: 18px;
      height: 18px;
      border: 2px solid #d9d9d9;
      border-top-color: #1890ff;
      border-radius: 50%;
      animation: spin 0.8s linear infinite;
    }
    @keyframes spin {
      to {
        transform: rotate(360deg);
      }
    }
  </style>
</head>
<body>
  <div class="print-loading">
    <span class="spinner"></span>
    <span>Loading print content...</span>
  </div>
</body>
</html>`);
    wind.document.close();

    this.Service.Post(URLConst.Printing, Array.from(this.setOfCheckedRno)).subscribe({
      next: (res) => {
        if (res && res.status === 200 && res.body != null) {
          wind.document.open();
          wind.document.write(`<!doctype html><html><head><meta charset="utf-8"></head><body>${res.body.data}</body></html>`);
          wind.document.close();

          setTimeout(() => {
            wind.focus();
            wind.print();
            wind.close();
          }, 200);
        } else {
          wind.close();
          this.message.error(res?.body?.message || '列印資料取得失敗');
        }
        this.isSpinning = false;
        this.isQueryLoading = false;
      },
      error: () => {
        wind.close();
        this.message.error('列印失敗，請稍後重試');
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    });
  }
  /**
   * 刷新勾選狀態
   */
  refreshCheckedStatus(): void {
    this.checked = this.detailTableData.every(({ rno }) => this.setOfCheckedRno.has(rno));
    this.indeterminate = this.detailTableData.some(({ rno }) => this.setOfCheckedRno.has(rno)) && !this.checked;
  }
  /**
   * 單項勾選事件處理
   */
  onItemChecked(rno: string, checked: boolean): void {
    this.updateCheckedSet(rno, checked);
    this.refreshCheckedStatus();
  }
  /**
   * 更新勾選集合
   */
  updateCheckedSet(rno: string, checked: boolean): void {
    if (checked) {
      this.setOfCheckedRno.add(rno);
    } else {
      this.setOfCheckedRno.delete(rno);
    }
  }
  /**
   * 全選/全不選事件處理
   */
  onAllChecked(checked: boolean): void {
    this.detailTableData.forEach(({ rno }) => this.updateCheckedSet(rno, checked));
    this.refreshCheckedStatus();
  }
  /**
   * 重置查詢參數
   */
  ResetQueryParams(): void {
    this.isSpinning = true;
    this.formInitial();
    this.showTable = false;
    this.isSpinning = false;
    this.curFormType = "";
  }
  /**
   * 頁碼變更事件處理
   */
  pageIndexChange(value) {
    this.pageIndex = value;
    this.queryResultWithParam();
  }
  /**
   * 每頁筆數變更事件處理
   */
  pageSizeChange(value) {
    this.pageSize = value;
    // 将分页大小保存到 printPagination
    if (this.pageSize !== 9999) {
      this.isPaginationEnabled = false;
      localStorage.setItem('printPagination', value.toString());
    }
    this.queryResultWithParam();
  }
  /**
   * 執行查詢並返回結果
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
    const savedPageSize = Number.parseInt(localStorage.getItem('printPagination') || '0', 10);
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = (savedPageSize > 0) ? savedPageSize : 10;
      this.setOfCheckedRno.clear();
      this.checked = false;
      this.indeterminate = false;
    }
    let selectCompany: any;
    let checkedCompany = paramValue.companyCode.filter(o => o.checked).map(o => o.value);
    if (checkedCompany.length == 0) {
      selectCompany = paramValue.companyCode.map(o => o.value);
    } else {
      selectCompany = checkedCompany;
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
        cuser: paramValue.applicantEmplid,
        status: paramValue.state,
        formcode: paramValue.formType,
        company: paramValue.companyCode && paramValue.companyCode.length > 0
          ? paramValue.companyCode
          : this.companyList.map(c => c.value),
        aemplid: paramValue.approval // 簽核人 目前尚未使用
      }
    }
    this.Service.Post(URLConst.PrintQuery, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: PrintInfo[] = [];
        res.body.data?.map(o => {
          result.push({
            rno: o.rno,
            formcode: o.formcode,
            cuser: o.cuser,
            cname: o.cname,
            cdate: !o.cdate ? null : format(new Date(o.cdate), "yyyy/MM/dd"),
            step: o.step,
            stepname: this.getLabelFromList(o.status, this.stateList),
            status: o.status,
            apid: o.apid,
            formname: this.getLabelFromList(o.formcode, this.formTypeList),
            company: o.company,
            payment: o.paymentdate,
            documentNo: o.documentNo,
            postStatus: o.postStatus,
          })
        });
        this.detailTableData = result;
        this.showTable = true;
        this.isQueryLoading = false;
      }
    });
  }
  /**
   * 從清單中獲取對應的多語言標籤
   */
  getLabelFromList(value: string, list: any[]): string {
    const found = list.find(item => item.value === value);
    return found ? found.label : value;
  }
  /**
   * 初始化表單
   */
  formInitial(): void {
    this.dataInit();
    if (this.companyList.length > 0)
      this.companyList.map(o => o.checked = this.userInfo.company == o.value);
    this.queryForm = this.fb.group({
      startDate: [null, [this.startDateValidator]],
      endDate: [null, [this.endDateValidator]],
      rno: [null],
      applicantEmplid: [{ value: null, disabled: true }],
      approval: [null],
      state: [[]],
      formType: [[]],
      companyCode: [[]],
    });
    let today = new Date();
    let year = new Date(`${today.getFullYear()}-01-01T00:00:00`);
    let end = new Date(today.getFullYear(), today.getMonth(), today.getDate(), 23, 59, 59, 999);
    this.queryForm.controls.startDate.setValue(year);
    this.queryForm.controls.endDate.setValue(end);
    if (!!this.userInfo?.emplid) { this.queryForm.controls.applicantEmplid.setValue(this.userInfo.emplid); }

    this.authService.CheckPermissionByRole(['Admin', 'Finance', 'FinanceAdmin']).subscribe(hasPermission => {
      this.isFin = hasPermission;
      if (hasPermission && this.queryForm.controls.applicantEmplid.disabled) { this.queryForm.controls.applicantEmplid.enable(); }
    });

    this.queryForm.get('formType')?.valueChanges.subscribe(value => {
      this.curFormType = value?.join(',') ?? '';  // 防 null/undefined
    });
  }

  /**
   * 初始化狀態數據（多語言）
   */
  dataInit(): void {
    this.stateList = statusList.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));
    this.formTypeList = this.formTypeList.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));
  }


  /**
   * 獲取員工資訊
   */
  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) {
      this.userInfo = { emplid: localStorage.getItem('userId') }
    }
  }
  /**
   * 獲取公司資料並合併兩個來源的公司清單
   */
  getCompanyData() {
    this.commonSrv.getCompanyDataForQuery(this.userInfo?.emplid).subscribe({
      next: (res) => {
        this.companyList = res.companyList;
        if (res.defaultCompany && this.queryForm?.controls?.companyCode) {
          this.queryForm.controls.companyCode.setValue([res.defaultCompany]);
        }
        this.isSpinning = false;
      },
      error: () => {
        this.isSpinning = false;
      }
    });
  }

  /**
   * 開始日期驗證器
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
   * 結束日期驗證器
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
   * 檢查並開啟單據詳情頁面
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
    }

    let apidKey = String(item.apid).trim().toLowerCase();
    let target = urlDic[apidKey];
    const url = this.router.serializeUrl(
      this.router.createUrlTree([`ers/${target}`], { queryParams: { data: JSON.stringify(data), preUrl: 'form104' } })
    );
    window.open(`${url}`, '_blank', 'noopener');
  }


  /**
   * 获取单据类型列表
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

  togglePagination() {
    if (this.isPaginationEnabled) {
      this.isPaginationEnabled = false;
      this.pageIndex = 1; // 重置页码
      this.pageSize = 10; // 重置页码
      localStorage.setItem('printPagination', "10");
      console.log("開啟分頁")
    } else {
      this.isPaginationEnabled = true;
      this.pageIndex = 1; // 重置页码
      this.pageSize = 9999; // 设置为总数以显示所有数据
      localStorage.setItem('printPagination', "9999");
      console.log("關閉分頁")
    }

    this.queryResultWithParam();
  }
}

