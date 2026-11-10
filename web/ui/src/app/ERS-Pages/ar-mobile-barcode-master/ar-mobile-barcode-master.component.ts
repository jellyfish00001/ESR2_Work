import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzUploadChangeParam, NzUploadFile, NzShowUploadList, UploadFilter } from 'ng-zorro-antd/upload';
import { Observable, Observer } from 'rxjs';
import { ERSConstants } from 'src/app/common/constant';
import { URLConst } from 'src/app/shared/const/url.const';
import { AuthService } from 'src/app/shared/service/auth.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { formatDateOnly } from 'src/app/shared/service/date';
import { filterExcelUploadFiles } from 'src/app/shared/utils/excel.util';

/**
 * 手機條碼主檔
 */
@Component({
  standalone: false,
  selector: 'app-ar-mobile-barcode-master',
  templateUrl: './ar-mobile-barcode-master.component.html',
  styleUrls: ['./ar-mobile-barcode-master.component.scss']
})
export class ArMobileBarcodeMasterComponent implements OnInit {

  /** 儲存成功（彈窗可關閉） 並傳出更新的表單資料 */
  @Output() saved = new EventEmitter<any>();

  isSpinning = false;
  addloading = false;
  isSaveLoading = false;
  canBatchUpload = false;
  batchUploadModal = false;
  batchUploadList: NzUploadFile[] = [];
  userInfo: any;
  updateDate = '';
  loveCodeList: { code: string; name: string }[] = [];
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
  };
  filters: UploadFilter[] = [];
  mainForm: UntypedFormGroup;
  private readonly barcodePattern = /^\/[0-9A-Z.+\-]{7}$/;
  private readonly templateFileName = 'UploadMobileBarcodeSample.xlsx';

  constructor(
    private fb: UntypedFormBuilder,
    private message: NzMessageService,
    private commonSrv: CommonService,
    private authService: AuthService,
    private Service: WebApiService,
    private translate: TranslateService,
  ) {}

  /**
   * 初始化表單與資料載入
   */
  ngOnInit(): void {
    this.initUploadFilters();
    this.userInfo = this.commonSrv.getUserInfo;

    // 申請人資訊取自 localStorage，僅顯示不可編輯
    let applicantEmplid = '';
    if (this.userInfo != null && this.userInfo.emplid != null) {
      applicantEmplid = this.userInfo.emplid;
    }
    let applicantName = '';
    if (this.userInfo != null && this.userInfo.cname != null) {
      applicantName = this.userInfo.cname;
    }
    this.mainForm = this.fb.group({
      applicantEmplid: [{ value: applicantEmplid, disabled: true }],
      applicantName: [{ value: applicantName, disabled: true }],
      mobileBarcode: ['', [Validators.required]],
      donateInvoice: ['N'],
      loveCode: [{ value: null, disabled: true }],
      printInvoice: ['N']
    });

    // 捐贈發票切換時連動愛心碼 enable／必填
    this.mainForm.get('donateInvoice').valueChanges.subscribe(value => {
      this.onDonateChange(value);
    });

    // AR_Barcode 角色才顯示大量上傳
    this.authService.CheckPermissionByRole([
      ERSConstants.AuthRole.AR_Barcode
    ]).subscribe(hasPermission => {
      this.canBatchUpload = hasPermission;
    });

    this.loadCharities();
    this.loadMine();
  }

  /**
   * 載入登入者手機條碼
   */
  loadMine(): void {
    this.isSpinning = true;
    this.Service.doGet(URLConst.GetArSysBarcodeMine, null).subscribe((res) => {
      if (res && res.status === 200 && res.body != null && res.body.status === 1) {
        const data = res.body.data;
        if (data) {
          // 將 API 欄位對應至表單（空值維持預設 N／null）
          let mobileBarcode = '';
          if (data.barcode_id != null && data.barcode_id !== '') {
            mobileBarcode = data.barcode_id;
          }
          let donateInvoice = 'N';
          if (data.donate_indicator != null && data.donate_indicator !== '') {
            donateInvoice = data.donate_indicator;
          }
          let loveCode: string | null = null;
          if (data.charity_id != null && data.charity_id !== '') {
            loveCode = data.charity_id;
          }
          let printInvoice = 'N';
          if (data.print_indicator != null && data.print_indicator !== '') {
            printInvoice = data.print_indicator;
          }
          this.mainForm.patchValue({
            mobileBarcode,
            donateInvoice,
            loveCode,
            printInvoice
          });
          this.onDonateChange(donateInvoice);

          // 更新日期僅供顯示
          const formattedDate = formatDateOnly(data.mdate);
          if (formattedDate != null) {
            this.updateDate = formattedDate;
          } else {
            this.updateDate = '';
          }
        } else {
          // 尚無主檔資料
          this.updateDate = '';
        }
      }
      this.isSpinning = false;
    }, () => {
      this.isSpinning = false;
    });
  }

  /**
   * 載入愛心碼下拉
   */
  loadCharities(): void {
    this.Service.doGet(URLConst.GetArSysBarcodeCharities, null).subscribe((res) => {
      if (res && res.status === 200 && res.body != null && res.body.status === 1 && Array.isArray(res.body.data)) {
        this.loveCodeList = res.body.data.map((item: { charity_id: string; descr: string }) => ({
          code: item.charity_id,
          name: item.descr
        }));
      }
    });
  }

  /**
   * 儲存登入者手機條碼
   */
  onSave(): void {
    // 前端驗證：必填、條碼格式、捐贈時愛心碼必填
    const mobileBarcodeCtrl = this.mainForm.get('mobileBarcode');
    let barcode = '';
    if (mobileBarcodeCtrl != null && mobileBarcodeCtrl.value != null) {
      barcode = String(mobileBarcodeCtrl.value).trim();
    }
    const donate = this.mainForm.get('donateInvoice').value;
    const loveCode = this.mainForm.get('loveCode').value;
    if (!barcode) {
      this.message.error(this.translate.instant('ar-mobile-barcode.input-required'));
      return;
    }
    if (!this.barcodePattern.test(barcode)) {
      this.message.error(this.translate.instant('ar-mobile-barcode.format-error'));
      return;
    }
    if (donate === 'Y' && !loveCode) {
      this.message.error(this.translate.instant('ar-mobile-barcode.select-love-code'));
      return;
    }

    // 組裝儲存 body；捐贈 N 時 charity_id 送空字串
    this.isSaveLoading = true;
    let charityId = '';
    if (donate === 'Y') {
      charityId = loveCode;
    }
    const body = {
      barcode_id: barcode,
      donate_indicator: donate,
      charity_id: charityId,
      print_indicator: this.mainForm.get('printInvoice').value
    };
    this.Service.Post(URLConst.SaveArSysBarcode, body).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status === 1) {
          let successMsg = this.translate.instant('save-successfully');
          if (res.body.message != null && res.body.message !== '') {
            successMsg = res.body.message;
          }
          this.message.success(successMsg);
          this.loadMine();
          // 傳出更新後的表單資料（getRawValue 包含 disabled 欄位）與愛心碼說明
          const rawValue = this.mainForm.getRawValue();
          const loveCodeDescr = this.loveCodeList.find(item => item.code === rawValue.loveCode)?.name ?? '';
          this.saved.emit({ ...rawValue, loveCodeDescr });
        } else {
          let errMsg = '';
          if (res.body.message != null) {
            errMsg = res.body.message;
          }
          this.message.error(errMsg);
        }
      } else {
        this.message.error(this.translate.instant('server-error'));
      }
      this.isSaveLoading = false;
    }, () => {
      this.isSaveLoading = false;
    });
  }

  /**
   * 開啟大量上傳彈窗
   */
  UploadFile(): void {
    this.batchUploadList = [];
    this.batchUploadModal = true;
  }

  /** 上傳前檢查：僅允許選一個 Excel 檔 */
  beforeUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      const upload = !(this.batchUploadList.length > 0);
      if (!upload) {
        this.message.error(this.translate.instant('can-upload-only-one-item'));
      }
      observer.next(upload);
      observer.complete();
    });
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
   * 同步上傳檔案至表單列表
   */
  handleFileChange(info: NzUploadChangeParam): void {
    let fileList = [...info.fileList];
    fileList = fileList.map(file => {
      file.status = 'done';
      this.assignLocalFileUrl(file);
      return file;
    });
    this.batchUploadList = fileList;
  }

  /** 預覽已選檔案（觸發本機下載） */
  handlePreview = async (file: NzUploadFile): Promise<void> => {
    if (!file.originFileObj) {
      return;
    }
    const objectUrl = URL.createObjectURL(file.originFileObj);
    const a = document.createElement('a');
    document.body.appendChild(a);
    a.setAttribute('style', 'display:none');
    a.setAttribute('href', objectUrl);
    a.setAttribute('download', file.name);
    a.click();
    URL.revokeObjectURL(objectUrl);
  };

  /**
   * 提交大量上傳 Excel
   */
  handleBatchUpload(): void {
    if (this.batchUploadList.length === 0) {
      this.message.error(this.translate.instant('upload-file'));
      return;
    }
    this.addloading = true;

    const formData = new FormData();
    this.batchUploadList.forEach((file: NzUploadFile) => {
      if (file.originFileObj) {
        formData.append('excelFile', file.originFileObj);
      }
    });
    this.Service.Post(URLConst.BatchUploadArSysBarcode, formData).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status === 1) {
          this.message.success(this.translate.instant('operate-successfully'));
          this.batchUploadModal = false;
          this.loadMine();
        } else {
          this.message.error(this.formatFailedMessage('operate-failed', res.body.message), { nzDuration: 8000 });
        }
      } else {
        this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      }
      this.addloading = false;
    }, () => {
      this.addloading = false;
    });
  }

  /**
   * 組合失敗訊息（標題與明細分行）
   */
  private formatFailedMessage(prefixKey: string, detail: string | null): string {
    const prefix = this.translate.instant(prefixKey);
    if (!detail) {
      return prefix;
    }
    return `${prefix}\n${detail}`;
  }

  /**
   * 下載大量上傳範本（前端產生多語系 Excel）
   */
  DownloadTemplate(event?: Event): void {
    if (event) {
      event.preventDefault();
      event.stopPropagation();
    }

    const headers = [
      this.translate.instant('ar-mobile-barcode-col-emplid'),
      this.translate.instant('ar-mobile-barcode-col-barcode'),
      this.translate.instant('ar-mobile-barcode-col-donate'),
      this.translate.instant('ar-mobile-barcode-col-charity'),
      this.translate.instant('ar-mobile-barcode-col-print'),
    ];

    let sampleEmplid = '';
    if (this.userInfo != null && this.userInfo.emplid != null) {
      sampleEmplid = this.userInfo.emplid;
    }

    this.commonSrv.exportTable(
      headers,
      [[sampleEmplid, '/A1B2C3D', 'N', '', 'N']],
      this.templateFileName,
      'sheet'
    );
  }

  /**
   * 初始化上傳檔案類型過濾
   */
  private initUploadFilters(): void {
    this.filters = [
      {
        name: 'type',
        fn: (fileList: NzUploadFile[]) => {
          const filterFiles = filterExcelUploadFiles(fileList);
          if (filterFiles.length !== fileList.length) {
            this.message.error(this.translate.instant('file-format-erro-excel'));
            return filterFiles;
          }
          return fileList;
        }
      }
    ];
  }

  /**
   * 依捐贈發票選項切換愛心碼必填與 enable 狀態；捐贈時列印發票強制 N 且不可維護
   */
  private onDonateChange(value: string): void {
    const loveCodeCtrl = this.mainForm.get('loveCode');
    const printInvoiceCtrl = this.mainForm.get('printInvoice');
    if (!loveCodeCtrl || !printInvoiceCtrl) {
      return;
    }
    if (value === 'Y') {
      // 捐贈：開放選擇愛心碼，列印發票改 N 並鎖定
      loveCodeCtrl.enable({ emitEvent: false });
      printInvoiceCtrl.setValue('N', { emitEvent: false });
      printInvoiceCtrl.disable({ emitEvent: false });
    } else {
      // 不捐贈：清空並鎖定愛心碼，列印發票開放維護
      loveCodeCtrl.setValue(null, { emitEvent: false });
      loveCodeCtrl.disable({ emitEvent: false });
      printInvoiceCtrl.enable({ emitEvent: false });
    }
  }
}
