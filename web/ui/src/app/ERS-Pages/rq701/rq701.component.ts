import { Component, OnDestroy, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormControl, UntypedFormGroup, UntypedFormArray, Validators, } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, UploadFilter, } from 'ng-zorro-antd/upload';
import { SalaryInfo, CompanySummary, CashXTemplateListItem } from './classes/data-item';
import { SalaryTableColumn, TemplateSelectTableColumn } from './classes/table-column';
import { TableColumnModel } from 'src/app/shared/models';
import { format } from 'date-fns';
import { formatDateOnly } from 'src/app/shared/service/date';
import { Observable, Observer } from 'rxjs';
import { CommonService } from 'src/app/shared/service/common.service';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item';
import { FormatService } from 'src/app/shared/service/format.service';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { firstValueFrom } from 'rxjs';
import { AbstractControl } from '@angular/forms';
import ExcelJS from 'exceljs';
import { saveAs } from 'file-saver';
import { de } from 'date-fns/locale';

@Component({
  standalone: false,
  selector: 'app-rq701',
  templateUrl: './rq701.component.html',
  styleUrls: ['./rq701.component.scss'],
})
export class RQ701Component implements OnInit, OnDestroy {
  navigationSubscription;

  nzFilterOption = (input, option) => {
    if (option.nzLabel.toLowerCase().indexOf(input.toLowerCase()) >= 0) {
      return true;
    }
    const data = this.sceneList.find((o) => o.id == option.nzValue);
    const keyword = data?.keyword;
    if (!!keyword && keyword.toLowerCase().indexOf(input.toLowerCase()) >= 0) {
      return true;
    }
    const senarioname = data?.senarioname;
    if (!!senarioname && senarioname.toLowerCase().indexOf(input.toLowerCase()) >= 0) {
      return true;
    }
    const expname = this.resolveExpenseName(data?.expcode);
    if (!!expname && expname.toLowerCase().indexOf(input.toLowerCase()) >= 0) {
      return true;
    }
    return false;
  };
  screenWidth: any;
  headForm: UntypedFormGroup;
  listForm: UntypedFormGroup;
  detailFormArray: UntypedFormArray = new UntypedFormArray([]);
  companyList: any[] = [];
  companyCodeList: any[] = [];
  bankList: any[] = [];
  /** MY 地區用：銀行清單（含 code、name），供依 VCF account_number 對應銀行名稱 */
  bankListWithCode: { code: string; name: string }[] = [];
  paymentWayList: any[] = [];
  projectCodeList: any[] = [];
  sceneList: any[] = [];
  curr: string;
  isaccount: boolean = false;
  showModal: boolean = false;
  isSaveLoading: boolean = false;
  listTableColumn = SalaryTableColumn;
  /** 明細表欄位（TW 地區隱藏銀行欄） */
  get displayListTableColumns(): TableColumnModel[] {
    if (this.area === 'TW') {
      return this.listTableColumn.filter((col) => col.columnKey !== 'bank');
    }
    return this.listTableColumn;
  }
  /**
   * 明細申請金額小數位：NTD / VND 四捨五入到整數，其餘保留兩位小數（與地區無關）。
   */
  detailAppliedAmountFractionDigits(curr: string): number {
    return this.formatService.isNTDOrVND(curr) ? 0 : 2;
  }
  /** 新增/編輯明細彈窗申請金額欄位小數位數 */
  get expenseAmtFractionDigits(): number {
    return this.detailAppliedAmountFractionDigits(this.listForm?.controls?.curr?.value);
  }
  /** 選擇模板彈窗表格欄位定義*/
  templateSelectTableColumn = TemplateSelectTableColumn;
  listTableData: SalaryInfo[] = [];
  listOfAction = ['Delete'];
  keyId: number = 0;
  uid: number = 0;
  isSpinning = false;
  attachmentList: NzUploadFile[] = [];
  previewImage: string | undefined = '';
  previewVisible = false;
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
  };
  isFirstLoading: boolean = true;
  frameSrc: SafeResourceUrl;
  drawerVisible: boolean = false;
  applicantInfo: any;
  userInfo: any;
  sceneKeyword: string = '';
  userIdList: string[] = [];
  expname: string = '';
  expensecodeList: any[] = [];
  cuser: string;
  batchUploadModal: boolean = false;
  batchUploadList: NzUploadFile[] = [];
  sampleUrl: string = null;
  sampleName: string = 'sample_batch_salary.xlsx';
  currList: any[] = [];
  deptList: any[] = [];
  costDeptList: any[] = [];
  vendorList: any[] = [];
  exchangeRate = 1;
  // 公司別統計表格
  companySummaryData: CompanySummary[] = [];
  // 用公司別和需款日期分類的附件清單
  private initialCompanyUploadList: { [companyRdateDeptKey: string]: NzUploadFile[] } = {};
  selectedCompanySap: string = '';
  selectedCompany: string = '';
  // 成本部門
  costdeptid: any = { deptId: null, deptName: null, deptLabel: null };
  // 公司所屬地區
  area: string = '';
  canSave: boolean = true;
  isReturned: boolean = false;
  // 是否顯示費用歸屬部門下拉框
  showCostDeptId: boolean = false;
  // 來源單據的模板/暫存旗標，加載已有單時從 headData 填入
  istemplate: string = 'N';
  istemp: string = 'N';
  // 模板名稱
  templateName: string = '';

  // 選擇模板彈窗
  selectTemplateModal: boolean = false;
  templateList: CashXTemplateListItem[] = [];
  /** 模板刪除*/
  templateDeleteRno: string | null = null;
  selectedTemplateRno: string = null;
  /** 是否由「選擇模板」載入*/
  private isFromTemplate: boolean = false;

  // 保存模板名稱輸入彈窗
  saveTemplateModal: boolean = false;
  saveTemplateNameInput: string = '';

  // 用來記錄原始 bank 的值
  originalBank: string | null = null;

  private deptListTimeout: any = null;
  private costDeptListTimeout: any = null;

  /** 欄寬度總和 */
  get templateSelectTableScrollX(): string {
    const sum = this.templateSelectTableColumn.reduce(
      (acc, c) => acc + parseFloat(String(c.columnWidth).replace(/px/gi, '').trim() || '0'),
      0
    );
    return `${sum}px`;
  }

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private modal: NzModalService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    public commonSrv: CommonService,
    private formatService: FormatService,
    private router: Router,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
    public domSanitizer: DomSanitizer
  ) {
    this.navigationSubscription = this.router.events.subscribe((event: any) => {
      if (event instanceof NavigationEnd) {
        this.dataInitial();
      }
    });
  }

  ngOnInit(): void {
    this.isSpinning = true;
    this.isFirstLoading = false;
    this.screenWidth =
      window.innerWidth < 580 ? window.innerWidth * 0.9 + 'px' : '580px';
    this.headForm = this.fb.group({
      emplid: [{ value: null, disabled: true }],
      dept: [{ value: null, disabled: true }],
      rno: [{ value: null, disabled: true }],
      payee: [{ value: null, disabled: true }],
      ext: [null],
      applicationReason: [null],
      projectCode: [null],
      appliedTotal: [{ value: 0, disabled: true }],
      actualTotal: [{ value: 0, disabled: true }],
      totalAmount: [{ value: 0, disabled: true }],
      detailFormArray: this.detailFormArray,
      status: [{ value: null, disabled: true }]
    });
    this.listForm = this.fb.group({
      seq: [null],
      companyCategory: [null, [Validators.required]],
      companyCode: [null, [Validators.required]],
      sceneCode: [null, [Validators.required]],
      feeDate: [null, [this.dateValidator]],
      salaryMonth: [null, [Validators.required]],
      bank: [null],
      requestPayment: [null, [Validators.required]],
      curr: [{ value: null }, [Validators.required]],
      appliedAmount: [null, [Validators.required]],
      toLocalAmt: [null],
      exchangeRate: [null],
      remarks: [null],
      vendorCode: [null],
      vendorName: [{ value: null, disabled: true }],
      expenseAttribDept: [null, [Validators.required]],
      costdeptid: [null],
      disabled: [false],
      id: [this.keyId],
    });

    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) {
      this.message.error(
        'Can not get user information. Please refresh the page...',
        { nzDuration: 6000 }
      );
    }
    // 獲取使用者的成本部門資訊
    this.getGetCostDeptid(this.userInfo?.deptid, this.userInfo?.company);
    this.headForm.controls.ext.setValue(this.userInfo?.phone);
    this.getEmployeeInfo();
    this.columnSubscribe();
    this.getRnoInfo();
    this.getCompanyData();
    this.getCurrency();
    this.GetExpenseList();
    this.getPaymentList();
    // 明細有資料就執行統計
    if (this.listTableData && this.listTableData.length > 0) {
      this.updateCompanySummary();
    }
  }
  /**
   * 获取货币列表
   */
  getCurrency() {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.GetCurrencyList,
      null
    ).subscribe((res) => {
      if (res && res.status === 200) {
        this.currList = res.body.map((item) => item.currency);
      } else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }
  /**
   * 监听表单列变化
   */
  columnSubscribe() {
    this.headForm.controls.emplid.valueChanges.subscribe((value) => {
      if (
        !!value &&
        this.headForm.controls.emplid.enabled &&
        !this.isSpinning
      ) {
        this.isSpinning = true;
        this.commonSrv.getEmployeeInfoById(value).subscribe((res) => {
          this.applicantInfo = res;
          this.getEmployeeInfo();
          this.isSpinning = false;
        });
      }
    });
    // 選擇報銷情景後，帶出名稱
    this.listForm.controls.sceneCode.valueChanges.subscribe((value) => {
      if (!!value) {
        let data = this.sceneList.filter((o) => o.id == value)[0];
        this.expname = this.resolveExpenseName(data?.expcode, this.listForm.controls.companyCategory?.value);
        if (!!data) {
          this.sceneKeyword = data.keyword;
          // 根據 costcenter 決定是否顯示費用歸屬部門
          if (data.costcenter && data.costcenter.trim() !== '') {
            this.showCostDeptId = true;
            // 如果費用歸屬部門無值，從核決部門帶入
            const currentCostDeptId = this.listForm.controls.costdeptid.value;
            if (!currentCostDeptId) {
              const currentDeptId = this.listForm.controls.expenseAttribDept.value;
              if (currentDeptId) {
                this.getCostDeptList(currentDeptId);
                this.listForm.controls.costdeptid.setValue(currentDeptId);
              }
            } else {
              // 如果已有值，載入下拉選單
              this.getCostDeptList(currentCostDeptId);
            }
          } else {
            // 沒有 costcenter 則清空並隱藏
            this.showCostDeptId = false;
            this.listForm.controls.costdeptid.setValue(null);
            this.costDeptList = [];
          }
        } else {
          this.sceneKeyword = '';
          this.showCostDeptId = false;
          this.listForm.controls.costdeptid.setValue(null);
          this.costDeptList = [];
        }
      } else {
        this.expname = '';
        this.showCostDeptId = false;
        this.listForm.controls.costdeptid.setValue(null);
        this.costDeptList = [];
      }
    });
    // 付款方式為現金自動帶入 Cash 並鎖定，其他則清空並開放編輯
    this.listForm.controls.requestPayment.valueChanges.subscribe((val) => {
      this.requestPayment;
      const bankCtrl = this.listForm.controls.bank;
      if (val === '8') {
        bankCtrl.setValue('Cash');
        bankCtrl.disable();
      } else {
        bankCtrl.setValue(this.bankList[0], { emitEvent: false });
        bankCtrl.enable();
      }
    });

    // 選擇 vendorCode 後，帶出 vendorName
    this.listForm.controls.vendorCode.valueChanges.subscribe((code) => {
      const v = this.vendorList.filter((o) => o.vendorCode == code)[0];
      this.listForm.controls.vendorName.setValue(v ? v.vendorName : null);
    });

    // 監聽核決部門變更，若顯示費用歸屬部門時自動更新下拉選單
    this.listForm.controls.expenseAttribDept.valueChanges.subscribe((deptId) => {
      if (this.showCostDeptId && deptId) {
        this.getCostDeptList(deptId);
      }
    });

    this.headForm.controls.actualTotal.valueChanges.subscribe((value) => {
      if (!!value) {
        let appliedTotal = Number(this.headForm.controls.appliedTotal.value);
        if (value > appliedTotal) {
          this.message.error(
            this.translate.instant('can-not-exceed-applied-amount')
          );
          this.headForm.controls.actualTotal.reset(appliedTotal);
        } else {
          this.headForm.controls.totalAmount.reset(value);
        }
      }
    });
    // 計算申請金額
    this.headForm.controls.actualTotal.valueChanges.subscribe((value) => {
      if (!!value) {
        let appliedTotal = Number(this.headForm.controls.appliedTotal.value);
        if (value > appliedTotal) {
          this.message.error(
            this.translate.instant('can-not-exceed-applied-amount')
          );
          this.headForm.controls.actualTotal.reset(appliedTotal);
        } else {
          this.headForm.controls.totalAmount.reset(value);
        }
      }
    });
  }
  /**
   * 组件销毁时清理订阅
   */
  ngOnDestroy() {
    if (this.navigationSubscription) {
      this.navigationSubscription.unsubscribe();
    }
  }
  // 上傳附件過濾器
  excelFilters: UploadFilter[] = [
    {
      name: 'type',
      fn: (fileList: NzUploadFile[]) => {
        const filterFiles = fileList.filter(
          (w) =>
            ~['application/vnd.ms-excel'].indexOf(w.type) ||
            ~[
              'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
            ].indexOf(w.type)
        );
        if (filterFiles.length !== fileList.length) {
          this.message.error(this.translate.instant('file-format-erro-excel'), {
            nzDuration: 6000,
          });
          return filterFiles;
        }
        return fileList;
      },
    },
  ];

  /**
   * 報銷格式模板
   */
  async DownloadFlow() {
    let title: string[] = [
      '公司別', '公司', '核決部門', '報銷項目', '需款日期', '薪資所屬期', 'Vendor Code/銀行別', '請款方式', '幣別', '申請金額', '摘要', '費用歸屬部門'
    ];

    const workbook = new ExcelJS.Workbook();
    const sheet = workbook.addWorksheet('Sheet1');

    // 添加標題行
    const titleRow = sheet.addRow(title);

    // 設定標題行的格式與樣式
    titleRow.eachCell((cell, colNumber) => {
      cell.font = {
        name: 'Arial',
        bold: true,
        color: { argb: 'FFFFFF' },
      };
      cell.fill = {
        type: 'pattern',
        pattern: 'solid',
        fgColor: { argb: '0070C0' },
      };
      cell.alignment = { vertical: 'middle', horizontal: 'center' };

      // 設置列寬
      if (colNumber === 1) {
        sheet.getColumn(colNumber).width = 25;
      } else if (colNumber <= 9) {
        sheet.getColumn(colNumber).width = 15;
      } else {
        sheet.getColumn(colNumber).width = 20;
      }
    });

    // 依公司別取得報銷情景列表，不同公司別對應不同下拉
    const sceneMapByCompany: Record<string, string[]> = {};

    if (this.companyList && this.companyList.length > 0) {
      for (const companyEntry of this.companyList) {
        try {
          const params = {
            Companycategory: companyEntry.companyCategory,
            Keyword: '',
            Category: 'payroll'
          };

          const res = await firstValueFrom(
            this.Service.doGet(
              this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioByExpenseCode,
              params
            )
          );

          if (res && res.status === 200 && res.body?.status == 1) {
            const sceneData = res.body.data || [];
            const names: string[] = sceneData
              .map((scene: any) => scene.senarioname as string)
              .filter((name): name is string => !!name);
            sceneMapByCompany[companyEntry.companyCategory] = [...new Set(names)].sort();
          }
        } catch (error) {
          console.error(`獲取公司別 ${companyEntry.companyCategory} 的場景列表失敗:`, error);
        }
      }
    }


    // 核決部門：預設申請人部門
    const defaultDept = this.applicantInfo?.deptname ?? this.headForm?.controls?.dept?.value ?? '';

    // 每列依該列公司別顯示對應的報銷情景下拉
    const startRow = 2; // 從第2行開始（第1行是標題）
    this.companyList.forEach((companyEntry, index) => {
      const rowNumber = startRow + index;
      const sceneNameList = sceneMapByCompany[companyEntry.companyCategory] ?? [];
      const defaultSceneName = sceneNameList.length > 0 ? sceneNameList[0] : '';

      sheet.addRow([
        companyEntry.company,
        companyEntry.companyCode,
        defaultDept,
        defaultSceneName,
        '2026/9/15',
        '202306',
        '0000640018',
        '匯款',
        companyEntry.baseCurrency,
        '279000',
        '摘要A',
        defaultDept
      ]);

      // 該列「報銷情景」下拉僅顯示此公司別的選項（與編輯彈窗行為一致）
      if (sceneNameList.length > 0) {
        const sceneCell = sheet.getCell(`D${rowNumber}`);
        sceneCell.dataValidation = {
          type: 'list',
          allowBlank: true,
          formulae: [`"${sceneNameList.join(',')}"`]
        };
      }
    });

    // 導出為 Excel
    workbook.xlsx.writeBuffer().then(buffer => {
      const blob = new Blob([buffer], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
      saveAs(blob, this.sampleName);
    }).catch(err => console.error('Error writing excel export', err));
  }

  /**
   * 数据初始化
   */
  dataInitial(): void {
    if (!this.isFirstLoading) {
      this.companyList = [];
      this.companyCodeList = [];
      this.bankList = [];
      this.paymentWayList = [];
      this.sceneList = [];
      this.curr = null;
      this.isaccount = false;
      this.showModal = false;
      this.isSaveLoading = false;
      this.listTableData = [];
      this.keyId = 0;
      this.uid = 0;
      this.exchangeRate = 1;
      this.isSpinning = false;
      this.attachmentList = [];
      this.previewImage = '';
      this.previewVisible = false;
      this.checked = false;
      this.addloading = false;
      this.editloading = false;
      this.deleteloading = false;
      this.indeterminate = false;
      this.listOfCurrentPageData = [];
      this.setOfCheckedId = new Set<number>();
      this.istemplate = 'N';
      this.istemp = 'N';
      this.templateName = '';
      this.selectedTemplateRno = null;
      this.saveTemplateModal = false;
      this.selectTemplateModal = false;
      this.ngOnInit();
    }
  }
  // 自動提示
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-past-date'),
    },
  };
  /**
   * 日期验证器
   */
  dateValidator = (control: UntypedFormControl): { [s: string]: boolean } => {
    const value = format(new Date(control.value), 'yyyy/MM/dd');
    if (!value) {
      return { error: true, required: true };
    } else if (value < format(new Date(), 'yyyy/MM/dd')) {
      return { date: true, error: true };
    }
  };
  /**
   * 获取单据编号信息
   */
  getRnoInfo() {
    this.actRoute.queryParams.subscribe(async (res) => {
      if (res && res.data && JSON.parse(res.data)) {
        let data = JSON.parse(res.data);
        if (!!data.rno) {
          this.isFromTemplate = !!data.fromTemplate;
          let rno: string = this.crypto.decrypt(data.rno);
          this.headForm.controls.rno.setValue(rno);
          // 获取单据信息
          this.Service.Post(
            this.EnvironmentconfigService.authConfig.ersUrl +
            URLConst.GetFormData,
            { rno: rno }
          ).subscribe(async (res) => {
            if (res != null && res.status === 200 && !!res.body) {
              if (res.body.status == 1) {
                this.isSpinning = true;
                await this.assembleFromData(res.body.data);
                if (this.isFromTemplate) {
                  this.clearFeeDateForTemplateApply();
                  this.isFromTemplate = false;
                }
                this.isSpinning = false;
              } else {
                this.message.error(res.body.message, { nzDuration: 6000 });
              }
            } else {
              this.message.error(
                res.message ?? this.translate.instant('server-error'),
                { nzDuration: 6000 }
              );
            }
          });
        }
      } else {
        this.getEmployeeInfo();
      }
    });
  }
  /**
   * 生成公司別+需款日期+核決部門的唯一鍵
   */
  private getCompanyRdateKey(companyCategory: string, rdate: string, expenseAttribDept: string): string {
    return `${companyCategory}||${rdate}||${expenseAttribDept ?? ''}`;
  }
  /**
   * 组装表单数据
   */
  async assembleFromData(value: any): Promise<void> {
    const headData = value.head;
    const listData = value.detail as any[];
    const headFiles = value.file as any[];
    const summaryAmount = value.amount;
    // Header
    if (headData) {
      if (!['temporary', 'rejected', 'canceled'].includes(headData.status)) {
        this.canSave = false;
      }
      if (headData.status == 'returned') {
        this.isReturned = true;
        this.headForm.get('ext').disable();
        this.headForm.controls.status.setValue(headData.status);
      }
      this.applicantInfo = {
        company: headData.company,
        emplid: headData.payeeId,
        deptid: headData.deptid,
        cname: headData.payeename,
        phone: headData.ext,
        curr: headData.currency,
        costdeptid: headData.costdeptid,
        isaccount: true
      };
      this.cuser = headData.cuser;
      this.istemplate = headData.istemplate ?? 'N';
      this.istemp = headData.istemp ?? 'N';
      this.templateName = headData.template_name ?? '';
      this.getEmployeeInfo();
      this.headForm.controls.ext.setValue(headData.ext);
      if (headData.projectcode) {
        this.getProjectCode(headData.projectcode, headData.projectcode);
      }
      this.headForm.controls.applicationReason.setValue(headData?.applicationReason ?? '');
      this.selectedCompanySap = headData?.companysap;
    }
    // 金額欄位（顯示用途）
    if (summaryAmount) {
      this.headForm.controls.totalAmount.setValue(summaryAmount.actamt);
    }
    // List 明細
    this.listTableData = [];
    if (Array.isArray(listData)) {

      const digestPromises = listData.map(async d => {
        const sceneValue = d.senarioid;
        const scenarioTypeName = d.senarioname;

        const param = {
          feeDate: formatDateOnly(d.rdate),
          summary: d.summary,
          scenarioTypeName,
          digest: d.remarks,
          payname: d.bank,
          company: d.company,
          companycode: d.companycode,
        };
        // 組合摘要
        const digestRes = await firstValueFrom(this.Service.Post(URLConst.AssembleDigest, param));
        const fullDigest = (digestRes && digestRes.status === 200 && digestRes.body.status == 1)
          ? digestRes.body.data
          : d.remarks;
        return {
          id: d.seq,
          seq: d.seq,
          companyCategory: d.company,
          companyCode: d.companycode,
          expenseAttribDept: d.deptid,
          costdeptid: d.costdeptid,
          vendorCode: d.vendorCode,
          vendorName: d.vendorCodeName,
          sceneCode: sceneValue,
          scenarioTypeName,
          expcode: d.expcode,
          acctcode: d.acctcode,
          acctname: d.acctname,
          feeDate: formatDateOnly(d.rdate),
          salaryMonth: d.summary,
          curr: d.currency,
          appliedAmount: d.amount ?? d.amount1 ?? 0,
          toLocalAmt: this.area === 'TW' ? Math.round(Number(d.baseamt)) : d.baseamt,
          exchangeRate: d.rate,
          bank: d.bank,
          digest: fullDigest,
          remarks: d.remarks,
          requestPayment: d.paytyp,
          requestPaymentName: d.payname,
          disabled: false,
          requiresattachment: d.requiresattachment ?? false,
        };
      });
      this.listTableData = await Promise.all(digestPromises);
      // 更新 keyId 為載入資料的最大 id 值，避免衝突
      if (this.listTableData.length > 0) {
        this.keyId = Math.max(...this.listTableData.map(item => item.id));
      }
      // 重新編排 seq 順序
      this.commonSrv.reorderSeq('seq', this.listTableData);
      // 刷新 Table
      this.listTableData = [...this.listTableData];
    }

    // 載入所有明細中出現的公司別的場景列表（確保能正確判斷 requiresAttachment）
    if (this.listTableData && this.listTableData.length > 0) {
      // 收集所有不同的公司別
      const uniqueCompanies = [...new Set(
        this.listTableData
          .filter(item => item.companyCategory)
          .map(item => item.companyCategory)
      )];

      // 初始化 sceneList
      this.sceneList = [];

      // 載入所有公司別的場景列表（合併到 sceneList）
      const sceneListPromises = uniqueCompanies.map(company => this.getSceneList(company));
      await Promise.all(sceneListPromises)

      // 判斷報銷情景 附件上傳
      this.listTableData.forEach(item => {
        const matchedScene = this.sceneList.find(scene => scene.id === item.sceneCode);
        if (matchedScene) {
          item.requiresattachment = matchedScene.requiresattachment || false;
        }
      });

    } else if (headData) {
      // 如果沒有明細資料，至少載入表頭的公司別場景列表
      this.sceneList = [];
      await this.getSceneList(headData.company);
    }
    // 依公司別+需款日期+核決部門分組
    this.initialCompanyUploadList = {};
    if (Array.isArray(headFiles)) {

      headFiles.forEach((f, idx) => {
        // 取公司別
        const company = f.company || headData?.company || '';
        // 取需款日期
        let rdate = '';
        // 檔案處理格式
        if (f.rdate)
          rdate = formatDateOnly(f.rdate) ?? '';

        // 取核決部門（舊資料可能無此欄位）
        const expenseAttribDept = f.deptid || '';

        const key = this.getCompanyRdateKey(company, rdate, expenseAttribDept);
        const url = this.commonSrv.changeDomain ? this.commonSrv.changeDomain(f.url) : f.url;
        const file: NzUploadFile = {
          uid: `server-${company}-${rdate}-${expenseAttribDept}-${idx}-${f.filename}`,
          name: f.filename,
          status: 'done',
          url: url,
          type: f.filetype,
          path: f.path,
          originFileObj: undefined as any,
          upload: true
        };

        if (!this.initialCompanyUploadList[key]) {
          this.initialCompanyUploadList[key] = [];
        }

        this.initialCompanyUploadList[key].push(file);
      });
    }
    // 更新公司別統計
    this.updateCompanySummary();
    // 同步數據 FormArray
    this.syncDataToFormArray();
    this.isSpinning = false;
  }
  /**
   * 处理文件预览
   */
  handlePreview = async (file: NzUploadFile): Promise<void> => {
    if (file.type.indexOf('image') !== -1) {
      if (!file.preview && file.url == '...') {
        file.preview = await this.commonSrv.getPicBase64(file.originFileObj!);
      }
      this.previewImage = file.url == '...' ? file.preview : file.url;
      this.previewVisible = true;
    }
    else if (file.type.indexOf('application/pdf') !== -1) {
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
  /**
   * 獲取員工信息
   */
  getEmployeeInfo() {
    if (!this.applicantInfo) {
      this.applicantInfo = this.userInfo;
    }
    // 成本部門訊
    if (this.applicantInfo?.costdeptid) {
      this.costdeptid.deptId = this.applicantInfo.costdeptid;
    }

    this.userIdList = this.commonSrv.getUserInfo?.proxylist ?? [];
    if (this.userIdList.indexOf(this.applicantInfo.emplid) == -1) {
      this.userIdList.push(this.applicantInfo.emplid);
    }

    this.headForm.controls.emplid.setValue(this.applicantInfo.emplid);
    this.headForm.controls.dept.setValue(this.applicantInfo.deptid);
    this.headForm.controls.payee.setValue(this.applicantInfo.cname);
    this.isaccount = this.applicantInfo.isaccount;

    // 首次加載頁面
    this.resetFormData(true);
  }
  /**
   * 获取公司数据
   */
  getCompanyData() {
    this.curr = '';
    this.companyList = [];
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryCategoryListByUserId,
      { userId: this.userInfo.emplid }
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        const companyCategories = (res.body.data || []) as BDcompanyCategory[];
        this.commonSrv.excludeWHKHFromFormCompanyList(companyCategories).forEach((o) => {
          this.companyList.push({
            company: o.company,
            companyCategory: o.companyCategory,
            primary: o.primary,
            baseCurrency: o.baseCurrency,
            area: o.area,
            companySap: o.companySap
          });
        });
        // 如果有公司資料，預設選擇第一筆
        if (this.companyList.length > 0) {
          this.companyList.sort((a, b) => {
            // 按 primary 排序，true 的排在前面
            if (a.primary !== b.primary) {
              return a.primary === true ? -1 : 1;
            }
            // 如果 primary 相同，则按 companyCategory 排序（假设是字符串）
            if (a.companyCategory < b.companyCategory) {
              return -1;
            } else if (a.companyCategory > b.companyCategory) {
              return 1;
            }
            // 如果 primary 和 companyCategory 都相同，保持原顺序
            return 0;
          });
          if (this.companyList[0].primary) {
            this.curr = this.companyList[0].baseCurrency;
            this.selectedCompanySap = this.companyList[0].companySap;
            this.selectedCompany = this.companyList[0].company;
            this.area = this.companyList[0].area;
          }
          // 获取公司站点列表
          this.getCompanyCodeList(this.companyList[0].companyCategory);
        }
        // 在獲取公司資料完成後，初始化公司別統計資料
        this.updateCompanySummary();
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
      this.isSpinning = false;
    });
  }
  /**
 * 輸入專案代碼
 * @param value
 */
  inputProjectCode(value) {
    this.getProjectCode(value);
  }
  /**
   * 獲取項目編碼
   */
  getProjectCode(value: string, selectedCode?: string) {
    // 先取明細彈窗選的公司別；若無則用第一筆公司或登入人公司
    const companyCategory =
      this.listForm?.controls?.companyCategory?.value ??
      this.companyList?.[0]?.companyCategory ??
      this.applicantInfo?.company ??
      this.userInfo?.company;

    if (!companyCategory) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }

    if (value?.length > 0) {
      const params = {
        code: value,
        company: companyCategory
      };
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetProjectCode,
        params
      ).subscribe((res) => {
        if (res && res.status === 200) {
          this.projectCodeList = res.body.map(
            (item) => `${item.code}-${item.description}`
          );
          // 若帶了 selectedCode，補充 label 並設定選取值（Value 仍是 code）
          if (selectedCode) {
            const exists = this.projectCodeList.some(x => x.split('-')[0] === selectedCode);
            if (!exists) {
              this.projectCodeList.push(`${selectedCode}-`);
            }
            this.headForm.controls.projectCode.setValue(selectedCode);
          }
        } else {
          this.message.error(res.message, { nzDuration: 6000 });
          // 仍確保選單可顯示出 code
          if (selectedCode) {
            this.projectCodeList = [`${selectedCode}-`];
            this.headForm.controls.projectCode.setValue(selectedCode);
          }
        }
      });
    } else {
      this.projectCodeList = [];
    }
  }
  /**
   * 获取付款方式列表
   */
  getPaymentList() {
    const queryParam = {
      pageIndex: 1,
      pageSize: 10,
      data: { category: 'payment_way' },
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryDataDictionary,
      queryParam
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.paymentWayList = res.body.data;
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }

  /**
   * 重置表单数据
   */
  resetFormData(first: boolean = false) {
    this.expname = '';
    let deptId = null;

    if (first) {
      // 使用者部門作預設值
      deptId = this.headForm.controls.dept.value;

      if (deptId) {
        this.deptList = [];
        this.deptList.push({
          deptId: deptId,
          deptName: this.applicantInfo?.deptid === deptId ? this.applicantInfo?.deptname : '',
          deptLabel: deptId
        });
      }

      this.listForm.controls.curr.setValue(this.curr);
      this.listForm.controls.expenseAttribDept.setValue(deptId);
      this.listForm.controls.costdeptid.setValue(null);
    } else {
      this.keyId++;
      // 預設帶入使用者公司
      const defaultCompany = this.companyList.length > 0 ? this.companyList[0].companyCategory : null;
      // 使用者部門作為預設值
      deptId = this.headForm.controls.dept.value;

      // 計算新的 seq
      const newSeq = this.listTableData.length + 1;
      this.listForm.reset({
        disabled: false,
        id: this.keyId,
        seq: newSeq, // 新增時設置 seq
        curr: this.curr,
        companyCategory: defaultCompany,
        companyCode: null,
        expenseAttribDept: deptId,
        costdeptid: null
      });
      // 如果有預設公司，觸發相關資料載入
      if (defaultCompany) {
        this.companyCategoryChange(defaultCompany);
      }
    }
  }
  /**
   * 獲取場景列表
   */
  async getSceneList(companyCategory: string): Promise<void> {
    // 如果沒有選擇公司，直接返回
    if (!companyCategory) {
      return;
    }
    // 明細資料
    const params = {
      Companycategory: companyCategory,
      Keyword: this.listForm?.controls?.sceneCode?.value ?? '',
      Category: 'payroll'
    };

    try {
      const res = await firstValueFrom(
        this.Service.doGet(
          this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioByExpenseCode,
          params
        )
      );

      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          // 依照expensecode排序
          res.body.data.sort((a, b) => a.expensecode.localeCompare(b.expensecode));
          const newSceneList = (res.body.data || []).map(o => ({
            id: o.id,
            expcode: o.expensecode,
            senarioname: o.senarioname,
            acctcode: o.accountcode,
            acctname: o.senarioname,
            keyword: o.keyword,
            category: o.category,
            requiresattachment: o.requiresattachment,
            costcenter: o.costcenter
          }));

          // 合併到現有的 sceneList，避免重複（以 id 為唯一鍵）
          if (!this.sceneList) {
            this.sceneList = [];
          }
          newSceneList.forEach(newScene => {
            // 如果該場景 ID 不存在，則加入
            if (!this.sceneList.find(s => s.id === newScene.id)) {
              this.sceneList.push(newScene);
            }
          });
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    } catch (error) {
      console.error('獲取場景列表失敗:', error);
    }
  }
  /**
 * 獲取銀行列表
 */
  getBankList(companyCategory: string) {
    // 如果沒有選擇公司，直接返回
    if (!companyCategory) {
      return;
    }
    // 從listForm獲取
    this.Service.doGet(
      URLConst.GetBankList +
      `?company=${companyCategory}`,
      null
    ).subscribe((res) => {
      if (res && res.status === 200) {
        this.bankList = res.body.data.filter((bank: string) => bank !== 'Cash');
      } else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
      this.isSpinning = false;
    });
  }
  /**
 * 廠商清單（依使用者輸入關鍵字查詢）
 */
  /**
   * 廠商清單
   */
  getVendorData(Keyword?: string) {
    if (!Keyword || !Keyword.trim()) return;
    this.commonSrv.getVendorList(Keyword, 'Z201').subscribe((result) => {
      this.vendorList = result;
      // 更新廠商下拉選單
      this.vendorList = [...this.vendorList];
    });
  }
  /**
   * 獲取部門列表
   */
  getDeptList(value: string) {
    clearTimeout(this.deptListTimeout);
    this.deptListTimeout = setTimeout(() => {
      if (value && value.length > 0) {
        this.deptList = [];
        this.commonSrv.getDeptList(value).subscribe((result) => {
          this.deptList = result;
          if (this.deptList.length > 0) {
            this.listForm.controls.expenseAttribDept.setValue(this.deptList[0].deptId);
            if (value == this.applicantInfo?.costdeptid && !this.costdeptid?.deptLabel) {
              this.costdeptid = this.deptList[0];
            }
          }
        });
      }
    }, 1000); // 1000ms防抖延迟
  }
  /**
   * 獲取費用歸屬部門列表
   */
  getCostDeptList(value: string) {
    clearTimeout(this.costDeptListTimeout);
    this.costDeptListTimeout = setTimeout(() => {
      if (value && value.length > 0) {
        this.costDeptList = [];
        this.commonSrv.getDeptList(value).subscribe((result) => {
          this.costDeptList = result;
        });
      }
    }, 1000); // 1000ms防抖延迟
  }
  ////////带选择框表
  checked = false;
  addloading = false;
  editloading = false;
  deleteloading = false;
  indeterminate = false;
  listOfCurrentPageData: SalaryInfo[] = [];
  setOfCheckedId = new Set<number>();
  /**
   * 更新选中状态集合
   */
  updateCheckedSet(id: number, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(id);
    } else {
      this.setOfCheckedId.delete(id);
    }
  }
  /**
   * 获取当前页数据变化
   */
  onCurrentPageDataChange(listOfCurrentPageData: any[]): void {
    // 將 FormControl 轉換為對應的資料格式
    this.listOfCurrentPageData = listOfCurrentPageData.map(formGroup => {
      const value = formGroup.value;
      return {
        id: value.id,
        disabled: value.disabled || false
      } as SalaryInfo;
    });
    this.refreshCheckedStatus();
  }
  /**
   * 刷新选中状态
   */
  refreshCheckedStatus(): void {
    // 使用 detailFormArray 作為資料來源
    const listOfEnabledData = this.detailFormArray.controls
      .filter(formGroup => !formGroup.get('disabled')?.value)
      .map(formGroup => ({ id: formGroup.get('id')?.value }));

    // 只有當有資料時才計算選中狀態
    if (listOfEnabledData.length === 0) {
      this.checked = false;
      this.indeterminate = false;
      return;
    }

    this.checked = listOfEnabledData.every(({ id }) =>
      this.setOfCheckedId.has(id)
    );
    this.indeterminate =
      listOfEnabledData.some(({ id }) => this.setOfCheckedId.has(id)) &&
      !this.checked;
  }
  /**
   * 更新选中状态
   */
  onItemChecked(id: number, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
  }
  /**
   * 更新全选状态
   */
  onAllChecked(checked: boolean): void {
    // 從實際的表格資料源 detailFormArray 中取得資料
    const enabledData = this.detailFormArray.controls
      .filter(formGroup => !formGroup.get('disabled')?.value)
      .map(formGroup => ({ id: formGroup.get('id')?.value }));

    enabledData.forEach(({ id }) => this.updateCheckedSet(id, checked));
    this.refreshCheckedStatus();
  }
  /**
   * 開啟選擇模板彈窗並載入清單
   */
  openSelectTemplateModal(): void {
    this.selectedTemplateRno = null;
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.CashXTemplateList,
      null
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body?.status === 1) {
        this.templateList = res.body.data ?? [];
        this.selectTemplateModal = true;
      } else {
        this.message.error(
          res?.body?.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }

  /**
   * 選擇模板列
   */
  selectTemplateRow(rno: string): void {
    this.selectedTemplateRno = rno;
  }

  /**
   * 刪除模板
   */
  deleteCashXTemplate(rno: string): void {
    if (!rno || this.templateDeleteRno) return;
    this.templateDeleteRno = rno;
    // 注意：doPost 回傳的是「純 body」；此處沿用全案慣例用 Post 取得 HttpResponse（含 status/body）
    this.Service.Post(URLConst.CashXTemplateDelete, { rno }).subscribe({
      next: (res) => {
        this.templateDeleteRno = null;
        if (res && res.status === 200 && res.body?.status === 1) {
          this.templateList = (this.templateList ?? []).filter((x) => x.rno !== rno);
          if (this.selectedTemplateRno === rno) {
            this.selectedTemplateRno = null;
          }
          this.message.success(this.translate.instant('tips-delete-success'));
        } else {
          this.message.error(
            res?.body?.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
        }
      },
      error: () => {
        this.templateDeleteRno = null;
        this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
      },
    });
  }

  /**
   * 確定選擇模板，導航至該單據
   */
  confirmSelectTemplate(): void {
    if (!this.selectedTemplateRno) return;
    this.selectTemplateModal = false;
    const data = { rno: this.crypto.encrypt(this.selectedTemplateRno), fromTemplate: true };
    this.router.navigate(['/ers/rq701'], {
      queryParams: { data: JSON.stringify(data) }
    });
  }

  /**
   * 套用模板時：需款日期在 UI 預設為 null
   * 存檔時再減何必填
   */
  private clearFeeDateForTemplateApply(): void {
    // 同步清空 listTableData
    this.listTableData = (this.listTableData ?? []).map(item => ({ ...item, feeDate: null }));

    // 同步清空表單控制項，確保 nz-date-picker 顯示空白
    this.detailFormArray.controls.forEach(ctrl => {
      const fg = ctrl as UntypedFormGroup;
      fg.get('feeDate')?.setValue(null, { emitEvent: false });
      fg.get('feeDate')?.markAsPristine();
      fg.get('feeDate')?.markAsUntouched();
    });

    // feeDate 為空時，公司別統計依 feeDate 分組會清空
    this.updateCompanySummary();
  }

  /**
   * 点击批量上传
   */
  clickBatchUpload(): void {
    if (this.userInfo.isMobile) {
      this.message.info(this.translate.instant('only-pc'), {
        nzDuration: 6000,
      });
      return;
    }
    this.batchUploadList = [];
    this.batchUploadModal = true;
  }
  /**
   * 处理批量上传
   */
  handleBatchUpload(): void {
    this.isSaveLoading = true;
    this.isSpinning = true;
    // 傳入所屬公司別
    const formData = new FormData();
    this.companyList.forEach((company, index) => {
      formData.append(`companyList[${index}].companyCategory`, company.companyCategory || '');
      formData.append(`companyList[${index}].area`, company.area || '');
    });
    this.batchUploadList
      .filter((o) => !o.upload)
      .forEach((file: any) => {
        formData.append('excelFile', file.originFileObj);
      });
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.BatchUploadSalary,
      formData
    ).subscribe(async (res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        // Excel 上傳為覆蓋：先移除現有明細，再以本次上傳結果為明細
        this.listTableData = [];
        let dataList = res.body.data?.map((o, index) => {
          return {
            companyCategory: o.company,
            companyCode: o.companycode,
            expenseAttribDept: o.deptid,
            costdeptid: o.costdeptid,
            sceneCode: o.expinfo?.id,
            scenarioTypeName: o.expinfo?.senarioname,
            expcode: o.expinfo?.expensecode,
            acctcode: o.expinfo?.accountcode,
            acctname: o.expinfo?.senarioname,
            vendorCode: (this.area != 'CN' && this.area != 'VN') ? o.vendorCode : null,
            vendorName: (this.area != 'CN' && this.area != 'VN') ? o.vendorName : null,
            feeDate: format(new Date(o.reqdate), 'yyyy/MM/dd'),
            salaryMonth: o.salarydate,
            bank: o.bank,
            requestPayment: o.payway?.paytype,
            requestPaymentName: o.payway?.payname,
            curr: o.currency,
            appliedAmount: o.amount,
            digest: o.digest,
            remarks: o.remarks,
            id: ++this.keyId,
            disabled: false,
          };
        });
        if (dataList.length > 0) {
          // 確認dataList中公司別都有包含在公司清單中，避免匯入的資料不包含使用者公司別
          const companyCategories = this.companyList.map(c => c.companyCategory);
          const invalidCompanies = dataList
            .map(d => d.companyCategory)
            .filter((value, index, self) => self.indexOf(value) === index)
            .filter(c => !companyCategories.includes(c));
          if (invalidCompanies.length > 0) {
            this.message.error(
              this.translate.instant('import-fail-company-not-exist') + invalidCompanies.join(', '),
              { nzDuration: 6000 }
            );
            this.isSpinning = false;
            this.isSaveLoading = false;
            return;
          }
          // 計算匯率
          await Promise.all(dataList.map(async (item) => {
            const rate = await this.calculateExchangeRate(item.curr, this.curr);
            item.exchangeRate = rate;
            const toLocalRaw = Number(item.appliedAmount) * Number(rate);
            item.toLocalAmt = this.area === 'TW' ? Math.round(toLocalRaw) : Number(toLocalRaw.toFixed(2));
          }));
          this.listTableData = dataList;
          if (this.listTableData.length > 0) {
            await this.uploadRequiresattachment();
          }

          // 重新編排 seq 順序
          this.commonSrv.reorderSeq('seq', this.listTableData);
          this.listTableData = [...this.listTableData];
          // 同步 FormArray
          this.syncDataToFormArray();
          // 在批量上傳完成後，更新公司別統計
          this.updateCompanySummary();
          // 統計
          this.setStatistic();
        }
        this.addloading = false;
        this.editloading = false;
        this.batchUploadModal = false;
        this.showModal = false;
      } else
        this.message.error(
          this.translate.instant('operate-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error')),
          { nzDuration: 6000 }
        );
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }
  /**
   * 添加新项目
   */
  addItem(): void {
    this.addloading = true;
    this.resetFormData();
    this.showModal = true;
  }
  /**
   * 编辑行
   */
  async editRow(id: number): Promise<void> {

    this.editloading = true;
    // 取得編輯行資料
    let rowFormData = this.listTableData.filter((d) => d.id == id)[0];
    // 設定成本部門
    this.costdeptid.deptId = rowFormData.expenseAttribDept;
    // 等待公司別變更完成（確保 sceneList 已載入）
    await this.companyCategoryChange(rowFormData.companyCategory);

    this.deptList = [];
    // 先加入使用者部門
    if (this.headForm.controls.dept.value) {
      this.deptList.push({
        deptId: this.headForm.controls.dept.value,
        deptName: this.applicantInfo?.deptid === this.headForm.controls.dept.value ? this.applicantInfo?.deptname : '',
        deptLabel: this.headForm.controls.dept.value
      });
    }
    // 如果與使用者部門不同再加入編輯資料的部門
    if (rowFormData.expenseAttribDept &&
      rowFormData.expenseAttribDept !== this.headForm.controls.dept.value) {
      this.deptList.push({
        deptId: rowFormData.expenseAttribDept,
        deptName: '',
        deptLabel: rowFormData.expenseAttribDept
      });
    }
    // 載入廠商資料
    if (rowFormData.vendorCode) {
      this.getVendorData(rowFormData.vendorCode);
    }

    // 存費用名稱
    const sceneData = this.sceneList.find(s => s.id === rowFormData.sceneCode);
    this.expname = this.resolveExpenseName(sceneData?.expcode, rowFormData.companyCategory);

    this.listForm.reset(rowFormData);
    // 設置 seq（編輯時保留原有 seq）
    if (rowFormData.seq) {
      this.listForm.controls.seq.setValue(rowFormData.seq);
    }

    // 編輯 vendorCode 帶出 vendorName
    if (rowFormData.vendorCode) {
      this.listForm.controls.vendorCode.setValue(rowFormData.vendorCode);
      this.listForm.controls.vendorName.setValue(rowFormData.vendorName, { emitEvent: false });
    }

    // 銀行
    if (rowFormData.bank && !this.bankList.includes(rowFormData.bank)) {
      this.bankList.push(rowFormData.bank);
    }
    this.listForm.controls.bank.setValue(rowFormData.bank);

    // reset 後重新判斷是否需要顯示費用歸屬部門（此時 sceneList 已確保有資料）
    this.costDeptList = [];
    this.showCostDeptId = false;
    if (rowFormData.sceneCode) {
      const sceneData = this.sceneList.find(s => s.id === rowFormData.sceneCode);
      if (sceneData && sceneData.costcenter && sceneData.costcenter.trim() !== '') {
        this.showCostDeptId = true;
        // 載入費用歸屬部門下拉選單並設定值
        if (rowFormData.costdeptid) {
          this.costDeptList = [{
            deptId: rowFormData.costdeptid,
            deptName: '',
            deptLabel: rowFormData.costdeptid
          }];
          this.getCostDeptList(rowFormData.costdeptid);
          this.listForm.controls.costdeptid.setValue(rowFormData.costdeptid, { emitEvent: false });
        }
      }
    }
    this.showModal = true;
    this.editloading = false;
  }
  /**
   * 删除行
   */
  deleteRow(id: number = -1): void {
    this.deleteloading = true;
    if (id == -1) {
      //多选操作
      this.listTableData = this.listTableData.filter(
        (d) => !this.setOfCheckedId.has(d.id)
      );
      this.setOfCheckedId.clear();
    } else {
      this.listTableData = this.listTableData.filter((d) => d.id != id);
      this.setOfCheckedId.delete(id);
    }
    // 重新編排 seq 順序（rq701 不需要同步檔案和發票）
    this.commonSrv.reorderSeq('seq', this.listTableData);
    // 同步數據到 FormArray
    this.syncDataToFormArray();
    // 更新公司別統計
    this.updateCompanySummary();
    // 重新計算選中狀態
    this.refreshCheckedStatus();

    this.setStatistic();
    this.deleteloading = false;
  }
  /**
   * 同步 listTableData 到 FormArray
   */
  syncDataToFormArray(): void {
    // 清空現有的 FormArray
    while (this.detailFormArray.length !== 0) {
      this.detailFormArray.removeAt(0);
    }
    // 為每一筆 listTableData 建立對應的 FormGroup
    this.listTableData.forEach(item => {
      const rowFormGroup = this.fb.group({
        id: [item.id],
        seq: [item.seq], // 明細編號（項目）
        companyCategory: [item.companyCategory],
        companyCode: [item.companyCode],
        expenseAttribDept: [item.expenseAttribDept],
        costdeptid: [item.costdeptid],
        exchangeRate: [item.exchangeRate],
        sceneCode: [item.sceneCode],
        scenarioTypeName: [item.scenarioTypeName],
        expcode: [item.expcode],
        acctcode: [item.acctcode],
        acctname: [item.acctname],
        feeDate: [item.feeDate, [Validators.required, this.dateValidator]],
        salaryMonth: [item.salaryMonth, [Validators.required]],
        bank: [item.bank],
        requestPayment: [item.requestPayment],
        requestPaymentName: [item.requestPaymentName],
        curr: [item.curr],
        appliedAmount: [item.appliedAmount, [Validators.required]],
        toLocalAmt: [item.toLocalAmt],
        digest: [item.digest],
        remarks: [item.remarks],
        disabled: [item.disabled],
        vendorCode: [item.vendorCode],
        vendorName: [item.vendorName],
        requiresattachment: [item.requiresattachment],
      });
      // 監聽 feeDate 變更
      rowFormGroup.get('feeDate')?.valueChanges.subscribe(newDate => {
        if (newDate) {
          const formattedDate = format(new Date(newDate), 'yyyy/MM/dd');
          // 更新對應的 listTableData
          const targetItem = this.listTableData.find(dataItem => dataItem.id === item.id);
          if (targetItem) {
            targetItem.feeDate = formattedDate;
            // 更新公司別統計
            this.updateCompanySummary();
          }
        }
      });
      // 監聽費用所屬期（與表單同步）
      rowFormGroup.get('salaryMonth')?.valueChanges.subscribe((v) => {
        const targetItem = this.listTableData.find(dataItem => dataItem.id === item.id);
        if (targetItem) {
          targetItem.salaryMonth = v;
        }
      });
      // 監聽 appliedAmount 變更
      rowFormGroup.get('appliedAmount')?.valueChanges.subscribe(newAmount => {
        if (newAmount !== null && newAmount !== undefined) {
          // 更新對應的 listTableData
          const targetItem = this.listTableData.find(dataItem => dataItem.id === item.id);
          if (targetItem) {
            targetItem.appliedAmount = newAmount;
            // 更新統計
            this.setStatistic();
            // 更新公司別統計
            this.updateCompanySummary();
            // 更新明細的 toLocalAmt 重新用匯率計算；TW 地區四捨五入到整數
            const toLocalRaw = targetItem.appliedAmount * targetItem.exchangeRate;
            targetItem.toLocalAmt = this.area === 'TW' ? Math.round(toLocalRaw) : Number(toLocalRaw.toFixed(2));
            rowFormGroup.get('toLocalAmt')?.setValue(targetItem.toLocalAmt);
          }
        }
      });
      this.detailFormArray.push(rowFormGroup);
    });

    // 同步完成後重新計算選中狀態
    this.refreshCheckedStatus();
  }

  /**
   * 明細「費用所屬期」編輯後離開輸入框時，呼叫 Summary（GenerateSummary）重新組成摘要（digest）
   */
  onSalaryMonthBlur(rowIndex: number): void {
    if (this.isReturned) {
      return;
    }
    const rowFormGroup = this.detailFormArray.at(rowIndex) as UntypedFormGroup;
    if (!rowFormGroup) {
      return;
    }
    const id = rowFormGroup.get('id')?.value;
    const targetItem = this.listTableData.find((d) => d.id === id);
    if (!targetItem) {
      return;
    }
    const salaryMonth = rowFormGroup.get('salaryMonth')?.value;
    targetItem.salaryMonth = salaryMonth;
    if (salaryMonth == null || String(salaryMonth).trim() === '') {
      return;
    }

    const sceneData = this.sceneList.find((s) => s.id === targetItem.sceneCode);
    const scenarioTypeName = sceneData?.senarioname ?? targetItem.scenarioTypeName;
    const keyword = sceneData?.keyword ?? '';

    const param = {
      feeDate: targetItem.feeDate,
      summary: salaryMonth,
      scenarioTypeName,
      keyword,
      digest: targetItem.remarks ?? '',
      payname: targetItem.bank,
      company: targetItem.companyCategory,
      companycode: targetItem.companyCode,
    };

    this.Service.Post(URLConst.AssembleDigest, param).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status === 1) {
          targetItem.digest = res.body.data;
          rowFormGroup.get('digest')?.setValue(res.body.data, { emitEvent: false });
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }

  /**
   * 從 FormArray 同步數據回 listTableData
   */
  syncFormArrayToData(): void {
    if (this.detailFormArray.length === this.listTableData.length) {
      this.detailFormArray.controls.forEach((formGroup, index) => {
        const formValue = formGroup.value;
        this.listTableData[index] = { ...this.listTableData[index], ...formValue };
      });
    }
  }
  /**
   * 确认操作
   */
  handleOk(): void {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.listForm.valid) {
      Object.values(this.listForm.controls).forEach((control) => {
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
      return;
    }

    let amount = this.listForm.controls.appliedAmount.value;
    if (amount == 0) {
      this.message.error(this.translate.instant('amount-zero-error'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    this.setListTableData();
  }
  /**
   * 设置列表表格数据
   */
  async setListTableData(): Promise<void> {
    // 需款日期
    let feeDType = typeof this.listForm.controls.feeDate.value;
    if (this.listForm.controls.feeDate.value != null && feeDType != 'string') {
      let feeDate =
        this.listForm.controls.feeDate.value == null
          ? null
          : format(this.listForm.controls.feeDate.value, 'yyyy/MM/dd');
      this.listForm.controls.feeDate.setValue(feeDate);
    }
    let sceneData = this.sceneList.filter(
      (o) => o.id == this.listForm.controls.sceneCode.value
    )[0];
    let data = this.listForm.getRawValue();
    // 匯率
    this.exchangeRate = await this.calculateExchangeRate(data.curr, this.curr);
    data['scenarioTypeName'] = sceneData.senarioname;
    data['requestPaymentName'] = this.paymentWayList
      .filter((t) => t.value == data.requestPayment)
      .map((t) => this.commonSrv.getLocalizedName(t.name, t.nameZhcn, t.nameZhtw, t.nameEs, t.nameVn, t.nameCz))[0];
    data['expcode'] = sceneData.expcode;
    data['expname'] = this.resolveExpenseName(sceneData.expcode, data.companyCategory);
    data['acctcode'] = sceneData.acctcode;
    data['acctname'] = sceneData.acctname;
    // 廠商
    const vendorCode = data.vendorCode;
    const v = (this.vendorList || []).find((o: any) => o.vendorCode == vendorCode);
    data['vendorCode'] = vendorCode ?? null;
    data['vendorName'] = v?.vendorName ?? null;
    data['exchangeRate'] = this.exchangeRate;
    const toLocalRaw = data.appliedAmount * this.exchangeRate;
    data['toLocalAmt'] = this.area === 'TW' ? Math.round(toLocalRaw) : Number(toLocalRaw.toFixed(2));
    data['requiresattachment'] = sceneData.requiresattachment ?? false;

    // MY 地區且明細有選擇 VCF（vendorCode 有值）：以 VCF 的 account_number 對應銀行 code，帶入銀行 name 至明細
    if (this.area === 'MY' && (data.vendorCode != null && String(data.vendorCode).trim() !== '')) {
      const accountNumber = String(data.vendorCode).trim();
      const matchedBank = (this.bankListWithCode || []).find(
        (b) => (b.code || '').trim() === accountNumber
      );
      if (matchedBank && matchedBank.name) {
        data['bank'] = matchedBank.name;
      } else {
      }
    }

    // 費用歸屬部門
    const rowId = this.listForm.controls.id.value;
    const editIndex = this.listTableData.findIndex(o => o.id === rowId);
    const isEditMode = editIndex > -1;
    // 新增設置 seq；編輯保留原有 seq
    if (!isEditMode) {
      data['seq'] = this.listTableData.length + 1;
    } else {
      data['seq'] = this.listTableData[editIndex].seq || this.listTableData.length + 1;
    }
    // 增加摘要组装
    let param = {
      feeDate: data.feeDate,
      summary: data.salaryMonth,
      scenarioTypeName: sceneData.senarioname,
      keyword: sceneData.keyword,
      digest: data.remarks,
      payname: data.bank,
      company: data.companyCategory,
      companycode: data.companyCode,
    };
    this.Service.Post(URLConst.AssembleDigest, param).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          data.digest = res.body.data;
          if (isEditMode) {
            // 編輯時保留原列位置與 seq，避免使用者找不到剛編輯的那筆
            this.listTableData[editIndex] = { ...this.listTableData[editIndex], ...data };
          } else {
            this.listTableData.push(data);
            // 新增時重新編排 seq 順序
            this.commonSrv.reorderSeq('seq', this.listTableData);
          }
          this.listTableData = [...this.listTableData];
          // 同步數據到 FormArray
          this.syncDataToFormArray();
          // 更新公司別統計
          this.updateCompanySummary();

          this.setStatistic();
          this.showModal = false;
          this.isSaveLoading = false;
          this.addloading = false;
          this.editloading = false;
          this.isSpinning = false;
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }
  /**
   * 设置统计信息
   */
  setStatistic(): void {
    if (this.listTableData.length > 0) {
      this.headForm.controls.emplid.disable({ emitEvent: false });
    } else {
      this.headForm.controls.emplid.enable({ emitEvent: false });
      // 當沒有資料時，清空選中狀態
      this.setOfCheckedId.clear();
      this.refreshCheckedStatus();
    }
    let appliedTotal = 0;
    this.listTableData.map((o) => {
      appliedTotal += Number(o.toLocalAmt);
    });
    this.headForm.controls.appliedTotal.setValue(
      appliedTotal
    );
    this.headForm.controls.actualTotal.setValue(
      appliedTotal
    );
  }
  /**
   * 处理取消操作
   */
  handleCancel(): void {
    this.showModal = false;
    this.addloading = false;
    this.editloading = false;
  }
  /**
   * 上传
   */
  beforeUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      let uploadedFile;

      // 檢查檔案大小是否為 0KB
      if (file.size === 0) {
        this.message.error(
          this.translate.instant('File size cannot be 0KB.'),
          { nzDuration: 6000 }
        );
        observer.next(false); // 阻止上傳
        observer.complete();
        return; // 直接結束，不執行後續邏輯
      }

      // 檢查是否為批量上傳模式
      if (this.batchUploadModal) {
        uploadedFile = this.batchUploadList.filter(
          (o) => o.originFileObj?.name == file.name
        );
      } else {
        // 檢查一般附件列表中是否已存在
        uploadedFile = this.attachmentList.filter(
          (o) => o.originFileObj?.name == file.name
        );

        // 如果不是一般附件，可能是公司別附件，不需特別檢查（因為是分開的 upload 區域）
      }

      let upload = uploadedFile.length == 0;
      if (!upload) {
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('has-been-uploaded-that'),
            uploadedFile[0].originFileObj?.name,
            uploadedFile[0].name
          ),
          { nzDuration: 6000 }
        );
      } else {
        upload = !(this.batchUploadList.length > 0 && this.batchUploadModal);
        if (!upload) {
          this.message.error(
            this.translate.instant('can-upload-only-one-item'),
            { nzDuration: 6000 }
          );
        }
      }
      observer.next(upload);
      observer.complete();
    });
  };
  /**
   * 处理文件上传状态变化
   */
  handleChange(info: NzUploadChangeParam): void {
    let fileList = [...info.fileList];
    fileList = fileList.map((file) => {
      file.status = 'done';
      file.url = !file.url ? '...' : file.url;
      return file;
    });
    if (this.batchUploadModal) {
      this.batchUploadList = fileList;
    } else {
      this.attachmentList = fileList;
    }
  }
  /**
   * 检查参数
   */
  checkParam(isSave: boolean = false): boolean {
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

    if (!this.headForm.valid) {
      const invalidFields: string[] = [];

      Object.entries(this.headForm.controls).forEach(([fieldName, control]) => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });

          // 將欄位名稱添加到 invalidFields
          invalidFields.push(fieldName);
        }
      });

      // Log 出所有未正確輸入的欄位
      if (invalidFields.length > 0) {
        console.error('表單以下欄位有錯誤：', invalidFields);

        this.message.error(
          `${this.translate.instant('fill-in-form')} (${invalidFields.join(', ')})`,
          { nzDuration: 6000 }
        );
      }

      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }

    // 檢查明細資料
    if (this.listTableData.length == 0) {
      this.message.error(this.translate.instant('fill-in-detail'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }

    // 檢查是否有需要附件的公司別+需款日期+核決部門組合  (附件檢測 暫存都不需要)
    if (!isSave) {
      const requiredAttachmentGroups = this.checkRequiredAttachments();
      if (requiredAttachmentGroups.length > 0) {
        // 檢查這些組合是否有上傳附件
        const missingAttachments = requiredAttachmentGroups.filter(groupKey => {
          // 解析組合字串取得 companyCategory、rdate、expenseAttribDept
          const match = groupKey.match(/^(.+) \((.+)\) \((.+)\)$/);
          if (match) {
            const [, companyCategory, rdate, expenseAttribDept] = match;
            const summary = this.companySummaryData.find(s =>
              s.companyCategory === companyCategory &&
              s.rdate === rdate &&
              (s.expenseAttribDept ?? '') === (expenseAttribDept ?? '')
            );
            return !summary || summary.attachments.length === 0;
          }
          return true;
        });

        if (missingAttachments.length > 0) {
          const groupNames = missingAttachments.join('、');
          this.message.error(`${groupNames} ${this.translate.instant('required-for-attachment')}`, {
            nzDuration: 6000,
          });
          this.isSpinning = false;
          this.isSaveLoading = false;
          return false;
        }
      }

      // CN 地區根據報銷情景判斷附件是否為空
      if (this.companySummaryData.length > 0) {
        for (let index = 0; index < this.companySummaryData.length; index++) {
          const summary = this.companySummaryData[index];
          // 只有當該公司別+需款日期需要上傳附件時，才檢查
          if (summary.requiresAttachment && !summary.uploadList.length) {
            this.message.error(
              `${summary.companyCategory} (${summary.rdate}) (${summary.expenseAttribDept}) ${this.translate.instant('required-for-attachment')}`,
              { nzDuration: 6000 }
            );
            this.isSpinning = false;
            this.isSaveLoading = false;
            return false;
          }
        }
      }

    }

    return true;
  }
  /**
   * 檢查需要附件的公司別+需款日期組合
   */
  checkRequiredAttachments(): string[] {
    const requiredGroups: string[] = [];
    // 檢查每個明細項目
    this.listTableData.forEach(item => {
      if (item.companyCategory && item.feeDate && item.sceneCode && item.expenseAttribDept) {
        // 查找對應的場景資料
        const sceneData = this.sceneList.find(s => s.id === item.sceneCode);
        if (sceneData && sceneData.requiresattachment === true) {
          const groupKey = `${item.companyCategory} (${item.feeDate}) (${item.expenseAttribDept})`;
          // 如果該組合還沒有被加入必填清單，則加入
          if (!requiredGroups.includes(groupKey)) {
            requiredGroups.push(groupKey);
          }
        }
      }
    });
    return requiredGroups;
  }
  /**
   * 送出
   */
  submit(): void {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.checkParam(false)) return;
    // 組裝表單資料
    let formData = this.SetParam('submit');
    // 提交表單
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SubmitRq701,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        this.modal.success({
          nzTitle: this.translate.instant('submit-successfully'),
          nzContent: `<p>Request NO: ${res.body.data.rno}</p>`,
          nzOkText: this.translate.instant('createNew'),
          nzClosable: false,
          nzOnOk: () => this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
            this.router.navigate(['/ers/rq701']);
          })   // reset form data
        });
      } else
        this.message.error(
          this.translate.instant('submit-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error')),
          { nzDuration: 6000 }
        );
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }
  /**
   * 保存模板：先彈出名稱輸入視窗
   */
  save(): void {
    if (!this.checkParam(true)) return;
    this.saveTemplateNameInput = this.templateName;
    this.saveTemplateModal = true;
  }

  /**
   * 使用者於名稱輸入視窗按確定後執行
   */
  confirmSaveTemplate(): void {
    const nameToSave = this.saveTemplateNameInput?.trim() ?? '';
    this.saveTemplateModal = false;

    const doSave = () => {
      this.isSpinning = true;
      this.isSaveLoading = true;
      const formData = this.SetParam('save', nameToSave);
      this.Service.Post(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SaveRq701,
        formData
      ).subscribe((res) => {
        if (res && res.status === 200 && res.body.status === 1) {
          this.message.success(
            this.translate.instant('save-successfully') +
            `Request NO: ${res.body.data.rno}`
          );
          this.headForm.controls.rno.setValue(res.body.data.rno);
          this.istemplate = 'Y';
          this.istemp = 'Y';
          this.templateName = nameToSave;
          if (!this.cuser) {
            this.cuser = this.userInfo?.emplid;
          }
        } else {
          this.message.error(
            this.translate.instant('save-failed') +
            (res.status === 200
              ? res.body.message
              : this.translate.instant('server-error')),
            { nzDuration: 6000 }
          );
        }
        this.isSpinning = false;
        this.isSaveLoading = false;
      });
    };

    // 舊模板才需要覆蓋確認
    if (this.istemplate === 'Y') {
      this.modal.confirm({
        nzTitle: this.translate.instant('confirm-overwrite-template'),
        nzOkText: this.translate.instant('button.confirm'),
        nzCancelText: this.translate.instant('cancel'),
        nzOnOk: () => doSave()
      });
    } else {
      doSave();
    }
  }
  /**
   * 暫存
   */
  draft(): void {
    const doDraft = () => {
      this.isSpinning = true;
      this.isSaveLoading = true;
      if (!this.checkParam(true)) return;
      let formData = this.SetParam('draft');
      this.Service.Post(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SaveRq701,
        formData
      ).subscribe((res) => {
        if (res && res.status === 200 && res.body.status === 1) {
          this.message.success(
            this.translate.instant('save-successfully') +
            `Request NO: ${res.body.data.rno}`
          );
          this.headForm.controls.rno.setValue(res.body.data.rno);
          this.istemplate = 'N';
          this.istemp = 'Y';
          if (!this.cuser) {
            this.cuser = this.userInfo?.emplid;
          }
        } else
          this.message.error(
            this.translate.instant('save-failed') +
            (res.status === 200
              ? res.body.message
              : this.translate.instant('server-error')),
            { nzDuration: 6000 }
          );
        this.isSpinning = false;
        this.isSaveLoading = false;
      });
    };

    // 模板改暫存：提示「暫存後送出此模板將不再保留」
    if (this.istemplate === 'Y') {
      this.modal.confirm({
        nzTitle: this.translate.instant('tips'),
        nzContent: this.translate.instant('rq701-template-to-draft-warning'),
        nzOkText: this.translate.instant('button.confirm'),
        nzCancelText: this.translate.instant('cancel'),
        nzOnOk: () => doDraft()
      });
      return;
    }

    doDraft();
  }
  /**
   * 組裝送出的 FormData
   */
  SetParam(status: string, templateNameOverride?: string): FormData {

    const formData = new FormData();

    // 所有情境都帶上 rno（新送出時 form 中 rno 為 null）
    const rno = this.headForm.controls.rno.value;

    // 依操作類型決定 istemplate / istemp
    let headIstemplate: string;
    let headIstemp: string;
    if (status === 'save') {
      headIstemplate = 'Y';
      headIstemp = 'Y';
    } else if (status === 'draft') {
      headIstemplate = 'N';
      headIstemp = 'Y';
    } else {
      // submit：傳遞來源單旗標，讓後端判斷拆單規則；新送出（無 rno）時為 N/N
      headIstemplate = rno ? this.istemplate : 'N';
      headIstemp = rno ? this.istemp : 'N';
    }

    // 是否存在於外幣 (只有一種外幣才會在 Cash_amount 儲存外幣)
    const forexCurr = this.listTableData
      .filter((data, index, self) =>
        self.findIndex(item => item.curr === data.curr) === index // 依据 curr 去重
      )
      .filter(data => data.curr !== this.curr); // 去掉固定本位幣

    // 單據標頭
    const headData = {
      rno: rno,
      cname: this.headForm.controls.payee.value,
      deptid: this.headForm.controls.dept.value,
      ext: this.headForm.controls.ext.value,
      projectcode: this.headForm.controls.projectCode.value,
      applicationReason: this.headForm.controls.applicationReason.value,
      currency: this.curr,
      payeeId: this.headForm.controls.emplid.value,
      payeename: this.headForm.controls.payee.value,
      company: this.selectedCompany,
      companySap: this.selectedCompanySap,
      status: this.headForm.controls.status.value,
      istemplate: headIstemplate,
      istemp: headIstemp,
      template_name: templateNameOverride !== undefined ? templateNameOverride : this.templateName,
    };
    formData.append('head', JSON.stringify(headData));
    // 明細帶 companycode(站點) 與 company(公司別)
    const listData = this.listTableData.map((o) => {
      const sceneData = this.sceneList.find(s => s.id === o.sceneCode);
      const expcode = o.expcode ?? sceneData?.expcode;
      return {
        rno: rno,
        seq: o.seq,
        expcode,
        expname: this.resolveExpenseName(expcode, o.companyCategory),
        senarioid: o.sceneCode,
        senarioname: o.scenarioTypeName,
        companycode: o.companyCode,
        company: o.companyCategory,
        rdate: o.feeDate,
        summary: o.salaryMonth,
        currency: o.curr,
        deptid: o.expenseAttribDept,
        costdeptid: o.costdeptid,
        basecurr: this.curr,
        amount1: Number(o.appliedAmount),
        rate: o.exchangeRate || 1,
        baseamt: this.formatService.roundMoneyByCurrency(Number(o.toLocalAmt), this.curr),
        amount: Number(o.appliedAmount),
        acctcode: o.acctcode,
        acctname: o.acctname,
        bank: o.bank,
        remarks: o.remarks,
        paytyp: o.requestPayment,
        payname: o.requestPaymentName,
        vendorCode: o.vendorCode,
        vendorCodeName: o.vendorName,
        projectcode: this.headForm.controls.projectCode.value,
        payeeId: this.headForm.controls.emplid.value,
        payeename: this.headForm.controls.payee.value,
      };
    });
    formData.append('detail', JSON.stringify(listData));
    // 不使用 inv
    formData.append('inv', JSON.stringify([]));
    // 僅使用公司別+需款日期統計表格的附件
    let item = 0;
    let seq = 1;
    const attachmentData = [];
    this.companySummaryData.forEach((summary) => {
      (summary.uploadList || []).forEach((file: any) => {
        attachmentData.push({
          rno: rno,
          // 對應資料行
          seq: seq,
          // 一行資料的檔案數量
          item: item++,
          filetype: file.type,
          filename: file.name,
          path: file.path,
          ishead: 'Y',
          status: 'F',
          key: file.uid,
          company: summary.companyCategory,
          rdate: summary.rdate, // 新增需款日期
          deptid: summary.expenseAttribDept, // 新增核決部門（拆分條件）
        });
      });
      seq++;
    });
    formData.append('file', JSON.stringify(attachmentData));
    // 避免含千分位字串（不設預設值，避免靜默錯誤）
    const toNumber = (v: any) => Number(v.toString().replace(/,/g, ''));
    // 每公司別+需款日期+核決部門一筆
    const amountList = this.companySummaryData.map(s => ({
      rno: rno,
      currency: this.curr,
      amount: this.formatService.roundMoneyByCurrency(toNumber(s.totalAmount), this.curr),
      actamt: this.formatService.roundMoneyByCurrency(toNumber(s.totalAmount), this.curr),
      company: s.companyCategory,
      rdate: s.rdate,
      deptid: s.expenseAttribDept,
      forex: forexCurr.length === 1 ? forexCurr[0].curr : this.curr,
      forexamount: forexCurr.length === 1
        ? this.formatService.roundMoneyByCurrency(toNumber(s.totalAmount) * forexCurr[0].exchangeRate, forexCurr[0].curr)
        : this.formatService.roundMoneyByCurrency(toNumber(s.totalAmount), this.curr),
      // 新建單據：外幣實際金額預設與申請金額一致（後續若財務調整才會不同）
      forexactamt: forexCurr.length === 1
        ? this.formatService.roundMoneyByCurrency(toNumber(s.totalAmount) * forexCurr[0].exchangeRate, forexCurr[0].curr)
        : this.formatService.roundMoneyByCurrency(toNumber(s.totalAmount), this.curr),
    }));
    formData.append('amount', JSON.stringify(amountList));

    // 二進位檔案：以 uid 當欄位名加入，後端 SaveFile 會用 key 過濾，只上傳屬於子單的檔案
    this.companySummaryData.forEach((summary) => {
      (summary.uploadList || []).forEach((file: any) => {
        formData.append(file.uid, file.originFileObj);
      });
    });
    return formData;
  }
  /**
   * 彈窗中公司別變更處理
   */
  async companyCategoryChange(companyCategory: string): Promise<void> {
    // 如果公司和原本不同才處理
    if (this.listForm.controls.companyCode.value !== companyCategory) {
      // 清空相關下拉選單
      this.listForm.controls.companyCode.setValue(null);
      this.listForm.controls.sceneCode.setValue(null);
      this.listForm.controls.bank.setValue(null);
      this.listForm.controls.expenseAttribDept.setValue(null);
      this.listForm.controls.vendorCode.setValue(null);
      this.listForm.controls.costdeptid.setValue(null);
      this.costDeptList = [];
      this.showCostDeptId = false;
      // 更新當前選擇公司的區域
      const selectedCompany = this.companyList.find(c => c.companyCategory === companyCategory);
      this.area = selectedCompany?.area || '';
      // 區域為 CN/VN/MY 銀行為必填並可下拉選取，其他區域廠商為必填
      const bankControl = this.listForm.controls.bank;
      const vendorCodeControl = this.listForm.controls.vendorCode;
      if (this.area == 'CN') {
        bankControl.setValidators([Validators.required]);
        vendorCodeControl.clearValidators();
        // CN 區域自動帶入固定 vendorCode
        this.listForm.controls.vendorCode.setValue('Z800001');
      } else if (this.area == 'VN') {
        bankControl.setValidators([Validators.required]);
        vendorCodeControl.clearValidators();
        this.listForm.controls.vendorCode.setValue(null);
      } else {
        bankControl.clearValidators();
        vendorCodeControl.setValidators([Validators.required]);
      }
      bankControl.updateValueAndValidity();
      vendorCodeControl.updateValueAndValidity();
      // 獲取公司站點列表
      this.getCompanyCodeList(companyCategory);
      // 在明細彈窗中切換公司別時，先清空場景列表，避免保留其他公司別的資料
      this.sceneList = [];
      // 等待場景列表載入完成
      await this.getSceneList(companyCategory);
      this.getBankList(companyCategory);
      if (this.area === 'MY') {
        this.getBankListWithCode(companyCategory);
      } else {
        this.bankListWithCode = [];
      }
      // 取部門
      if (this.costdeptid.deptId) {
        this.getDeptList(this.costdeptid.deptId);
      }
    }
  }
  /**
   * 獲取銀行清單（含 code、name），供 MY 地區以 VCF account_number 對應銀行名稱
   */
  getBankListWithCode(companyCategory: string): void {
    if (!companyCategory) {
      this.bankListWithCode = [];
      return;
    }
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetBankListWithCode + `?company=${encodeURIComponent(companyCategory)}`,
      null
    ).subscribe({
      next: (res) => {
        if (res && res.status === 200 && Array.isArray(res.body?.data)) {
          this.bankListWithCode = (res.body.data as any[]).map((b: any) => ({
            code: (b.code ?? '').toString().trim(),
            name: (b.name ?? '').toString().trim()
          })).filter((b: { code: string; name: string }) => b.code !== '' || b.name !== '');
        } else {
          this.bankListWithCode = [];
        }
      },
      error: (err) => {
        this.bankListWithCode = [];
      }
    });
  }
  /**
   * 获取公司站点列表
   */
  getCompanyCodeList(companyCategory: string) {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCompanySiteListByCategory,
      { companyCategory: companyCategory }
    ).subscribe(async (res) => {
      if (res && res.status === 200 && res.body?.data) {
        // 取出 company 並去重
        const uniqueCompanies = Array.from(
          new Set(res.body.data.map((item) => item.company))
        );
        // 建立公司代碼
        const tempCompanyCodeList = uniqueCompanies.map((companyCode) => ({
          companyCode,
          companyName: companyCode
        }));
        // 公司代碼資訊
        const namePromises = tempCompanyCodeList.map(async (item) => {
          try {
            const nameRes = await firstValueFrom(
              this.Service.doGet(
                this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCompanyByCode,
                { CompanyCode: item.companyCode, Language: this.translate.currentLang }
              )
            );
            if (nameRes && nameRes.status === 200 && nameRes.body?.data) {
              item.companyName = item.companyCode + ' - ' + (nameRes.body.data.descrShort || '');
            }
          } catch (error) {
            console.error('獲取公司名稱失敗:', item.companyCode, error);
          }
          return item;
        });
        // 等所有請求完成
        try {
          this.companyCodeList = await Promise.all(namePromises);
        } catch (error) {
          console.error('處理公司名稱錯誤:', error);
          this.companyCodeList = tempCompanyCodeList;
        }

      } else {
        this.companyCodeList = [];
      }
    });
  }
  /**
   * 更新公司別統計資料
   */
  updateCompanySummary(): void {
    // 如果沒有明細資料，清空統計並返回
    if (!this.listTableData || this.listTableData.length === 0) {
      this.companySummaryData = [];
      return;
    }
    // 從明細資料中提取所有出現的公司別+需款日期+核決部門組合
    const uniqueCompanyRdateGroups = [...new Set(
      this.listTableData
        .filter(item => item.companyCategory && item.feeDate && item.expenseAttribDept) // 過濾掉空值
        .map(item => {
          const key = this.getCompanyRdateKey(item.companyCategory, item.feeDate, item.expenseAttribDept);
          return key;
        })
    )];
    // 建立新的統計資料，但保留原有的附件資訊
    const newCompanySummaryData: CompanySummary[] = [];

    uniqueCompanyRdateGroups.forEach(key => {
      if (key && key.includes('||')) {
        const [companyCategory, rdate, expenseAttribDept] = key.split('||');
        if (companyCategory && rdate) {
          const companyRdateItems = this.listTableData.filter(item =>
            item.companyCategory === companyCategory &&
            item.feeDate === rdate &&
            (item.expenseAttribDept ?? '') === (expenseAttribDept ?? '')
          );
          const totalAmount = companyRdateItems.reduce((sum, item) => sum + (Number(item.toLocalAmt) || 0), 0);

          // 判斷該公司別+需款日期組合是否需要上傳附件
          // 只要有任一明細的報銷情景需要上傳附件，該組合就需要上傳
          const requiresAttachment = companyRdateItems.some(item => {
            if (item.requiresattachment) {
              return item.requiresattachment;
            }
            else if (item.sceneCode) {
              const sceneData = this.sceneList.find(s => s.id === item.sceneCode);
              return sceneData && sceneData.requiresattachment === true;
            }
            return false;
          });

          // 查找原有的統計資料，保留附件資訊
          const existingSummary = this.companySummaryData.find(s =>
            s.companyCategory === companyCategory &&
            s.rdate === rdate &&
            (s.expenseAttribDept ?? '') === (expenseAttribDept ?? '')
          );
          // 合併既有 uploadList + 後端回填 uploadList，依 name+url 去重
          const oldUploadList = existingSummary?.uploadList ?? [];
          const serverUploadList = this.initialCompanyUploadList[key] ?? [];
          const mergedMap = new Map<string, NzUploadFile>();

          // 優先保留後端回填的檔案（有實際 URL）
          [...serverUploadList, ...oldUploadList].forEach(f => {
            // 只保留有名稱且 URL 不是臨時佔位符的檔案
            if (f.name && f.url && f.url !== '...') {
              const mapKey = `${f.name}||${f.url}`;
              if (!mergedMap.has(mapKey)) mergedMap.set(mapKey, f);
            } else if (f.name && f.url === '...') {
              // 新上傳的檔案（URL 為 '...'），用 name+uid 作為 key
              const mapKey = `${f.name}||${f.uid ?? ''}`;
              if (!mergedMap.has(mapKey)) mergedMap.set(mapKey, f);
            }
          });
          const mergedUploadList = Array.from(mergedMap.values());
          newCompanySummaryData.push({
            companyCategory,
            expenseAttribDept: expenseAttribDept ?? '',
            rdate,
            totalAmount,
            requiresAttachment,
            attachments: mergedUploadList
              .filter(f => f.name) // 只保留有名稱的附件
              .map(f => ({
                name: f.name,
                url: f.url
              })),
            uploadList: mergedUploadList,
          });
        }
      }
    });
    this.companySummaryData = [...newCompanySummaryData];
  }
  /**
   * 更新公司別附件資訊
   */
  updateCompanyAttachments(): void {
    // 這裡可以根據實際需求實作附件分組邏輯
    // 目前先清空，後續可以根據業務需求調整
    this.companySummaryData.forEach(summary => {
      summary.attachments = [];
    });
  }
  /**
   * 處理公司別+需款日期附件上傳變更
   */
  handleCompanyAttachmentChange(info: NzUploadChangeParam, companyCategory: string, rdate: string, expenseAttribDept: string): void {
    let fileList = [...info.fileList];
    fileList = fileList.map((file) => {
      file.status = 'done';
      // 參考 rq401，新上傳的檔案 URL 設為 '...'
      file.url = !file.url ? '...' : file.url;
      return file;
    });

    // 更新對應公司+需款日期的上傳列表
    const summary = this.companySummaryData.find(s =>
      s.companyCategory === companyCategory &&
      s.rdate === rdate &&
      (s.expenseAttribDept ?? '') === (expenseAttribDept ?? '')
    );
    if (summary) {
      summary.uploadList = fileList;
      // 只保留有效的附件資訊
      summary.attachments = fileList
        .filter(file => file.name)
        .map(file => ({
          name: file.name,
          url: file.url
        }));
      // 強制更新視圖
      this.companySummaryData = [...this.companySummaryData];
    }
  }

  /**
   * 數字格式化顯示
   */
  formatter = this.formatService.numberFormatter;
  /**
   * 成本部門
   */
  async getGetCostDeptid(deptid: string, company: string): Promise<any> {
    if (!deptid || !company) return;

    const costDeptId = await this.commonSrv.getCostDeptid(deptid, company);
    if (costDeptId) {
      this.userInfo.costdeptid = costDeptId;
      this.costdeptid.deptId = costDeptId;
    }
  }
  /**
   * 表單控制項的錯誤訊息
   */
  public getErrorMessage(control: AbstractControl): string {
    if (control && control.errors) {
      if (control.hasError('required')) {
        // 使用 translate service 來取得翻譯後的文字
        return this.translate.instant('can-not-be-null');
      }
      if (control.hasError('date')) {
        return this.translate.instant('can-not-be-past-date');
      }
    }
    return '';
  }
  // 获取当前的 requestPayment 值
  get requestPayment(): string {
    return this.listForm.controls["requestPayment"].value;
  }
  /**
   * 計算匯率
   */
  /**
   * 計算匯率
   */
  public async calculateExchangeRate(baseCurr: string, curr: string): Promise<number> {
    return await this.commonSrv.calculateExchangeRate(baseCurr, curr);
  }

  /**
   * 更新附件上船狀態
   */
  public async uploadRequiresattachment(): Promise<void> {
    // 載入所有明細中出現的公司別的場景列表（確保能正確判斷 requiresAttachment）
    if (this.listTableData && this.listTableData.length > 0) {
      // 收集所有不同的公司別
      const uniqueCompanies = [...new Set(
        this.listTableData
          .filter(item => item.companyCategory)
          .map(item => item.companyCategory)
      )];

      // 初始化 sceneList
      this.sceneList = [];

      // 載入所有公司別的場景列表（合併到 sceneList）
      const sceneListPromises = uniqueCompanies.map(company => this.getSceneList(company));
      await Promise.all(sceneListPromises)

      // 判斷報銷情景 附件上傳
      this.listTableData.forEach(item => {
        const matchedScene = this.sceneList.find(scene => scene.id === item.sceneCode);
        if (matchedScene) {
          item.requiresattachment = matchedScene.requiresattachment || false;
        }
      });
    }
  }

  print() {
    this.commonSrv.print(new Set<string>([this.headForm.controls.rno.value]))
  }

  /**
   * 依費用代碼與公司別 area 取得費用類別名稱（對齊後端 GetExpenseNameByCodeAndArea）
   */
  resolveExpenseName(expcode: string | null | undefined, companyCategory?: string): string {
    if (!expcode) {
      return '';
    }
    const area = this.companyList.find((c) => c.companyCategory === companyCategory)?.area ?? this.area;
    const expenseItem = this.expensecodeList.find((item) => item.expcode === expcode);
    return this.commonSrv.getExpenseNameByArea(area, expenseItem);
  }

  /**
   * 获取费用代码列表
   */
  GetExpenseList() {
    this.expensecodeList = [];
    this.Service.doGet(URLConst.GetExpenseList, null).subscribe((res) => {
      if (res && res.status === 200) {
        this.expensecodeList = res.body.data;
      } else {
        this.message.error(res.message);
      }
    });
  }
}
