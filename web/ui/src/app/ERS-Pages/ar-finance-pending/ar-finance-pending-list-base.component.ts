import { Directive, Injector, OnInit } from '@angular/core';
import { UntypedFormGroup } from '@angular/forms';
import { BehaviorSubject } from 'rxjs';
import { catchError, debounceTime, filter, map, switchMap } from 'rxjs/operators';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { format } from 'date-fns';
import { NzModalService } from 'ng-zorro-antd/modal';
import { Approver } from 'src/app/shared/models/assign-step';
import { URLConst } from 'src/app/shared/const/url.const';
import { CashCarry_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { FormatService } from 'src/app/shared/service/format.service';
import { BaseComponent } from '../base.component';
import { AccountListItem } from './classes/data-item';
import { AccountDetailTableColumn, ArFinancePendingHeadTableColumn } from './classes/table-column';

/**
 * 待簽核入賬清單共用互動與查詢流程
 */
@Directive()
export abstract class ArFinancePendingListBaseComponent extends BaseComponent implements OnInit {
  readonly tagColors = CashCarry_TAG_COLORS;
  readonly detailTableColumn = AccountDetailTableColumn;
  readonly listScrollWidth = '2100px';
  isQueryLoading = false;
  total = 0;
  pageIndex = 1;
  pageSize = 10;
  queryParam: any;
  listTableData: AccountListItem[] = [];
  readonly allListTableColumns = ArFinancePendingHeadTableColumn;
  companyList: string[] = [];
  paymentTypeList: Array<{ code: string; name: string }> = [];
  employeeInfoList: Approver[] = [];
  isEmployeeLoading = false;
  searchChange$ = new BehaviorSubject('');
  queryForm!: UntypedFormGroup;
  selectedRno = new Set<string>();
  isAllChecked = false;
  indeterminate = false;
  approveRemark = '';
  formatService: FormatService;
  checkedPageRows: AccountListItem[] = [];

  protected abstract readonly queryListUrl: string;

  get pageMode(): 'account' | 'reverse' {
    if (this.queryListUrl === URLConst.QueryArFinancePendingAccountReverseList) {
      return 'reverse';
    }
    return 'account';
  }

  get pageKey(): string {
    if (this.pageMode === 'reverse') {
      return 'ar-finance-pending-reverse';
    }
    return 'ar-finance-pending-account';
  }

  protected constructor(
    injector: Injector,
    protected readonly modal: NzModalService
  ) {
    super(injector);
    this.formatService = injector.get(FormatService);
  }

  ngOnInit(): void {
    this.queryForm = this.fb.group({
      rno: [null],
      company: [null],
      acctant: [null],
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

  pageIndexChange(value: number): void {
    this.pageIndex = value;
    this.queryResultWithParam();
  }

  pageSizeChange(value: number): void {
    this.pageSize = value;
    this.queryResultWithParam();
  }

  search(): void {
    this.queryResultWithParam(true);
  }

  onSearch(value: string): void {
    this.searchChange$.next(value);
  }

  compareFn = (left: Approver, right: Approver): boolean => {
    if (!left || !right) {
      return left === right;
    }
    return left.emplid === right.emplid;
  };

  onCurrentPageDataChange(rows: readonly AccountListItem[]): void {
    this.checkedPageRows = [...rows];
    this.refreshCheckedStatus();
  }

  onAllChecked(checked: boolean): void {
    this.checkedPageRows.forEach((row) => this.updateCheckedSet(row.rno, checked));
    this.refreshCheckedStatus();
  }

  onItemChecked(rno: string, checked: boolean): void {
    this.updateCheckedSet(rno, checked);
    this.refreshCheckedStatus();
  }

  onExpandChange(row: AccountListItem, expanded: boolean): void {
    row.expand = expanded;
    if (!expanded || (row.detailRows?.length ?? 0) > 0) {
      return;
    }
    this.loadDetail(row);
  }

  protected mapQueryRows(response: any): AccountListItem[] {
    const rows = response?.data ?? [];
    return rows.map((row: AccountListItem) => ({
      ...row,
      expand: false,
      detailLoading: false,
      detailRows: []
    }));
  }

  protected loadDetail(row: AccountListItem): void {
    row.detailLoading = true;
    this.service.doGet(URLConst.QueryArFinancePendingAccountDetail, { carryHeadId: row.carryHeadId }).subscribe({
      next: (res) => {
        row.detailLoading = false;
        if (res && res.status === 200 && res.body?.status === 1) {
          row.detailRows = res.body.data ?? [];
          return;
        }
        this.message.error(res?.body?.message || this.translate.instant('server-error'));
      },
      error: () => {
        row.detailLoading = false;
        this.message.error(this.translate.instant('server-error'));
      }
    });
  }

  protected loadCompanies(): void {
    this.service.doGet(URLConst.GetArCategoryListByUserId, null).subscribe((res) => {
      if (res && res.status === 200 && res.body?.data) {
        this.companyList = res.body.data;
      }
    });
  }

  protected loadPaymentTypes(): void {
    this.service.doGet(URLConst.GetArPaymentType, {}).subscribe((res) => {
      if (res && res.status === 200 && res.body?.status === 1) {
        this.paymentTypeList = res.body.data ?? [];
      }
    });
  }

  openDetail(rno?: string): void {
    if (!rno) {
      if (this.pageMode === 'reverse') {
        this.message.warning(this.translate.instant('ar-payment-pending.rno-required'));
        return;
      }
      this.message.info(this.translate.instant('ar-finance-pending-account.detail-not-ready'));
      return;
    }
    const data: { rno: string; preUrl?: string } = { rno: this.crypto.encrypt(rno) };
    if (this.pageMode === 'reverse') {
      data.preUrl = this.crypto.encrypt('ar-finance-pending-reverse-list');
    }

    const url = `ers/ar-payment-slip?data=${encodeURIComponent(JSON.stringify(data))}`;
    window.open(url, '_blank', 'noopener');
  }

  get listTableColumn() {
    return this.allListTableColumns.filter((column) => !column.module || column.module === this.pageMode);
  }

  approveSelect(): void {
    if (this.selectedRno.size === 0) {
      this.message.warning(this.translate.instant(`${this.pageKey}.select-approve`));
      return;
    }
    this.modal.confirm({
      nzTitle: this.translate.instant(`${this.pageKey}.confirm-approve`, { n: this.selectedRno.size }),
      nzOnOk: () => this.submitSign(true)
    });
  }

  rejectSelect(): void {
    if (this.selectedRno.size === 0) {
      this.message.warning(this.translate.instant(`${this.pageKey}.select-reject`));
      return;
    }
    if (!this.approveRemark || this.approveRemark.trim() === '') {
      this.message.warning(this.translate.instant(`${this.pageKey}.reject-remark-required`));
      document.getElementById(`${this.pageKey}-remark`)?.focus();
      return;
    }
    const remark = this.approveRemark.trim();
    this.modal.confirm({
      nzTitle: this.translate.instant(`${this.pageKey}.confirm-reject`, { n: this.selectedRno.size }),
      nzContent: this.translate.instant(`${this.pageKey}.confirm-reject-remark`, { remark }),
      nzOnOk: () => this.submitSign(false)
    });
  }

  protected queryResultWithParam(initial = false): void {
    this.isSpinning = true;
    this.isQueryLoading = true;
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
      this.selectedRno.clear();
      this.approveRemark = '';
    }

    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: this.buildQueryData()
    };

    this.service.Post(this.queryListUrl, this.queryParam).subscribe({
      next: (res) => {
        this.isSpinning = false;
        this.isQueryLoading = false;
        if (res && res.status === 200 && res.body != null) {
          this.total = res.body.total ?? 0;
          this.listTableData = this.mapQueryRows(res.body);
          this.showTable = true;
          this.refreshCheckedStatus();
          return;
        }
        this.message.error(res?.body?.message || this.translate.instant('server-error'));
      },
      error: () => {
        this.isSpinning = false;
        this.isQueryLoading = false;
        this.message.error(this.translate.instant('server-error'));
      }
    });
  }

  private buildQueryData(): any {
    const raw = this.queryForm.getRawValue();
    return {
      rno: this.normalizeText(raw.rno),
      company: this.normalizeText(raw.company),
      acctant: raw.acctant?.emplid || null,
      startDate: raw.startDate ? format(new Date(raw.startDate), 'yyyy-MM-dd') : null,
      endDate: raw.endDate ? format(new Date(raw.endDate), 'yyyy-MM-dd') : null,
      paymentType: this.normalizeText(raw.paymentType),
      paymentSubject: this.normalizeText(raw.paymentSubject)
    };
  }

  private submitSign(approve: boolean): void {
    if (this.isQueryLoading) {
      return;
    }
    this.isQueryLoading = true;
    this.isSpinning = true;
    const baseUrl = this.getSignUrl(approve);
    const url = `${baseUrl}?approveRemark=${encodeURIComponent(this.approveRemark || '')}`;
    this.service.Post(url, Array.from(this.selectedRno)).subscribe({
      next: (res) => {
        this.isQueryLoading = false;
        this.isSpinning = false;
        if (res && res.status === 200 && res.body?.status === 1) {
          this.message.success(res.body.message || this.translate.instant('success'));
          this.selectedRno.clear();
          this.approveRemark = '';
          this.queryResultWithParam(true);
          return;
        }
        this.message.error(res?.body?.message || this.translate.instant('server-error'));
      },
      error: () => {
        this.isQueryLoading = false;
        this.isSpinning = false;
        this.message.error(this.translate.instant('server-error'));
      }
    });
  }

  /**
   * 依頁別取簽核 API：入賬走 Post Review、Reverse 走 Reverse Review
   */
  private getSignUrl(approve: boolean): string {
    if (this.pageMode === 'reverse') {
      if (approve) {
        return URLConst.ApproveArFinancePendingReverse;
      }
      return URLConst.RejectArFinancePendingReverse;
    }
    if (approve) {
      return URLConst.ApproveArFinancePendingAccount;
    }
    return URLConst.RejectArFinancePendingAccount;
  }

  private normalizeText(value: any): string | null {
    if (value == null) {
      return null;
    }
    const text = lodashTrim(String(value));
    if (lodashIsEmpty(text)) {
      return null;
    }
    return text;
  }

  private setupEmployeeSearch(): void {
    const getEmployeeList = (keyword: string) =>
      this.service.doGet(URLConst.QueryEmployeeInfos, { deptid: '', keyword }).pipe(
        catchError(() => []),
        map((res: any) => (res?.body?.data ?? []) as Approver[])
      );

    this.searchChange$
      .asObservable()
      .pipe(
        debounceTime(500),
        filter((value) => value != null && String(value).length >= 2),
        switchMap((value) => {
          this.isEmployeeLoading = true;
          return getEmployeeList(String(value));
        })
      )
      .subscribe((list) => {
        this.employeeInfoList = list;
        this.isEmployeeLoading = false;
      });
  }

  private updateCheckedSet(rno: string, checked: boolean): void {
    if (checked) {
      this.selectedRno.add(rno);
      return;
    }
    this.selectedRno.delete(rno);
  }

  protected refreshCheckedStatus(): void {
    if (!this.checkedPageRows.length) {
      this.isAllChecked = false;
      this.indeterminate = false;
      return;
    }
    this.isAllChecked = this.checkedPageRows.every((row) => this.selectedRno.has(row.rno));
    this.indeterminate = this.checkedPageRows.some((row) => this.selectedRno.has(row.rno)) && !this.isAllChecked;
  }
}