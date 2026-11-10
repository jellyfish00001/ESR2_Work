import { Component, Injector, OnInit } from '@angular/core';
import { UntypedFormGroup } from '@angular/forms';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile } from 'ng-zorro-antd/upload';
import { BehaviorSubject, Observable, Observer } from 'rxjs';
import { catchError, debounceTime, filter, map, switchMap } from 'rxjs/operators';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { format } from 'date-fns';
import { Approver } from 'src/app/shared/models/assign-step';
import { URLConst } from 'src/app/shared/const/url.const';
import { FormatService } from 'src/app/shared/service/format.service';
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
  uploadErrors: string[] = [];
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
  /** 分攤上傳清單：檔名可點預覽／下載 */
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
  };
  queryForm: UntypedFormGroup;
  formatService: FormatService;

  constructor(protected injector: Injector) {
    super(injector);
    this.formatService = injector.get(FormatService);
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
      preUrl: 'ar-payment-report-pending-approval'
    };

    // const url = `ers/ar-payment-slip?data=${encodeURIComponent(JSON.stringify(data))}&preUrl=ar-payment-report-pending-approval`;
    // window.open(url, '_blank', 'noopener');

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
    this.revokeBatchUploadUrls();
    this.batchUploadList = [];
    this.uploadErrors = [];
    this.showUploadModal = true;
  }

  /**
   * 關閉上傳
   */
  closeUpload(): void {
    this.showUploadModal = false;
    this.revokeBatchUploadUrls();
    this.batchUploadList = [];
    this.uploadErrors = [];
  }

  /**
   * 上傳前：僅允許單一 Excel；已有檔則先清掉再接受新檔
   */
  beforeUpload = (_file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      if (this.batchUploadList.length > 0) {
        this.revokeBatchUploadUrls();
        this.batchUploadList = [];
      }
      observer.next(true);
      observer.complete();
    });
  };

  /**
   * 同步檔案清單並補 blob url，檔名才會是可點開的藍色連結
   */
  handleFileChange(info: NzUploadChangeParam): void {
    if (info.file.status === 'removed') {
      if (info.file.url?.startsWith('blob:')) {
        URL.revokeObjectURL(info.file.url);
      }
      this.batchUploadList = this.batchUploadList.filter((item) => item.uid !== info.file.uid);
      return;
    }
    const fileList = info.fileList.slice(-1).map((file) => {
      file.status = 'done';
      this.assignLocalFileUrl(file);
      return file;
    });
    this.batchUploadList = fileList;
  }

  /**
   * 點檔名／預覽：下載本機暫存 Excel
   */
  handlePreview = async (file: NzUploadFile): Promise<void> => {
    const raw = file.originFileObj || (file as unknown as File);
    if (!raw) {
      return;
    }
    const objectUrl = URL.createObjectURL(raw);
    const link = document.createElement('a');
    document.body.appendChild(link);
    link.setAttribute('style', 'display:none');
    link.setAttribute('href', objectUrl);
    link.setAttribute('download', file.name || 'ar-payment-allocate.xlsx');
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(objectUrl);
  };

  /**
   * 本機檔補 blob 網址，檔名才是可點開的連結
   */
  private assignLocalFileUrl(file: NzUploadFile): void {
    if (file.url && file.url !== '...') {
      return;
    }
    const raw = file.originFileObj || (file as unknown as File);
    if (!raw) {
      return;
    }
    if (!file.originFileObj) {
      file.originFileObj = raw as File;
    }
    file.url = URL.createObjectURL(raw);
  }

  /**
   * 釋放分攤上傳暫存的 blob URL
   */
  private revokeBatchUploadUrls(): void {
    this.batchUploadList.forEach((file) => {
      if (file.url?.startsWith('blob:')) {
        URL.revokeObjectURL(file.url);
      }
    });
  }

  /**
   * 確認上傳分攤
   */
  confirmUpload(): void {
    if (!this.batchUploadList.length) {
      this.message.warning(this.translate.instant('ar-payment-pending.upload-required'));
      return;
    }
    const selected = this.batchUploadList[0];
    const raw = selected.originFileObj || (selected as unknown as File);
    if (!raw) {
      this.message.warning(this.translate.instant('ar-payment-pending.upload-required'));
      return;
    }
    const formData = new FormData();
    formData.append('excelFile', raw, selected.name || 'ar-payment-allocate.xlsx');
    this.uploadErrors = [];
    this.isUploading = true;
    this.service.Post(URLConst.UploadArPaymentAllocate, formData).subscribe((res) => {
      this.isUploading = false;
      if (res && res.status === 200 && res.body?.status === 1) {
        this.message.success(this.translate.instant('ar-payment-pending.upload-success'));
        this.closeUpload();
        this.queryResultWithParam();
      } else {
        this.uploadErrors = this.splitUploadErrors(res?.body?.message);
      }
    }, () => {
      this.isUploading = false;
      this.uploadErrors = [this.translate.instant('ar-payment-pending.upload-fail')];
    });
  }

  /**
   * 上傳失敗訊息拆成清單（後端以換行或分號分隔多筆）
   */
  splitUploadErrors(message: string): string[] {
    const text = (message || this.translate.instant('ar-payment-pending.upload-fail')).trim();
    const parts = text.split(/\r?\n|；/).map((item) => item.trim()).filter((item) => item.length > 0);
    return parts.length ? parts : [text];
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
    this.service.doGet(URLConst.GetArSignCompanyListByUserId, null).subscribe((res) => {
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
