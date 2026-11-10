import { Component, OnInit, Injector } from '@angular/core';
import { Validators } from '@angular/forms';
import { URLConst } from 'src/app/shared/const/url.const';
import { format } from 'date-fns';
import { AuthService } from 'src/app/shared/service/auth.service';
import { ERSConstants } from 'src/app/common/constant';
import { FormatService } from 'src/app/shared/service/format.service';
import { BaseComponent } from '../base.component';
import { ArBankStmt_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import {
  ArBankStmtQrDetail,
  ArBankStmtIcbcDetail,
  ArBankStmtCcbDetail,
  ArBankStmtUnifiedDetail
} from './classes/data-item';
import {
  ArBankStmtQrTableColumn,
  ArBankStmtIcbcTableColumn,
  ArBankStmtCcbTableColumn,
  ArBankStmtUnifiedTableColumn,
  arBankStmtAmountKeys
} from './classes/table-column';

@Component({
  standalone: false,
  selector: 'app-ar-bank-stmt',
  templateUrl: './ar-bank-stmt.component.html',
  styleUrls: ['./ar-bank-stmt.component.scss']
})
export class ArBankStmtComponent extends BaseComponent implements OnInit {
  readonly tagColors = ArBankStmt_TAG_COLORS;
  readonly amountColumnKeys = arBankStmtAmountKeys;
  formatService: FormatService;

  // ====== 基本狀態 ======
  isSpinning = false;
  isQueryLoading = false;
  showTable = false;
  showUploadModal = false;
  total = 0;
  pageIndex = 1;
  pageSize = 10;

  // ====== 表格數據 ======
  listTableData: any[] = [];
  listTableColumn: any[] = [];
  currentStmtType: string = 'qr'; // 當前查詢的帳單類型

  // ====== 查詢條件 ======
  queryForm: any;
  companyList: any[] = [];
  stmtTypeList = [
    { label: 'ArBankStmt_qr', value: 'qr' },
    { label: 'ArBankStmt_icbc', value: 'icbc' },
    { label: 'ArBankStmt_ccb', value: 'ccb' },
    { label: 'ArBankStmt_unified', value: 'unified' }
  ];
  statusList = [
    { label: 'ar_unposted', value: 'unposted' },
    { label: 'ar_posted', value: 'posted' },
    { label: 'ar_exempt', value: 'exempt' }
  ];

  // ====== 上傳功能 ======
  uploadForm: any;
  uploadFile: File | null = null;
  currencyList: any[] = [];
  uploadLoading = false;

  // ====== 勾選功能 ======
  allChecked = false;
  selectedRows: Set<string> = new Set();
  checkedCount = 0;

  constructor(
    protected injector: Injector,
    private authService: AuthService
  ) {
    super(injector);
    this.formatService = injector.get(FormatService);
  }

  ngOnInit(): void {
    this.isSpinning = true;
    this.authService.CheckPermissionByRoleAndRedirect(['Admin', 'AR_FinanceAdmin', 'AR_Treasure']);
    this.initializeForms();
    this.getCompanyData();
    this.getCurrency();

    this.uploadForm.get('stmtType')?.valueChanges.subscribe((value: string) => {
      const currencyControl = this.uploadForm.get('currency');
      if (value === 'qr' || value === 'icbc') {
        currencyControl?.clearValidators();
        currencyControl?.setValue('');
      } else {
        currencyControl?.setValidators([Validators.required]);
      }
      currencyControl?.updateValueAndValidity();
    });
  }

  // ====== 初始化表單 ======
  initializeForms() {
    this.queryForm = this.fb.group({
      company: ['',[Validators.required]], // 預設為使用者公司
      stmtType: [this.stmtTypeList[0]?.value,[Validators.required]],
      status: [''],
      rno: ['']
    });

    this.uploadForm = this.fb.group({
      company: ['', [Validators.required]],
      stmtType: [this.stmtTypeList[0]?.value, [Validators.required]],
      currency: ['', [Validators.required]]
    });
  }

  // ====== 獲取公司列表 ======
  protected getCompanyData(): void {
    this.service.doGet(URLConst.GetArCategoryListByUserId, null).subscribe((res) => {
      if (res && res.status === 200 && res.body?.data) {
        this.companyList = res.body.data;
        this.queryForm.controls.company.setValue(this.companyList[0] ?? '');
        this.isSpinning = false;
      }
    });
  }

  // ====== 獲取幣別列表 ======
  getCurrency() {
    this.service.doGet(
      URLConst.GetCurrencyList,
      null
    ).subscribe((res) => {
      if (res && res.status === 200) {
        this.currencyList = res.body.map((item: any) => item.currency);
      }
    });
  }

  // ====== 查詢功能 ======
  onQuery(initial: boolean = false) {

    if (!this.queryForm.valid) {
      this.errorMessage('required-Fields-excelFile');
      return;
    }

    this.isSpinning = true;
    this.isQueryLoading = true;

    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
    }

    const paramValue = this.queryForm.getRawValue();
    const stmtType = paramValue.stmtType || 'qr';

    if (stmtType === '') {
      this.message.warning('fill-in-form',  { nzDuration: 6000 });
      this.isSpinning = false;
      return;
    }

    this.currentStmtType = stmtType;

    // 設置表格列
    this.setTableColumn(stmtType);

    const queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        companyList: paramValue.company ? [paramValue.company] : this.companyList,
        stmtType: stmtType,
        status: paramValue.status || '',
        rno: paramValue.rno || ''
      }
    };

    this.service.Post(URLConst.QueryArBankStmtList, queryParam).subscribe(
      (res) => {
        if (res && res.status === 200 && res.body != null) {
          this.total = res.body.total;

          // 直接使用 as 進行類型斷言（假設後端 DTO 字段名與前端 Interface 相同）
          switch (stmtType) {
            case 'icbc':
              this.listTableData = res.body.data.arBankStmtIcbe as ArBankStmtIcbcDetail[];
              break;
            case 'ccb':
              this.listTableData = res.body.data.arBankStmtCc as ArBankStmtCcbDetail[];
              break;
            case 'unified':
              this.listTableData = res.body.data.arBankStmtUnified as ArBankStmtUnifiedDetail[];
              break;
            case 'qr':
            default:
              this.listTableData = res.body.data.arBankStmtQr as ArBankStmtQrDetail[];
              break;
          }

          this.showTable = true;
        } else {
          this.message.error(res?.body?.message || 'Query failed', { nzDuration: 6000 });
          this.showTable = false;
        }
        this.isSpinning = false;
        this.isQueryLoading = false;
      },
      (error) => {
        this.message.error('Query error', { nzDuration: 6000 });
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    );
  }

  // ====== 設置表格列 ======
  setTableColumn(stmtType: string) {
    switch (stmtType) {
      case 'icbc':
        this.listTableColumn = ArBankStmtIcbcTableColumn;
        break;
      case 'ccb':
        this.listTableColumn = ArBankStmtCcbTableColumn;
        break;
      case 'unified':
        this.listTableColumn = ArBankStmtUnifiedTableColumn;
        break;
      case 'qr':
      default:
        this.listTableColumn = ArBankStmtQrTableColumn;
        break;
    }
  }

  // ====== 重設查詢條件 ======
  onReset() {
    this.queryForm.reset({
      company: '',
      status: '',
      rno: ''
    });
    this.listTableData = [];
    this.showTable = false;
    this.allChecked = false;
    this.selectedRows.clear();
    this.checkedCount = 0;
  }

  // ====== 分頁變化 ======
  pageIndexChange(value: number) {
    this.pageIndex = value;
    this.onQuery();
  }

  pageSizeChange(value: number) {
    this.pageSize = value;
    this.pageIndex = 1;
    this.onQuery();
  }

  // ====== 勾選表格行 ======
  onSelectionChange(isChecked: boolean, rowId?: string) {

    if (rowId) {
      // 單筆勾選
      if (isChecked) {
        this.selectedRows.add(rowId);
      } else {
        this.selectedRows.delete(rowId);
      }

      // 僅統計可勾選資料
      const selectableRows = this.listTableData.filter(row => this.isExemptable(row));
      this.allChecked =
        selectableRows.length > 0 &&
        selectableRows.every(row => this.selectedRows.has(row.id));
    } else {
      // 全選 / 全取消
      if (isChecked) {
        this.listTableData
          .filter(row => this.isExemptable(row))
          .forEach(row => {
            this.selectedRows.add(row.id);
          });
      } else {
        this.listTableData
          .filter(row => this.isExemptable(row))
          .forEach(row => {
            this.selectedRows.delete(row.id);
          });
      }
      this.allChecked = isChecked;
    }
    this.checkedCount = this.selectedRows.size;
  }

  /** 僅未開單列可設為無需開單 */
  isExemptable(row: any): boolean {
    return row?.status === 'unposted';
  }

  // ====== 無須開單功能 ======
  onExempt(id?: string) {
    const ids = id ? [id] : Array.from(this.selectedRows);

    if (ids.length === 0) {
      this.message.warning('please-select-at-least-one-item', { nzDuration: 6000 });
      return;
    }

    this.isSpinning = true;
    const updateParam = {
      ids: ids,
      newStatus: 'exempt',
      stmtType: this.currentStmtType
    };

    this.service.Post(URLConst.UpdateArBankStmtStatus, updateParam).subscribe(
      (res) => {
        if (res && res.status === 200 && res.body?.status === 1) {
          this.message.success('Status updated successfully', { nzDuration: 6000 });
          this.onQuery();
          this.allChecked = false;
          this.selectedRows.clear();
          this.checkedCount = 0;
        } else {
          this.message.error(res?.body?.message || 'Update failed', { nzDuration: 6000 });
        }
        this.isSpinning = false;
      },
      (error) => {
        this.message.error('Update error', { nzDuration: 6000 });
        this.isSpinning = false;
      }
    );
  }

  // ====== 上傳 Modal 相關 ======
  onOpenUploadModal() {
    this.showUploadModal = true;
    this.uploadForm.reset({
      company: '',
      stmtType: this.stmtTypeList[0]?.value,
      currency: ''
    });
    this.uploadFile = null;
  }

  onUploadModalCancel() {
    this.showUploadModal = false;
    this.uploadFile = null;
  }

  onUploadChange(event: any) {
    if (event.fileList && event.fileList.length > 0) {
      const fileItem = event.fileList[event.fileList.length - 1];
      const file = fileItem.originFileObj;
      if (file) {
        if (file.type !== 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' &&
            file.type !== 'application/vnd.ms-excel') {
          this.errorMessage('Only Excel files are allowed');
          return;
        }
        this.uploadFile = file;
      }
    }
  }

  onOpenFile() {
    if (!this.uploadFile) {
      this.message.warning('no-file-selected', { nzDuration: 3000 });
      return;
    }

    const url = URL.createObjectURL(this.uploadFile);
    const link = document.createElement('a');
    link.href = url;
    link.download = this.uploadFile.name;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);
  }

  onDeleteFile() {
    this.uploadFile = null;
    const fileInput = document.querySelector('#fileInput') as HTMLInputElement;
    if (fileInput) {
      fileInput.value = '';
    }
    this.message.success(this.translate.instant('tips-delete-success'), { nzDuration: 3000 });
  }

  onUploadConfirm() {
    if (!this.uploadForm.valid) {
      this.errorMessage('required-Fields-excelFile');
      return;
    }

    if (!this.uploadFile) {
      this.errorMessage('fileNotExists');
      return;
    }

    const fileName = this.uploadFile.name.toLowerCase();
    const uploadValue = this.uploadForm.getRawValue();

    if (!fileName.includes(uploadValue.stmtType.toLowerCase())) {
      const stmtTypeItem = this.stmtTypeList.find(
        x => x.value === uploadValue.stmtType
      );

      const stmtTypeLabel = stmtTypeItem?.label ?? uploadValue.stmtType;
      this.message.warning(this.commonSrv.FormatString(this.translate.instant('tips.attach-required'),this.translate.instant(stmtTypeLabel)));
      return;
    }

    this.uploadLoading = true;
    const formData = new FormData();
    formData.append('company', uploadValue.company);
    formData.append('stmtType', uploadValue.stmtType);
    formData.append('currency', uploadValue.currency);
    formData.append('file', this.uploadFile);

    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.UploadArBankStmt, formData).subscribe(
      (res) => {
        this.uploadLoading = false;
        if (res && res.status === 200 && res.body != null && res.body.status === 1) {
          // 有未成功儲存的資料列（重複或格式錯誤）時，提示後端回傳的訊息（含 Excel 列號）
          const failedCount = res.body.data?.length ?? 0;
          if (failedCount > 0) {
            this.message.warning(res.body.message, { nzDuration: 10000 });
          } else {
            this.message.success(this.translate.instant('save-successfully'), { nzDuration: 6000 });
          }
          this.queryForm.controls.stmtType.setValue(uploadValue.stmtType);
          this.queryForm.controls.company.setValue(uploadValue.company);
          this.showUploadModal = false;
          this.uploadFile = null;
          this.uploadForm.reset();
          this.onQuery();
        } else {
          this.errorMessage(res?.body?.message || 'Upload failed');
        }
      },
      (error) => {
        this.uploadLoading = false;
        this.errorMessage('save-failed');
      }
    );
  }

  // ====== 下載功能 ======
  onDownload() {
    this.isSpinning = true;
    const paramValue = this.queryForm.getRawValue();
    const stmtType = paramValue.stmtType || 'qr';

    if (stmtType === '') {
      this.errorMessage('ArBankStmt_type_Null');
      this.isSpinning = false;
      return;
    }

    const downloadParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        companyList: paramValue.company ? [paramValue.company] : this.companyList,
        stmtType: stmtType,
        status: paramValue.status || '',
        rno: paramValue.rno || ''
      }
    };

    this.service.doPost(URLConst.DownloadArBankStmt, downloadParam, true).subscribe(
      (res) => {
        this.commonSrv.downloadFlow(res, `ar-bank-stmt-${stmtType}.xlsx`);
        this.isSpinning = false;
      },
      (error) => {
        this.message.error('Download error', { nzDuration: 6000 });
        this.isSpinning = false;
      }
    );
  }



  // ====== 單據跳轉 ======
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
    const url = `ers/ar-payment-slip?data=${encodeURIComponent(JSON.stringify(data))}&preUrl=app-ar-bank-stmt`;
    window.open(url, '_blank', 'noopener');
  }

  // ====== 狀態重新定義文合前端顯示 ======
  getStatusLabel(status: string): string {
    return this.statusList.find(x => x.value === status)?.label ?? status;
  }

  // ====== 下載範例檔 ======
  get templateFilePath(): string {
    const stmtType =
      this.uploadForm.get('stmtType')?.value || 'qr';
    return `assets/file/ar-bank-stmt-template-${stmtType}.xlsx`;
  }
}
