import { Component, OnInit, Injector } from '@angular/core';
import { BaseComponent } from 'src/app/ERS-Pages/base.component';
import { cashcarryStatus, formTypeList } from 'src/app/shared/constants/formData.constans';
import { URLConst } from 'src/app/shared/const/url.const';
import { CashHeadDto } from './classes/data-item'
import { CashCarryTableColumn } from './classes/table-column'
import { AccountingDetailTableColumn } from 'src/app/shared/components/common/CashCarrytable/classes/table-column'
import { CashCarry_TAG_COLORS,RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { NzModalService } from 'ng-zorro-antd/modal'; // 新增：引入 Modal 服務
import { ERSConstants } from 'src/app/common/constant';
import { FormControl, UntypedFormBuilder, UntypedFormControl, UntypedFormGroup, Validators } from '@angular/forms';
import { AuthService } from 'src/app/shared/service/auth.service';
import { statusList, voucherTypeListForQuery } from 'src/app/shared/constants/formData.constans';
import { BehaviorSubject, Observable } from 'rxjs';
import { catchError, debounceTime, filter, map, switchMap } from 'rxjs/operators';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { Approver } from 'src/app/shared/models/assign-step';


@Component({
  standalone: false,
  selector: 'app-account-report',
  templateUrl: './account-report.component.html',
  styleUrls: ['./account-report.component.scss']
})
export class AccountReportComponent extends BaseComponent implements OnInit {
    // ...existing code...
    /**
     * 批量设置每条数据的 canReverseFlag
     */
    async setCanReverseFlags() {
      if (!this.QueryHeadTableData) return;
      for (const item of this.QueryHeadTableData) {
        item.canReverseFlag = await this.canReverse(item);
      }
    }
  readonly tagColors = CashCarry_TAG_COLORS;
  readonly formTagColors = RNO_STATUS_TAG_COLORS;

  paymentStatusList = [
    { value: 'Y', label: this.translate.instant('paid') },
    { value: 'N', label: this.translate.instant('unpaid') }
  ];
    // 纸本需求和ByPass筛选选项
  checkboxPaper = [
    { label: 'Necessary', value: 'Y' },
    { label: 'Unnecessary', value: 'N' }
  ];
  checkboxByPass = [
    { label: 'Y', value: 'Y' },
    { label: 'N', value: 'N' }
  ];

  private translateCheckboxPaper() {
    this.checkboxPaper = this.checkboxPaper.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));
  }

  private translateCheckboxByPass() {
    this.checkboxByPass = this.checkboxByPass.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));
  }
  public pageIndex: number = 1;
  public pageSize: number = 10;
  public isPaginationEnabled: boolean = false;
  public total: number = 0;
  public queryParam: any;
  // Head List
  companyList: any[] = [];
  bankList: any[] = [];
  formTypeList: any[] = [];
  expensecodeList: any[] = [];
  stateList: any[] = [];
  formStateList: any[] = [];
  invTypeList: any[] = [];
  screenWidth: any;
  // Table
  QueryHeadTableData: CashHeadDto[] = [];
  headlListTableColumn = CashCarryTableColumn;
  detailListTableColumn = AccountingDetailTableColumn;
  // 查詢下拉：入賬會計 / 收款人工號
  signAccountSearchChange$ = new BehaviorSubject('');
  payeeEmplidSearchChange$ = new BehaviorSubject('');
  signAccountOptions: Approver[] = [];
  payeeEmplidOptions: Approver[] = [];
  isEmployeeLoading = false;

  showDetailTable: boolean = false;
  collapsedRows: boolean[] = [];
  isReverseLoading = false;
  isReturnLoading = false;
  updateDocnoLoading = false;
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      postingdate: this.translate.instant('can-not-be-future-date'),
      startdate: this.translate.instant('can-not-later-than-end-date'),
      enddate: this.translate.instant('can-not-earlier-than-start-date'),
    }
  };
  // 取消弹窗相关变量
  ReverseModalVisible = false;
  updateDocnoReverseModalVisible = false;
  ReverseReason: string = '';
  ReverseDocno: string = '';
  ReverseRowData: any = null;
  // 取消原因输入框 formControl
  ReverseForm = new UntypedFormGroup({
    ReverseReason: new UntypedFormControl(''),
    ReverseDocno: new UntypedFormControl('')
  });
  // returnFinance1弹框、
  ReturnFinance1ModalVisible = false;
  /**
   * 打开取消原因弹窗
   */
  openReverseModal(item: any): void {
    this.ReverseRowData = item;
    this.ReverseReason = '';
    this.ReverseForm.reset();
    this.ReverseModalVisible = true;
  }

  /**
   * 弹窗点击确定
   */
  handleReverseModalOk(): void {
    const reason = this.ReverseForm.get('ReverseReason')?.value;
    if (!reason || reason.trim() === '') {
      this.message.warning(this.translate.instant('inputReverseReason'));
      return;
    }
    this.ReverseModalVisible = false;
    this.ReverseRow(this.ReverseRowData, reason);
  }
  // 弹窗点击取消
  handleReverseModalCancel(): void {
    this.ReverseModalVisible = false;
    this.ReverseReason = '';
    this.ReverseRowData = null;
  }
  /**
   * 判断是否可回转
   */
  async canReverse(data: any): Promise<boolean> {
    if (
      data?.postStatus?.toLowerCase() === 'posted' &&
      data?.tagStatus?.toLowerCase() !== ERSConstants.FormStatus.Returned &&
      data?.sysNo == null &&
      this.userInfo?.alluserid?.includes(data?.acctant?.split('/')[0])
    ) {
      try {
        const res = await this.service.doGet(
          this.environmentConfig.authConfig.ersUrl + URLConst.CanReverse,
          { rno: data.rno }
        ).toPromise();
        return res === true || (res && res.body === true);
      } catch (error) {
        return false;
      }
    } else {
    }
    return false;
  }

  // --updatedocno
  openUpdateDocnoReverseModal(item: any): void {
    this.ReverseRowData = item;
    this.ReverseDocno = '';
    this.ReverseForm.reset();
    this.updateDocnoReverseModalVisible = true;
  }
  /**
   * 弹窗点击确定--updatedocno
   */
  handleUpdateDocnoReverseModalOk(): void {
    const ReverseDocno = this.ReverseForm.get('ReverseDocno')?.value;
    if (!ReverseDocno || ReverseDocno.trim() === '') {
      this.message.warning(this.translate.instant('inputReverseDocno'));
      return;
    }
    this.updateDocnoReverseModalVisible = false;
    this.updateDocnoRow(this.ReverseRowData, ReverseDocno);
  }
  // 弹窗点击取消--updatedocno
  handleUpdateDocnoReverseModalCancel(): void {
    this.updateDocnoReverseModalVisible = false;
    this.ReverseDocno = '';
    this.ReverseRowData = null;
  }
  // 勾選
  selectedRnos = new Set<string>();
  isAllChecked: boolean = false;
  indeterminate: boolean = false;
  isDownloading: boolean = false;
  isMerging: boolean = false; // 新增：合併按鈕狀態

  constructor(
    injector: Injector,
    private modal: NzModalService, // 新增：注入 Modal 服務
    private authService: AuthService,

  ) {
    super(injector);
  }

  private buildEmployeeOptionsStream(search$: BehaviorSubject<string>, assign: (data: Approver[]) => void) {
    const getEmployeeInfoList = (keyword: string): Observable<Approver[]> =>
      this.service
        .doGet(this.environmentConfig.authConfig.ersUrl + URLConst.QueryEmployeeInfos + `?keyword=${keyword}`, null)
        .pipe(
          catchError((err) => {
            throw err;
          }),
          map((res: any) => res?.body?.data || []),
          map((list: any[]) => list.map((item: any) => {
            return {
              emplid: item.emplid,
              name: item.name,
              nameA: item.nameA,
              display: lodashIsEmpty(lodashTrim(item.nameA)) ? item.name : item.nameA,
              deptid: item.deptid
            } as Approver;
          }))
        );

    search$
      .asObservable()
      .pipe(
        filter((keyword: string) => !lodashIsEmpty(lodashTrim(keyword)) && keyword.length >= 2),
        debounceTime(300),
        switchMap(getEmployeeInfoList)
      )
      .subscribe({
        next: (data) => {
          assign(data);
          this.isEmployeeLoading = false;
        },
        error: () => {
          this.isEmployeeLoading = false;
        }
      });
  }

  onSearchSignAccount(value: string): void {
    this.isEmployeeLoading = true;
    this.signAccountSearchChange$.next(value);
  }

  onSearchPayeeEmplid(value: string): void {
    this.isEmployeeLoading = true;
    this.payeeEmplidSearchChange$.next(value);
  }

  public compareApproverFn(o1: Approver, o2: Approver): boolean {
    return !!o1 && !!o2 && o1.emplid === o2.emplid;
  }

  ngOnInit(): void {
    this.translateCheckboxPaper();
    this.translateCheckboxByPass();
    this.getEmployeeInfo();
    // 建立兩個獨立的遠端搜尋流（避免兩個欄位互相覆蓋選項）
    this.buildEmployeeOptionsStream(this.signAccountSearchChange$, (data) => (this.signAccountOptions = data));
    this.buildEmployeeOptionsStream(this.payeeEmplidSearchChange$, (data) => (this.payeeEmplidOptions = data));

    this.screenWidth = window.innerWidth < 580 ? window.innerWidth * 0.9 + 'px' : '580px';
    // 公司別列表
    this.commonSrv.getAuthCompanys().subscribe(res => {
      this.companyList = res;
      this.isSpinning = false;
    });
    this.GetExpenseList();
    // 單據類別
    this.formTypeList = formTypeList;
    // 狀態
    this.stateList = cashcarryStatus;
    // 初始化formStateList为带多语言label的数组
    this.formStateList = statusList.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));
    // 分页开关初始化
    const savedPageSize = localStorage.getItem('accountReportPagination');
    if (savedPageSize) {
      this.pageSize = Number(savedPageSize);
      this.isPaginationEnabled = this.pageSize === 9999;
    } else {
      this.pageSize = 10;
      this.isPaginationEnabled = false;
    }

    this.infoForm = this.fb.group({
      rno: [''],
      docNo: [''],
      // 改為下拉（Approver 物件），送出時取 emplid
      payeeEmplid: [null],
      signAccount: [null],
      paymentStatus: [''],
      senarioname: [''],
      companyCode: [[]],
      startDate: [null],
      signtimeStart: [null],
      signtimeEnd: [null],
      endDate: [null],
      banks: [this.bankList],
      formType: [this.formTypeList],
      state: [this.stateList],
      paper: [[]], // 新增：纸本需求筛选
      isByPass: [[]], // 新增：是否ByPass筛选
    });

    // 入賬會計預設帶入登入人（用於查詢條件）
    const loginEmplid = this.userInfo?.emplid || this.commonSrv?.getUserInfo?.emplid;
    const loginNameA = this.userInfo?.ename || this.commonSrv?.getUserInfo?.ename;
    const loginName = this.userInfo?.name || this.commonSrv?.getUserInfo?.name;
    if (loginEmplid) {
      const me = {
        emplid: loginEmplid,
        name: loginName,
        nameA: loginNameA,
        display: lodashIsEmpty(lodashTrim(loginNameA)) ? loginName : loginNameA,
      } as Approver;
      this.signAccountOptions = [me, ...this.signAccountOptions.filter(x => x.emplid !== me.emplid)];
      this.infoForm.patchValue({ signAccount: me });
    }

    this.collapsedRows = new Array(this.QueryHeadTableData.length).fill(false);
  }
  togglePagination() {
    this.isSpinning = true; // 全页面 loading
    if (!this.isPaginationEnabled) {
      this.isPaginationEnabled = true;
      this.pageIndex = 1;
      this.pageSize = 9999;
      localStorage.setItem('accountReportPagination', '9999');
    } else {
      this.isPaginationEnabled = false;
      this.pageIndex = 1;
      this.pageSize = 10;
      localStorage.setItem('accountReportPagination', '10');
    }
    this.queryResultWithParam();
  }

    /**
     * 财务退回功能（弹框填写原因）
     */
    returnFinance1(item: any): void {
      this.ReverseRowData = item;
      this.ReturnFinance1Reason = '';
      this.ReturnFinance1Form.reset();
      this.ReturnFinance1ModalVisible = true;
    }

    /**
     * 财务退回弹窗点击确定
     */
    handleReturnFinance1ModalOk(): void {
      const reason = this.ReturnFinance1Form.get('ReturnFinance1Reason')?.value;
      if (!reason || reason.trim() === '') {
        this.message.warning(this.translate.instant('inputReverseReason'));
        return;
      }
      this.isReturnLoading = true;
      this.service.doGet(this.environmentConfig.authConfig.ersUrl + URLConst.ReturnFin1Api, { rno: this.ReverseRowData.rno, reason }).subscribe({
        next: (res) => {
          if (res && res.status === 200 && res.body != null) {
            if (res.body.status == 1) {
              this.message.success(this.translate.instant('success-returntofin1'));
              this.isReturnLoading = false;
              this.ReturnFinance1ModalVisible = false;
              this.queryResultWithParam();
            } else {
              this.message.error(res.body.message);
              this.isReturnLoading = false;
            }
          } else {
            this.isReturnLoading = false;
          }
        },
        error: (error) => {
          this.isReturnLoading = false;
          this.message.error(this.translate.instant('query-failed') || '请求失败');
        }
      });
    }

    /**
     * 财务退回弹窗点击取消
     */
    handleReturnFinance1ModalCancel(): void {
      this.ReturnFinance1ModalVisible = false;
      this.ReturnFinance1Reason = '';
      this.ReverseRowData = null;
    }
    // 财务退回弹窗表单
    ReturnFinance1Reason: string = '';
    ReturnFinance1Form = new UntypedFormGroup({
      ReturnFinance1Reason: new UntypedFormControl('')
    });
  /**
   * 查詢 Cash_Carry_Table 資料
   */
  queryResultWithParam(initial: boolean = false) {
    // Check
    if (!this.infoForm.valid) {
      Object.values(this.infoForm.controls).forEach(control => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('exist-invalid-field'));
      return;
    }
    this.isSpinning = true;
    this.btnQueryLoading = true;

    let paramValue = this.infoForm.getRawValue();

    // 保持pageSize由localStorage和分页开关控制，不在此处重置

    const signAccountEmplid = typeof paramValue.signAccount === 'string'
      ? paramValue.signAccount
      : paramValue.signAccount?.emplid;
    const payeeEmplid = typeof paramValue.payeeEmplid === 'string'
      ? paramValue.payeeEmplid
      : paramValue.payeeEmplid?.emplid;

    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        startdate: paramValue.startDate,
        enddate: paramValue.endDate,
        signtimeStart: paramValue.signtimeStart,
        signtimeEnd: paramValue.signtimeEnd,
        rno: paramValue.rno,
        docno: paramValue.docNo,
        payeeEmplid: payeeEmplid,
        identification: signAccountEmplid,
        senarioname: paramValue.senarioname,
        paymentStatus: paramValue.paymentStatus || '',
        expcode: paramValue.expcode || [],
        bank: Array.isArray(paramValue.banks)
          ? paramValue.banks.map(o => o.value || o)
          : (typeof paramValue.banks === 'string' ? [paramValue.banks] : []),
        status: Array.isArray(paramValue.state) ? paramValue.state
          .filter(o => o.checked || (typeof o === 'string' && paramValue.state.includes(o)))
          .map(o => o.value || o) : [],
        formcode: Array.isArray(paramValue.formType) ? paramValue.formType
          .filter(o => o.checked || (typeof o === 'string' && paramValue.formType.includes(o)))
          .map(o => o.value || o) : [],
        company: paramValue.companyCode == '' ? this.companyList.filter(o => o != '') : [paramValue.companyCode],
        requirespaperattachment: Array.isArray(paramValue.paper) ? paramValue.paper[0] : paramValue.paper,
        isbypass: Array.isArray(paramValue.isByPass) ? paramValue.isByPass[0] : paramValue.isByPass
      }
    }
    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.QueryAccountHeadReportAll, this.queryParam).subscribe({
      next: (res) => {
        if (res && res.status === 200 && res.body != null) {
          this.total = res.body.total;
          // 直接將回傳資料映射到 TypeScript 類型，确保为数组
          this.QueryHeadTableData = Array.isArray(res.body.data) ? res.body.data as CashHeadDto[] : [];
          // 处理每条数据的 formStatus 字段
          this.QueryHeadTableData.forEach(o => {
            o.tagStatus = o.formStatus;
            o.formStatus = o.formStatus === ERSConstants.FormStatus.Returned
              ? (o.stepName ? `${o.stepName}:${this.getStatusLabel(o.formStatus)}` : this.getStatusLabel(o.formStatus))
              : this.getStatusLabel(o.formStatus);
          });
          // 重置勾選狀態
          this.refreshCheckedStatus();
          // 批量设置 canReverseFlag
          this.setCanReverseFlags();
        }

        this.showTable = true;
        this.isSpinning = false;
        this.btnQueryLoading = false;
      },
      error: (error) => {
        console.error('查询失败:', error);
        this.message.error(this.translate.instant('query-failed') || '查询失败');
        this.isSpinning = false;
        this.btnQueryLoading = false;
      }
    });
  }
  // Cash_Carry_Table Page
  pageIndexChange(value) {
    this.pageIndex = value;
    this.isSpinning = true; // 全页面 loading
    this.queryResultWithParam();
  }
  // Cash_Carry_Table Page
  pageSizeChange(value) {
    this.pageSize = value;
    this.isSpinning = true; // 全页面 loading
    if (this.pageSize !== 9999) {
      this.isPaginationEnabled = false;
      localStorage.setItem('accountReportPagination', value.toString());
    }
    this.queryResultWithParam();
  }
  // 更新選擇集合
  updateCheckedSet(rno: string, checked: boolean): void {
    if (checked) {
      this.selectedRnos.add(rno);
    } else {
      this.selectedRnos.delete(rno);
    }
  }

  // 获取状态多语言label
  getStatusLabel(status: string): string {
    const found = this.formStateList.find(s => s.value === status);
    return found ? found.label : status;
  }
  /**
   * 單選處理：根據 CarryNo 一起勾選所有相同 CarryNo 的項目
   */
  onItemChecked(data: CashHeadDto, checked: boolean): void {
    const clickedCarryNo = data.carryNo;
    // 找出所有相同 CarryNo 的項目
    const itemsWithSameCarryNo = this.QueryHeadTableData.filter((item: CashHeadDto) =>
      item.carryNo === clickedCarryNo
    );
    // 將所有相同 CarryNo 的項目的 Rno 加入或移除 selectedRnos
    itemsWithSameCarryNo.forEach(item => {
      this.updateCheckedSet(item.rno, checked);
    });
    // 刷新全選狀態
    this.refreshCheckedStatus();
  }
  /**
   * 刷新全選狀態
   */
  refreshCheckedStatus(): void {
    if (!this.QueryHeadTableData || this.QueryHeadTableData.length === 0) {
      this.isAllChecked = false;
      this.indeterminate = false;
      return;
    }
    // 計算已選中的數量
    const selectedCount = this.QueryHeadTableData.filter(item =>
      this.selectedRnos.has(item.rno)
    ).length;

    const totalCount = this.QueryHeadTableData.length;
    // 檢查是否所有項目都被選中
    this.isAllChecked = selectedCount === totalCount && totalCount > 0;
    // 檢查是否有部分項目被選中（半選狀態）
    this.indeterminate = selectedCount > 0 && selectedCount < totalCount;
  }
  /**
   * 全選處理
   */
  onAllChecked(checked: boolean): void {
    if (!this.QueryHeadTableData || this.QueryHeadTableData.length === 0) {
      return;
    }
    // 根據 checked 狀態更新
    this.QueryHeadTableData.forEach(item => {
      this.updateCheckedSet(item.rno, checked);
    });
    // 更新全選狀態
    this.isAllChecked = checked;
    this.indeterminate = false;
  }
  // 檢查勾選中（rno）
  isItemChecked(data: CashHeadDto): boolean {
    return this.selectedRnos.has(data.rno);
  }
  // 頁面數據變化時刷新狀態
  onCurrentPageDataChange(data: CashHeadDto[]): void {
    this.QueryHeadTableData = data;
    this.refreshCheckedStatus();
  }
  // 切换折叠状态
  toggleCollapse(rowId: string | number): void {
    this.collapsedRows[rowId] = !this.collapsedRows[rowId];
  }
  /**
   * 獲取選中項目的唯一 carryNo 列表
   */


  /**
   * 批量下載入賬清單
   */
  downloadSelectedFiles(allPage: string): void {
this.isDownloading = true;
this.service.Download(
  this.environmentConfig.authConfig.ersUrl + URLConst.DownloadAccountList + '?allPage=' + allPage,
  this.queryParam,
  'AccountReport.xlsx'
    );
    // 若 Download 为同步方法，loading 只能短暂显示
    setTimeout(() => {
      this.isDownloading = false;
    }, 10000); // 可根据实际情况调整时间
  }
  /**
   * 下載單個入賬清單
   */
  /**
   * 下載指定的入賬清單
   */
  /**
   * 跳轉至原單據頁面
   */
  skipToForm(item: CashHeadDto): void {
    // 構建加密後的 rno 數據
    const data = {
      rno: this.crypto.encrypt(item.rno)
    };
    // 動態確定目標頁面路徑
    const target = item.apid.toLowerCase();
    // 導航到對應的單據頁面
    this.router.navigate([`ers/${target}`], {
      queryParams: {
        data: JSON.stringify(data),
        preUrl: 'account-report'
      }
    });
  }
  /**
   * 在新分頁開啟原單據頁面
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
   * 檢查選中的項目中是否有 Posting 狀態
   */
  hasPostingStatus(): boolean {
    const selectedItems = this.QueryHeadTableData.filter(item =>
      this.selectedRnos.has(item.rno)
    );

    return selectedItems.some(item =>
      item.postStatus && item.postStatus.toLowerCase() === 'posting'
    );
  }

    //根据公司别得到不同的银行
  companyCategoryChange(companyCode: string) {
    // 清空当前银行列表
    this.bankList = [];
    // 重置银行表单控件的值
    this.infoForm.patchValue({ banks: null });

    if (companyCode) {
      this.getBankList(companyCode);
    }
  }
    /**
   * 獲取銀行列表
   */
    getBankList(companyCode: string) {
      // 如果沒有選擇公司，直接返回
      if (!companyCode) {
        return;
      }
      // 從listForm獲取
      this.service.doGet(
        URLConst.GetBankList +
        `?company=${companyCode}`,
        null
      ).subscribe((res) => {
        if (res && res.status === 200) {
          this.bankList = res.body.data;
        } else {
          this.message.error(res.message, { nzDuration: 6000 });
        }
        this.isSpinning = false;
      });
    }

  /**
   * 獲取選中的項目
   */
  getSelectedItems(): CashHeadDto[] {
    return this.QueryHeadTableData.filter(item =>
      this.selectedRnos.has(item.rno)
    );
  }

  /**
   * 合併單據
   */
  mergeAccounts(): void {
    const selectedItems = this.getSelectedItems();

    // 檢查是否有選中項目
    if (selectedItems.length === 0) {
      this.message.warning(this.translate.instant('please-select-data-first'));
      return;
    }
    // 檢查是否至少選中兩筆
    if (selectedItems.length < 2) {
      this.message.warning(this.translate.instant('merge-at-least-two'));
      return;
    }
    // 檢查是否有 Posting 狀態
    if (this.hasPostingStatus()) {
      this.message.error(this.translate.instant('cannot-merge-posting'));
      return;
    }
    // 確認對話框
    this.modal.confirm({
      nzTitle: this.translate.instant('confirm'),
      nzContent:
        `${this.translate.instant('confirm-merge-accounts')} ${selectedItems.length} ${this.translate.instant('itemData')}？<br/>` +
        `${this.translate.instant('merge-warning')}`,
      nzOnOk: () => this.executeMerge(selectedItems)
    });
  }

  /**
   * 报销费用類型
   */
  GetExpenseList() {
    this.expensecodeList = [];
    this.service.doGet(URLConst.GetExpenseList, null).subscribe((res) => {
      if (res && res.status === 200) {
        this.expensecodeList = res.body.data;
      }
      else { this.message.error(res.message); }
      this.isSpinning = false;
    });
  }
  /**
   * 執行合併操作
   */
  executeMerge(selectedItems: CashHeadDto[]): void {
    this.isMerging = true;

    // 取得所有選中的 rno
    const rnoList = selectedItems.map(item => item.rno);

    // 構建請求參數
    const mergeParam = {
      rnoList: rnoList,
      userId: this.userInfo?.emplid
    };

    // 呼叫 API 進行合併
    this.service.Post(
      this.environmentConfig.authConfig.ersUrl + URLConst.UpdateAccountList,
      mergeParam
    ).subscribe({
      next: (res) => {
        this.isMerging = false;

        if (res && res.status === 200 && res.body != null) {
          if (res.body.status === 1) {
            this.message.success(
              this.translate.instant('merge-success'),
              { nzDuration: 5000 }
            );
            // 清空選擇並重新查詢
            this.selectedRnos.clear();
            this.queryResultWithParam();
          } else {
            this.message.error(res.body.message, { nzDuration: 6000 });
          }
        }
      },
      error: (err) => {
        this.isMerging = false;
        this.message.error(
          this.translate.instant('merge-failed'),
          { nzDuration: 6000 }
        );
      }
    });
  }

  /**
   * 檢查合併按鈕是否應該禁用
   */
  isMergeDisabled(): boolean {
    const selectedItems = this.getSelectedItems();
    return selectedItems.length < 2 || this.hasPostingStatus();
  }

  /**
   * 獲取合併按鈕的提示文字
   */
  getMergeTooltip(): string {
    const selectedItems = this.getSelectedItems();

    if (selectedItems.length === 0) {
      return this.translate.instant('please-select-data-first');
    }

    if (selectedItems.length < 2) {
      return this.translate.instant('merge-at-least-two');
    }

    if (this.hasPostingStatus()) {
      return this.translate.instant('cannot-merge-posting');
    }

    return this.translate.instant('click-to-merge');
  }

   /**
   * 回转单据
  */
  ReverseRow(item: any, reason: string): void {
    this.isReverseLoading = true;
    this.isSpinning = true;

    // 只传rno和reason，不传detail
    const payload = {
    data: {
        Rno: item.rno,
        Reference: item.reference,
        PostStatus: ERSConstants.PostStatus.Reversing,
        ReverseReason:  this.translate.instant('ReverseReason') + ": " + reason
      }
    };
    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.UpdateCashCarryStatus, payload).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('success-to-reverse'));
          this.queryResultWithParam();
        } else {
          this.message.error(res.body.message);
        }
      }
      this.isReverseLoading = false;
      this.isSpinning = false;
    });
  }
     /**
   * 回转单据
  */
  updateDocnoRow(item: any, ReverseDocno: string): void {
    this.updateDocnoLoading = true;
    this.isSpinning = true;

    // 只传rno和reason，不传detail
    const payload = {
    data: {
        Rno: item.rno,
        Reference: item.reference,
        PostStatus: ERSConstants.PostStatus.ApprovedReversed,
        ReverseDocno:  ReverseDocno
      }
    };
    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.UpdateReverseDocno, payload).subscribe((res) => {
      console.log("res", res);
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('success-to-update-docno'));
          this.queryResultWithParam();
        } else {
          this.message.error(res.body.message);
        }
      }
      this.updateDocnoLoading = false;
      this.isSpinning = false;
    });
  }
}
