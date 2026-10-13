import { Component, Injector, OnInit } from '@angular/core';
import { UntypedFormGroup } from '@angular/forms';
import { NzUploadFile } from 'ng-zorro-antd/upload';
import { BehaviorSubject, Observable } from 'rxjs';
import { catchError, debounceTime, filter, map, switchMap } from 'rxjs/operators';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { format } from 'date-fns';
import { Approver } from 'src/app/shared/models/assign-step';
import { URLConst } from 'src/app/shared/const/url.const';
import { BaseComponent } from '../base.component';
import { PendingListItem } from './classes/data-item';
import { PendingTableColumn } from './classes/table-column';

/**
 * 繳款待簽核列表＋AR04 分攤上下傳
 */
@Component({
  standalone: false,
  selector: 'app-ar-payment-report-pending-approval',
  templateUrl: './ar-payment-report-pending-approval.component.html',
  styleUrls: ['./ar-payment-report-pending-approval.component.scss']
})
export class ArPaymentReportPendingApprovalComponent extends BaseComponent implements OnInit {
  isSpinning = false;
  isQueryLoading = false;
  isDownloading = false;
  isUploading = false;
  showUploadModal = false;
  showTable = false;
  total = 0;
  pageIndex = 1;
  pageSize = 10;
  queryParam: any;
  listTableData: PendingListItem[] = [];
  listTableColumn = PendingTableColumn;
  companyList: string[] = [];
  paymentTypeList: Array<{ code: string; name: string }> = [];
  employeeInfoList: Approver[] = [];
  isEmployeeLoading = false;
  searchChange$ = new BehaviorSubject('');
  batchUploadList: NzUploadFile[] = [];
  queryForm: UntypedFormGroup;

  constructor(protected injector: Injector) {
    super(injector);
  }

  /**
   * 初始化查詢表單與下拉，並載入待簽核列表
   */
  ngOnInit(): void {
    this.queryForm = this.fb.group({
      rno: [null],
      company: [null],
      applicantEmplid: [null],
      startDate: [null],
      endDate: [null],
      paymentType: [null],
      paymentSubject: [null]
    });
    this.setupEmployeeSearch();
    this.loadCompanies();
    this.loadPaymentTypes();
    this.queryResultWithParam(true);
  }

  /**
   * 是否顯示分攤上下傳（以 AR04 查詢且當前頁有可分攤列）
   */
  get showAllocateActions(): boolean {
    return this.queryParam?.data?.paymentType === 'AR04'
      && this.listTableData.some((x) => x.canAllocate);
  }

  /**
   * 分頁：切換頁碼
   */
  pageIndexChange(value: number): void {
    this.pageIndex = value;
    this.queryResultWithParam();
  }

  /**
   * 分頁：變更每頁筆數
   */
  pageSizeChange(value: number): void {
    this.pageSize = value;
    this.queryResultWithParam();
  }

  /**
   * 查詢按鈕
   */
  search(): void {
    this.queryResultWithParam(true);
  }

  /**
   * 員工搜尋
   */
  onSearch(value: string): void {
    this.searchChange$.next(value);
  }

  /**
   * 申請人下拉比對
   */
  compareFn = (o1: Approver, o2: Approver): boolean => {
    if (!o1 || !o2) {
      return o1 === o2;
    }
    return o1.emplid === o2.emplid;
  };

  /**
   * 點申請單號／步驟：加密 rno 導向開立頁（簽核模式由單據 status 決定）
   */
  openDetail(rno?: string): void {
    if (!rno) {
      this.message.warning(this.translate.instant('ar-payment-pending.rno-required'));
      return;
    }
    const data = {
      rno: this.crypto.encrypt(rno),
      preUrl: this.crypto.encrypt('ar-payment-report-pending-approval')
    };
    this.router.navigate(['/ers/ar-payment-slip'], { queryParams: { data: JSON.stringify(data) } });
  }

  /**
   * 下載分攤
   */
  downloadAllocate(): void {
    this.isDownloading = true;
    // 不帶 rnoList：後端依查詢條件取全部可分攤單，不受分頁限制
    const body = {
      query: this.queryParam?.data ?? this.buildQueryData()
    };
    this.service.doPost(URLConst.DownloadArPaymentAllocate, body, true).subscribe((res) => {
      this.commonSrv.downloadFlow(res, 'ar-payment-allocate.xlsx');
      this.message.info(this.translate.instant('ar-payment-pending.download-allocate-hint'));
      this.isDownloading = false;
    }, () => {
      this.isDownloading = false;
    });
  }

  /**
   * 開啟上傳分攤
   */
  openUpload(): void {
    this.batchUploadList = [];
    this.showUploadModal = true;
  }

  /**
   * 關閉上傳
   */
  closeUpload(): void {
    this.showUploadModal = false;
    this.batchUploadList = [];
  }

  /**
   * 上傳前攔截（僅保留檔案清單）
   */
  beforeUpload = (file: NzUploadFile): boolean => {
    this.batchUploadList = [file];
    return false;
  };

  /**
   * 確認上傳分攤
   */
  confirmUpload(): void {
    if (!this.batchUploadList.length) {
      this.message.warning(this.translate.instant('ar-payment-pending.upload-required'));
      return;
    }
    const formData = new FormData();
    formData.append('excelFile', this.batchUploadList[0] as any);
    this.isUploading = true;
    this.service.Post(URLConst.UploadArPaymentAllocate, formData).subscribe((res) => {
      this.isUploading = false;
      if (res && res.status === 200 && res.body?.status === 1) {
        this.message.success(this.translate.instant('ar-payment-pending.upload-success'));
        this.closeUpload();
        this.queryResultWithParam();
      } else {
        this.message.error(res?.body?.message || this.translate.instant('ar-payment-pending.upload-fail'));
      }
    }, () => {
      this.isUploading = false;
      this.message.error(this.translate.instant('ar-payment-pending.upload-fail'));
    });
  }

  /**
   * 查詢列表
   */
  private queryResultWithParam(initial: boolean = false): void {
    this.isSpinning = true;
    this.isQueryLoading = true;
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: this.buildQueryData()
    };
    this.service.Post(URLConst.QueryArPaymentPendingList, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total || 0;
        const rows: PendingListItem[] = [];
        (res.body.data || []).forEach((o: any) => {
          rows.push({
            company: o.company,
            rno: o.rno,
            formType: o.formType,
            paymentType: o.paymentType,
            paymentTypeName: o.paymentTypeName || o.paymentType,
            paymentSubject: o.paymentSubject,
            currency: o.currency,
            amount: o.amount,
            applicantEmplid: o.applicantEmplid,
            applicantName: o.applicantName,
            applicantDept: o.applicantDept,
            applyDate: o.applyDate ? format(new Date(o.applyDate), 'yyyy-MM-dd') : '',
            stepName: o.stepName,
            pendingDays: o.pendingDays ?? 0,
            canAllocate: !!o.canAllocate
          });
        });
        this.listTableData = rows;
        this.showTable = true;
      }
      this.isQueryLoading = false;
      this.isSpinning = false;
    }, () => {
      this.isQueryLoading = false;
      this.isSpinning = false;
    });
  }

  /**
   * 組裝查詢條件（空白字串轉 null）
   */
  private buildQueryData(): any {
    const raw = this.queryForm.getRawValue();
    const applicant = raw.applicantEmplid as Approver;
    return {
      rno: lodashTrim(raw.rno || '') || null,
      company: raw.company || null,
      applicantEmplid: applicant?.emplid || null,
      startDate: raw.startDate || null,
      endDate: raw.endDate || null,
      paymentType: raw.paymentType || null,
      paymentSubject: lodashTrim(raw.paymentSubject || '') || null
    };
  }

  /**
   * 載入公司別下拉
   */
  private loadCompanies(): void {
    this.service.doGet(URLConst.GetArPaymentPendingCompanies, null).subscribe((res) => {
      if (res && res.status === 200 && res.body?.data) {
        this.companyList = res.body.data;
      }
    });
  }

  /**
   * 載入繳款類別下拉
   */
  private loadPaymentTypes(): void {
    this.service.doGet(URLConst.GetArPaymentPendingTypes, null).subscribe((res) => {
      if (res && res.status === 200 && res.body?.data) {
        this.paymentTypeList = res.body.data;
      }
    });
  }

  /**
   * 申請人關鍵字搜尋（debounce ≥2 字）
   */
  private setupEmployeeSearch(): void {
    const getEmployeeInfoList = (keyword: string): Observable<any> =>
      this.service
        .doGet(URLConst.QueryEmployeeInfos + `?keyword=${keyword}`, null)
        .pipe(catchError(() => []))
        .pipe(
          map((res: any) => {
            if (!(res && res.status === 200 && Array.isArray(res.body?.data))) {
              return [];
            }
            return res.body.data.map((item) => {
              const name = lodashIsEmpty(item.name) ? item.nameA : item.name;
              const display = lodashIsEmpty(item.nameA) ? item.name : item.nameA;
              return {
                emplid: item.emplid,
                deptid: item.deptid,
                name,
                nameA: item.nameA,
                display
              } as Approver;
            });
          })
        );

    const optionList$: Observable<Approver[]> = this.searchChange$
      .asObservable()
      .pipe(debounceTime(500))
      .pipe(filter((value) => !!value && (value as string).length >= 2))
      .pipe(switchMap(getEmployeeInfoList));

    optionList$.subscribe((data) => {
      this.employeeInfoList = data;
      this.isEmployeeLoading = false;
    });

    this.searchChange$.subscribe((value) => {
      if (!!value && (value as string).length >= 2) {
        this.isEmployeeLoading = true;
      }
    });
  }

}
