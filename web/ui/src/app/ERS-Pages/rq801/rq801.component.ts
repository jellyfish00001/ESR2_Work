import { Component, OnDestroy, OnInit, Injector, Input, Output, EventEmitter, ChangeDetectorRef, ViewChild } from '@angular/core';
import { UntypedFormGroup, Validators } from '@angular/forms';
import { URLConst } from 'src/app/shared/const/url.const';
import { SafeResourceUrl } from '@angular/platform-browser';
import { NzModalService } from 'ng-zorro-antd/modal';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, UploadFilter } from 'ng-zorro-antd/upload';
import { Observable, Observer, firstValueFrom } from 'rxjs';
import { NavigationEnd } from '@angular/router';
import { ExcelTableColumn } from './classes/table-column';
import { Cash5ExcelDto } from './classes/data-item';
import { ERSConstants } from "src/app/common/constant";
import { BDcompanyCategory } from 'src/app/shared/classes/data-item'
import { BaseComponent } from '../base.component';
import { AuthService } from 'src/app/shared/service/auth.service';
import Decimal from 'decimal.js';
import { FormatService } from 'src/app/shared/service/format.service';
import { SignPreviewList } from '../_components/sign-preview/classes/data-item';
import { SignPreviewTemplateComponent } from '../_components/sign-preview/sign-preview.component';
@Component({
  standalone: false,
  selector: 'app-rq801',
  templateUrl: './rq801.component.html',
  styleUrls: ['./rq801.component.scss']
})
export class RQ801Component extends BaseComponent implements OnInit, OnDestroy {
  @ViewChild('signPreviewComp') signPreviewComp!: SignPreviewTemplateComponent;
  /**
   * 子元件 input
   * auditMode ? 'rq804 不可編輯' : 'rq801 可編輯'
   */
  @Input() auditMode: boolean = false;
  @Input() finUser: boolean = false;
  /**
   * 付款方式下拉選單取得策略
   * - filtered：維持 rq801 原本的過濾規則（現金/角色/區域）
   * - all：不過濾，直接取得全部付款方式（給 rq804 簽核顯示用）
   */
  @Input() paymentWayListMode: 'filtered' | 'all' = 'filtered';
  /**
   * 子元件 output
   */
  @Output() editRowEvent = new EventEmitter<number>();
  /**
   * 子组件触发 editRow，通知父组件
   */
  triggerEditRow(rowId: number): void {
    this.editRowEvent.emit(rowId);
  }

  navigationSubscription;
  private authService: AuthService;
  private formatService: FormatService;
  constructor(
    protected injector: Injector,
    private modal: NzModalService,
    private cd: ChangeDetectorRef) {
    super(injector);
    this.authService = this.injector.get(AuthService);
    this.formatService = this.injector.get(FormatService);
    this.navigationSubscription = this.router.events.subscribe((event: any) => {
      if (event instanceof NavigationEnd) {
        this.dataInitial();
      }
    });
  }

  // 基本配置
  screenWidth: any;
  preUrl: string;
  isSpinning = false;
  isFirstLoading: boolean = true;
  addloading: boolean = false;
  isQueryLoading: boolean = false;
  isSaveLoading: boolean = false;
  canSave: boolean = true;
  rnoStatus: boolean = false;

  // 判斷欄位是否可編輯
  isAuditMode: boolean = false;
  // 判斷是否為會計人員
  isFinUser: boolean;
  // 報銷幣別 model
  currencySelectionModel: boolean;
  // 報銷幣別 (true 台幣 false 外幣)
  currencySelection: boolean = true;
  // 申請人表頭
  headForm: UntypedFormGroup;
  // 報銷 Table
  excelColumn = ExcelTableColumn;
  excelData: Cash5ExcelDto[] = [];
  /** 報銷描述明細表格分頁 */
  excelTablePageIndex = 1;
  excelTablePageSize = 50;
  isExcelPaginationEnabled = false;
  private static readonly EXCEL_PAGINATION_STORAGE_KEY = 'rq801ExcelPagination';
  // 存取附件 List
  attachmentList: NzUploadFile[] = [];
  attachfileData: any[] = [];
  totalAttachList = []; // 待確認
  requiresattachment: boolean = false;  // 是否需要附件
  requiresinvoice: boolean = false; // 是否需要發票
  requirespaperattachment: boolean = false; // 是否需要紙本附件
  fileCategory = ''; // 佐證文件格式
  fileRequstTips: any[] = []; // 佐證文件提示文字
  // 上傳
  batchUploadModal: boolean = false;
  batchUploadList: NzUploadFile[] = [];
  // PDF & 圖檔
  drawerVisible: boolean = false;
  frameSrc: SafeResourceUrl;
  previewVisible = false;
  previewImage: string | undefined = ''; //預覽檔案
  // 公司別
  companyList = [] as BDcompanyCategory[];
  selectedCompanySap: string = '';
  selectedArea: string = '';
  // 廠商
  vendorList: any[] = [];
  selectedVendor: string = '';
  // Project Code
  projectCodeList: any[] = [];
  // 報銷類型
  reimbursementList: any[] = [];
  // 付款方式
  paymentList: any[] = [];
  authCashReceiver: boolean = false;
  //費用類別
  bdexpensesenarioList: any[] = [];
  /** 費用類別主檔（依 area 解析 expname） */
  expensecodeList: any[] = [];
  // 幣別
  currency: string = '';
  basecurr: string = '';
  rate: number;
  unCheckBankCompanyLs: string[] = [];
  isReturned: boolean = false;
  cuser: string = ''
  /** 簽核流程預覽 modal */
  signPreviewModal: boolean = false;
  signPreviewList: SignPreviewList[] = [];
  //报销情景提示
  attachmentnoticeList: string[] = [];

  async ngOnInit() {
    this.isSpinning = true;
    this.isFirstLoading = false;
    this.excelColumn = ExcelTableColumn;
    this.excelData = []
    this.initExcelTablePaginationFromStorage();
    this.isAuditMode = this.auditMode;
    this.isFinUser = this.finUser;
    this.screenWidth = window.innerWidth < 580 ? window.innerWidth * 0.9 + 'px' : '580px';

    // 申請人基本資料
    this.getEmployeeInfo();
    this.authService.CheckPermissionByRole([ERSConstants.AuthRole.CashReceiver]).subscribe(hasPermission => {
      this.authCashReceiver = hasPermission;
    });

    this.headForm = this.fb.group({
      rno: [{ value: null, disabled: true }],
      applicantEmplid: [{ value: null, disabled: true }],
      applicantName: [{ value: null, disabled: true }],
      applicantDept: [{ value: null, disabled: true }],
      applicantExt: [{ value: null, disabled: true }],
      companyCode: [{ value: null, disabled: this.isAuditMode }, Validators.required],
      expensetype: [{ value: null, disabled: this.isAuditMode }, Validators.required],
      paymentWay: [{ value: 'T', disabled: this.isAuditMode }, Validators.required],
      requestAmount: [{ value: null, disabled: this.isAuditMode }, Validators.required],
      vendor: [{ value: null, disabled: this.isAuditMode }],
      paymentdate: [{ value: null, disabled: this.isAuditMode }],
      applicationReason: [{ value: null, disabled: this.isAuditMode }],
      baseamt: [null],
      actualReimbursementAmount: [null],
      status: [{ value: null, disabled: true }],
      expenseProject: [{ value: null, disabled: this.isAuditMode }]
    });
    let unCheckBankCompany = await this.commonSrv.getNoNeedCheckBankCompany();
    this.unCheckBankCompanyLs = unCheckBankCompany?.body?.data?.split(',') || [];
    // 監聽報銷類型的變化（選週轉金且可編輯時預設現金，否則預設匯款；有 rno 則不覆寫）
    this.headForm.get('expensetype').valueChanges.subscribe(value => {
      this.updateValidators(value);
      if (this.headForm?.controls?.rno?.value) return;
      if (value === ERSConstants.Expensetype.workingCapital && this.authCashReceiver) {
        this.headForm.controls.paymentWay.setValue('8');
      } else if (value) {
        this.headForm.controls.paymentWay.setValue('T');
      }
    });

    this.updateValidators(this.headForm.get('expensetype').value);
    this.getVendorData();
    this.getExpenseCodeList();

    // 抓取單據預設資料 (有 rno 才抓) 沒有就是新增單據
    this.getRnoInfo().subscribe((res) => {
      if (res) {
        this.assembleFromData(res);
      }
      else {
        this.getApplicant();
        this.getCompanyData(this.userInfo.emplid);
        setTimeout(() => {
          if (this.isAuditMode) {
            this.currencySelectionModel = false;
          }
          else {
            this.currencySelectionModel = true;
          }
        }, 100);
      }
    });

    // companyCode 變更時，重置相依欄位並更新區域
    this.headForm.controls.companyCode.valueChanges.subscribe((value) => {
      if (!!value && this.headForm.controls.companyCode.enabled) {
        const companyData = this.companyList.find(x => x.companyCategory === value)
        this.selectedArea = companyData?.area || '';
        this.selectedCompanySap = companyData?.companySap || '';
        this.basecurr = companyData?.baseCurrency;
        if (!this.currency) {
          this.currency = companyData?.baseCurrency;
        }
        this.updateSelectedArea();
        this.getPaymentList();
      }
    });

    this.commonSrv.getDataDictionaryTypeList(ERSConstants.DataDictionary.reimbursement).subscribe(
      (data) => {
        this.reimbursementList = data;
      }
    );

    this.isSpinning = false
  }

  /** 從 localStorage 還原報銷描述明細表格分頁設定 */
  private initExcelTablePaginationFromStorage(): void {
    const key = RQ801Component.EXCEL_PAGINATION_STORAGE_KEY;
    this.isExcelPaginationEnabled = localStorage.getItem(key) === '9999';
    const saved = localStorage.getItem(key);
    if (saved) {
      const n = Number(saved);
      this.excelTablePageSize = Number.isFinite(n) && n > 0 ? n : 50;
    } else {
      this.excelTablePageSize = 50;
    }
    if (this.isExcelPaginationEnabled) {
      this.excelTablePageSize = 9999;
    }
    this.excelTablePageIndex = 1;
  }
  /**
   * 報銷描述明細表格分頁索引變更
   */
  onExcelTablePageIndexChange(value: number): void {
    this.excelTablePageIndex = value;
  }
  /**
   * 報銷描述明細表格分頁大小變更
   */
  onExcelTablePageSizeChange(value: number): void {
    this.excelTablePageSize = value;
    this.excelTablePageIndex = 1;
    if (this.excelTablePageSize !== 9999) {
      this.isExcelPaginationEnabled = false;
      localStorage.setItem(RQ801Component.EXCEL_PAGINATION_STORAGE_KEY, value.toString());
    }
  }
  /**
   * 報銷描述明細表格分頁開關
   */
  toggleExcelTablePagination(): void {
    const key = RQ801Component.EXCEL_PAGINATION_STORAGE_KEY;
    if (!this.isExcelPaginationEnabled) {
      this.isExcelPaginationEnabled = true;
      this.excelTablePageIndex = 1;
      this.excelTablePageSize = 9999;
      localStorage.setItem(key, '9999');
    } else {
      this.isExcelPaginationEnabled = false;
      this.excelTablePageIndex = 1;
      this.excelTablePageSize = 50;
      localStorage.setItem(key, '50');
    }
  }

  // 初始資料
  async assembleFromData(value): Promise<void> {
    this.isSpinning = true;
    let headData = value.head;
    let listData = value.detail;
    let amountData = value.amount;
    this.attachmentList = value.file;
    this.currencySelection = true; // 預設都是台幣

    if (headData != null && this.headForm.controls) {
      this.getCompanyData(headData.cuser,headData.company);
      if (!['temporary', 'rejected', 'canceled'].includes(headData.status)) {
        this.canSave = false;
      }
      if (headData.status == 'returned') {
        this.isReturned = true;
        this.headForm.controls.status.setValue(headData.status);
      }

      switch (headData.status) {
        case 'returned':
        case 'invited':
          this.rnoStatus = true;
          break;
        default:
          this.rnoStatus = false
          break;
      }

      this.rno = headData.rno;
      this.headForm.controls.applicantEmplid.setValue(headData.cuser); //申请人
      this.headForm.controls.applicantName.setValue(headData.cname); //申请人姓名
      this.headForm.controls.applicantDept.setValue(headData.deptid); //申请人部门
      this.headForm.controls.applicantExt.setValue(headData.ext); //申请人分机
      this.headForm.controls.companyCode.setValue(headData.company);
      this.headForm.controls.rno.setValue(headData.rno || '');
      this.headForm.controls.expensetype.setValue(headData.expensetype || '');
      this.headForm.controls.paymentWay.setValue(headData.paymentway || 'T');
      this.headForm.controls.requestAmount.setValue(headData.requestAmount || '');
      this.headForm.controls.expenseProject.setValue(headData.dtype || '');
      this.headForm.controls.applicationReason.setValue(headData.applicationReason || '');

      this.selectedCompanySap = headData?.companysap;
      this.cuser = headData.cuser;
      if (headData.expensetype === "vendor") {
        this.headForm.controls.vendor.setValue(headData.vendor || '');
        this.headForm.controls.paymentdate.setValue(headData.paymentdate || '');
      }
    } else {
      console.error('头部数据或表单控制项未正确初始化。');
      return;
    }
    // 表格数据
    if (listData != null) {
      const mappedDataPromises = listData.map(async (item, index) => {
        const projectCode = item.pjcodeDto?.code || '';
        const projectDesc = item.pjcodeDto?.description || '';

        return {
          rno: item.rno,
          seq: item.seq, // 如果資料庫有 seq 就使用，否則依序排序
          senarioid: item.senarioid,
          senarioname: item.senarioname,
          expname: this.resolveExpname(item),
          deptid: item.deptid,
          agentemplid: "",
          unifycode: item.unifycode,
          summary: item.summary,
          requestrno: item.requestrno,
          invoice: item.invoice,
          rdate: item.rdate,
          pretaxamount: item.pretaxamount,
          importtax: item.importtax,
          taxexpense: item.taxexpense,
          amount1: item.amount1,
          taxbaseamount: item.taxbaseamount,
          tradePromotionFee: item.tradePromotionFee,
          expcode: item.expcode,
          acctcode: item.acctcode,
          disabled: false,
          currency: item.currency,
          rate: item.rate,
          assignment: item.assignment,
          projectcode: projectCode,
          projectcodeDisplay: projectCode && projectDesc ? `${projectCode}-${projectDesc}` : '',
          baseamt: item.baseamt,
          basecurr: item.basecurr,
        };
      });
      this.rate = listData[0]?.rate;
      this.excelData = await Promise.all(mappedDataPromises);
      // 重新編排 seq 順序
      this.commonSrv.reorderSeq('seq', this.excelData);
      // 私車公用/交通車 付款方式為匯款
      const company = headData.company || '';
      if (this.excelData.some((item: any) => (item.expcode === 'EXP38' && company === 'WHQ') || (item.expcode === 'EXP24' && company === 'WIH'))) {
        this.headForm.controls.paymentWay.setValue('T');
      }
    } else {
      this.excelData = []
    }
    // 金額
    if (amountData != null) {
      this.basecurr = amountData?.currency;
      this.currency = amountData?.forex;

      this.headForm.controls.baseamt?.setValue(amountData?.forexamount);
      this.headForm.controls.actualReimbursementAmount?.setValue(amountData?.amount);
    }
    // 幣別不同 = 外幣
    if (this.currency != this.basecurr) {
      this.currencySelection = false;
    }
    // 附件資料
    this.attachmentList.map(async (o) => {
      o.uid = o.item.toString(),
        o.name = o.filename,
        o.status = 'done',
        o.url = this.commonSrv.changeDomain(o.url),
        o.type = o.filetype,
        o.originFileObj = await this.commonSrv.getFileData(o.url, o.filename, o.type);
    });

    this.GetSenarioByCode();
    this.projectCodeList = [];
    this.getPaymentList();
    this.isSpinning = false;
  }
  /**
   * 付款方式是否可編輯：僅當報銷類型為「週轉金」且登入者擁有 CashReceiver 角色時可編輯
   */
  get isPaymentWayEditable(): boolean {
    // rq804 是簽核唯讀畫面(auditMode=true)，無論角色，付款方式都不應可操作
    return this.authCashReceiver && !this.rnoStatus;
  }
  /**
   * 取得付款方式下拉選單
   */
  getPaymentList(): void {
    const queryParam = {
      pageIndex: 1,
      pageSize: 100,
      data: { category: 'payment_method' },
    };
    this.service.Post(
      this.environmentConfig.authConfig.ersUrl + URLConst.QueryDataDictionary,
      queryParam
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.paymentList = res.body.data || [];
        if (!this.headForm?.controls?.rno?.value) {
          this.headForm.controls.paymentWay.setValue('T');
        }
        if (this.paymentWayListMode === 'filtered' &&
          !this.authCashReceiver &&
          this.selectedArea !== ERSConstants.Area.MX &&
          this.selectedArea !== ERSConstants.Area.US) {
          this.paymentList = this.paymentList.filter(o => o.value !== '8');
          this.headForm.controls.paymentWay.setValue('T');
        }
      }
    });
  }
  // 更新驗證器
  updateValidators(expensetype: string) {
    const vendorControl = this.headForm.get('vendor');  //廠商
    const paymentDateControl = this.headForm.get('paymentdate'); //付款日期

    if (expensetype === 'vendor') {
      // 當 expensetype 為 '2' 時，添加必填驗證
      vendorControl.setValidators([Validators.required]);
      paymentDateControl.setValidators([Validators.required]);
    } else {
      // 當 expensetype 不為 '2' 時，移除驗證並清空值
      vendorControl.setValidators(null);
      paymentDateControl.setValidators(null);
      vendorControl.setValue(null);
      paymentDateControl.setValue(null);
    }

    // 更新控制項的驗證狀態
    vendorControl.updateValueAndValidity();
    paymentDateControl.updateValueAndValidity();
  }
  // 銷毀
  ngOnDestroy(): void {
    if (this.navigationSubscription) {
      this.navigationSubscription.unsubscribe();
    }
  }
  // 取得專案代碼
  getProjectCode(value): Promise<void> {
    return new Promise((resolve, reject) => {

      if (!this.headForm.controls.companyCode.value) {
        this.errorMessage('Please choose company first!');
        return;
      }

      if (value && value.length > 0) {
        const params = {
          code: value,
          company: this.headForm.controls.companyCode.value
        };

        this.service.doGet(this.environmentConfig.authConfig.ersUrl + URLConst.GetProjectCode, params).subscribe({
          next: (res) => {
            if (res && res.status === 200) {
              this.projectCodeList = res.body.map(item => `${item.code}-${item.description}`);
              resolve();
            } else {
              this.errorMessage('Error fetching project codes');
            }
          },
          error: (err) => {
            this.errorMessage('Error making API call:', err);
          }
        });
      } else {
        this.projectCodeList = [];
        resolve();
      }
    });
  }
  // 更新 exceldata 中的 projectcode
  updateProjectCode(rowData: any, selectedValue: any): void {
    rowData.projectcodeDisplay = selectedValue.nzValue;
    rowData.projectcode = selectedValue.nzValue.split('-')[0];
  }
  // 初始申請用
  getApplicant() {
    this.headForm.controls.applicantEmplid.setValue(this.userInfo?.emplid); //申请人
    this.headForm.controls.applicantName.setValue(this.userInfo?.cname); //申请人姓名
    this.headForm.controls.applicantDept.setValue(this.userInfo?.deptid); //申请人部门
    this.headForm.controls.applicantExt.setValue(this.userInfo?.phone); //申请人分机
  }
  // 取得公司資料
  getCompanyData(userid: string, company : string = '') {
    this.commonSrv.getCompanyList(userid).subscribe({
      next: (data) => {
        this.companyList = (data || []) as BDcompanyCategory[];
        if (this.companyList.length > 0) {
          this.companyList.sort((a, b) => (a.primary === b.primary ? 0 : a.primary ? -1 : 1));
          if (this.companyList[0].primary && !this.headForm.controls.rno.value) {
            this.headForm.controls.companyCode.setValue(this.companyList[0].companyCategory);
          }
          const primary = this.companyList.find(c => c.primary) || this.companyList[0];

          if(company)
          {
            this.headForm.controls.companyCode.setValue(company);
          } else {
            this.headForm.controls.companyCode.setValue(primary.companyCategory);
          }
          this.selectedArea = primary.area;
          this.selectedCompanySap = primary.companySap;
          this.basecurr = primary.baseCurrency;
          if (!this.currency) {
            this.currency = primary.baseCurrency;
          }
          this.getPaymentList();
        }
      },
      error: (err) => {
        this.message.error(err.message ?? this.translate.instant('server-error'), {
          nzDuration: 6000,
        });
      },
    });
  }
  // 取得廠商資料
  getVendorData() {
    if (this.vendorList.length == 0) {
      this.service.doGet(URLConst.GetAllVendors, null).subscribe((res) => {
        if (res && res.status === 200) {
          this.vendorList = res.body.data?.map(o => { return { unifyCode: o.unifyCode, vendorName: o.venderName, vendorCode: o.venderCode } });
        }
        else { this.message.error(res.message); }
      });
    }
  }
  // 更新選中的廠商
  updateSelectedVendor() {
    this.selectedVendor = '';
    if (this.headForm.controls.vendor.value) {
      this.vendorList.forEach((o) => {
        if (o.VendorCode == this.headForm.controls.vendor.value) {
          this.selectedVendor = o.VendorCode;
          return;
        }
      });
    }
  }
  /**
   * 幣別選擇框 確認
   */
  handleOk(): void {
    this.currencySelectionModel = false;
  }
  /**
   * 幣別選擇框 取消
   */
  handleCancel(): void {
    this.currencySelectionModel = false;
  }
  /**
   * 更新选中的公司和区域
   */
  updateSelectedArea() {
    this.selectedArea = '';
    if (this.headForm.controls.companyCode.value) {
      this.companyList.forEach((o) => {
        if (o.companyCategory == this.headForm.controls.companyCode.value) {
          this.selectedArea = o.area;
          return;
        }
      });
    }
  }
  // 上傳檔案
  uploadFile() {
    if (this.checkInput()) {
      this.batchUploadList = [];
      this.batchUploadModal = true;
    }
  }
  // 檢查輸入
  checkInput(): boolean {
    if (!this.headForm.controls.companyCode.value) {
      this.errorMessage('tips.select-company-first');
      return false;
    }

    if (!this.headForm.controls.expensetype.value) {
      this.errorMessage('NeedReimbursementType');
      return false;
    }

    if (this.headForm.controls.expensetype.value == 2) {
      if (!this.headForm.controls.vendor.value) {
        this.errorMessage('NeedVandor');
        return false;
      }
      if (!this.headForm.controls.paymentdate.value) {
        this.errorMessage('NeedRDate');
        return false;
      }
    }

    if (!this.headForm.controls.requestAmount.value) {
      this.errorMessage('NeedPayment');
      return false
    }

    return true;
  }
  // 上傳檔案過濾器
  filters: UploadFilter[] = [
    {
      name: 'type',
      fn: (fileList: NzUploadFile[]) => {
        const filterFiles = fileList.filter(w =>
          ~['application/vnd.ms-excel'].indexOf(w.type) ||
          ~['application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'].indexOf(w.type));
        if (filterFiles.length !== fileList.length) {
          this.message.error(this.translate.instant('file-format-erro-excel'));
          return filterFiles;
        }
        return fileList;
      }
    }
  ];
  // 預覽檔案
  handlePreview = async (file: NzUploadFile): Promise<void> => {
    if (file.type.indexOf('image') !== -1) {
      if (!file.preview && file.url == '...') {
        file.preview = await this.commonSrv.getPicBase64(file.originFileObj!);
      }
      this.previewImage = file.url == '...' ? file.preview : file.url;
      this.previewVisible = true;
    } else if (file.type.indexOf('application/pdf') !== -1) {
      file.safeUrl = this.commonSrv.getFileUrl(file.originFileObj);
      this.frameSrc = file.safeUrl;
      this.drawerVisible = true;
    } else {
      const objectUrl = URL.createObjectURL(file.originFileObj);
      const a = document.createElement('a');
      document.body.appendChild(a);
      a.setAttribute('style', 'display:none');
      a.setAttribute('href', objectUrl);
      a.setAttribute('download', file.name);
      a.click();
      URL.revokeObjectURL(objectUrl);
    }
  };
  // 上傳檔案前檢查（不阻擋重複檔名，允許大量上傳同名檔案）
  beforeUpload = (file: NzUploadFile, _fileList: NzUploadFile[]): Observable<boolean> => {
    return new Observable((observer: Observer<boolean>) => {

      observer.next(true);
      observer.complete();
    });
  };
  // 上傳檔案圖示
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
  };
  // 上傳檔案變化
  handleFileChange(info: NzUploadChangeParam): void {   // 批量上传
    let fileList = [...info.fileList];
    fileList = fileList.map(file => {
      file.status = "done";
      file.url = !file.url ? '...' : file.url;
      return file;
    });
    this.batchUploadList = fileList;
  }
  // 上傳檔案變化
  handleChange(info: NzUploadChangeParam): void {
    let fileList = [...info.fileList];
    fileList = fileList.map((file) => {
      file.status = 'done';
      if (!file.url) file.url = '...';
      return file;
    });
    this.attachmentList = fileList;
  }
  // Excel 上傳檢測資料
  async handleBatchUpload() {
    if (this.batchUploadList.length === 0) {
      this.message.warning(this.translate.instant('upload-attachment-required'));
      return;
    }
    this.addloading = true;
    const formData = new FormData();
    let forextotalBaseAmt = 0;

    this.batchUploadList.forEach((file: any) => {
      formData.append('excelFile', file.originFileObj);
      formData.append('company', this.headForm.controls.companyCode.value);
      formData.append('totalAmount', this.headForm.controls.requestAmount.value);
      formData.append('userId', this.headForm.controls.applicantEmplid.value);
      formData.append('currency', this.basecurr);
      formData.append('currencySelection', this.currencySelection.toString());
    });
    //上傳廠商與總務報銷Excel
    const res = await firstValueFrom(this.service.Post(URLConst.BatchUploadCash5Excel, formData));
    if (res && res.status === 200 && res.body != null) {
      if (res.body.status == 1) {
        // Excel 上傳為覆蓋：先清空再以本次上傳結果為明細
        this.excelData = [];
        this.excelData = res.body.data?.map((o, index) => ({
          ...o,
          disabled: false,
          projectcode: o.pjcode,
          projectcodeDisplay: o.pjcode && o.pjDescription ? `${o.pjcode}-${o.pjDescription}` : o.pjcode || '',
          expname: this.resolveExpname(o),
          seq: index + 1 // 依照明細數量依序排序 seq
        })) ?? [];
        //选NTD时检查金额栏位是否都为整数
        if (this.currencySelection && this.excelData.some(item => !Number.isInteger(Number(item.amount1)) || !Number.isInteger(Number(item.taxexpense)) || !Number.isInteger(Number(item.tradePromotionFee)) || !Number.isInteger(Number(item.importtax)) || !Number.isInteger(Number(item.taxbaseamount)))) {
          this.message.error(this.translate.instant('PleaseTypeInteger'));
          this.addloading = false;
          return;
        }

        // 是否需要附件
        this.requiresattachment = this.excelData.some(item => item.requiresattachment === true);
        // 是否需要發票
        this.requiresinvoice = this.excelData.some(item => item.requiresinvoice === true);
        // 是否需要紙本附件
        this.requirespaperattachment = this.excelData.some(item => item.requirespaperattachment === true);
        // 抓第一筆 外幣幣別
        this.basecurr = this.excelData[0].basecurr;  // 本位幣
        this.currency = this.excelData[0].currency;  // 外幣
        // 申請金額加總後 = 實際金額
        let totalBaseAmt = this.excelData
          .reduce((sum, item) => sum + (Number(item.amount1) || 0), 0);

        // 外幣金額加總
        forextotalBaseAmt = Number(
          this.excelData
            .reduce((sum, item) => sum + (Number(item.baseamt) || 0), 0)
            .toFixed(2)
        );
        //TW的按鈕要顯示上傳其他佐證類型
        this.fileCategory = res.body.data[0]?.requiresattachment == true ? res.body.data[0]?.attachmentname : '';
        //获取报销情景提示
        this.fileRequstTips = res.body.data?.map(o => o.attachmentnotice).filter((value, index, self) => self.indexOf(value) === index && value) || [];

        this.headForm.controls.baseamt?.setValue(totalBaseAmt);
        this.headForm.controls.actualReimbursementAmount?.setValue(forextotalBaseAmt);

        // 私車公用/交通車 付款方式為匯款
        const company = this.headForm.controls.companyCode.value || '';
        if (this.excelData.some((item: any) => (item.expcode === 'EXP38' && company === 'WHQ') || (item.expcode === 'EXP24' && company === 'WIH'))) {
          this.headForm.controls.paymentWay.setValue('T');
        }

        this.message.success(this.translate.instant('operate-successfully'));
        this.batchUploadModal = false;
      }
      else this.message.error(this.translate.instant('operate-failed') + (res.body.message == null ? '' : this.translate.instant(res.body.message)));
    }
    else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
    this.addloading = false;
    this.isQueryLoading = false;
    this.isSpinning = false;
  }
  // 自動提示
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-future-date'),
    },
  };
  // 檢查參數
  checkParam(action: string): boolean {
    //檢查銀行帳號
    if (!this.userInfo?.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    //檢查申請者手動輸入資訊
    if (!this.headForm.valid) {
      Object.values(this.headForm.controls).forEach((control) => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('fill-in-form'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    //檢查是否有上傳廠商與總務報銷資料
    if (this.excelData.length == 0) {
      var errormsg = this.commonSrv.FormatString(
        this.translate.instant('tips.attach-required'),//請上傳{0}檔案
        this.translate.instant('many-reimbursement')//廠商與總務報銷
      )

      this.message.error(errormsg, {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    // 紙本附件 & 佐證文件 & 紙本發票 檢查
    if (action == 'submit') {
      if (!this.attachmentList.length && (this.requiresattachment || this.requiresinvoice)) {
        this.errorMessage('upload-attachment-required');
        this.isSpinning = false;
        this.isSaveLoading = false;
        return false;
      }
      // 驗證請款總計金額與費用總計是否相同（依是否外幣決定比對小數位數：外幣 2 位、台幣 0 位）
      const requestAmountValue = this.headForm.controls.requestAmount.value?.toString()?.replace(/,/g, '') || '0';
      const requestAmount = new Decimal(requestAmountValue);
      const totalExpenseAmountValue = this.headForm.controls.baseamt.value?.toString()?.replace(/,/g, '') || '0';
      const totalExpenseAmount = new Decimal(totalExpenseAmountValue);
      const decimalPlaces = this.currencySelection === false ? 2 : 0;
      if (!requestAmount.toDecimalPlaces(decimalPlaces).equals(totalExpenseAmount.toDecimalPlaces(decimalPlaces))) {
        this.message.error(this.translate.instant('request-amount-not-match-expense-total'), {
          nzDuration: 6000,
        });
        this.isSpinning = false;
        this.isSaveLoading = false;
        return false;
      }
    }

    return true;
  }
  // 新增並更新 Table 表
  SubmitItem(params: any) {
    params.Id = null;
    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.SaveRq801, params).subscribe({
      next: (res) => {
        if (res && res.status === 200 && res.body != null) {
          if (res.body.status == 1) {
            this.message.success(
              this.translate.instant('save-successfully') +
              `Request NO: ${res.body.data.rno}`
            );
            this.headForm.controls.rno.setValue(res.body.data.rno);
            this.rno = res.body.data.rno;
            if (!this.cuser) {
              this.cuser = this.userInfo?.emplid;
            }
          }
          else this.message.error(this.translate.instant('save-failed') + (res.body.message == null ? '' : res.body.message));
        }
        else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
        this.isSpinning = false;
        this.isSaveLoading = false;
      },
      error: () => {
        this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
        this.isSpinning = false;
        this.isSaveLoading = false;
      },
    });
  }
  /**
   * 取得費用類別主檔（補齊 cash_detail.expname 用）
   */
  getExpenseCodeList(): void {
    this.expensecodeList = [];
    this.service.doGet(URLConst.GetExpenseList, null).subscribe((res) => {
      if (res && res.status === 200) {
        this.expensecodeList = res.body?.data || [];
      }
    });
  }

  /**
   * 送出/儲存前確保費用類別主檔已載入
   */
  async ensureExpenseCodeList(): Promise<void> {
    if (this.expensecodeList?.length > 0) {
      return;
    }
    const res = await firstValueFrom(this.service.doGet(URLConst.GetExpenseList, null));
    if (res && res.status === 200) {
      this.expensecodeList = res.body?.data || [];
    }
  }

  /**
   * 解析費用類別名稱：優先用明細既有 expname，否則依 expcode + area 自主檔帶出。
   */
  resolveExpname(item: { expcode?: string; expname?: string } | null | undefined): string {
    const existing = (item?.expname ?? '').toString().trim();
    if (existing) {
      return existing;
    }
    const expenseItem = this.expensecodeList.find((e) => e.expcode === item?.expcode);
    return this.commonSrv.getExpenseNameByArea(this.selectedArea, expenseItem) || '';
  }

  // 透過ID 取得發票夾資訊
  async getSenarioById(id: string): Promise<any> {
    return firstValueFrom(
      this.service.doGet(
        this.environmentConfig.authConfig.ersUrl + URLConst.GetSenarioById + id,
        null
      )
    );
  }
  // 將資料包裝起來
  SetParam(): FormData {
    const formData = new FormData();
    const rno = this.headForm.controls.rno.value;

    // TW vendor 會固定 Z00012
    let vendorValue;
    if (this.headForm.controls.expensetype.value === ERSConstants.Expensetype.workingCapital && this.selectedArea === ERSConstants.Area.TW) {
      vendorValue = 'Z00012';
    } else {
      vendorValue = this.headForm.controls.vendor.value;
    }
    // Head
    let headFormData = {
      rno: rno,
      cname: this.headForm.controls.applicantName.value, // 申請人姓名
      deptid: this.headForm.controls.applicantDept.value, // 申請人部門
      ext: this.headForm.controls.applicantExt.value, // 申請人分機
      company: this.headForm.controls.companyCode.value, // 公司別
      expensetype: this.headForm.controls.expensetype.value, // 報銷類型
      paymentway: this.headForm.controls.paymentWay.value || 'T', // 付款方式，預設匯款
      requestAmount: this.headForm.controls.requestAmount.value, // 請款總金額
      applicationReason: this.headForm.controls.applicationReason.value,
      vendor: vendorValue, // 廠商
      paymentdate: this.headForm.controls.paymentdate.value, // 付款日期
      payeeId: this.headForm.controls.applicantEmplid.value, // 付款人工號
      payeename: this.headForm.controls.applicantName.value, // 付款人姓名
      companySap: this.selectedCompanySap, // SAP
      currency: this.currency, // 本位幣
      status: this.headForm.controls.status.value, // 狀態
    };
    formData.append('head', JSON.stringify(headFormData));

    const formattedExcelData = this.excelData.map((item, index) => ({
      rno: item.projectcode || '',
      seq: item.seq, // 依照明細數量依序排序 seq
      senarioid: item.senarioid,
      senarioname: item.senarioname || '',
      // 正式送出必填：與 rq101/rq501 相同，依 expensecodeList + area 補齊費用類別名稱
      expname: this.resolveExpname(item),
      deptid: item.deptid || '',
      agentemplid: item.agentemplid || '',
      unifycode: item.unifycode || '',
      summary: item.summary || '',
      requestrno: item.requestrno || '',
      invoice: item.invoice || '',
      rdate: item.rdate || null,
      pretaxamount: item.pretaxamount || 0,
      importtax: item.importtax || 0,
      tradePromotionFee: item.tradePromotionFee || 0,
      taxexpense: item.taxexpense || 0,
      amount1: item.amount1 || 0,
      taxbaseamount: item.taxbaseamount || 0,
      expcode: item.expcode || '',
      acctcode: item.acctcode || '',
      currency: item.currency || '',
      rate: item.rate || '',
      assignment: item.assignment || '',
      baseamt: item.baseamt || 0,
      basecurr: item.basecurr || '',

      // 封装为 PjcodeDto
      pjcodeDto: {
        code: item.projectcode || '',
        description: item.projectcodeDisplay || '',
      },

      whiteRemark: item.whiteRemark || '',
      payeeId: this.headForm.controls.applicantEmplid.value, // 付款人工號
      payeename: this.headForm.controls.applicantName.value, // 付款人姓名
    }));

    formData.append('data', JSON.stringify(formattedExcelData));

    const attachFileData = this.totalAttachList.map((o) => {
      return {
        rno: this.headForm.controls.rno.value,
        seq: o.seq,
        item: o.index,
        filetype: o.type,
        filename: o.name,
        category: o.category || '',
        ishead: 'N',
        status: 'F',
        key: o.uid,
      };
    });

    let indx = 0;
    const attachmentData = this.attachmentList.map((o) => {
      return {
        rno: this.headForm.controls.rno.value,
        seq: 0,
        item: ++indx,
        filetype: o.type,
        filename: o.name,
        ishead: 'Y',
        status: 'F',
        key: o.uid,
      };
    });

    // File
    formData.append('file', JSON.stringify(attachmentData.concat(attachFileData)));

    this.attachmentList.forEach((file: any) => {
      formData.append(file.uid, file.originFileObj);
    });

    // Amount
    let amountData = {
      rno: this.headForm.controls.rno.value,
      currency: this.basecurr,
      amount: this.formatService.roundMoneyByCurrency(Number(this.headForm.controls.actualReimbursementAmount.value), this.basecurr),
      actamt: this.formatService.roundMoneyByCurrency(Number(this.headForm.controls.actualReimbursementAmount.value), this.basecurr),
      forex: this.currency,
      forexamount: Number(this.headForm.controls.baseamt.value),
      forexactamt: Number(this.headForm.controls.baseamt.value),
    };

    formData.append('amount', JSON.stringify(amountData));
    return formData;
  }
  // 保存
  async save() {
    this.isSpinning = true;
    this.isSaveLoading = true;

    // 發票資料
    if (!this.checkParam('save')) {
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    // 確認 excelData 是否有資料
    if (!this.excelData || this.excelData.length === 0) {
      this.message.error(this.translate.instant('table-no-data')); // 提示表格无数据
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    await this.ensureExpenseCodeList();
    let fromdata = this.SetParam();
    this.SubmitItem(fromdata);
  }
  /**
   * 送出前先預覽簽核流程
   */
  async submit(): Promise<void> {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.checkParam('submit')) {
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    this.signPreviewList = [];
    await this.ensureExpenseCodeList();
    const formData = this.SetParam();
    formData.append('formCode', 'CASH_5');
    this.service.Post(
      this.environmentConfig.authConfig.ersUrl + URLConst.SignPreviewApi, formData).subscribe({
        next: (res) => {
          if (res && res.status === 200 && res.body.status === 1) {
            res.body.data.map((i) => {
              this.signPreviewList.push({
                rno: i.rno,
                step: i.step,
                stepname: i.stepname,
                approverdeptid: i.approverdeptid,
                approveremplid: i.approveremplid,
                approvername: i.approvername,
                assignedname: i.assignedname,
                assigneddeptid: i.assigneddeptid,
                aassignedemplid: i.aassignedemplid,
                status: i.status,
                company: i.company,
                count: i.count,
                order: i.order
              });
            });
            this.signPreviewList = [...this.signPreviewList];
            this.signPreviewModal = true;
          } else {
            this.message.error(
              this.translate.instant('submit-failed') +
              (res.status === 200
                ? res.body.message
                : this.translate.instant('server-error')),
              { nzDuration: 6000 }
            );
          }
          this.isSpinning = false;
          this.isSaveLoading = false;
        },
        error: (error) => {
          if (error && error.status === 403) {
            this.message.error(this.translate.instant('system.permission-denied'), { nzDuration: 6000 });
          } else {
            this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
          }
          this.isSpinning = false;
          this.isSaveLoading = false;
        },
      });
  }

  /**
   * 關閉簽核流程預覽
   */
  closeSignPreviewModal(): void {
    this.signPreviewModal = false;
    this.signPreviewList = [];
  }

  /**
   * 確認預覽後正式送出（帶 sign）
   */
  async submitSign(): Promise<void> {
    this.isSpinning = true;
    this.isSaveLoading = true;
    const isSignValid = this.signPreviewComp?.prepareForSubmit();
    if (isSignValid === false) {
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    await this.ensureExpenseCodeList();
    const formData = this.SetParam();
    formData.append('sign', JSON.stringify(this.signPreviewList));
    this.service.Post(
      this.environmentConfig.authConfig.ersUrl + URLConst.SubmitRq801, formData).subscribe({
        next: (res) => {
          if (res && res.status === 200 && res.body.status === 1) {
            this.signPreviewModal = false;
            this.modal.success({
              nzTitle: this.translate.instant('submit-successfully'),
              nzContent: `<p>Request NO: ${res.body.data.rno}</p>`,
              nzOkText: this.translate.instant('createNew'),
              nzClosable: false,
              nzOnOk: () => this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
                this.router.navigate(['/ers/rq801']);
              })
            });
          } else {
            this.message.error(
              this.translate.instant('submit-failed') +
              (res.status === 200
                ? res.body.message
                : this.translate.instant('server-error')),
              { nzDuration: 6000 }
            );
          }
          this.isSpinning = false;
          this.isSaveLoading = false;
        },
        error: (error) => {
          if (error && error.status === 403) {
            this.message.error(this.translate.instant('system.permission-denied'), { nzDuration: 6000 });
          } else {
            this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
          }
          this.isSpinning = false;
          this.isSaveLoading = false;
        },
      });
  }
  // 初始化資料
  dataInitial(): void {
    if (!this.isFirstLoading) {
      this.companyList = [];
      this.ngOnInit();
    }
  }
  // 取得報銷情景
  GetSenarioByCode(): void {
    const expenseCodeList = Array.from(
      new Set(this.excelData.map((item: any) => item.expcode).filter((code: string) => !!code))
    );

    const expenseNameList = Array.from(
      new Set(this.excelData.map((item: any) => item.senarioname).filter((name: string) => !!name))
    );
    const queryParam = {
      company: this.headForm.controls.companyCode.value,
      ExpenseCodeList: expenseCodeList,
      category: null,
    };

    this.commonSrv.GetSenarioByCode(queryParam).subscribe({
      next: (response) => {
        if (Array.isArray(response)) {
          const filteredResponse = response.filter(item => expenseNameList.includes(item.senarioname));

          this.requiresattachment = filteredResponse.some(item => item.requiresattachment === true);
          this.requiresinvoice = filteredResponse.some(item => item.requiresinvoice === true);
          this.requirespaperattachment = filteredResponse.some(item => item.requirespaperattachment === true);
          this.fileRequstTips = filteredResponse.map(o => o.attachmentnotice).filter((value, index, self) => self.indexOf(value) === index && value) || [];
        }
      },
      error: (err) => {
        this.errorMessage("API Error:", err);
      },
    });
  }

  print(){
    this.commonSrv.print(new Set<string>([this.rno]))
  }
}
