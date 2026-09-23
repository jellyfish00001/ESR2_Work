import { Component, Injector, OnInit } from '@angular/core';
import { UntypedFormControl, UntypedFormGroup } from '@angular/forms';
import { BehaviorSubject, of } from 'rxjs';
import { catchError, debounceTime, filter, map, switchMap } from 'rxjs/operators';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { format } from 'date-fns';
import { Approver } from 'src/app/shared/models/assign-step';
import { URLConst } from 'src/app/shared/const/url.const';
import { CashCarry_TAG_COLORS, RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { cashcarryStatus } from 'src/app/shared/constants/formData.constans';
import { BaseComponent } from '../base.component';
import { AccountReportDetailItem, AccountReportListItem } from './classes/data-item';
import { AccountReportDetailTableColumn, AccountReportHeadTableColumn } from './classes/table-column';

/**
 * 繳款入賬清單明細報表
 */
@Component({
  standalone: false,
  selector: 'app-ar-account-report',
  templateUrl: './ar-account-report.component.html',
  styleUrls: ['./ar-account-report.component.scss']
})
export class ArAccountReportComponent extends BaseComponent implements OnInit {
  readonly tagColors = CashCarry_TAG_COLORS;
  readonly formStatusColors = RNO_STATUS_TAG_COLORS;
  readonly postStatusOptions = cashcarryStatus;

  isSpinning = false;
  isQueryLoading = false;
  isReverseLoading = false;
  showTable = false;
  total = 0;
  pageIndex = 1;
  pageSize = 10;
  queryParam: any;
  listTableData: AccountReportListItem[] = [];
  listTableColumn = AccountReportHeadTableColumn;
  detailTableColumn = AccountReportDetailTableColumn;
  companyList: string[] = [];
  paymentTypeList: Array<{ code: string; name: string }> = [];
  acctantOptions: Approver[] = [];
  applicantOptions: Approver[] = [];
  isAcctantLoading = false;
  isApplicantLoading = false;
  acctantSearchChange$ = new BehaviorSubject('');
  applicantSearchChange$ = new BehaviorSubject('');
  queryForm: UntypedFormGroup;
  reverseModalVisible = false;
  updateDocnoModalVisible = false;
  reverseRow: AccountReportListItem = null;
  reverseForm = new UntypedFormGroup({
    reverseReason: new UntypedFormControl(''),
    reverseDocno: new UntypedFormControl('')
  });

  constructor(protected injector: Injector) {
    super(injector);
  }

  /**
   * 初始化查詢與載入列表
   */
  ngOnInit(): void {
    this.queryForm = this.fb.group({
      rno: [null],
      docNo: [null],
      paymentType: [null],
      paymentSubject: [null],
      company: [null],
      postStatus: [null],
      acctant: [null],
      cuser: [null],
      startDate: [null],
      endDate: [null],
      signTimeStart: [null],
      signTimeEnd: [null]
    });
    this.setupEmployeeSearch(this.acctantSearchChange$, (list) => {
      this.acctantOptions = list;
      this.isAcctantLoading = false;
    }, () => {
      this.isAcctantLoading = true;
    });
    this.setupEmployeeSearch(this.applicantSearchChange$, (list) => {
      this.applicantOptions = list;
      this.isApplicantLoading = false;
    }, () => {
      this.isApplicantLoading = true;
    });
    // 預設入賬會計＝登入者後立刻查一次
    this.patchDefaultAcctant();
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
   * 入賬會計搜尋
   */
  onSearchAcctant(value: string): void {
    this.acctantSearchChange$.next(value);
  }

  /**
   * 申請人搜尋
   */
  onSearchApplicant(value: string): void {
    this.applicantSearchChange$.next(value);
  }

  /**
   * 員工下拉比對
   */
  compareFn = (o1: Approver, o2: Approver): boolean => {
    if (!o1 || !o2) {
      return o1 === o2;
    }
    return o1.emplid === o2.emplid;
  };

  /**
   * 展開／收起入賬明細
   */
  onExpandChange(row: AccountReportListItem, expanded: boolean): void {
    row.expand = expanded;
    // 收起或已載過明細不重打 API
    if (!expanded || (row.detailRows && row.detailRows.length > 0)) {
      return;
    }
    this.loadDetail(row);
  }

  /**
   * 入賬報表單號連結開立頁，取代原 stub toast
   */
  openDetailPlaceholder(rno?: string): void {
    if (!rno) {
      this.message.info(this.translate.instant('ar-account-report.detail-not-ready'));
      return;
    }
    const data = { rno: this.crypto.encrypt(rno) };
    this.router.navigate(['/ers/ar-payment-slip'], { queryParams: { data: JSON.stringify(data) } });
  }

  /**
   * 下載分頁或全部
   */
  download(allPage: string): void {
    this.service.Download(
      URLConst.DownloadArAccountReport + '?allPage=' + allPage,
      this.queryParam,
      'AccountReport.xlsx'
    );
  }

  /**
   * 開啟 Reverse 彈窗
   */
  openReverseModal(row: AccountReportListItem): void {
    if (!row?.canReverse) {
      return;
    }
    this.reverseRow = row;
    this.reverseForm.reset();
    this.reverseModalVisible = true;
  }

  /**
   * Reverse 確認
   */
  handleReverseOk(): void {
    const reason = (this.reverseForm.get('reverseReason')?.value || '').toString().trim();
    if (!reason) {
      this.message.warning(this.translate.instant('ar-account-report.reverse-reason-required'));
      return;
    }
    this.reverseModalVisible = false;
    this.submitReverse(this.reverseRow, reason);
  }

  /**
   * Reverse 取消
   */
  handleReverseCancel(): void {
    this.reverseModalVisible = false;
    this.reverseRow = null;
  }

  /**
   * 開啟更新傳票號彈窗
   */
  openUpdateDocnoModal(row: AccountReportListItem): void {
    if (!row?.canUpdateDocNo) {
      return;
    }
    this.reverseRow = row;
    this.reverseForm.reset();
    this.updateDocnoModalVisible = true;
  }

  /**
   * 更新傳票號確認
   */
  handleUpdateDocnoOk(): void {
    const docNo = (this.reverseForm.get('reverseDocno')?.value || '').toString().trim();
    if (!docNo) {
      this.message.warning(this.translate.instant('ar-account-report.docno-required'));
      return;
    }
    this.updateDocnoModalVisible = false;
    this.submitUpdateDocno(this.reverseRow, docNo);
  }

  /**
   * 更新傳票號取消
   */
  handleUpdateDocnoCancel(): void {
    this.updateDocnoModalVisible = false;
    this.reverseRow = null;
  }

  /**
   * 查詢列表
   */
  private queryResultWithParam(initial: boolean = false): void {
    this.isSpinning = true;
    this.isQueryLoading = true;
    // 點查詢時重設到第一頁；分頁切換沿用目前 pageIndex／pageSize
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: this.buildQueryData()
    };
    this.service.Post(URLConst.QueryArAccountReportList, this.queryParam).subscribe((res) => {
      this.isSpinning = false;
      this.isQueryLoading = false;
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total ?? 0;
        const rows = res.body.data ?? [];
        this.listTableData = rows.map((o: any) => this.mapListRow(o));
        this.showTable = true;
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
    return {
      rno: this.normalizeText(raw.rno),
      docNo: this.normalizeText(raw.docNo),
      paymentType: this.normalizeText(raw.paymentType),
      paymentSubject: this.normalizeText(raw.paymentSubject),
      company: this.normalizeText(raw.company),
      postStatus: this.normalizeText(raw.postStatus),
      // 下拉物件只送 emplid；日期轉 yyyy-MM-dd 給後端
      acctant: raw.acctant?.emplid || null,
      cuser: raw.cuser?.emplid || null,
      startDate: raw.startDate ? format(new Date(raw.startDate), 'yyyy-MM-dd') : null,
      endDate: raw.endDate ? format(new Date(raw.endDate), 'yyyy-MM-dd') : null,
      signTimeStart: raw.signTimeStart ? format(new Date(raw.signTimeStart), 'yyyy-MM-dd') : null,
      signTimeEnd: raw.signTimeEnd ? format(new Date(raw.signTimeEnd), 'yyyy-MM-dd') : null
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
  private mapListRow(o: any): AccountReportListItem {
    let signTime = '';
    // 簽核時間轉畫面格式；展開列與明細另載
    if (o.signTime) {
      signTime = format(new Date(o.signTime), 'yyyy-MM-dd HH:mm');
    }
    return {
      carryNo: o.carryNo,
      rno: o.rno,
      formType: o.formType,
      paymentSubject: o.paymentSubject,
      applicantEmplid: o.applicantEmplid,
      applicantName: o.applicantName,
      reference: o.reference,
      docNo: o.docNo,
      postStatus: o.postStatus,
      formStatus: o.formStatus,
      acctant: o.acctant,
      signTime,
      company: o.company,
      amount: Number(o.amount ?? 0),
      baseCurr: o.baseCurr,
      canReverse: !!o.canReverse,
      canUpdateDocNo: !!o.canUpdateDocNo,
      expand: false,
      detailLoading: false,
      detailRows: []
    };
  }

  /**
   * 載入入賬明細
   */
  private loadDetail(row: AccountReportListItem): void {
    row.detailLoading = true;
    const query = { rno: row.rno, carryNo: row.carryNo };
    this.service.doGet(URLConst.QueryArAccountReportDetail, query).subscribe((res) => {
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
  private mapDetailRow(d: any): AccountReportDetailItem {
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
   * 送出 Reverse
   */
  private submitReverse(row: AccountReportListItem, reason: string): void {
    if (!row) {
      return;
    }
    this.isReverseLoading = true;
    this.isSpinning = true;
    const url = `${URLConst.ReverseArAccountReport}?carryNo=${encodeURIComponent(row.carryNo)}`;
    this.service.Post(url, reason).subscribe({
      next: (res) => {
        this.isReverseLoading = false;
        this.isSpinning = false;
        if (res && res.status === 200 && res.body?.status === 1) {
          // 成功訊息帶目前傳票號，並重查列表刷新狀態
          const docNo = res.body.data || row.docNo || '';
          this.message.success(this.translate.instant('ar-account-report.reverse-success', { docNo }));
          this.queryResultWithParam();
        } else {
          this.message.error(res?.body?.message || this.translate.instant('server-error'));
        }
      },
      error: () => {
        this.isReverseLoading = false;
        this.isSpinning = false;
        this.message.error(this.translate.instant('server-error'));
      }
    });
  }

  /**
   * 送出更新傳票號
   */
  private submitUpdateDocno(row: AccountReportListItem, docNo: string): void {
    if (!row) {
      return;
    }
    this.isReverseLoading = true;
    this.isSpinning = true;
    const url = `${URLConst.UpdateArAccountReportDocNo}?carryNo=${encodeURIComponent(row.carryNo)}`;
    this.service.Post(url, docNo).subscribe({
      next: (res) => {
        this.isReverseLoading = false;
        this.isSpinning = false;
        if (res && res.status === 200 && res.body?.status === 1) {
          // 寫入 Reverse 傳票號成功後重查，列表應變 Reversed
          const newNo = res.body.data || docNo;
          this.message.success(this.translate.instant('ar-account-report.update-docno-success', { docNo: newNo }));
          this.queryResultWithParam();
        } else {
          this.message.error(res?.body?.message || this.translate.instant('server-error'));
        }
      },
      error: () => {
        this.isReverseLoading = false;
        this.isSpinning = false;
        this.message.error(this.translate.instant('server-error'));
      }
    });
  }

  /**
   * 入賬會計預設登入者
   */
  private patchDefaultAcctant(): void {
    const loginEmplid = this.userInfo?.emplid || this.commonSrv?.getUserInfo?.emplid;
    const loginNameA = this.userInfo?.ename || this.commonSrv?.getUserInfo?.ename;
    const loginName = this.userInfo?.name || this.commonSrv?.getUserInfo?.name;
    if (!loginEmplid) {
      return;
    }
    // display 優先英文名，給下拉預設選中登入者
    const display = lodashIsEmpty(lodashTrim(loginNameA)) ? loginName : loginNameA;
    const me = {
      emplid: loginEmplid,
      name: loginName,
      nameA: loginNameA,
      display
    } as Approver;
    this.acctantOptions = [me];
    this.queryForm.patchValue({ acctant: me });
  }

  /**
   * 載入公司別
   */
  private loadCompanies(): void {
    this.service.doGet(URLConst.GetArAccountReportCompanies, {}).subscribe((res) => {
      if (res && res.status === 200 && res.body?.status === 1) {
        this.companyList = res.body.data ?? [];
      }
    });
  }

  /**
   * 載入繳款類別
   */
  private loadPaymentTypes(): void {
    this.service.doGet(URLConst.GetArAccountReportTypes, {}).subscribe((res) => {
      if (res && res.status === 200 && res.body?.status === 1) {
        this.paymentTypeList = res.body.data ?? [];
      }
    });
  }

  /**
   * 員工即時搜尋
   */
  private setupEmployeeSearch(
    source: BehaviorSubject<string>,
    onList: (list: Approver[]) => void,
    onLoading: () => void
  ): void {
    const getEmployeeList = (keyword: string) =>
      this.service.doGet(URLConst.QueryEmployeeInfos, { deptid: '', keyword }).pipe(
        catchError(() => of([])),
        map((res: any) => {
          const list = (res?.body?.data ?? []) as any[];
          return list.map((o) => {
            const nameA = o.nameA || o.name_a;
            const display = o.display || nameA || o.name;
            return {
              emplid: o.emplid,
              name: o.name,
              nameA,
              display
            } as Approver;
          });
        })
      );

    // 至少 2 字、debounce 500ms 才打員工 API，避免每個字元都查
    source.asObservable()
      .pipe(
        debounceTime(500),
        filter((value) => value != null && String(value).length >= 2),
        switchMap((value) => {
          onLoading();
          return getEmployeeList(String(value));
        })
      )
      .subscribe((list) => {
        onList(list);
      });
  }
}
