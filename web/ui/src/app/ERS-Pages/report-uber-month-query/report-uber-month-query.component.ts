import { Component, Injector, OnInit, ChangeDetectorRef } from '@angular/core';
import { BaseComponent } from '../base.component';
import { UberMonthlyStatus } from './classes/data-item'
import { UberMonthTableColum } from './classes/table-column'
import { URLConst } from 'src/app/shared/const/url.const';
import { format } from 'date-fns';
import { NzUploadFile } from 'ng-zorro-antd/upload';
import moment from 'moment';
import { Observable, Observer } from 'rxjs';
import { AuthService } from 'src/app/shared/service/auth.service';

@Component({
  standalone: false,
  selector: 'app-report-uber-month-query',
  templateUrl: './report-uber-month-query.component.html',
  styleUrl: './report-uber-month-query.component.scss'
})

export class ReportUberMonthQueryComponent extends BaseComponent implements OnInit {

  isSpinning: boolean = false;
  isQueryLoading: boolean = false;

  queryParam: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  total: number = 0;

  companyList: any[] = [];
  selectedCompany: string = '';

  uberMonthTableData: UberMonthlyStatus[] = [];
  uberMonthTableColumn = UberMonthTableColum;

  // 需要上傳的文件
  selectedFile: File | null = null;

  // 上傳
  batchUploadModal: boolean = false;
  batchUploadList: NzUploadFile[] = [];
  isSaveLoading: boolean = false;
  selectedMonth: Date | null = null;
  selectedUberId: string = '';
  currentFileRno: string = '';
  reloadFileRno: string = '';
  TransformationUberMonthModal: boolean = false;
  uploadIcons: boolean = true;
  filters = [];
  currencySelection: boolean = false;

  disableNonPreviousTwoMonths = (current: Date): boolean => {
    const previousMonth = new Date();
    previousMonth.setMonth(previousMonth.getMonth() - 1);
    const twoMonthsAgo = new Date();
    twoMonthsAgo.setMonth(twoMonthsAgo.getMonth() - 2);

    const currentMonth = current.getFullYear() * 12 + current.getMonth();
    const earliestAllowedMonth = twoMonthsAgo.getFullYear() * 12 + twoMonthsAgo.getMonth();
    const latestAllowedMonth = previousMonth.getFullYear() * 12 + previousMonth.getMonth();

    return currentMonth < earliestAllowedMonth || currentMonth > latestAllowedMonth;
  };

  constructor(
    protected injector: Injector,
    private authService: AuthService,
    private cdr: ChangeDetectorRef) {
    super(injector);
  }

  ngOnInit(): void {
    this.authService.CheckPermissionByRoleAndRedirect(['Admin', 'UberAdmin']);
    this.isSpinning = true;
    this.getUberCompanyData();
    this.getEmployeeInfo();

    // 初始化表單
    this.infoForm = this.fb.group({
      selectedMonth: [moment().format('YYYY-MM')],
      companyCode: [[]]
    });

    this.isSpinning = false;
  }

  queryResultWithParam(initial: boolean = false) {
    this.isSpinning = true;

    console.log(this.companyList);
    let paramValue = this.infoForm.getRawValue();
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        monthly: paramValue.selectedMonth,
        company: paramValue.companyCode && paramValue.companyCode.length > 0
          ? paramValue.companyCode
          : this.companyList,
      }
    };

    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.GetUberMonthQuery, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;

        // 自动映射后端数据到 UberMonth
        const result: UberMonthlyStatus[] = res.body.data as UberMonthlyStatus[];
        this.uberMonthTableData = result
        this.isSpinning = false;
      } else {
        this.isSpinning = false;
        return this.errorMessage(res.body.message);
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

  // 打開文件選擇器
  triggerFileInput(): void {
    const fileInput: HTMLElement | null = document.getElementById('fileInput');
    if (fileInput) {
      fileInput.click();
    }
  }

  checkDetail(fileRno: string, monthly: string, company: string): void {
    // 導航至目標頁面
    const fileRnoJs = JSON.stringify(fileRno);
    const mmonthlyJs = JSON.stringify(monthly);
    const companyJs = JSON.stringify(company);
    this.router.navigate(['/ers/uber-month-checkdetail'], { queryParams: { fileRno: fileRnoJs, monthly: mmonthlyJs, company: companyJs } });
  }

  reload(fileRno: string): void {
    this.isSpinning = true;
    const formData = new FormData();
    const transformationUrl = this.environmentConfig.authConfig.ersUrl + URLConst.ReloadUberMonth;
    formData.append('fileRno', fileRno);

    this.service.Post(transformationUrl, formData).subscribe((res) => {
      if (res && res.status === 200 && res.body != null && res.body.status == 1) {
        this.message.success(this.translate.instant('operate-successfully'));
        this.isSpinning = false;
      } else {
        this.errorMessage(res.body.message);
        this.isSpinning = false;
      }
    });
  }


  deleteRecord(data: string) {
    this.isSpinning = true;
    const formData = new FormData();
    const transformationUrl = this.environmentConfig.authConfig.ersUrl + URLConst.DeleteUberMonth;
    formData.append('fileRno', data);

    this.service.Post(transformationUrl, formData).subscribe((res) => {
      if (res && res.status === 200 && res.body != null && res.body.status == 1) {
        this.queryResultWithParam();
      } else {
        this.errorMessage(res.body.message);
        this.isSpinning = false;
      }
    });
  }

  confirmAndUpdateStatus(fileRno: string): void {
    const isConfirmed = window.confirm(this.translate.instant('CheckConfirmed'));
    if (isConfirmed) {
      this.updataStatus(fileRno);
    }
  }

  updataStatus(data: string) {
    this.isSpinning = true;
    const formData = new FormData();
    const transformationUrl = this.environmentConfig.authConfig.ersUrl + URLConst.UpdataUberMonthStatus;
    formData.append('fileRno', data);

    this.service.Post(transformationUrl, formData).subscribe((res) => {
      if (res && res.status === 200 && res.body != null && res.body.status == 1) {
        this.queryResultWithParam();
      } else {
        this.errorMessage(res.body.message);
        this.isSpinning = false;
      }
    });
  }

  // 轉換為報銷格式
  convertFile(data: string, id: string) {
    this.isSpinning = true;
    const formData = new FormData();
    const transformationUrl = this.environmentConfig.authConfig.ersUrl + URLConst.TransformationUberMonth;
    formData.append('fileRno', data);
    formData.append('selectedUberId', id);
    this.service.doPost(transformationUrl, formData, true).subscribe({
      next: (res: Blob) => {
        // 成功返回文件，直接下載
        this.commonSrv.downloadFlow(res, `${this.translate.instant('UberTransactional')}-${format(new Date(), 'yyyyMMdd')}.xlsx`);
        this.isSpinning = false;
      },
      error: (err) => {
        console.error('文件上傳失敗', err);
        this.isSpinning = false;
      }
    });
  }

  // 開啟轉檔視窗
  openModal(fileRno: string): void {
    this.TransformationUberMonthModal = true;
    this.currentFileRno = fileRno;
  }

  // 確定轉檔
  handleOk(): void {
    this.TransformationUberMonthModal = false;
    this.convertFile(this.currentFileRno, this.selectedUberId);
    this.selectedUberId = '';
    this.currentFileRno = '';
  }

  // 關閉模態框
  handleCancel(): void {
    this.TransformationUberMonthModal = false;
    this.selectedUberId = '';
    this.currentFileRno = '';
  }

  // 上傳檔案
  uploadFileModel() {
    this.batchUploadList = [];
    this.batchUploadModal = true;
  }

  // 檔案下載


  // 模態框確認時的操作（整合上傳文件邏輯）
  handleBatchUpload(): void {
    if (!this.selectedMonth || this.batchUploadList.length === 0 || !this.selectedCompany) {
      this.errorMessage('required-Fields-excelFile');
      return;
    }

    this.isSaveLoading = true;

    const uploadUrl = this.environmentConfig.authConfig.ersUrl + URLConst.UberUploadExcel; // API 路徑
    const formData = new FormData();

    // 將月份與文件資料追加到 FormData 中
    formData.append('selectedMonth', this.selectedMonth.toISOString().slice(0, 7)); // 取年份和月份部分
    formData.append('excelFile', this.batchUploadList[0].originFileObj); // 獲取文件
    formData.append('selectedCompany', this.selectedCompany); // 公司別

    this.service.Post(uploadUrl, formData).subscribe((res) => {
      this.isSaveLoading = false;

      if (res && res.status === 200 && res.body != null && res.body.status === 1) {
        this.message.success(this.translate.instant('operate-successfully'));
        this.queryResultWithParam();
        this.batchUploadModal = false; // 關閉模態框
        this.batchUploadList = []; // 清空文件列表
        this.selectedMonth = null; // 重置月份選擇
        this.selectedCompany = null; // 清空公司選擇
      } else {
        this.errorMessage(res.body.message);
      }
    });
  }

  // 關閉月結上船視窗
  closeBatchUploadModal(): void {
    this.batchUploadModal = false;
    this.batchUploadList = [];
    this.selectedMonth = null;
  }

  // 文件上傳
  beforeUploadHandler(listName: 'batchUploadList') {
    return (file: NzUploadFile, fileList: NzUploadFile[]) => {
      const targetList = this.batchUploadList;
      return new Observable((observer: Observer<boolean>) => {
        // 1. 檢查副檔名
        const allowedExtensions = ['.xlsx', '.xls', '.csv'];
        const fileName = file.name.toLowerCase();
        const isValidExtension = allowedExtensions.some(ext => fileName.endsWith(ext));

        if (!isValidExtension) {
          this.errorMessage('file-format-error-excel');
          observer.next(false);
          observer.complete();
          return;
        }

        // 2. 檢查是否已上傳過
        const uploadedFile = targetList.find(
          (existingFile) => existingFile.name === file.name
        );
        const canUpload = !uploadedFile;

        if (!canUpload) {
          this.errorMessage('has-been-uploaded-that', [
            uploadedFile.originFileObj?.name,
            uploadedFile.name,
          ]);
        }

        observer.next(canUpload); // 是否允许上传
        observer.complete();
      });
    };
  }

  // 文件列表变更事件处理 (Head)
  onFileListChange(updatedFiles: NzUploadFile[], listName: 'batchUploadList'): void {
    if (listName === 'batchUploadList') {
      this.batchUploadList = updatedFiles; // 更新主檔案列表
    }
  }

  // 文件移除事件处理 (Head)
  onFileRemove(file: NzUploadFile, listName: 'batchUploadList'): void {
    if (listName === 'batchUploadList') {
      this.batchUploadList = this.batchUploadList.filter((item) => item.uid !== file.uid);
    }
  }

  // 觸發月份選擇的回調
  onMonthSelected(selected: Date): void {
    console.log('選擇的月份:', selected);
  }

  // 公司別
  getUberCompanyData(): void {
    this.commonSrv.getUberCompanys().subscribe((res) => {
      this.companyList = res;
    });
  }

  // 當月已有月結資料，且狀態為Confirmed 或者是 MonthyJob，則不允許顯示
  canShow(monthly: string, company: string, cuser: string): boolean {
    const existsInTable = this.uberMonthTableData.some(
      (entry) => entry.monthly === monthly && entry.company === company && entry.status === 'Confirmed'
    );
    return existsInTable || cuser === 'MonthyJob';
  }
}
