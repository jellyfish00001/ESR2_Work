import { Component, Injector, OnInit } from '@angular/core';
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
import { BaseComponent } from '../base.component';
import { ReverseDetailItem, ReverseListItem } from './classes/data-item';
import { ReverseDetailTableColumn, ReverseHeadTableColumn } from './classes/table-column';

/**
 * 待簽核 Reverse 清單（Reverse Review）
 */
@Component({
  standalone: false,
  selector: 'app-ar-finance-pending-reverse-list',
  templateUrl: './ar-finance-pending-reverse-list.component.html',
  styleUrls: ['./ar-finance-pending-reverse-list.component.scss']
})
export class ArFinancePendingReverseListComponent extends BaseComponent implements OnInit {
  readonly tagColors = CashCarry_TAG_COLORS;
  isSpinning = false;
  isQueryLoading = false;
  showTable = false;
  total = 0;
  pageIndex = 1;
  pageSize = 10;
  queryParam: any;
  listTableData: ReverseListItem[] = [];
  listTableColumn = ReverseHeadTableColumn;
  detailTableColumn = ReverseDetailTableColumn;
  companyList: string[] = [];
  paymentTypeList: Array<{ code: string; name: string }> = [];
  employeeInfoList: Approver[] = [];
  isEmployeeLoading = false;
  searchChange$ = new BehaviorSubject('');
  queryForm: UntypedFormGroup;
  selectedRno = new Set<string>();
  isAllChecked = false;
  indeterminate = false;
  approveRemark = '';
  checkedPageRows: ReverseListItem[] = [];

  constructor(
    protected injector: Injector,
    private modal: NzModalService
  ) {
    super(injector);
  }

  /**
   * 初始化查詢與載入列表
   */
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
   * 入賬會計下拉比對
   */
  compareFn = (o1: Approver, o2: Approver): boolean => {
    if (!o1 || !o2) {
      return o1 === o2;
    }
    return o1.emplid === o2.emplid;
  };

  /**
   * 當頁資料變更時同步全選狀態
   */
  onCurrentPageDataChange(rows: readonly ReverseListItem[]): void {
    this.checkedPageRows = [...rows];
    this.refreshCheckedStatus();
  }

  /**
   * 全選／取消全選
   */
  onAllChecked(checked: boolean): void {
    this.checkedPageRows.forEach((row) => this.updateCheckedSet(row.rno, checked));
    this.refreshCheckedStatus();
  }

  /**
   * 單列勾選
   */
  onItemChecked(rno: string, checked: boolean): void {
    this.updateCheckedSet(rno, checked);
    this.refreshCheckedStatus();
  }

  /**
   * 展開／收起入賬明細
   */
  onExpandChange(row: ReverseListItem, expanded: boolean): void {
    row.expand = expanded;
    if (!expanded || (row.detailRows && row.detailRows.length > 0)) {
      return;
    }
    this.loadDetail(row);
  }

  /**
   * 點申請單號：加密 rno 導向開立頁（檢視模式由單據 status 決定）
   */
  openDetail(rno?: string): void {
    if (!rno) {
      this.message.warning(this.translate.instant('ar-payment-pending.rno-required'));
      return;
    }
    const data = {
      rno: this.crypto.encrypt(rno),
      preUrl: this.crypto.encrypt('ar-finance-pending-reverse-list')
    };
    this.router.navigate(['/ers/ar-payment-slip'], { queryParams: { data: JSON.stringify(data) } });
  }

  /**
   * 批次同意
   */
  approveSelect(): void {
    if (this.selectedRno.size === 0) {
      this.message.warning(this.translate.instant('ar-finance-pending-reverse.select-approve'));
      return;
    }
    const count = this.selectedRno.size;
    this.modal.confirm({
      nzTitle: this.translate.instant('ar-finance-pending-reverse.confirm-approve', { n: count }),
      nzOnOk: () => this.submitSign(true)
    });
  }

  /**
   * 批次駁回
   */
  rejectSelect(): void {
    if (this.selectedRno.size === 0) {
      this.message.warning(this.translate.instant('ar-finance-pending-reverse.select-reject'));
      return;
    }
    if (!this.approveRemark || this.approveRemark.trim() === '') {
      this.message.warning(this.translate.instant('ar-finance-pending-reverse.reject-remark-required'));
      const el = document.getElementById('ar-finance-pending-reverse-remark');
      if (el) {
        el.focus();
      }
      return;
    }
    const count = this.selectedRno.size;
    const remark = this.approveRemark.trim();
    this.modal.confirm({
      nzTitle: this.translate.instant('ar-finance-pending-reverse.confirm-reject', { n: count }),
      nzContent: this.translate.instant('ar-finance-pending-reverse.confirm-reject-remark', { remark }),
      nzOnOk: () => this.submitSign(false)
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
      this.selectedRno.clear();
      this.approveRemark = '';
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: this.buildQueryData()
    };
    this.service.Post(URLConst.QueryArFinancePendingReverseList, this.queryParam).subscribe((res) => {
      this.isSpinning = false;
      this.isQueryLoading = false;
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total ?? 0;
        const rows = res.body.data ?? [];
        this.listTableData = rows.map((o: any) => this.mapListRow(o));
        this.showTable = true;
        this.refreshCheckedStatus();
      } else {
        this.message.error(res?.body?.message || this.translate.instant('server-error'));
      }
    }, () => {
      this.isSpinning = false;
      this.isQueryLoading = false;
      this.message.error(this.translate.instant('server-error'));
    });
  }

  /**
   * 組查詢條件
   */
  private buildQueryData(): any {
    const raw = this.queryForm.getRawValue();
    const acctantValue = raw.acctant?.emplid || null;
    return {
      rno: this.normalizeText(raw.rno),
      company: this.normalizeText(raw.company),
      acctant: acctantValue,
      startDate: raw.startDate ? format(new Date(raw.startDate), 'yyyy-MM-dd') : null,
      endDate: raw.endDate ? format(new Date(raw.endDate), 'yyyy-MM-dd') : null,
      paymentType: this.normalizeText(raw.paymentType),
      paymentSubject: this.normalizeText(raw.paymentSubject)
    };
  }

  /**
   * 空白轉 null
   */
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

  /**
   * 映射主表列
   */
  private mapListRow(o: any): ReverseListItem {
    return {
      carryNo: o.carryNo,
      company: o.company,
      rno: o.rno,
      postDate: o.postDate ? format(new Date(o.postDate), 'yyyy-MM-dd') : '',
      postStatus: o.postStatus,
      formType: o.formType,
      paymentType: o.paymentType,
      paymentSubject: o.paymentSubject,
      baseCurr: o.baseCurr,
      amount: Number(o.amount ?? 0),
      applicantEmplid: o.applicantEmplid,
      applicantName: o.applicantName,
      applicantDept: o.applicantDept,
      acctant: o.acctant,
      reverseDocNo: o.reverseDocNo,
      reverseReason: o.reverseReason,
      expand: false,
      detailLoading: false,
      detailRows: []
    };
  }

  /**
   * 載入入賬明細
   */
  private loadDetail(row: ReverseListItem): void {
    row.detailLoading = true;
    const query = { rno: row.rno, carryNo: row.carryNo };
    this.service.doGet(URLConst.QueryArFinancePendingReverseDetail, query).subscribe((res) => {
      row.detailLoading = false;
      if (res && res.status === 200 && res.body?.status === 1) {
        const rows = res.body.data ?? [];
        row.detailRows = rows.map((d: any) => this.mapDetailRow(d));
      } else {
        this.message.error(res?.body?.message || this.translate.instant('server-error'));
      }
    }, () => {
      row.detailLoading = false;
      this.message.error(this.translate.instant('server-error'));
    });
  }

  /**
   * 映射明細列
   */
  private mapDetailRow(d: any): ReverseDetailItem {
    return {
      rNo: d.rNo,
      docNo: d.docNo,
      documentDate: d.documentDate ? format(new Date(d.documentDate), 'yyyy-MM-dd') : '',
      postingDate: d.postingDate ? format(new Date(d.postingDate), 'yyyy-MM-dd') : '',
      companyCode: d.companyCode,
      currencyKey: d.currencyKey,
      exchangeRate: d.exchangeRate,
      reference: d.reference,
      documentHeaderText: d.documentHeaderText,
      documentType: d.documentType,
      postingKey: d.postingKey,
      accountNumber: d.accountNumber,
      specialGLIndicator: d.specialGLIndicator,
      amountInDocCurrency: d.amountInDocCurrency,
      amountInLocalCurrency: d.amountInLocalCurrency,
      paymentTerm: d.paymentTerm,
      paymentMethod: d.paymentMethod,
      baselineDate: d.baselineDate ? format(new Date(d.baselineDate), 'yyyy-MM-dd') : '',
      taxCode: d.taxCode,
      taxBaseAmount: d.taxBaseAmount,
      lcTaxBaseAmount: d.lcTaxBaseAmount,
      withholdingTaxType: d.withholdingTaxType,
      withholdingTaxCode: d.withholdingTaxCode,
      withholdingTaxBaseAmount: d.withholdingTaxBaseAmount,
      withholdingTaxAmount: d.withholdingTaxAmount,
      costCenter: d.costCenter,
      order: d.order,
      lineText: d.lineText,
      assignmentNumber: d.assignmentNumber,
      profitCenter: d.profitCenter,
      partnerProfitCenter: d.partnerProfitCenter,
      customerCode: d.customerCode,
      plant: d.plant,
      businessType: d.businessType,
      endCustomer: d.endCustomer,
      carryNo: d.carryNo
    };
  }

  /**
   * 送出同意／駁回
   */
  private submitSign(approve: boolean): void {
    if (this.isQueryLoading) {
      return;
    }
    this.isQueryLoading = true;
    this.isSpinning = true;
    const baseUrl = approve
      ? URLConst.ApproveArFinancePendingReverse
      : URLConst.RejectArFinancePendingReverse;
    const remark = encodeURIComponent(this.approveRemark || '');
    const url = `${baseUrl}?approveRemark=${remark}`;
    this.service.Post(url, Array.from(this.selectedRno)).subscribe({
      next: (res) => {
        this.isQueryLoading = false;
        this.isSpinning = false;
        if (res && res.status === 200 && res.body?.status === 1) {
          this.message.success(res.body.message || this.translate.instant('success'));
          this.selectedRno.clear();
          this.approveRemark = '';
          this.queryResultWithParam(true);
        } else {
          this.message.error(res?.body?.message || this.translate.instant('server-error'));
        }
      },
      error: () => {
        this.isQueryLoading = false;
        this.isSpinning = false;
        this.message.error(this.translate.instant('server-error'));
      }
    });
  }

  /**
   * 更新勾選集合
   */
  private updateCheckedSet(rno: string, checked: boolean): void {
    if (checked) {
      this.selectedRno.add(rno);
    } else {
      this.selectedRno.delete(rno);
    }
  }

  /**
   * 刷新全選狀態
   */
  private refreshCheckedStatus(): void {
    const list = this.checkedPageRows;
    if (!list.length) {
      this.isAllChecked = false;
      this.indeterminate = false;
      return;
    }
    this.isAllChecked = list.every((item) => this.selectedRno.has(item.rno));
    this.indeterminate = list.some((item) => this.selectedRno.has(item.rno)) && !this.isAllChecked;
  }

  /**
   * 載入公司別
   */
  private loadCompanies(): void {
    this.service.doGet(URLConst.GetArFinancePendingReverseCompanies, {}).subscribe((res) => {
      if (res && res.status === 200 && res.body?.status === 1) {
        this.companyList = res.body.data ?? [];
      }
    });
  }

  /**
   * 載入繳款類別
   */
  private loadPaymentTypes(): void {
    this.service.doGet(URLConst.GetArFinancePendingReverseTypes, {}).subscribe((res) => {
      if (res && res.status === 200 && res.body?.status === 1) {
        this.paymentTypeList = res.body.data ?? [];
      }
    });
  }

  /**
   * 員工即時搜尋
   */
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
}
