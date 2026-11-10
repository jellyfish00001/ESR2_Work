import { Component, Injector, OnInit } from '@angular/core';
import { UntypedFormGroup,UntypedFormControl } from '@angular/forms';
import { format } from 'date-fns';
import { NzTableSortOrder } from 'ng-zorro-antd/table';
import lodashTrim from 'lodash-es/trim';
import { AuthService } from 'src/app/shared/service/auth.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { RNO_STATUS_TAG_COLORS,ArCheckStatus_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { FormatService } from 'src/app/shared/service/format.service';
import { BaseComponent } from '../base.component';
import { SubmittedListItem } from './classes/data-item';
import { SubmittedTableColumn } from './classes/table-column';
import { ERSConstants } from 'src/app/common/constant';
import { NzModalService } from 'ng-zorro-antd/modal';

/**
 * 繳款已申請表單查詢
 */
@Component({
  standalone: false,
  selector: 'app-ar-payment-report-submitted',
  templateUrl: './ar-payment-report-submitted.component.html',
  styleUrls: ['./ar-payment-report-submitted.component.scss']
})
export class ArPaymentReportSubmittedComponent extends BaseComponent implements OnInit {
  readonly tagColors = RNO_STATUS_TAG_COLORS;
  readonly manageRoles = ['Admin', 'AR_Finance', 'AR_FinanceAdmin'];
  readonly checkStatusTagColors = ArCheckStatus_TAG_COLORS;

  isSpinning = false;
  isQueryLoading = false;
  isDownloading = false;
  showTable = false;
  isManageUser = false;
  total = 0;
  pageIndex = 1;
  pageSize = 10;
  sortField = 'applyDate';
  sortOrder = 'desc';
  activeSortKey: string | null = null;
  activeSortOrder: NzTableSortOrder = null;
  queryParam: any;
  listTableData: SubmittedListItem[] = [];
  listTableColumn = SubmittedTableColumn;
  companyList: Array<{ label: string; value: string }> = [];
  paymentTypeList: Array<{ code: string; name: string }> = [];
  stateList: Array<{ label: string; value: string }> = [];
  checkStatusList: Array<{ label: string; value: string }> = [];
  queryForm: UntypedFormGroup;

  // 取消弹窗相关变量
  cancelModalVisible = false;
  cancelReason: string = '';
  cancelRowData: any = null;
  // 取消原因输入框 formControl
  cancelForm = new UntypedFormGroup({
    cancelReason: new UntypedFormControl('')
  });

  private authService: AuthService;
  formatService: FormatService;
  private rnoClearing = false;

  constructor(protected injector: Injector, private modal: NzModalService) {
    super(injector);
    this.authService = this.injector.get(AuthService);
    this.formatService = this.injector.get(FormatService);
  }

  /**
   * 初始化預設條件並載入列表
   */
  ngOnInit(): void {
    this.getEmployeeInfo();
    this.initOptionLists();
    this.buildQueryForm();
    this.setupRnoPriority();
    this.loadCompanies();
    this.loadPaymentTypes();
    this.resolveManageRoleAndQuery();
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
   * 重設為預設條件並立即查詢
   */
  reset(): void {
    this.sortField = 'applyDate';
    this.sortOrder = 'desc';
    this.activeSortKey = null;
    this.activeSortOrder = null;
    this.applyDefaultValues();
    this.queryResultWithParam(true);
  }

  /**
   * 表格排序（伺服端）
   */
  onSort(sortField: string, sortOrder: string | null): void {
    if (!sortOrder) {
      this.sortField = 'applyDate';
      this.sortOrder = 'desc';
      this.activeSortKey = null;
      this.activeSortOrder = null;
    } else {
      this.sortField = sortField;
      this.sortOrder = sortOrder === 'ascend' ? 'asc' : 'desc';
      this.activeSortKey = sortField;
      this.activeSortOrder = sortOrder as NzTableSortOrder;
    }
    this.queryResultWithParam(true);
  }

  /**
   * 表頭排序箭頭狀態（重設後清除）
   */
  getColumnSortOrder(columnKey: string): NzTableSortOrder {
    if (columnKey !== this.activeSortKey) {
      return null;
    }
    return this.activeSortOrder;
  }

  /**
   * 繳款對象顯示（員工／廠商）
   */
  getCategoryLabel(category: string): string {
    if (category === 'Vendor') {
      return this.translate.instant('vendor');
    }
    if (category === 'Employee') {
      return this.translate.instant('Employee');
    }
    return category || '';
  }

  /**
   * 單據狀態顯示文案
   */
  getStatusDisplay(row: SubmittedListItem): string {
    if (row.statusDisplay) {
      return row.statusDisplay;
    }
    return this.getStatusLabel(row.status);
  }

  /**
   * 單據狀態 i18n
   */
  getStatusLabel(status: string): string {
    const found = this.stateList.find((s) => s.value === status);
    if (found) {
      return found.label;
    }
    return status || '';
  }

  /**
   * 繳款狀態顯示文案（優先後端本地化）
   */
  getCheckStatusLabel(rowOrCode: SubmittedListItem | string): string {
    if (typeof rowOrCode === 'string') {
      const found = this.checkStatusList.find((s) => s.value === rowOrCode);
      if (found) {
        return found.label;
      }
      return rowOrCode || '';
    }

    if (rowOrCode.checkStatusDisplay) {
      return rowOrCode.checkStatusDisplay;
    }

    const found = this.checkStatusList.find((s) => s.value === rowOrCode.checkStatus);
    if (found) {
      return found.label;
    }
    return rowOrCode.checkStatus || '';
  }

  /**
   * 是否顯示編輯
   */
  canEdit(status: string): boolean {
    return status === 'rejected' || status === 'canceled' || status === 'temporary';
  }

  /**
   * 是否顯示取消（Finance1／Finance2 已進入待簽或之後不可取消，對齊後端閘門）
   */
  canCancel(status: string, stepName: string): boolean {
    if (status === ERSConstants.FormStatus.Temporary) {
      return true;
    }
    if (status !== ERSConstants.FormStatus.PendingApproval) {
      return false;
    }
    const step = String(stepName || '').trim();
    if (step === ERSConstants.FlowStep.Finance1 || step === ERSConstants.FlowStep.Finance2) {
      return false;
    }
    return true;
  }

  /**
   * 導向開立頁檢視／編輯；rno 加密 query 對齊 base.getArRnoInfo 慣例
   */
  openDetailPlaceholder(rno?: string): void {

    if (!rno) {
      this.message.error(this.translate.instant('invalid-data'));
      return;
    }

    const data = {
      rno: this.crypto.encrypt(rno)
    };

    const url = `ers/ar-payment-slip?data=${encodeURIComponent(JSON.stringify(data))}&preUrl=ar-payment-report-submitted`;
    window.open(url, '_blank', 'noopener');
  }

  /**
   * 取消繳款單：確認後呼叫 API，成功後刷新列表
   */
  onCancel(row: SubmittedListItem, reason: string): void {
    if (!row?.rno) {
      return;
    }

    this.isSpinning = true;
    const url = `${URLConst.CancelArPaymentSubmitted}?rno=${encodeURIComponent(row.rno)}&reason=${encodeURIComponent(reason)}`;
    this.service.doPost(url, {}).subscribe({
      next: (res) => {
        this.isSpinning = false;
        if (res?.status === 1) {
          this.message.success(
            res.message || this.translate.instant('ar-payment-submitted.cancel-success')
          );
          this.queryResultWithParam(false);
          return;
        }
        this.message.error(
          res?.message || this.translate.instant('ar-payment-submitted.cancel-failed')
        );
      },
      error: () => {
        this.isSpinning = false;
        this.message.error(this.translate.instant('ar-payment-submitted.cancel-failed'));
      }
    });
  }

  /**
   * 下載 Excel
   */
  download(): void {
    if (!this.queryParam) {
      this.queryParam = {
        pageIndex: 1,
        pageSize: 10,
        data: this.buildQueryData()
      };
    }
    this.isDownloading = true;
    this.service.doPost(URLConst.DownloadArPaymentSubmitted, this.queryParam, true).subscribe((res) => {
      this.commonSrv.downloadFlow(res, `ArPaymentSubmitted_${format(new Date(), 'yyyy-MM-dd')}.xlsx`);
      this.isDownloading = false;
    }, () => {
      this.isDownloading = false;
    });
  }

  
  handleCancel(item: any): void {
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
    this.onCancel(this.cancelRowData, reason);
  }
  // 弹窗点击取消
  handleCancelModalCancel(): void {
    this.cancelModalVisible = false;
    this.cancelReason = '';
    this.cancelRowData = null;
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
    this.service.Post(URLConst.QueryArPaymentSubmittedList, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total || 0;
        const rows: SubmittedListItem[] = [];
        (res.body.data || []).forEach((o: any) => {
          rows.push({
            company: o.company,
            rno: o.rno,
            paymentType: o.paymentType,
            paymentTypeName: o.paymentTypeName || o.paymentType,
            paymentSubject: o.paymentSubject,
            category: o.category,
            status: o.status,
            statusDisplay: o.statusDisplay || this.getStatusLabel(o.status),
            stepName: o.stepName,
            checkStatus: o.checkStatus,
            checkStatusDisplay: o.checkStatusDisplay || this.getCheckStatusLabel(o.checkStatus),
            applicantDept: o.applicantDept,
            applicantEmplid: o.applicantEmplid,
            applicantName: o.applicantName,
            applyDate: o.applyDate ? format(new Date(o.applyDate), 'yyyy/MM/dd HH:mm:ss') : '',
            currency: o.currency,
            totalAmount: o.totalAmount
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
   * 組裝查詢條件
   */
  private buildQueryData(): any {
    const raw = this.queryForm.getRawValue();
    const companies = Array.isArray(raw.company) ? raw.company : [];
    const statuses = Array.isArray(raw.state) ? raw.state : [];
    const checkStatuses = Array.isArray(raw.checkStatus) ? raw.checkStatus : [];
    return {
      startDate: raw.startDate || null,
      endDate: raw.endDate || null,
      rno: lodashTrim(raw.rno || '') || null,
      paymentType: raw.paymentType || null,
      paymentSubject: lodashTrim(raw.paymentSubject || '') || null,
      applicantEmplid: lodashTrim(raw.applicantEmplid || '') || null,
      checkStatus: checkStatuses,
      status: statuses,
      company: companies.length > 0
        ? companies
        : this.companyList.map((c) => c.value),
      sortField: this.sortField,
      sortOrder: this.sortOrder
    };
  }

  /**
   * 建立查詢表單
   */
  private buildQueryForm(): void {
    this.queryForm = this.fb.group({
      startDate: [null],
      endDate: [null],
      rno: [null],
      paymentType: [null],
      paymentSubject: [null],
      applicantEmplid: [null],
      checkStatus: [[]],
      state: [[]],
      company: [[]]
    });
    this.applyDefaultValues();
  }

  /**
   * 套用預設值
   */
  private applyDefaultValues(): void {
    const today = new Date();
    const yearStart = new Date(`${today.getFullYear()}-01-01T00:00:00`);
    const end = new Date(today.getFullYear(), today.getMonth(), today.getDate(), 23, 59, 59, 999);
    this.queryForm.patchValue({
      startDate: yearStart,
      endDate: end,
      rno: null,
      paymentType: null,
      paymentSubject: null,
      checkStatus: [],
      state: [],
      company: []
    });
    this.queryForm.get('applicantEmplid')?.setValue(this.userInfo?.emplid || null);
  }

  /**
   * 繳款單號優先：有值時清空其他條件（非管理保留申請人）
   */
  private setupRnoPriority(): void {
    this.queryForm.get('rno')?.valueChanges.subscribe((val) => {
      if (this.rnoClearing) {
        return;
      }
      if (!val || String(val).length === 0) {
        return;
      }
      this.rnoClearing = true;
      const keepApplicant = this.queryForm.get('applicantEmplid')?.value;
      Object.keys(this.queryForm.controls).forEach((key) => {
        if (key === 'rno') {
          return;
        }
        if (key === 'applicantEmplid' && !this.isManageUser) {
          return;
        }
        const control = this.queryForm.get(key);
        if (!control) {
          return;
        }
        if (Array.isArray(control.value)) {
          control.setValue([]);
        } else {
          control.setValue(null);
        }
      });
      if (!this.isManageUser) {
        this.queryForm.get('applicantEmplid')?.setValue(keepApplicant);
      }
      this.rnoClearing = false;
    });
  }

  /**
   * 解析管理角色後啟用申請人並查詢
   */
  private resolveManageRoleAndQuery(): void {
    this.authService.CheckPermissionByRole(this.manageRoles).subscribe((hasPermission) => {
      this.isManageUser = hasPermission;
      if (this.isManageUser) {
        this.queryForm.get('applicantEmplid')?.enable({ emitEvent: false });
        this.queryForm.get('approverEmplid')?.updateValueAndValidity();
      } else {
        this.queryForm.get('applicantEmplid')?.disable({ emitEvent: false });
        this.queryForm.get('applicantEmplid')?.setValue(this.userInfo?.emplid || null, { emitEvent: false });
        this.queryForm.get('approverEmplid')?.updateValueAndValidity();
      }
      this.queryResultWithParam(true);
    });
  }

  /**
   * 初始化狀態／繳款狀態選項（含退回）
   */
  private initOptionLists(): void {
    this.stateList = [
      { label: this.translate.instant('save-state'), value: 'temporary' },
      { label: this.translate.instant('signing'), value: 'pending_approval' },
      { label: this.translate.instant('approved'), value: 'approved' },
      { label: this.translate.instant('reject'), value: 'rejected' },
      { label: this.translate.instant('cancel'), value: 'canceled' },
      { label: this.translate.instant('posted'), value: 'posted' },
      { label: this.translate.instant('confirmed_posted_approved'), value: 'confirmed_posted_approved' },
      { label: this.translate.instant('confirmed_posted_rejected'), value: 'confirmed_posted_rejected' },
      { label: this.translate.instant('closed'), value: 'closed' }
    ];
    this.checkStatusList = [
      { label: this.translate.instant('ar-payment-submitted.check-unpaid'), value: 'Unpaid' },
      { label: this.translate.instant('ar-payment-submitted.check-paid'), value: 'Paid' },
      { label: this.translate.instant('ar-payment-submitted.check-incorrect'), value: 'IncorrectAmount' }
    ];
  }

  /**
   * 載入公司別
   */
  private loadCompanies(): void {
    this.service.doGet(URLConst.GetArCategoryListByUserId, null).subscribe((res) => {
      if (res && res.status === 200 && res.body?.data) {
        this.companyList = (res.body.data as string[]).map((c) => ({ label: c, value: c }));
      }
    });
  }

  /**
   * 載入繳款類別
   */
  private loadPaymentTypes(): void {
    this.service.doGet(URLConst.GetArPaymentSubmittedTypes, null).subscribe((res) => {
      if (res && res.status === 200 && res.body?.data) {
        this.paymentTypeList = res.body.data;
      }
    });
  }


}
