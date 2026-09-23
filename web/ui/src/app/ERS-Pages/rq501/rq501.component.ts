import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { UntypedFormBuilder, UntypedFormControl, UntypedFormGroup, Validators, } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, UploadFilter, } from 'ng-zorro-antd/upload';
import { ExceptionDetail, GeneralExpenseInfo, OverdueChargeAgainstDetail } from './classes/data-item';
import {
  DetailTableColumn,
  ExpenseTableColumn,
  ExpenseTableColumnMX,
  OvertimeMealExpenseTableColumn,
  DriveFuelExpenseTableColumn,
  chargeAgainstTableColumn,
} from './classes/table-column';
import { format } from 'date-fns';
import { Guid } from 'guid-typescript';
import { BehaviorSubject, firstValueFrom, Observable, Observer } from 'rxjs';
import { catchError, filter, map, switchMap } from 'rxjs/operators';
import { CommonService } from 'src/app/shared/service/common.service';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { HttpParams } from '@angular/common/http';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item';
import { ExcelGeneratorService } from 'src/app/shared/service/excel-generator.service';
import { ERSConstants } from 'src/app/common/constant';
import { debounceTime } from 'rxjs';
import { dateToString2, convertToAsiaTime, formatDateOnly } from 'src/app/shared/service/date';
import Decimal from 'decimal.js';
import { Approver } from '../bd002/classes/data-item';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { FormatService } from 'src/app/shared/service/format.service';

@Component({
  standalone: false,
  selector: 'app-rq501',
  templateUrl: './rq501.component.html',
  styleUrls: ['./rq501.component.scss'],
})
export class RQ501Component implements OnInit, OnDestroy {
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
    const expname = this.commonSrv.buildCashDetailExpenseFields(
      data,
      this.selectedArea,
      this.expensecodeList
    ).expname;
    if (!!expname && expname.toLowerCase().indexOf(input.toLowerCase()) >= 0) {
      return true;
    }
    return false;
  };
  screenWidth: any;
  headForm: UntypedFormGroup;
  listForm: UntypedFormGroup;
  listFormPayee: UntypedFormGroup;
  companyList = [] as BDcompanyCategory[];
  projectCodeList: any[] = [];
  currList: any[] = [];
  deptList: any[] = [];
  sceneList: any[];
  cityList: any[] = [];
  carTypeList: any[] = [];
  curr: string;
  costdeptid: string;
  isaccount: boolean = false;
  showModal: boolean = false;
  batchUploadModal: boolean = false;
  isSaveLoading: boolean = false;
  detailListTableColumn = DetailTableColumn;
  listTableColumn = ExpenseTableColumn;
  listTableColumnMX = ExpenseTableColumnMX;
  overtimeMealListTableColumn = OvertimeMealExpenseTableColumn;
  driveFuelListTableColumn = DriveFuelExpenseTableColumn;
  detailTableShowData: ExceptionDetail[] = [];
  listTableData: GeneralExpenseInfo[] = [];
  listOfAction = ['Delete'];
  keyId: number = 0;
  exTotalWarning: any[] = [];
  isSpinning = false;
  isAllUpload = true;
  vcfTipModel: boolean = false;
  exchangeRate = 1;
  fileList: NzUploadFile[] = [];
  attachList: NzUploadFile[] = [];
  attachmentList: NzUploadFile[] = [];
  batchUploadList: NzUploadFile[] = [];
  previewImage: string | undefined = '';
  previewVisible = false;
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
  };
  showPicList: boolean = false;
  isFirstLoading: boolean = true;
  frameSrc: SafeResourceUrl;
  drawerVisible: boolean = false;
  type: string = null;
  sampleUrl: string = null;
  sampleName: string = null;
  userInfo: any;
  formCode: string = 'CASH_4'; // 批量報銷的 formCode
  nameList: any[] = [];
  sceneKeyword: string = '';
  vcfcodeShowGroup: string = '';
  vcfcodeSampleUrl: string = '';
  expname: string = '';
  expensecodeList: any[] = [];
  taxRate: number = 0.25;
  selectedArea: string = '';
  selectedVatrate: number = 0;
  selectedCompanySap: string = '';
  canSave: boolean = true;
  selectedScenario: any;
  payeeList: any = [];
  pendingSceneId: any = null; // 暫存待設定的 scene ID
  isLoadingSceneList: boolean = false; // 防止重複調用 getSceneList
  unCheckBankCompanyLs: string[] = [];
  isReturned: boolean = false;
  attachmentNotice: string;
  selectedInvs: any[] = [];
  showChargeAgainst: boolean = false;
  overdueTableColumn = chargeAgainstTableColumn;
  chargeAgainstTableData: OverdueChargeAgainstDetail[] = [];
  chargeAgainstShowTableData: OverdueChargeAgainstDetail[] = [];
  selectedRno: string = null;
  advanceRemindCompany: string = '';
  totalInvoiceDetailList: any[] = [];
  selectedAdvanceRnos: string[] = [];
  shareCompany: boolean = false;
  shareSceneIds: any[] = [];
  searchChange$ = new BehaviorSubject('');
  onSearch(value: string): void {
    this.searchChange$.next(value);
  }
  isLoading = false;
  employeeInfoList: Approver[] = [];
  CompanysCanExpandByInvoices: string = '';

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private modal: NzModalService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    private commonSrv: CommonService,
    private formatService: FormatService,
    private router: Router,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
    public domSanitizer: DomSanitizer,
    private excelService: ExcelGeneratorService
  ) {
    this.navigationSubscription = this.router.events.subscribe((event: any) => {
      if (event instanceof NavigationEnd) {
        this.dataInitial();
      }
    });
    /**
     * 获取员工信息列表
     */
    const getEmployeeInfoList = (keyword: string): Observable<any> =>
      this.Service
        .doGet(URLConst.QueryEmployeeInfos + `?keyword=${keyword}`, null)
        .pipe(
          catchError((err, caught) => {
            console.log(err);
            throw err;
          }),
          map((res: any) => res.body.data),
          map((list: Approver[]) => list.map((item: any) => {
            return {
              emplid: item.emplid,
              name: item.name,
              nameA: item.nameA,
              display: lodashIsEmpty(lodashTrim(item.nameA)) ? item.name : item.nameA,
            } as Approver;
          })
          ),
        );

    const employeeInfoList$: Observable<Approver[]> = this.searchChange$
      .asObservable()
      .pipe(
        filter((keyword: string) => !lodashIsEmpty(lodashTrim(keyword)) && keyword.length >= 2),
        debounceTime(300),
        switchMap(getEmployeeInfoList)
      );
    employeeInfoList$.subscribe(data => {
      this.employeeInfoList = data;
      this.isLoading = false;
    });
  }
  /**
   * @description 頁面初始化/重置所有數據
   */
  async ngOnInit() {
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
      companyCode: [null, Validators.required],
      appliedTotal: [{ value: 0, disabled: true }],
      individualTax: [{ value: 0, disabled: true }],
      actualTotal: [{ value: 0, disabled: true }],
      totalAmount: [{ value: 0, disabled: true }],
      invoiceDetailList: [[]],
      attachList: [[]],
      attachmentList: [[]],
      fileList: [[]],
      fileCategory: [null],
      fileRequstTips: [null],
      scene: [null],
      status: [null],
      borrowedAmount: [{ value: 0, disabled: true }],
    });
    this.listForm = this.fb.group({
      attribDept: [null, [Validators.required]],
      payeeId: [null],
      payeeName: [null],
      payeeDeptid: [null],
      bankName: [null],
      startingPlace: [null],
      cityOnBusiness: [null],
      feeDate: [null],
      carType: [null],
      carTypeName: [null],
      kil: [null],
      digest: [null],
      startingTime: [null],
      backTime: [null],
      curr: [null],
      expenseAmt: [null],
      exchangeRate: [null],
      toLocalAmt: [null],
      id: [this.keyId],
      disabled: [false],
      taxexpense: [null],
      invoice: [null],
      retentionIVA: [null],
      retentionISR: [null],
      advanceRno: [{ value: null, disabled: true }],
      advanceAmount: [null],
      advanceCurrency: [null],
      seq: [{ value: null, disabled: true }],
      selectedUser: [null],
    });
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) {
      this.message.error(
        'Can not get user information. Please refresh the page...',
        { nzDuration: 6000 }
      );
    }
    let unCheckBankCompany = await this.commonSrv.getNoNeedCheckBankCompany();
    this.unCheckBankCompanyLs = unCheckBankCompany?.body?.data?.split(',') || [];
    let costDeptInfo = await this.getGetCostDeptid(this.userInfo?.deptid, this.userInfo?.company);
    this.userInfo.costdeptid = costDeptInfo?.body?.data;
    this.getRnoInfo();
    this.columnValueChange();
    this.getEmployeeInfo();
    this.getCompanyData();
    this.getCurrency();
    this.GetExpenseList();


    // 监听某个控件的值变化
    this.headForm.get('companyCode')?.valueChanges.subscribe((value) => {
      this.updateTableColumn(value);
    });

    this.commonSrv.GetValueByKey('ExpenseSignByApplicationDept').subscribe((result) => {
      this.shareSceneIds = result?.split(',') || [];
    });
    this.commonSrv.GetValueByKey('NeedExpandByInvoices').subscribe((result) => {
      this.CompanysCanExpandByInvoices = result;
    });
    this.listForm.controls.payeeId?.valueChanges
      .pipe(debounceTime(300)) // 300 毫秒防抖
      .subscribe(keyword => this.getPayeeList(keyword, this.curr));

    let res = await this.GetAdvanceRemindCompanyInfo();
    this.advanceRemindCompany = res?.body?.data
  }

  /**
   * @description 取消訂閱路由事件
   */
  ngOnDestroy() {
    if (this.navigationSubscription) {
      this.navigationSubscription.unsubscribe();
    }
  }
  /**
  * @description 據公司別代碼取稅率
  * @param value - 公司代碼
  */
  getTaxRate(value) {
    const queryParam = {
      pageIndex: 1,
      pageSize: 10,
      data: [value],
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.OperateBd008,
      queryParam
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        let result: any[] = [];
        res.body.data?.map((o) => {
          result.push({
            id: o.id,
            companyCode: o.company,
            company: o.companycode,
            sapCompanyCode: o.companysap,
            companyDesc: o.companydesc,
            abbr: o.stwit,
            curr: o.basecurr,
            taxpayerNo: o.identificationcode,
            taxRate: o.incomeTaxRate,
            area: o.area,
            timezone: o.timezone,
            timezoneName: null,
            creator: o.cuser,
            createDate:
              o.cdate == null ? null : format(new Date(o.cdate), 'yyyy/MM/dd'),
            updateUser: o.muser,
            updateDate:
              o.mdate == null ? null : format(new Date(o.mdate), 'yyyy/MM/dd'),
            disabled: false
          });
        });
        this.taxRate = result[0]?.taxRate;
      }
      this.isSpinning = false;
    });
  }
  /**
   * @description 監聽表單內各欄位數值變化
   */
  columnValueChange() {
    this.headForm.controls.companyCode.valueChanges.subscribe(async (value) => {

      if (!!value && this.headForm.controls.companyCode.enabled) {
        if (!!this.headForm.controls.projectCode.value) {
          this.headForm.controls.projectCode.reset();
        }
        this.selectedArea = this.companyList.find(x => x.companyCategory === value)?.area || '';
        this.selectedVatrate = this.companyList.find(x => x.companyCategory === value)?.vatrate || 0;
        this.selectedCompanySap = this.companyList.find((o) => o.companyCategory == value)?.companySap || '';
        this.curr = this.companyList.find((o) => o.companyCategory == value)?.baseCurrency || '';
        this.getChargeAgainstTableData();
        // MX 地區清除發票相關驗證
        if (this.selectedArea === 'MX') {
          this.headForm.get('invoiceDetailList')!.clearValidators();
          this.headForm.get('invoiceDetailList')!.markAsPristine();
          this.headForm.get('invoiceDetailList')!.updateValueAndValidity();
        }

        this.getSceneList();
      }
      this.getTaxRate(value);
      this.updateSelectedArea();
    });

    this.listForm.get('curr').valueChanges.subscribe((value) => {
      if (!this.isSaveLoading) {
        let exchangeRate = 1;
        if (!!value && value != this.curr) {
          //手动单笔新增default报销明细获取汇率
          const params = {
            ccurfrom: value,
            ccurto: this.curr,
          };
          this.Service.doGet(
            this.EnvironmentconfigService.authConfig.ersUrl +
            URLConst.GetExchangeRate,
            params
          ).subscribe((res) => {
            if (res && res.status === 200) {
              exchangeRate = res.body;
            } else {
              this.message.error(res.message, { nzDuration: 6000 });
              exchangeRate = 0;
            }
            this.listForm.controls.exchangeRate.setValue(exchangeRate);
          });
        } else if (value == this.curr) {
          exchangeRate = 1;
          this.listForm.controls.exchangeRate.setValue(exchangeRate);
        }
      }
    });

    this.headForm.controls.scene.valueChanges.subscribe((value) => {

      // 從明細第一筆取得senarioid
      let scenarioId = this.listForm.controls.scenarioId ? this.listForm.controls.scenarioId.value : null;
      if (value != null && !!this.sceneList) {
        if (this.headForm.controls.companyCode.enabled)
          this.headForm.controls.companyCode.disable();
        let sceneData = this.sceneList.filter((o) => o.id == value)[0];
        this.expname = this.commonSrv.buildCashDetailExpenseFields(
          sceneData,
          this.selectedArea,
          this.expensecodeList
        ).expname;
        // 載入單據資料時，即使有 listTableData，也要確保 type 被正確設定
        let shouldSetType = this.listTableData.length == 0 || !this.type;

        if (!!sceneData && shouldSetType) {
          // 決定顯示什麼樣的表單欄位
          let type = sceneData.extraformcode;
          switch (type) {
            case "0": {
              this.type = 'default';
              this.listTableColumn = ExpenseTableColumn;
              // 保留原有静态URL作为备份
              this.sampleUrl = 'javascript:void(0)'; // 改为JavaScript事件
              this.sampleName = this.translate.instant('sample.batch.default');
              if (this.listForm.controls.curr.value != this.curr)
                this.listForm.controls.curr.setValue(this.curr);
              if (!this.listForm.controls.curr.enabled)
                this.listForm.controls.curr.enable();
              if (!this.listForm.controls.expenseAmt.enabled)
                this.listForm.controls.expenseAmt.enable();
              break;
            }
            case "1": {
              this.type = 'overtimeMeal';
              this.listTableColumn = OvertimeMealExpenseTableColumn;
              this.sampleUrl = 'javascript:void(0)'; // 改为JavaScript事件
              this.sampleName = this.translate.instant(
                'sample.batch.overtime-meal'
              );
              if (this.cityList.length == 0) this.getCityList();
              if (!!this.listForm.controls.curr.value)
                this.listForm.controls.curr.reset();
              if (!this.listForm.controls.curr.disabled)
                this.listForm.controls.curr.disable();
              if (!this.listForm.controls.expenseAmt.disabled)
                this.listForm.controls.expenseAmt.disable();
              break;
            }
            case "2": {
              this.type = 'drive';
              this.listTableColumn = DriveFuelExpenseTableColumn;
              this.sampleUrl = 'javascript:void(0)'; // 改为JavaScript事件
              this.sampleName = this.translate.instant('sample.batch.drive');
              if (this.carTypeList.length == 0) this.getCarType();
              if (this.listForm.controls.curr.value != this.curr)
                this.listForm.controls.curr.setValue(this.curr);
              if (!this.listForm.controls.curr.disabled)
                this.listForm.controls.curr.disable();
              if (!this.listForm.controls.expenseAmt.disabled)
                this.listForm.controls.expenseAmt.disable();
              break;
            }
            case "3": {
              this.type = null;
              this.headForm.controls.scene.reset();
              this.message.warning(this.translate.instant('senario-extraformcode-module-third'), { nzDuration: 6000 });
              break;
            }
            default:
              this.type = null;
              this.headForm.controls.scene.reset();
              this.message.error(
                'Invalid data, please contact the administrator.',
                { nzDuration: 6000 }
              );
              break;
          }
          this.sceneKeyword = sceneData.keyword;
          if (sceneData.attachmentname) {
          } else {
            this.headForm.controls.fileCategory.reset();
          }
          this.headForm.controls.fileRequstTips.setValue(sceneData.descriptionnotice);
          // 決定顯示發票夾
          if (sceneData.requiresattachment) {
            this.headForm.get('attachmentList')!.setValidators(Validators.required);
            this.headForm.get('attachmentList')!.markAsDirty();
          } else {
            this.headForm.get('attachmentList')!.clearValidators();
            this.headForm.get('attachmentList')!.markAsPristine();
          }
          // 和附件夾（MX 地區不需要發票）
          if (sceneData.requiresinvoice && this.selectedArea !== 'MX') {
            this.headForm
              .get('invoiceDetailList')!
              .setValidators(Validators.required);
            this.headForm.get('invoiceDetailList')!.markAsDirty();
          } else {
            this.headForm.get('invoiceDetailList')!.clearValidators();
            this.headForm.get('invoiceDetailList')!.markAsPristine();
          }
          this.headForm.get('attachList')!.updateValueAndValidity();
          this.headForm.get('invoiceDetailList')!.updateValueAndValidity();
        } else if (!sceneData) {
          this.message.error(
            this.translate.instant(
              'Invalid data, please contact the administrator.'
            ),
            { nzDuration: 6000 }
          );
          this.headForm.controls.scene.reset();
        }
        //报销情景传给新增发票页面判断栏位显示
        this.onExpenseSenarioChange(this.sceneList?.find(s => s.id === value));
      } else {


        // 如果有 pendingSceneId，不要清空 expname，等 sceneList 載入完成
        if (!this.pendingSceneId) {
          this.expname = '';
          this.headForm.controls.fileCategory.reset();
          this.type = null;
          this.headForm.controls.fileRequstTips.reset();
        } else {
        }
      }
    });

    this.listForm.controls.carType.valueChanges.subscribe((value) => {
      if (!this.isSaveLoading && this.type == 'drive') {
        if (!!value && !!this.listForm.controls.kil.value) {
          let amount = this.carTypeList.filter((o) => o.type == value)[0]
            ?.amount;
          if (!!amount) {
            // Decimal 計算費用金額
            let expenseAmt = new Decimal(this.listForm.controls.kil.value || 0)
              .times(new Decimal(amount))
              .toDecimalPlaces(2)
              .toNumber();
            this.listForm.controls.expenseAmt.setValue(expenseAmt);
          }
        } else if (!!this.listForm.controls.expenseAmt.value)
          this.listForm.controls.expenseAmt.reset();
      }
    });

    this.listForm.controls.kil.valueChanges.subscribe((value) => {
      if (!this.isSaveLoading && this.type == 'drive') {
        if (!!value && !!this.listForm.controls.carType.value) {
          let amount = this.carTypeList.filter(
            (o) => o.type == this.listForm.controls.carType.value
          )[0]?.amount;
          if (!!amount) {
            // Decimal 計算費用金額
            let expenseAmt = new Decimal(value || 0)
              .times(new Decimal(amount))
              .toDecimalPlaces(2)
              .toNumber();
            this.listForm.controls.expenseAmt.setValue(expenseAmt);
          }
        } else if (!!this.listForm.controls.expenseAmt.value)
          this.listForm.controls.expenseAmt.reset();
      }
    });

    this.listForm.controls.cityOnBusiness.valueChanges.subscribe((value) => {
      if (!this.isSaveLoading && this.type == 'overtimeMeal') {
        if (
          !!value &&
          !!this.listForm.controls.startingTime.value &&
          !!this.listForm.controls.backTime.value
        )
          this.getOverMealExpenseAmt();
        else {
          if (!!this.listForm.controls.curr.value)
            this.listForm.controls.curr.reset();
          if (!!this.listForm.controls.expenseAmt.value)
            this.listForm.controls.expenseAmt.reset();
        }
      }
    });

    this.listForm.controls.startingTime.valueChanges.subscribe((value) => {
      if (!this.isSaveLoading && this.type == 'overtimeMeal') {
        if (
          !!value &&
          !!this.listForm.controls.cityOnBusiness.value &&
          !!this.listForm.controls.backTime.value
        )
          this.getOverMealExpenseAmt();
        else {
          if (!!this.listForm.controls.curr.value)
            this.listForm.controls.curr.reset();
          if (!!this.listForm.controls.expenseAmt.value)
            this.listForm.controls.expenseAmt.reset();
        }
      }
    });

    this.listForm.controls.backTime.valueChanges.subscribe((value) => {
      if (!this.isSaveLoading && this.type == 'overtimeMeal') {
        if (
          !!value &&
          !!this.listForm.controls.cityOnBusiness.value &&
          !!this.listForm.controls.startingTime.value
        )
          this.getOverMealExpenseAmt();
        else {
          if (!!this.listForm.controls.curr.value)
            this.listForm.controls.curr.reset();
          if (!!this.listForm.controls.expenseAmt.value)
            this.listForm.controls.expenseAmt.reset();
        }
      }
    });

    this.listForm.controls.payeeId.valueChanges.subscribe((value) => {
      if (!!value && !!this.payeeList && this.payeeList.length > 0) {
        let payeeInfo = this.payeeList.filter((o) => o.payeeid == value)[0];
        if (!!payeeInfo) {
          this.listForm.controls.payeeName.setValue(payeeInfo.payeename);
          this.listForm.controls.payeeDeptid.setValue(payeeInfo.payeedept);
          this.listForm.controls.bankName.setValue(payeeInfo.bank);
        } else {
          value = null;
        }
      }
    });
  }

  /**
   * @description 頁面初始化/重置所有數據
   */
  dataInitial(): void {
    if (!this.isFirstLoading) {
      this.companyList = [] as BDcompanyCategory[];
      this.projectCodeList = [];
      this.currList = [];
      this.carTypeList = [];
      this.deptList = [];
      this.sceneList = [];
      this.curr = null;
      this.costdeptid = null;
      this.isaccount = false;
      this.showModal = false;
      this.isSaveLoading = false;
      this.detailTableShowData = [];
      this.listTableData = [];
      this.keyId = 0;
      this.exTotalWarning = [];
      this.isSpinning = false;
      this.isAllUpload = true;
      this.exchangeRate = 1;
      this.fileList = [];
      this.attachmentList = [];
      this.attachList = [];
      this.type = null;
      this.previewImage = '';
      this.previewVisible = false;
      this.checked = false;
      this.addloading = false;
      this.editloading = false;
      this.deleteloading = false;
      this.indeterminate = false;
      this.listOfCurrentPageData = [];
      this.setOfCheckedId = new Set<number>();
      this.showPicList = false;
      this.expname = '';
      this.pendingSceneId = null;
      this.isLoadingSceneList = false;
      this.ngOnInit();
    }
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-future-date'),
    },
  };

  dateValidator = (control: UntypedFormControl): { [s: string]: boolean } => {
    if (!control.value) {
      return { error: true, required: true };
    } else if (control.value > new Date()) {
      return { date: true, error: true };
    }
  };
  /**
     * @description 從路由參數中取報銷單號(rno)，並據單號載入已存在的表單資料
     */
  getRnoInfo() {
    this.actRoute.queryParams.subscribe((res) => {
      if (res && res.data && JSON.parse(res.data)) {
        let data = JSON.parse(res.data);
        let rno: string = this.crypto.decrypt(data.rno);
        this.headForm.controls.rno.setValue(rno);
        // 获取单据信息
        this.Service.Post(
          this.EnvironmentconfigService.authConfig.ersUrl +
          URLConst.GetFormData,
          { rno: rno }
        ).subscribe((res) => {
          if (res != null && res.status === 200 && !!res.body) {
            if (res.body.status == 1) {
              this.assembleFromData(res.body.data);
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
    });
  }
  /**
     * @description 將從後端取的表單資料，組裝並填入到前端的各個表單欄位與表格中
     * @param value - 後端回傳的表單資料
     */
  async assembleFromData(value) {
    // assembleFromData start

    let headData = value.head;
    let listData = value.detail;
    let allFileList = value.file;
    let invoiceDetailList = value.invList;
    let summaryAtmData = value.amount;

    if (headData != null) {
      // headData loaded

      if (!['temporary', 'rejected', 'canceled'].includes(headData.status)) {
        this.canSave = false;
      }
      if (headData.status == 'returned') {
        this.isReturned = true;
        this.headForm.get('ext').disable();
        this.headForm.controls.status.setValue(headData.status);
      }
      // 暫存 scene ID，等 sceneList 載入完成後再設定
      this.pendingSceneId = headData.scene;

      // 設定其他欄位
      this.headForm.controls.emplid.setValue(headData.payeeId);
      this.headForm.controls.dept.setValue(headData.deptid);
      this.headForm.controls.payee.setValue(headData.payeename);
      this.headForm.controls.ext.setValue(headData.ext);
      this.headForm.controls.applicationReason.setValue(headData?.applicationReason ?? '');
      this.selectedCompanySap = headData?.companysap;
      this.headForm.controls.borrowedAmount.setValue(headData.amount);

      // 設定公司別
      if (this.headForm.controls.companyCode.value != headData.company) {
        this.headForm.controls.companyCode.setValue(headData.company);
        this.updateSelectedArea();
        // getSceneList 會在 companyCode.valueChanges 中被調用
      } else {
        // company same; call getSceneList
        // 公司別相同時，手動調用 getSceneList
        this.updateSelectedArea();
        this.getSceneList();
      }

      if (headData.projectcode != null) {
        this.getProjectCode(headData.projectcode, headData.projectcode);
      }
    }
    if (summaryAtmData != null) {
      this.headForm.controls.appliedTotal.setValue(summaryAtmData.amount);
      this.headForm.controls.actualTotal.setValue(summaryAtmData.actamt);
      this.headForm.controls.totalAmount.setValue(summaryAtmData.actamt);
    }

    // 组装文件
    allFileList
      .sort((a, b) => b.item - a.item)
      .map((o) => {
        if (o.status == 'I') {
          this.fileList.push({
            id: o.seq,
            uid: o.item.toString(),
            name: o.filename,
            filename: o.tofn,
            status: 'done',
            url: this.commonSrv.changeDomain(o.url),
            type: o.filetype,
            originFileObj: null,
            upload: true,
          });
        } else if (o.status == 'F') {
          this.attachList.push({
            id: o.seq,
            uid: Guid.create().toString(),
            name: o.filename,
            filename: o.tofn,
            status: 'done',
            url: this.commonSrv.changeDomain(o.url),
            type: o.filetype,
            category: o.category,
            source: '',
            originFileObj: null,
          });
        } else {
          this.attachmentList.push({
            uid: Guid.create().toString(),
            name: o.filename,
            filename: o.tofn,
            status: 'done',
            url: this.commonSrv.changeDomain(o.url),
            type: o.filetype,
          });
        }
      });
    let fileCategory =
      this.attachList.length > 0 ? this.attachList[0].category : null;
    if (!!fileCategory) {
    }
    let index = 1;
    let detailList = invoiceDetailList.map((i) => {
      if (i.expcode != null && i.expcode != '') {
        this.exTotalWarning.push(index++ + '. ' + i.expcode);
      }
      return {
        invoiceCode: i.invcode,
        invoiceNo: i.invno,
        invno: i.invno,
        invcode: i.invcode,
        amount: i.amount,
        taxLoss: i.taxloss,
        curr: i.curr,
        affordParty:
          i.undertaker == 'self'
            ? this.translate.instant('individual-afford')
            : i.undertaker == 'company'
              ? this.translate.instant('company-afford')
              : '',
        disabled: i.abnormal == 'N',
        id: i.seq,
        index: i.item,
        uid: i.item,
        toLocalTaxLoss: i.taxloss,
        affordPartyValue: i.undertaker,
        reason: i.reason,
        invdate: i.invdate,
        taxamount: i.taxamount,
        oamount: i.oamount,
        invstat: i.invstat,
        abnormalamount: i.abnormalamount,
        paymentName: i.paymentName,
        paymentNo: i.paymentNo,
        collectionName: i.collectionName,
        collectionNo: i.collectionNo,
        expdesc: i.expdesc,
        expcode: i.expcode,
        invdesc: i.invdesc,
        underwriter: i.underwriter,
        invtype: i.invtype,
        invtypename: i.invtypename,
        invtypecode: i.invtypecode,
        invoiceid: i.invoiceid,
        invabnormalreason: i.invabnormalreason,
        fileurl: i.fileurl,
        baseamt: i.baseamt,
        isAbnormal: i.expdesc != null ? this.translate.instant('yes') : this.translate.instant('no'),
        rno: i.rno,
      };
    });
    this.headForm.controls.invoiceDetailList.setValue(detailList);

    if (listData != null) {
      this.selectedRno = listData[0].advancerno;
      if (this.selectedRno) {
        this.headForm.controls.scene.disable();
      }
      listData.map((o) => {
        console.log(o)
        this.listTableData.push({
          seq: o.seq,
          attribDept: o.deptid,
          payeeId: o.payeeid,
          payeeName: o.payeename,
          payeeDeptid: o.payeedeptid,
          bankName: o.bank,
          startingPlace: o.location,
          cityOnBusiness: o.city,
          feeDate: formatDateOnly(o.rdate),
          carType: o.cartype,
          carTypeName: null,
          kil: o.journey,
          digest: o.summary,
          startingTime: format(new Date(o.gotime), 'HH:mm'),
          backTime: format(new Date(o.backtime), 'HH:mm'),
          curr: o.currency,
          expenseAmt: o.amount1,
          exchangeRate: o.rate,
          toLocalAmt: this.selectedArea === 'TW' ? Math.round(Number(o.baseamt)) : o.baseamt,
          id: o.seq,
          disabled: false,
          whiteRemark: '',
          taxexpense: o.taxexpense,
          invoice: o.invoice,
          retentionIVA: o.retentionIVA,
          retentionISR: o.retentionISR,
          advanceRno: o.advancerno ?? '',
          advanceAmount: o.advanceamount,
          advanceCurrency: o.advancecurrency,
          invoiceDetailList: o.invlist,
          senarioname: o.senarioname,
          selectedUser: o.payeeid,
        });
      });
      await this.getChargeAgainstTableData(true);//加載完明細後再獲取預支金信息進行比對
      this.keyId = this.listTableData.sort((a, b) => b.id - a.id)[0].id;
      // 重新編排 seq 順序（rq501 的發票在 headForm，不需要同步）
      this.commonSrv.reorderSeq('seq', this.listTableData);
      if (this.listTableData.length > 0) {
        let nameList = this.listTableData.map((o) => {
          return { emplid: o.payeeId, label: o.payeeId + '/' + o.payeeName };
        });
        this.nameList = nameList.reduce((accumalator, current) => {
          if (
            !accumalator.some(
              (item) =>
                item.emplid === current.emplid && item.label === current.label
            )
          ) {
            accumalator.push(current);
          }
          return accumalator;
        }, []);
      }

      this.listTableData = this.listTableData.sort((a, b) => a.id - b.id);
      this.listTableData = [...this.listTableData];
      this.fileList = [...this.fileList];
      this.attachList = [...this.attachList];
      this.attachmentList = [...this.attachmentList];
      this.setDetailTableShowData();
      this.exSetStatistic();
    }
    this.isSpinning = false;
    this.fileList.map(async (o) => {
      o.originFileObj = await this.commonSrv.getFileData(
        o.url,
        o.filename,
        o.type
      );
    });
    this.attachList.map(async (o) => {
      o.originFileObj = await this.commonSrv.getFileData(
        o.url,
        o.filename,
        o.type
      );
    });
    this.attachmentList.map(async (o) => {
      o.originFileObj = await this.commonSrv.getFileData(
        o.url,
        o.filename,
        o.type
      );
    });
    this.headForm.controls.fileList.setValue(this.fileList);
    this.headForm.controls.attachList.setValue(this.attachList);

    // assembleFromData end
  }
  /**
     * @description 處理附件的預覽功能，據檔案類型（圖片、PDF、其他）執行不同的預覽操作
     * @param file - 使用者點擊預覽的檔案物件
     */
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

  filters: UploadFilter[] = [
    {
      name: 'type',
      fn: (fileList: NzUploadFile[]) => {
        const filterFiles = fileList.filter(
          (w) =>
            ~['image/jpeg'].indexOf(w.type) ||
            ~['image/png'].indexOf(w.type) ||
            ~['image/bmp'].indexOf(w.type) ||
            ~['application/pdf'].indexOf(w.type)
        );
        if (filterFiles.length !== fileList.length) {
          this.message.error(this.translate.instant('file-format-erro-inv'), {
            nzDuration: 6000,
          });
          return filterFiles;
        }
        return fileList;
      },
    },
  ];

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
   * @description 取得目前登入使用者的基本資訊，並設定至表頭
   */
  getEmployeeInfo() {
    if (!this.userInfo) {
      this.message.error(
        'Can not get user information. Please refresh the page...',
        { nzDuration: 6000 }
      );
      return;
    }
    this.headForm.controls.emplid.setValue(this.userInfo.emplid);
    this.headForm.controls.dept.setValue(this.userInfo.deptid);
    this.headForm.controls.payee.setValue(this.userInfo.cname);
    this.headForm.controls.ext.setValue(this.userInfo.phone);

    this.completeEmployeeInfoSetup();

  }
  /**
   * @description 更新異常報銷明細表格中「稅金損失」欄位的標題，加上當前的本位幣別-无实际需求
   */
  private updateTaxLossColumnTitle(): void {
    if (this.curr &&
      this.detailListTableColumn
        .filter((o) => o.columnKey == 'taxLoss')[0]
        .title.indexOf('(') == -1) {
      this.detailListTableColumn.filter(
        (o) => o.columnKey == 'taxLoss'
      )[0].title =
        this.translate.instant(
          this.detailListTableColumn.filter((o) => o.columnKey == 'taxLoss')[0]
            .title
        ) + `(${this.curr})`;
    }
  }
  /**
   * @description 完成使用者資訊的後續設定，包含成本部門、銀行帳戶狀態等
   * @returns {void}
   */
  private completeEmployeeInfoSetup(): void {
    this.costdeptid = this.userInfo.costdeptid;
    this.isaccount = this.userInfo.isaccount;

    if (!this.userInfo.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), {
        nzDuration: 6000,
      });
      this.headForm.controls.scene.disable();
      return;
    }

    this.isSpinning = false;
  }
  /**
     * @description 取使用者可用的公司別列表
     */
  getCompanyData() {
    this.curr = '';
    this.selectedArea = '';
    this.selectedVatrate = 0;
    this.companyList = [] as BDcompanyCategory[];
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryCategoryListByUserId,
      { userId: this.userInfo.emplid }
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.companyList = res.body.data || [] as BDcompanyCategory[];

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
            this.headForm.controls.companyCode.setValue(this.companyList[0].companyCategory);
            this.curr = this.companyList[0].baseCurrency;
            this.selectedArea = this.companyList[0].area;
            this.selectedVatrate = this.companyList[0].vatrate;
            this.selectedCompanySap = this.companyList[0].companySap;
          }
          //暂存单据根据公司别带入所选区域，金额取整判断要用
          this.selectedArea = this.companyList.find((o) => o.companyCategory == this.headForm.controls.companyCode.value)?.area;
        }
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
     * @description 當使用者在 Project Code 輸入框中輸入時，觸發搜尋
     * @param value - 使用者輸入的關鍵字
     */
  inputProjectCode(value) {
    this.getProjectCode(value);
  }
  /**
   * @description 據關鍵字和已選的公司別，向後端請求 Project Code 列表
   * @param value - 搜尋關鍵字
  */
  getProjectCode(value, selectedCode?) {
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }
    if (value.length > 0) {
      const params = {
        code: value,
        company: this.headForm.controls.companyCode.value,
      };
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl +
        URLConst.GetProjectCode,
        params
      ).subscribe((res) => {
        if (res && res.status === 200) {
          this.projectCodeList = res.body.map(
            (item) => `${item.code}-${item.description}`
          );
          if (selectedCode) {
            const exists = this.projectCodeList.some(x => x.split('-')[0] === selectedCode);
            if (!exists) {
              this.projectCodeList.push(`${selectedCode}-`);
            }
            this.headForm.controls.projectCode.setValue(selectedCode);
          }
        } else {
          this.message.error(res.message, { nzDuration: 6000 });
          if (selectedCode) {
            this.projectCodeList = [`${selectedCode}-`];
            this.headForm.controls.projectCode.setValue(selectedCode);
          }
        }
      });
    } else this.projectCodeList = [];
  }
  /**
   * @description 據關鍵字和公司別，取費用歸屬部門列表
   * @param value 搜尋關鍵字
   */
  async getDeptList(value) {
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }
    if (value.length > 0) {
      const params = {
        deptid: value,
        company: this.headForm.controls.companyCode.value,
      };
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetDeptList,
        params
      ).toPromise().then(((res) => {
        if (res && res.status === 200) {
          this.deptList = res.body.map(
            (item) => `${item.deptid} : ${item.descr}`
          );
          if (!this.showModal) {
            this.listForm.controls.attribDept.setValue(
              this.deptList[0].split(' : ')[0]
            );
          }
        } else {
          this.message.error(res.message, { nzDuration: 6000 });
        }
      }));
    } else this.deptList = [];
  }
  /**
   * @description 據公司別取可用的報銷情景列表
   */
  getSceneList() {
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }
    this.isLoadingSceneList = true;

    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioByExpenseCode,
      { Companycategory: this.headForm.controls.companyCode.value, Category: "reimbursement", Keyword: '' }
    ).subscribe((res) => {
      this.isLoadingSceneList = false;

      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.sceneList = res.body.data;
          this.sceneList = this.sceneList.filter(x => x.extraformcode != 3).sort((a, b) => a.expensecode.localeCompare(b.expensecode));
          // 檢查是否有待設定的 scene ID（從後端載入的單據）
          if (this.pendingSceneId) {
            let sceneData = this.sceneList.find(o => o.id === this.pendingSceneId);
            if (sceneData) {
              this.expname = this.commonSrv.buildCashDetailExpenseFields(
                sceneData,
                this.selectedArea,
                this.expensecodeList
              ).expname;
              // 再設定 scene（這會觸發 scene.valueChanges，但因為 sceneList 已存在，會再次設定 expname）
              this.headForm.controls.scene.setValue(this.pendingSceneId);
              this.pendingSceneId = null; // 清除暫存
            }
          } else if (this.listTableData.length > 0) {
            // 原有邏輯：如果有明細資料，重新設定 scene
            let scene = this.headForm.controls.scene.value;
            if (scene) {
              this.headForm.controls.scene.setValue(scene);
            }
          }
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
      this.isSpinning = false;
    }, (error) => {
      this.isLoadingSceneList = false;
      this.isSpinning = false;
      console.log('getSceneList 錯誤:', error);
    });
  }

  /**
   * @description 當使用者選擇報銷情景時，带出相應的 expname
   */
  async onSceneSelect(value: string) {
    const res = await this.getSenarioById(value);//this.sceneList.filter((o) => o.expensecode == value)[0];
    let sceneData: any = res?.body?.data;
    this.attachmentNotice = sceneData?.attachmentnotice || '';

    // 用來判斷是否需顯示 分攤部門是否有人力
    this.checkNeedShareScene(sceneData);
  }
  /**
     * @description 據公司別取城市列表，用於「公出誤餐費」類型
     */
  getCityList() {
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCityList,
      { company: this.headForm.controls.companyCode.value }
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.cityList = res.body.data;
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

  checkNeedShareScene(data: any) {
    if (this.shareSceneIds.includes(data?.expensecode) && this.shareCompany) {
      this.modal.warning({
        nzTitle: this.translate.instant('tips'),
        nzContent: this.translate.instant('have-sufficient-manpower'),
        nzOnOk: () => console.log('提示模態框已確認')
      });
    }
  }

  /**
   * @description 根關鍵字，取收款人列表
   * @param value 搜尋關鍵字
   */

  getPayeeList(keyword: string, currency: string) {
    if (keyword) {
      this.isSpinning = true;
      this.Service.doPost(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetPayeeInfo + `?keyword=${keyword}&currency=${currency}`, null).subscribe({
        next: (res) => {
          if (res && res.data != null) { // 判断 res.data 是否存在
            this.payeeList = res.data?.map((o: any) => ({ // 直接使用 res.data
              payeeid: o.payeeid,
              payeename: o.payeename,
              payeename_EN: o.payeename_EN,
              bank: o.bank,
              payeedept: o.payeedept,
            })) ?? [];
          } else {
            this.payeeList = [];
          }
          this.isSpinning = false;
        },
        error: (err) => {
          this.payeeList = [];
          this.isSpinning = false;
        }
      });
    }
  }

  onPayeeChange(user: string) {
    const selectedProxy = this.payeeList.find(user => user.payeeid === user);
    if (selectedProxy) {
      this.listFormPayee.patchValue({
        proxySelection: selectedProxy.id.toString(),
      });
    }
  }

  /**
     * @description 據公司別取車型列表，用於「自駕油費」類型
     */
  getCarType() {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCarTypeList,
      { company: this.headForm.controls.companyCode.value }
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.carTypeList = res.body.data;
          if (this.listTableData.length > 0) {
            this.listTableData
              .filter((o) => o.carTypeName == null)
              .map((o) => {
                o.carTypeName = this.carTypeList.filter(
                  (f) => f.type == o.carType
                )[0]?.name;
              });
          }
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
     * @description 取所有可用的幣別列表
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
     * @description 據城市、起訖時間和公司別，計算並取「公出誤餐費」的金額
     */
  getOverMealExpenseAmt() {
    if (this.isSaveLoading) return;
    if (
      this.listForm.controls.startingTime.value >
      this.listForm.controls.backTime.value
    ) {
      this.message.error(
        this.translate.instant('tips.starttime-later-than-backtime'),
        { nzDuration: 6000 }
      );
      if (!!this.listForm.controls.curr.value)
        this.listForm.controls.curr.reset();
      if (!!this.listForm.controls.expenseAmt.value)
        this.listForm.controls.expenseAmt.reset();
      return;
    }
    let gotimeDate = format(
      this.listForm.controls.startingTime.value,
      'yyyy-MM-dd'
    );
    let gotimespan = format(
      this.listForm.controls.startingTime.value,
      'HH:mm:ss'
    );
    let gotime = gotimeDate + 'T' + gotimespan;
    let backtimeDate = format(
      this.listForm.controls.backTime.value,
      'yyyy-MM-dd'
    );
    let backtimespan = format(
      this.listForm.controls.backTime.value,
      'HH:mm:ss'
    );
    let backtime = backtimeDate + 'T' + backtimespan;
    let param = {
      city: this.listForm.controls.cityOnBusiness.value,
      gotime: gotime,
      backtime: backtime,
      company: this.headForm.controls.companyCode.value,
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.GetOverMealExpenseAmt,
      param
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.listForm.controls.curr.setValue(res.body.data.currency);
          this.listForm.controls.expenseAmt.setValue(res.body.data.amount);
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

  ////////带选择框表
  checked = false;
  addloading = false;
  editloading = false;
  deleteloading = false;
  indeterminate = false;
  listOfCurrentPageData: GeneralExpenseInfo[] = [];
  setOfCheckedId = new Set<number>();
  /**
   * @description 更新單筆資料的勾選狀態
   * @param id - 資料的唯一識別碼
   * @param checked - 是否勾選
   */
  updateCheckedSet(id: number, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(id);
    } else {
      this.setOfCheckedId.delete(id);
    }
  }
  /**
     * @description 當表格換頁時，更新當前頁的資料列表
     * @param listOfCurrentPageData - 當前頁的資料陣列
     */
  onCurrentPageDataChange(listOfCurrentPageData: GeneralExpenseInfo[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }
  /**
     * @description 據目前資料的勾選狀態，更新表頭的「全選」勾選框狀態 (全選/部分選/全不選)
     */
  refreshCheckedStatus(): void {
    const listOfEnabledData = this.listOfCurrentPageData.filter(
      ({ disabled }) => !disabled
    );
    this.checked = listOfEnabledData.every(({ id }) =>
      this.setOfCheckedId.has(id)
    );
    this.indeterminate =
      listOfEnabledData.some(({ id }) => this.setOfCheckedId.has(id)) &&
      !this.checked;
  }
  /**
     * @description 處理表格中單筆資料的勾選事件
     * @param id - 被勾選資料的ID
     * @param checked - 勾選狀態
     */
  onItemChecked(id: number, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
  }
  /**
     * @description 處理表格中「全選」勾選框的事件
     * @param checked - 勾選狀態
     */
  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData
      .filter(({ disabled }) => !disabled)
      .forEach(({ id }) => this.updateCheckedSet(id, checked));
    this.refreshCheckedStatus();
  }
  /**
   * @description 打開「新增費用明細」彈出視窗，並初始化表單
   */
  addItem(): void {
    if (!this.userInfo.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), {
        nzDuration: 6000,
      });
      return;
    }
    if (!this.headForm.controls.scene.value) {
      this.message.error(this.translate.instant('tips.select-expense-scene'), {
        nzDuration: 6000,
      });
      return;
    }
    this.addloading = true;
    this.keyId++;
    let deptId = null;
    if (this.userInfo.costdeptid) {
      this.getDeptList(this.userInfo.costdeptid);
      deptId = this.userInfo.costdeptid;
    }


    this.listForm.reset({
      attribDept: deptId,
      id: this.keyId,
      curr: this.curr,
      exchangeRate: 1,
      disabled: false,
    });
    // 有選擇發票時，所有明細幣別由發票帶入且唯讀
    const invList = this.headForm.controls.invoiceDetailList.value;
    if (Array.isArray(invList) && invList.length > 0 && invList[0].curr != null && invList[0].curr !== '') {
      this.listForm.controls.curr.setValue(invList[0].curr);
    }
    this.listForm.controls.digest.enable();

    this.listForm.controls.advanceRno.setValue(this.selectedRno ? this.selectedRno : '');
    this.showModal = true;
  }
  /**
     * @description 打開「編輯費用明細」彈出視窗，並將該筆資料的數值填入表單中
     * @param id - 欲編輯的資料ID
     */
  editRow(id: number): void {
    this.editloading = true;
    let rowFormData = this.listTableData.filter((d) => d.id == id)[0];
    if (rowFormData != null) {
      this.deptList.push(rowFormData.attribDept);
      this.payeeList = [];
      this.payeeList.push({
        payeeid: rowFormData.payeeId,
        payeename: rowFormData.payeeName,
        payeedept: rowFormData.payeeDeptid,
        bank: rowFormData.bankName,
      });
      this.listForm.reset(rowFormData);
      // 有選擇發票時，所有明細幣別由發票帶入且唯讀
      const invList = this.headForm.controls.invoiceDetailList.value;
      if (Array.isArray(invList) && invList.length > 0 && invList[0].curr != null && invList[0].curr !== '') {
        this.listForm.controls.curr.setValue(invList[0].curr);
      }
      this.listForm.controls.startingTime.setValue(
        new Date(
          rowFormData.startingTime == null
            ? null
            : new Date().toLocaleDateString() + ' ' + rowFormData.startingTime
        )
      );
      this.listForm.controls.backTime.setValue(
        new Date(
          rowFormData.backTime == null
            ? null
            : new Date().toLocaleDateString() + ' ' + rowFormData.backTime
        )
      );
      this.employeeInfoList.unshift({
        emplid: rowFormData.payeeId,
        name: rowFormData.payeeName,
        nameA: null,
        display: null
      });
      this.listForm.controls.selectedUser.setValue(this.employeeInfoList[0]);
      this.showModal = true;
    }
    this.editloading = false;
  }
  /**
     * @description 刪除一筆或多筆費用明細
     * @param id - (可選) 欲刪除的單筆資料ID若不提供，則會刪除所有已勾選的資料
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
    // 重新編排 seq 順序（rq501 的發票在 headForm，不需要同步）
    this.commonSrv.reorderSeq('seq', this.listTableData);
    this.setStatistic();
    this.deleteloading = false;
  }
  /**
     * @description 據不同的報銷情景類型，動態設定「新增/編輯費用明細」彈出視窗中表單的驗證規則
     */
  setValidatorOfListForm(): void {
    Object.values(this.listForm.controls).forEach((control) => {
      control.clearValidators();
      control.updateValueAndValidity({ onlySelf: true, emitEvent: false });
    });
    // 重新驗證部門(未查明為何驗證失效因此增加這段)
    this.listForm.controls.attribDept.setValidators([Validators.required]);
    this.listForm.controls.attribDept.updateValueAndValidity({ onlySelf: true, emitEvent: false });
    // 正常需驗證欄位（排除不需驗證的欄位）
    let exceptList = [
      'payeeDeptid',
      'bankName',
      'payeeName',
      'exchangeRate',
      'toLocalAmt',
      'attribDept',
      'scenarioTypeName',
      'carTypeName',
      'taxexpense',      // MX 地區專用，會在後面單獨處理
      'invoice',         // MX 地區專用，會在後面單獨處理
      'retentionIVA',    // MX 地區專用，會在後面單獨處理
      'retentionISR',    // MX 地區專用，會在後面單獨處理
      'advanceAmount',
    ];

    // 根據地區選擇使用的 column
    let tableColumn = this.selectedArea === 'MX' ? this.listTableColumnMX : this.listTableColumn;

    let columnsList = tableColumn
      .filter((o) => exceptList.indexOf(o.columnKey) == -1)
      .map((o) => o.columnKey);
    if (this.type == 'drive') columnsList.push('carType');

    columnsList.map((o) => {
      if (o == 'feeDate')
        this.listForm.get(o)!.setValidators(this.dateValidator);
      else this.listForm.get(o)!.setValidators(Validators.required);
      this.listForm.get(o)!.markAsDirty();
      this.listForm.get(o)!.updateValueAndValidity();
    });

    this.listForm.updateValueAndValidity({ onlySelf: true, emitEvent: false });
  }
  /**
     * @description 「新增/編輯費用明細」彈出視窗的「確認」按鈕事件處理
     * 會先進行表單驗證，驗證通過後才將資料寫入主表格
     */
  async handleOk() {
    this.isSpinning = true;
    this.isSaveLoading = true;
    // 设置验证逻辑
    this.setValidatorOfListForm();
    if (!this.listForm.valid) {
      Object.values(this.listForm.controls).forEach((control) => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true, emitEvent: false });
        }
      });
      Object.keys(this.listForm.controls).forEach(key => {
        const control = this.listForm.controls[key];
      });
      this.message.error(this.translate.instant('fill-in-form'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    let amount = this.listForm.controls.expenseAmt.value;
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
     * @description 將「新增/編輯費用明細」彈出視窗中的表單資料，整理並更新至主頁面的費用明細表格(`listTableData`)中
     */
  setListTableData(): void {
    let amount = this.listForm.controls.expenseAmt.value;
    let exchangeRate = this.listForm.controls.exchangeRate.value;
    const toLocalRaw = new Decimal(amount || 0).times(new Decimal(exchangeRate || 1)).toNumber();
    // TW 地區：折算本位幣四捨五入到整數；非 TW 保留兩位小數
    const toLocalAmt = this.selectedArea === 'TW'
      ? Math.round(toLocalRaw)
      : new Decimal(toLocalRaw).toDecimalPlaces(2).toNumber();
    this.listForm.controls.toLocalAmt.setValue(toLocalAmt);

    // 转换日期
    let feeType = typeof this.listForm.controls.feeDate.value;
    if (this.listForm.controls.feeDate.value != null && feeType != 'string') {
      let feeDate =
        this.listForm.controls.feeDate.value == null
          ? null
          : format(this.listForm.controls.feeDate.value, 'yyyy/MM/dd');
      this.listForm.controls.feeDate.setValue(feeDate);
    }

    let rowId = this.listForm.controls.id.value;
    const existingItem = this.listTableData.find(o => o.id === rowId);
    this.listTableData = this.listTableData.filter((o) => o.id != rowId);
    let data = this.listForm.getRawValue();
    // 新增設置 seq；編輯，保留原有 seq
    if (!existingItem) {
      // 新增
      data['seq'] = this.listTableData.length + 1;
    } else {
      // 編輯
      data['seq'] = existingItem.seq || this.listTableData.length + 1;
    }

    // 计算amount2
    let selfAmt = 0;
    this.headForm.controls.invoiceDetailList.value
      ?.forEach((f) => {
        if (f.affordPartyValue == 'self') {
          selfAmt += Number(f.amount * this.taxRate);
        }
        f.taxloss = f.expdesc ? Number((f.amount * this.taxRate).toFixed(2)) : 0;
        f.taxLoss = f.taxloss;
        f.toLocalTaxLoss = f.taxloss * this.exchangeRate
      });
    data['selfTaxAmt'] = Number(selfAmt.toFixed(2));
    const toLocalRawRow = data.expenseAmt * data.exchangeRate;
    data.toLocalAmt = this.selectedArea === 'TW' ? Math.round(toLocalRawRow) : Number((toLocalRawRow).toFixed(2));
    let actualAmt = data.toLocalAmt - selfAmt;
    // 使用 decimal.js 精準計算並設置預支金金額和幣別
    if (!!data.advanceRno) {
      const advanceData = this.chargeAgainstTableData.filter(
        (f) => f.advanceFundRno == data.advanceRno
      )[0];
      let notChargeAmtDec = advanceData?.notChargeAgainstAmt ?? 0;
      //批量報銷共用一張預支金，可衝銷金額要根據已填寫的明細逐減
      this.listTableData.forEach(x => {
        if (x.advanceRno && x.advanceAmount) {
          notChargeAmtDec = notChargeAmtDec - x.advanceAmount
        }
      });
      //可衝銷減去明細金額變負數時取0
      notChargeAmtDec = notChargeAmtDec < 0 ? 0 : notChargeAmtDec;
      let actualAmtDec = new Decimal(actualAmt ?? 0);

      // 計算該明細使用的預支金金額：取實報金額與未沖賬金額的較小值
      const advanceAmountDec = Decimal.min(actualAmtDec, new Decimal(notChargeAmtDec));
      data['advanceAmount'] = Number(advanceAmountDec.toFixed(2));
      data['advanceCurrency'] = advanceData?.currency || null;

      // 扣減未沖賬金額後的實報金額，且不小於 0
      actualAmtDec = actualAmtDec.minus(notChargeAmtDec);
      if (actualAmtDec.isNegative()) {
        actualAmtDec = new Decimal(0);
      }
      actualAmt = actualAmtDec.toNumber();
    } else {
      data['advanceAmount'] = null;
      data['advanceCurrency'] = null;
    }
    data['actualAmt'] = Number(actualAmt.toFixed(2));

    if (
      !!this.listForm.controls.startingTime.value &&
      !!this.listForm.controls.backTime.value
    ) {
      // 转换时间格式-timepick组件不允许赋值为string类型
      data.startingTime = format(
        this.listForm.controls.startingTime.value,
        'HH:mm'
      );
      data.backTime = format(this.listForm.controls.backTime.value, 'HH:mm');
    }

    if (!!this.listForm.controls.carType.value) {
      let carTypeName = this.carTypeList.filter(
        (o) => o.type == this.listForm.controls.carType.value
      )[0].name;
      data.carTypeName = carTypeName;
    }

    this.listTableData.push(data);
    // 重新編排 seq 順序（rq501 的發票在 headForm，不需要同步）
    this.commonSrv.reorderSeq('seq', this.listTableData);
    this.listTableData = [...this.listTableData]; // 刷新表格

    this.setStatistic();
    this.showModal = false;
    this.isSaveLoading = false;
    this.addloading = false;
    this.editloading = false;
    this.isSpinning = false;
  }
  /**
     * @description 重新計算並設定頁面底部的統計金額，包括申請總額、個人承擔稅金、實際報銷總額等
     */
  setStatistic(): void {
    // Decimal 計算費用金額
    let appliedTotal = new Decimal(0);
    let borrowedAmt = 0;
    let rnoList = this.listTableData.map((o) => {
      return o.advanceRno;
    });
    let detailsBorrowedAmt = 0;
    let notChargeAgainstAmt = 0;
    //冲销金额加总应该从明细里的报销金额计算
    this.listTableData.map((o) => {
      if (o.advanceRno) {
        detailsBorrowedAmt += Number(o.toLocalAmt);
      }
    });
    this.chargeAgainstTableData
      .filter((o) => rnoList.indexOf(o.advanceFundRno) !== -1)
      .map((o) => (notChargeAgainstAmt += o.notChargeAgainstAmt));

    //当用了冲销的明细的金额大于预支金可冲销金额时，取预支金剩余可冲销金额
    if (detailsBorrowedAmt > notChargeAgainstAmt) {
      borrowedAmt = notChargeAgainstAmt;
    } else {
      borrowedAmt = detailsBorrowedAmt;
    }
    //20260605已向公司借支金额栏位统一显示冲销预支金的实际可冲销金额
    this.headForm.controls.borrowedAmount.setValue(notChargeAgainstAmt);

    this.listTableData.forEach((o) => {
      appliedTotal = appliedTotal.plus(new Decimal(o.toLocalAmt || 0));
    });
    // Decimal 計算費用金額
    let selfTax = new Decimal(0);
    let invoiceDetailList = this.headForm.controls.invoiceDetailList.value;
    invoiceDetailList
      .filter((o) => o.affordPartyValue == 'self')
      .forEach((o) => {
        selfTax = selfTax.plus(new Decimal(o.toLocalTaxLoss || 0));
      });

    // 計算實際報銷總額
    let actualTotal = appliedTotal.minus(selfTax).minus(borrowedAmt).toDecimalPlaces(2);
    this.headForm.controls.individualTax.setValue(
      selfTax
    );
    this.headForm.controls.appliedTotal.setValue(
      appliedTotal.toDecimalPlaces(2).toNumber()
    );
    this.headForm.controls.actualTotal.setValue(
      actualTotal.toNumber()
    );
    this.headForm.controls.totalAmount.setValue(
      appliedTotal.toDecimalPlaces(2).toNumber()
    );
    if (this.listTableData.length > 0) {
      this.headForm.controls.scene.disable();
      let nameList = this.listTableData.map((o) => {
        return { emplid: o.payeeId, label: o.payeeId + '/' + o.payeeName };
      });
      this.nameList = nameList.reduce((accumalator, current) => {
        if (
          !accumalator.some(
            (item) =>
              item.emplid === current.emplid && item.label === current.label
          )
        ) {
          accumalator.push(current);
        }
        return accumalator;
      }, []);
      let emplidList = this.nameList.map((o) => {
        return o.emplid;
      });
      // 使异常报销明细中失效的underwriter重置
      let detailTableData = this.headForm.controls.invoiceDetailList.value;
      detailTableData
        .filter(
          (o) =>
            o.affordPartyValue == 'self' &&
            !!o.underwriter &&
            emplidList.indexOf(o.underwriter) == -1
        )
        .map((o) => (o.underwriter = null));
      this.headForm.controls.invoiceDetailList.setValue(detailTableData);
      this.setDetailTableShowData();
    } else this.nameList = [];
    if (
      !this.headForm.controls.scene.enabled &&
      this.fileList.length == 0 &&
      this.headForm.controls.invoiceDetailList.value.length == 0 &&
      this.listTableData.length == 0 &&
      this.attachList.length == 0
    )
      this.headForm.controls.scene.enable();

    //WTX的单据检查费用归属部门，如果是C开头的，则projectcode必填
    if (this.headForm.controls.companyCode.value === ERSConstants.CompanyList.WTX) {
      let projectCodeRequired = false;
      this.listTableData.forEach((o) => {
        if (o.attribDept?.toUpperCase().startsWith('C')) {
          projectCodeRequired = true;
          return;
        }
      });
      if (projectCodeRequired) {
        this.headForm.get('projectCode').setValidators(Validators.required);
        this.headForm.get('projectCode').markAsDirty();
        this.headForm.get('projectCode').updateValueAndValidity();
      } else {
        this.headForm.get('projectCode').clearValidators();
        this.headForm.get('projectCode').updateValueAndValidity();
      }
    }
  }
  /**
     * @description 關閉「新增/編輯費用明細」彈出視窗
     */
  handleCancel(): void {
    this.showModal = false;
    this.addloading = false;
    this.editloading = false;
  }
  /**
     * @description 重新計算與異常發票相關的統計數據，例如個人承擔稅金總額和異常提示訊息
     */
  exSetStatistic(): void {
    // Decimal 計算總金額
    let appliedTotal = new Decimal(0);
    this.listTableData.forEach((o) => {
      appliedTotal = appliedTotal.plus(new Decimal(o.toLocalAmt || 0));
    });

    // Decimal計算個人承擔稅金
    let selfTax = new Decimal(0);
    let invoiceDetailList = this.headForm.controls.invoiceDetailList.value;
    invoiceDetailList
      .filter((o) => o.affordPartyValue == 'self')
      .forEach((f) => {
        selfTax = selfTax.plus(new Decimal(f.amount * this.taxRate || 0));
        f.taxloss = f.expdesc ? Number((f.amount * this.taxRate).toFixed(2)) : 0;
        f.taxLoss = f.taxloss;
        f.toLocalTaxLoss = f.taxloss * this.exchangeRate
      });
    this.headForm.controls.individualTax.setValue(selfTax.toDecimalPlaces(2).toNumber());
    this.headForm.controls.actualTotal.setValue(
      appliedTotal.minus(selfTax).toDecimalPlaces(2).toNumber()
    );
    // 异常提示：
    this.exTotalWarning = [];
    let idx = 0;
    invoiceDetailList.map((o) => {
      o.taxloss = o.expdesc ? Number(
        (o.amount * this.taxRate).toFixed(2)
      ) : 0;
      o.toLocalTaxLoss = o.taxloss;
      o.taxlosstotal = o.taxloss;
      const baseCurrencyTaxLossRaw = (o.taxloss || 0) * (this.exchangeRate || 1);
      // 如果是台幣四捨五入整數
      const baseCurrencyTaxLoss = /^(NTD)$/i.test(this.curr || '')
        ? Math.round(baseCurrencyTaxLossRaw)
        : Number(baseCurrencyTaxLossRaw.toFixed(2));
      o.exTips = o.expdesc ? this.commonSrv.FormatString(
        this.translate.instant('manual-exception-warning-sample'),
        o.invoiceNo == null ? this.translate.instant('null') : o.invoiceNo,
        o.oamount.toLocaleString(),
        o.curr,
        o.expdesc,
        baseCurrencyTaxLoss?.toLocaleString(),
        o.affordParty
      ) : null;
      if (!!o.exTips || !o.disabled) {
        this.exTotalWarning.push(++idx + '. ' + o.exTips);
      }
    });
    if (
      this.headForm.controls.scene.enabled &&
      (this.fileList.length > 0 ||
        invoiceDetailList.length > 0 ||
        this.listTableData.length > 0 ||
        this.attachList.length > 0)
    )
      this.headForm.controls.scene.disable();
    if (
      !this.headForm.controls.scene.enabled &&
      this.fileList.length == 0 &&
      invoiceDetailList.length == 0 &&
      this.listTableData.length == 0 &&
      this.attachList.length == 0
    )
      this.headForm.controls.scene.enable();
  }
  /**
     * @description 當使用者在異常報銷明細表格中選擇費用承擔人時，更新對應資料
     * @param value - 選擇的承擔人工號
     * @param index - 該筆資料的索引
     */
  SelectUnderwriter(value: string, index: string): void {
    let detailTableData = this.headForm.controls.invoiceDetailList.value;
    detailTableData
      .filter((d) => d.index == index)
      .map((o) => (o.underwriter = value));
    this.headForm.controls.invoiceDetailList.setValue(detailTableData);
    this.setDetailTableShowData();
  }
  /**
     * @description 刪除一筆手動新增的異常報銷明細
     * @param item - 欲刪除的資料物件
     */
  deleteExRow(item: any): void {
    let invoiceid = item.invoiceid;
    let detailTableData = this.headForm.controls.invoiceDetailList.value;
    detailTableData = detailTableData.filter((d) => d.invoiceid != invoiceid);
    this.headForm.controls.invoiceDetailList.setValue(detailTableData);
    this.fileList = this.fileList.filter((x) => x.uid != invoiceid);
    this.exSetStatistic();
    this.setDetailTableShowData();
  }
  /**
     * @description 上傳檔案前的處理函式，用於附件和大量上傳的 Excel 檔案
     * @param file - 準備上傳的檔案
     * @param _fileList - 當前的檔案列表
     * @returns 回傳一個 Observable<boolean>，決定是否允許上傳
     */
  beforeUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    // 上传附件 & 批量文件
    return new Observable((observer: Observer<boolean>) => {
      let uploadedFile;
      if (!this.batchUploadModal)
        uploadedFile = this.attachList.filter(
          (o) => o.originFileObj.name == file.name
        );
      else
        uploadedFile = this.batchUploadList.filter(
          (o) => o.originFileObj.name == file.name
        );
      let upload = uploadedFile.length == 0;
      if (!upload)
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('has-been-uploaded-that'),
            uploadedFile[0].originFileObj.name,
            uploadedFile[0].name
          ),
          { nzDuration: 6000 }
        );

      upload = !(this.batchUploadList.length > 0 && this.batchUploadModal);
      if (!upload)
        this.message.error(this.translate.instant('can-upload-only-one-item'), {
          nzDuration: 6000,
        });
      observer.next(upload);
      observer.complete();
    });
  };
  /**
     * @description 上傳檔案前的處理函式，用於 BPM 附件和大量上傳的 Excel 檔案
     * @param file - 準備上傳的檔案
     * @param _fileList - 當前的檔案列表
     * @returns 回傳一個 Observable<boolean>，決定是否允許上傳
     */
  beforeInvoiceUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      let uploadedFile = this.fileList.filter(
        (o) => o.originFileObj.name == file.name
      );
      let upload = uploadedFile.length == 0;
      if (!upload)
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('has-been-uploaded-that'),
            uploadedFile[0].originFileObj.name,
            uploadedFile[0].name
          ),
          { nzDuration: 6000 }
        );
      observer.next(upload);
      observer.complete();
    });
  };
  /**
     * @description 上傳一般附件前的處理函式
     * @param file - 準備上傳的檔案
     * @param _fileList - 當前的檔案列表
     * @returns 回傳一個 Observable<boolean>，決定是否允許上傳
     */
  beforeAttachmentUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      let uploadedFile = this.attachmentList.filter(
        (o) => o.originFileObj.name == file.name
      );
      let upload = uploadedFile.length == 0;
      if (!upload)
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('has-been-uploaded-that'),
            uploadedFile[0].originFileObj.name,
            uploadedFile[0].name
          ),
          { nzDuration: 6000 }
        );
      observer.next(upload);
      observer.complete();
    });
  };
  /**
     * @description 移除已上傳的發票檔案
     * @param file - 欲移除的檔案物件
     * @returns 回傳一個 Observable<boolean>，表示操作是否完成
     */
  removeFile = (file: NzUploadFile) => {
    return new Observable((observer: Observer<boolean>) => {
      let detailTableData = this.headForm.controls.invoiceDetailList.value;
      detailTableData = detailTableData.filter((o) => o.uid != file.uid);
      this.headForm.controls.invoiceDetailList.setValue(detailTableData);
      this.exSetStatistic();
      this.setDetailTableShowData();
      observer.next(true);
      observer.complete();
    });
  };

  removeAttach = (file: NzUploadFile) => {
    return new Observable((observer: Observer<boolean>) => {
      this.headForm.controls.attachList.setValue(this.attachList);
      observer.next(true);
      observer.complete();
    });
  };
  /**
     * @description 處理附件或大量上傳檔案列表的變更事件
     * @param info - 包含檔案列表變更資訊的物件
     */
  handleAttachChange(info: NzUploadChangeParam): void {
    // 附件 & 大量上传文件
    let attachList = [...info.fileList];
    attachList = attachList.map((file) => {
      file.status = 'done';
      file.url = !file.url ? '...' : file.url;
      if (!this.batchUploadModal) {
        file.source = 'upload';
        file.category = this.headForm.controls.fileCategory.value;
      }
      return file;
    });
    if (!this.batchUploadModal) {
      this.attachList = attachList;
      this.headForm.controls.attachList.setValue(this.attachList);
      if (this.attachList.length > 0) this.headForm.controls.scene.disable();
      if (
        !this.headForm.controls.scene.enabled &&
        this.fileList.length == 0 &&
        this.headForm.controls.invoiceDetailList.value.length == 0 &&
        this.listTableData.length == 0 &&
        this.attachList.length == 0
      )
        this.headForm.controls.scene.enable();
    } else this.batchUploadList = attachList;
  }

  handleInvoiceFileChange(info: NzUploadChangeParam): void {
    // 发票
    let fileList = [...info.fileList];
    fileList = fileList.map((file) => {
      file.status = 'done';
      if (!file.url) file.url = '...';
      file.upload = file.upload ? true : false;
      file.url = file.upload ? (!file.url ? '...' : file.url) : null;
      return file;
    });
    this.fileList = fileList;
    this.isAllUpload = this.fileList.filter((o) => !o.upload).length == 0;
    if (this.fileList.length > 0) this.headForm.controls.scene.disable();
    if (
      !this.headForm.controls.scene.enabled &&
      this.fileList.length == 0 &&
      this.headForm.controls.invoiceDetailList.value.length == 0 &&
      this.listTableData.length == 0 &&
      this.attachList.length == 0
    )
      this.headForm.controls.scene.enable();
  }
  /**
     * @description 處理一般附件列表的變更事件
     * @param info - 包含檔案列表變更資訊的物件
     */
  handleAttachmentChange(info: NzUploadChangeParam): void {
    // 附件
    let fileList = [...info.fileList];
    fileList = fileList.map((file) => {
      file.status = 'done';
      if (!file.url) file.url = '...';
      return file;
    });
    this.attachmentList = fileList;
    this.headForm.controls.attachmentList.setValue(this.attachmentList);
  }
  /**
     * @description 「大量上傳」按鈕的點擊事件處理，會打開大量上傳的彈出視窗
     */
  /**
   * 下载Excel模板
   * 使用ExcelGeneratorService生成当前语言的模板，如果失败则回退到静态模板
   */
  downloadExcelTemplate(): void {
    if (this.type == null) {
      this.message.error(this.translate.instant('tips.select-expense-scene'), {
        nzDuration: 6000,
      });
      return;
    }

    // 获取适当的静态文件URL作为备用方案
    const getStaticTemplateUrl = () => {
      switch (this.type) {
        case 'default':
          return '../../../assets/file/default-batch-sample.xlsx';
        case 'overtimeMeal':
          return '../../../assets/file/overtimemeal-batch-sample.xlsx';
        case 'drive':
          return '../../../assets/file/selfdrive-batch-sample.xlsx';
        default:
          return '../../../assets/file/default-batch-sample.xlsx';
      }
    };

    // 下载静态模板的辅助方法
    const downloadStaticTemplate = () => {
      try {
        const staticUrl = getStaticTemplateUrl();
        if (staticUrl) {
          // 创建一个链接元素来下载静态文件
          const link = document.createElement('a');
          link.href = staticUrl;
          const finalFileName = this.sampleName.endsWith('.xlsx') ? this.sampleName : this.sampleName + '.xlsx';
          link.download = finalFileName;
          document.body.appendChild(link);
          link.click();
          document.body.removeChild(link);
          return true;
        }
        return false;
      } catch (staticError) {
        console.error('Static template download failed:', staticError);
        return false;
      }
    };

    try {
      // 设置超时时间以确保用户不会等待太久
      const timeoutMs = 10000; // 10秒超时
      let isTimeout = false;

      // 显示加载中消息
      const loadingMsg = this.message.loading(this.translate.instant('generating-template'), { nzDuration: 0 }).messageId;

      // 设置超时定时器
      const timeoutId = setTimeout(() => {
        isTimeout = true;
        this.message.remove(loadingMsg);
        this.message.warning(this.translate.instant('template-generation-timeout'));

        // 超时时下载静态模板
        if (downloadStaticTemplate()) {
          this.message.info(this.translate.instant('using-static-template'));
        } else {
          this.message.error(this.translate.instant('template-download-failed'));
        }
      }, timeoutMs);

      // 根据模板类型和当前语言生成文件名
      const fileName = this.sampleName;

      // 调用Excel生成服务下载模板（MX 公司需带入额外欄位）
      this.excelService.downloadTemplate(this.type, fileName, { isMX: this.selectedArea === 'MX' })
        .then(() => {
          if (!isTimeout) {
            clearTimeout(timeoutId);
            this.message.remove(loadingMsg);
          }
        })
        .catch((error) => {
          if (!isTimeout) {
            clearTimeout(timeoutId);
            console.error('Template download failed:', error);
            this.message.remove(loadingMsg);
            // 提示用户
            this.message.warning(this.translate.instant('using-static-template-instead'));
            // 下载静态模板
            if (!downloadStaticTemplate()) {
              this.message.error(this.translate.instant('template-download-failed'));
            }
          }
        });
    } catch (error) {
      console.error('Error in downloadExcelTemplate:', error);
      this.message.error(this.translate.instant('unexpected-error-occurred'));

      // 出错时尝试下载静态模板作为最后的备选方案
      if (downloadStaticTemplate()) {
        this.message.info(this.translate.instant('using-static-template'));
      }
    }
  }

  clickBatchUpload(): void {
    if (this.userInfo.isMobile) {
      this.message.info(this.translate.instant('only-pc'), {
        nzDuration: 6000,
      });
      return;
    }
    if (!this.userInfo.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), {
        nzDuration: 6000,
      });
      return;
    }
    if (this.type == null) {
      this.message.error(this.translate.instant('tips.select-expense-scene'), {
        nzDuration: 6000,
      });
      return;
    }
    this.batchUploadList = [];
    this.batchUploadModal = true;
  }
  /**
     * @description 處理大量上傳彈出視窗的「確認上傳」事件
     */
  handleBatchUpload(): void {
    this.isSaveLoading = true;
    this.isSpinning = true;
    const formData = new FormData();
    this.batchUploadList
      .filter((o) => !o.upload)
      .forEach((file: any) => {
        formData.append('excelFile', file.originFileObj);
      });
    formData.append('company', this.headForm.controls.companyCode.value);
    let url =
      this.type == 'default'
        ? URLConst.BatchUploadDefault
        : this.type == 'overtimeMeal'
          ? URLConst.BatchUploadOvertmeMeal
          : URLConst.BatchUploadDrive;
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + url,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        // 大量上傳為覆蓋：先移除現有明細，再以 Excel 資料為新明細
        this.listTableData = [];
        let seqCounter = 0;
        let dataList = res.body.data?.map((o) => {
          seqCounter++;
          return {
            attribDept: o.deptid,
            startingPlace: o.departureplace,
            cityOnBusiness: o.businesscity,
            feeDate: dateToString2(convertToAsiaTime(new Date(o.cdate), false)),
            carType: o.vehiclevalue,
            carTypeName: o.vehicletype,
            kil: o.kilometers,
            digest: o.summary,
            startingTime:
              o.departuretime == null
                ? null
                : format(new Date(o.departuretime), 'HH:mm'),
            backTime:
              o.backtime == null ? null : format(new Date(o.backtime), 'HH:mm'),
            curr: o.currency == null ? this.curr : o.currency,
            expenseAmt: o.amount == null ? o.total : o.amount,
            exchangeRate: o.rate,
            toLocalAmt: o.baseamt == null ? o.total : o.baseamt,
            id: ++this.keyId,
            disabled: false,
            payeeId: o.payeeid,
            payeeName: o.payeename,
            payeeDeptid: o.payeedept,
            bankName: o.bank,
            taxexpense: o.taxexpense,
            invoice: o.invoice,
            retentionIVA: o.retentionIVA,
            retentionISR: o.retentionISR,
            seq: seqCounter,
          };
        });
        if (dataList.length > 0) {
          this.listTableData = dataList;
          this.commonSrv.reorderSeq('seq', this.listTableData);
          if (this.selectedRno) {
            this.listTableData.forEach(x => {
              x.advanceRno = this.selectedRno;
              // 计算amount2
              let selfAmt = 0;
              this.headForm.controls.invoiceDetailList.value
                ?.forEach((f) => {
                  if (f.affordPartyValue == 'self') {
                    selfAmt += Number(f.amount * this.taxRate);
                  }
                  f.taxloss = f.expdesc ? Number((f.amount * this.taxRate).toFixed(2)) : 0;
                  f.taxLoss = f.taxloss;
                  f.toLocalTaxLoss = f.taxloss * this.exchangeRate
                });
              x['selfTaxAmt'] = Number(selfAmt.toFixed(2));
              const toLocalRawRow = x.expenseAmt * x.exchangeRate;
              x.toLocalAmt = this.selectedArea === 'TW' ? Math.round(toLocalRawRow) : Number((toLocalRawRow).toFixed(2));
              let actualAmt = x.toLocalAmt - selfAmt;
              if (!!x.advanceRno) {
                const advanceData = this.chargeAgainstTableData.filter(
                  (f) => f.advanceFundRno == x.advanceRno
                )[0];

                let notChargeAmtDec = advanceData?.notChargeAgainstAmt ?? 0;
                //批量報銷共用一張預支金，可衝銷金額要根據已填寫的明細逐減
                this.listTableData.forEach(x => {
                  if (x.advanceRno && x.advanceAmount) {
                    notChargeAmtDec = notChargeAmtDec - x.advanceAmount
                  }
                });
                //可衝銷減去明細金額變負數時取0
                notChargeAmtDec = notChargeAmtDec < 0 ? 0 : notChargeAmtDec;
                let actualAmtDec = new Decimal(actualAmt ?? 0);

                // 計算該明細使用的預支金金額：取實報金額與未沖賬金額的較小值
                const advanceAmountDec = Decimal.min(actualAmtDec, new Decimal(notChargeAmtDec));
                console.log('advanceAmount',advanceAmountDec,actualAmt,notChargeAmtDec)
                x['advanceAmount'] = Number(advanceAmountDec.toFixed(2));
                x['advanceCurrency'] = advanceData?.currency || null;

                // 扣減未沖賬金額後的實報金額，且不小於 0
                actualAmtDec = actualAmtDec.minus(notChargeAmtDec);
                if (actualAmtDec.isNegative()) {
                  actualAmtDec = new Decimal(0);
                }
                actualAmt = actualAmtDec.toNumber();
              } else {
                x['advanceAmount'] = null;
                x['advanceCurrency'] = null;
              }
            });

          };
          this.listTableData = [...this.listTableData];
          //vn上傳檢查發票號碼
          if (this.selectedArea === ERSConstants.Area.VN) {
            let invoiceDetailList = this.headForm.controls.invoiceDetailList.value;
            let invNoList = [];
            let hasEmptyInvDetail = false;
            this.listTableData?.forEach(x => {
              if (x.invoice && !invNoList.includes(x.invoice)) {
                invNoList.push(x.invoice)
              }
              if (!x.invoice) {
                hasEmptyInvDetail = true;
              }
              });
            if (invoiceDetailList) {
              if(invNoList.length !== invoiceDetailList.length) {
                this.message.warning(this.translate.instant('invalid-detail-invoice'));
              }
            }
            if (invoiceDetailList && hasEmptyInvDetail) {
              this.message.warning(this.translate.instant('invalid-detail-invoice-empty'));
              this.listTableData = [];
            }
          }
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
   * 新增发票
   * @param value
   */
  async addInvoice(value) {
    // 取得已有的發票列表
    let detailTableData = this.headForm.controls.invoiceDetailList.value;
    // 過濾掉已關閉的項目
    detailTableData = detailTableData.filter((o) => !o.disabled);

    this.fileList = [];

    // 將新傳入的發票資料加入新陣列
    value.forEach((o) => {
      // 格式化發票日期
      o.invdate = o.invdate ? format(new Date(o.invdate), 'yyyy-MM-dd') : null;
      // 檢查金額是否存在
      if (!o.baseamt) {
        this.message.error(
          this.translate.instant('invalid-invoice-message', { 0: o.invoiceNo }),
          { nzDuration: 6000 }
        );
      }
      let item = o;
      item.isAbnormal = item.expdesc != null ? this.translate.instant('yes') : this.translate.instant('no');
      detailTableData.push(item);
      this.fileList.push({
        id: o.id,
        uid: o.invoiceid,
        url: o.fileurl,
        name: o.invtype + o.oamount,
        upload: true,
      });

      if (this.selectedInvs.find((inv) => inv.id === o.id) == null) {
        this.selectedInvs.push({ id: o.id, amount: o.amount, taxamount: o.taxamount, oamount: o.oamount });
      }
    });


    this.headForm.controls.invoiceDetailList.setValue(detailTableData);
    // 選擇發票時，明細幣別由發票帶入；若已有明細則一併更新所有明細的幣別為發票幣別
    const invCurr = detailTableData.length > 0 && detailTableData[0].curr != null && detailTableData[0].curr !== ''
      ? detailTableData[0].curr
      : null;
    if (invCurr != null) {
      this.listForm.controls.curr.setValue(invCurr);
      this.listTableData.forEach((row) => { row.curr = invCurr; });
      this.listTableData = [...this.listTableData];
    }

    let sceneInfo = this.sceneList?.find(s => s.id === this.headForm.controls.scene.value);
    let res = await this.getSenarioById(sceneInfo?.id);
    let sceneExtra = res?.body.data;
    let sameInvType = true;
    //检查所选发票的类型是否符合报销情景
    value?.forEach(element => {
      //异常发票不需要检查发票类型
      if (sceneExtra?.invtypecode && !element.expdesc) {
        let invtypecodeLs = sceneInfo.invtypecode.split(',');
        if (invtypecodeLs.indexOf(element.invtypecode) === -1) {
          sameInvType = false;
          return;
        }
      }
    });
    if (!sameInvType) {
      this.message.error(this.translate.instant('different_invoice_type'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      this.headForm.controls.invoiceDetailList.setValue([]);
      this.setDetailTableShowData();
      return;
    }
    if (this.selectedArea === ERSConstants.Area.TW) {
      if (!sceneExtra?.isvatdeductable) {
        this.headForm.controls.invoiceDetailList.value.forEach(o => {
          o.amount = o.oamount;//税后金额清空
          o.taxamount = 0;//税额清空
        });
      } else {
        let incomeTaxRate = this.companyList.find(x => x.companyCategory === this.headForm.controls.companyCode.value)?.incomeTaxRate;
        if (incomeTaxRate && incomeTaxRate > 0) {
          this.headForm.controls.invoiceDetailList.value.forEach(o => {
            let selectedInv = this.selectedInvs.find(s => s.id === o.id);
            o.amount = Math.round((selectedInv?.oamount / (1 + incomeTaxRate)));
            o.taxamount = selectedInv?.oamount - o.amount;
          });
        }
      }
    }

    // 异常提示：
    this.exTotalWarning = [];
    let idx = 0;
    value.map((o) => {
      o.taxloss = o.expdesc ? Number(
        (o.amount * this.taxRate).toFixed(2)
      ) : 0;
      o.toLocalTaxLoss = o.taxloss;
      o.taxlosstotal = o.taxloss;
      const baseCurrencyTaxLossRaw = (o.taxloss || 0) * (this.exchangeRate || 1);
      // 如果是台幣四捨五入整數
      const baseCurrencyTaxLoss = /^(NTD)$/i.test(this.curr || '')
        ? Math.round(baseCurrencyTaxLossRaw)
        : Number(baseCurrencyTaxLossRaw.toFixed(2));
      o.exTips = o.expdesc ? this.commonSrv.FormatString(
        this.translate.instant('manual-exception-warning-sample'),
        o.invoiceNo == null ? this.translate.instant('null') : o.invoiceNo,
        o.oamount.toLocaleString(),
        o.curr,
        o.expdesc,
        baseCurrencyTaxLoss?.toLocaleString(),
        o.affordParty
      ) : null;
      if (!!o.exTips || !o.disabled) {
        this.exTotalWarning.push(++idx + '. ' + o.exTips);
      }
    });

    this.setStatistic();
    this.setDetailTableShowData();
    this.isAllUpload = true;
  }
  /**
   * 設定顯示的發票列表
   */
  setDetailTableShowData() {
    let detailTableData = this.headForm.controls.invoiceDetailList.value;
    // 刷新表格
    this.detailTableShowData = [...detailTableData];
  }

  checkParam(action: string): boolean {
    if (!this.userInfo.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }

    // MX 地區不檢核發票相關欄位
    if (this.selectedArea !== 'MX') {
      if (this.fileList.filter((o) => !o.upload).length > 0) {
        this.message.error(this.translate.instant('upload-invoice-required'), {
          nzDuration: 6000,
        });
        this.isSpinning = false;
        this.isSaveLoading = false;
        return false;
      }
      let fileRequired =
        this.headForm.controls.invoiceDetailList.validator != null;

      if (action == 'submit') {
        if (
          fileRequired &&
          this.headForm.controls.invoiceDetailList.value.length == 0 &&
          this.fileList.length == 0
        ) {
          this.message.error(this.translate.instant('add-invoice-required-batch'), {
            nzDuration: 6000,
          });
          this.isSpinning = false;
          this.isSaveLoading = false;
          return false;
        }
      }
    }
    // 只有當 fileCategory 有值且 validator 不為 null 時才檢核
    let attachRequired = this.headForm.controls.attachList.validator != null &&
      !!this.headForm.controls.fileCategory.value;
    if (attachRequired && this.attachList.length == 0) {
      let msg = this.commonSrv.FormatString(
        this.translate.instant('tips.attach-required'),
        this.headForm.controls.fileCategory.value
      );
      this.message.error(msg, { nzDuration: 6000 });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    // 檢查一般附件是否必填
    let attachmentRequired = this.headForm.controls.attachmentList.validator != null;
    if (attachmentRequired && this.attachmentList.length == 0 && action == 'submit') {
      this.message.error(this.translate.instant('upload-attachment-required'), { nzDuration: 6000 });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }

    if (!this.headForm.valid) {
      Object.keys(this.headForm.controls).forEach(key => {
        const control = this.headForm.controls[key];
      });
      this.message.error(this.translate.instant('fill-in-form'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    if (this.listTableData.length == 0) {
      this.message.error(this.translate.instant('fill-in-detail'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    // MX 地區應該不需要檢核發票承擔人
    if (this.selectedArea !== 'MX') {
      let invoiceWithSelfAndNoUnderwriter = this.headForm.controls.invoiceDetailList.value.filter(
        (o) => o.affordPartyValue == 'self' && !o.underwriter
      );
      if (
        this.headForm.controls.invoiceDetailList.value.length > 0 &&
        invoiceWithSelfAndNoUnderwriter.length > 0
      ) {
        this.message.error(this.translate.instant('select-underwriter'), {
          nzDuration: 6000,
        });
        this.isSpinning = false;
        this.isSaveLoading = false;
        return false;
      }
      // 檢核：每個承擔人的發票稅損總和不得大於下方對應收款人的申請金額總和
      // 只取「承擔方」為「個人承擔」(affordPartyValue === 'self') 的發票，且金額只用 taxLoss（個人承擔稅損），不用 taxloss 避免誤取到內部表示
      const normalizeEmplid = (v: string) => (v || '').trim().split('/')[0].trim();
      let invoiceDetailList = this.headForm.controls.invoiceDetailList.value;
      let invoicesWithUnderwriter = invoiceDetailList.filter(
        (o) => o.affordPartyValue === 'self' && !!o.underwriter && o.taxLoss != null
      );
      if (invoicesWithUnderwriter.length > 0) {
        let taxLossByUnderwriter: Record<string, Decimal> = {};
        invoicesWithUnderwriter.forEach((o) => {
          let emplid = normalizeEmplid(o.underwriter || '');
          if (!emplid) return;
          let taxLoss = Number(o.taxLoss);
          if (!Number.isFinite(taxLoss) || taxLoss < 0) return;
          if (!taxLossByUnderwriter[emplid]) taxLossByUnderwriter[emplid] = new Decimal(0);
          taxLossByUnderwriter[emplid] = taxLossByUnderwriter[emplid].plus(new Decimal(taxLoss));
        });
        let payeeAmountByEmplid: Record<string, Decimal> = {};
        this.listTableData.forEach((row) => {
          let emplid = normalizeEmplid(row.payeeId || '');
          if (!emplid) return;
          let amt = row.expenseAmt != null ? Number(row.expenseAmt) : 0;
          if (!payeeAmountByEmplid[emplid]) payeeAmountByEmplid[emplid] = new Decimal(0);
          payeeAmountByEmplid[emplid] = payeeAmountByEmplid[emplid].plus(new Decimal(amt));
        });
        for (const emplid of Object.keys(taxLossByUnderwriter)) {
          let totalTaxLoss = taxLossByUnderwriter[emplid].toDecimalPlaces(2);
          let payeeTotal = (payeeAmountByEmplid[emplid] || new Decimal(0)).toDecimalPlaces(2);
          if (totalTaxLoss.greaterThan(payeeTotal)) {
            this.message.error(this.translate.instant('invoice-underwriter-amount-insufficient'), {
              nzDuration: 6000,
            });
            this.isSpinning = false;
            this.isSaveLoading = false;
            return false;
          }
        }
      }
    }
    //VN单据检查明细的发票号码是否都在所选发票里，以及明细金额不能大于发票金额
    if (this.selectedArea === ERSConstants.Area.VN) {
      let invoiceDetailList = this.headForm.controls.invoiceDetailList.value;
      let pass = true;
      let invNoList = [];
      this.listTableData.forEach(x => {
        if (x.invoice) {
          if (!invNoList.includes(x.invoice)) {
            invNoList.push(x.invoice);
          }
          let mapInv = invoiceDetailList.find(i => i.invoiceNo === x.invoice);
          if (mapInv) {
            if (x.expenseAmt > mapInv.amount) {
              this.message.error(
                this.commonSrv.FormatString(
                  this.translate.instant('amount-error'),
                  this.curr + ':' + x.expenseAmt.toLocaleString(),
                  this.curr + ':' + mapInv.amount.toLocaleString()
                ),
                { nzDuration: 6000 }
              );
              pass = false;
              return;
            }
          } else {
            //invalid-invoice-error
            this.message.error(this.translate.instant('invalid-invoice-error') + ': ' + x.invoice);
            pass = false;
            return;
          }
        }
      });

      if(invNoList.length !== invoiceDetailList.length) {
        this.message.error(this.translate.instant('invalid-detail-invoice'));
        pass = false;
      } else {
        for (const inv of invoiceDetailList) {
          if (invNoList.indexOf(inv.invoiceNo) === -1) {
            this.message.error(this.translate.instant('invalid-detail-invoice'));
            pass = false;
            break;
          }
          if (!pass) {
            break;
          }
        };
      }

      if (!pass) {
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }
    }
    // MX 地區不檢核發票金額邏輯
    if (this.selectedArea !== 'MX') {
      let amount = new Decimal(this.headForm.controls.appliedTotal.value
        .toString()
        ?.replace(/,/g, '') || 0);

      // Decimal 計算發票金額
      let invoiceExAmount = new Decimal(0);
      let totalExAmount = new Decimal(0);
      this.headForm.controls.invoiceDetailList.value.forEach((o) => {
        if (o.disabled) {
          invoiceExAmount = invoiceExAmount.plus(new Decimal(o.baseamt || 0));
          totalExAmount = totalExAmount.plus(new Decimal(o.baseamt || 0));
        } else {
          totalExAmount = totalExAmount.plus(new Decimal(o.amount || 0));
        }
      });

      if (invoiceExAmount.greaterThan(0)) {
        if (invoiceExAmount.toDecimalPlaces(2).lessThan(amount.toDecimalPlaces(2))) {
          this.message.error(
            this.commonSrv.FormatString(
              this.translate.instant('amount-error-ex-ap'),
              this.curr + ':' + amount.toDecimalPlaces(2).toNumber().toLocaleString(),
              this.curr + ':' + invoiceExAmount.toDecimalPlaces(2).toNumber().toLocaleString()
            ),
            { nzDuration: 6000 }
          );
          this.isSpinning = false;
          this.isSaveLoading = false;
          return;
        }
      } else if (
        invoiceExAmount.greaterThan(0) &&
        !invoiceExAmount.toDecimalPlaces(2).equals(amount.toDecimalPlaces(2))
      ) {
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('amount-not-equal-ex-ap'),
            invoiceExAmount.toDecimalPlaces(2).toNumber().toLocaleString(),
            amount.toDecimalPlaces(2).toNumber().toLocaleString()
          ),
          { nzDuration: 6000 }
        );
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }
    }
    return true;
  }

  handleVcfTipClose() {
    this.isSaveLoading = false;
    this.isSpinning = false;
    this.vcfTipModel = false;
  }

  /**
   * 確認送出
   */
  async submit(): Promise<void> {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.checkParam('submit')) return;
    // 先校验判断是否是WTX（此公司的vendercode从vcf抓取），判断收款人是否存在vcfcode
    const isValid = await this.checkVcfcodeSubmit();
    if (!isValid) {
      this.isSaveLoading = false;
      this.vcfTipModel = true;
      return;
    }
    // 檢查 收款人銀行是否相同
    if (this.listTableData.length > 0) {
      const firstBankName = this.listTableData[0].bankName;
      const hasDifferentBankName = this.listTableData.some(item => item.bankName !== firstBankName);

      if (hasDifferentBankName) {
        this.message.error(this.translate.instant('bank-name-must-be-same'), { nzDuration: 6000 });
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }
    }

    let formData = await this.SetParam();
    // 提交表單
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SubmitRq501,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        let tips = res.body.message;
        this.modal.success({
          nzTitle: this.translate.instant('submit-successfully'),
          nzContent: `<p>Request NO: ${res.body.data.rno}</p>`,
          nzOkText: this.translate.instant('createNew'),
          nzClosable: false,
          nzOnOk: () => this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
            this.router.navigate(['/ers/rq501']);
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
   * @description 暫存表單
   */
  async save(): Promise<void> {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.checkParam('save')) return;
    let formData = await this.SetParam();
    //暫存表單
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SaveRq501,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        this.message.success(
          this.translate.instant('save-successfully') +
          `Request NO: ${res.body.data.rno}`
        );
        this.headForm.controls.rno.setValue(res.body.data.rno);
      } else
        this.message.error(
          this.translate.instant('save-failed') +
          (res.status === 200
            ? res.body.message ?? res.body.data?.message
            : this.translate.instant('server-error')),
          { nzDuration: 6000 }
        );
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }
  /**
   * @description 組裝表單資料
   * @returns 回傳一個 FormData 物件，包含表單資料
   */
  async SetParam(): Promise<FormData> {

    // 當前的 companyCode 查詢幣別 防止後續沒有戴上幣別可以備用
    const companyWithCurrency = this.companyList.find(
      company => company.company === this.headForm.controls['companyCode'].value
    );

    const formData = new FormData();
    let rno = this.headForm.controls.rno.value;
    let headData = {
      rno: rno,
      cname: this.headForm.controls.payee.value,
      deptid: this.headForm.controls.dept.value,
      ext: this.headForm.controls.ext.value,
      company: this.headForm.controls.companyCode.value,
      projectcode: this.headForm.controls.projectCode.value,
      applicationReason: this.headForm.controls.applicationReason.value,
      currency: this.curr,
      payeeId: this.headForm.controls.emplid.value,
      payeename: this.headForm.controls.payee.value,
      companySap: this.selectedCompanySap,
      status: this.headForm.controls.status.value,
      amount: this.formatService.roundMoneyByCurrency(Number(this.headForm.controls.borrowedAmount.value), this.curr),
    };
    formData.append('head', JSON.stringify(headData));
    // 報銷情境
    let sceneData = this.sceneList.filter(
      (o) => o.id == this.headForm.controls.scene.value
    )[0];
    let res = await this.getSenarioById(sceneData.id);
    // 報銷情境
    let sceneExtra = res?.body.data;
    const expenseFields = this.commonSrv.buildCashDetailExpenseFields(
      sceneData,
      this.selectedArea,
      this.expensecodeList
    );
    let listData = this.listTableData.map((o) => {
      // Decimal計算個人承擔稅金
      let selfAmt = new Decimal(0);
      this.headForm.controls.invoiceDetailList.value
        ?.filter((f) => f.id == o.id && f.affordPartyValue == 'self')
        .forEach((f) => {
          selfAmt = selfAmt.plus(new Decimal(f.taxloss || 0));
        });

      // 計算實際報銷金額（送出前依幣別統一取整/保留小數）
      let amount = new Decimal(o.expenseAmt).minus(selfAmt).toDecimalPlaces(2).toNumber();

      // 計算可抵扣稅額
      let taxDeductible = new Decimal(0);
      let invoiceDetailList = this.headForm.controls.invoiceDetailList.value?.filter((f) => f.id == o.id) || [];

      // 只要有 taxamount 就使用它；CN 僅限特定 invtypecode 才列入 taxexpense
      if (invoiceDetailList.length > 0) {
        invoiceDetailList.forEach(invoice => {
          if (
            invoice.taxamount &&
            this.shouldIncludeInvoiceTaxInTaxexpense(invoice)
          ) {
            taxDeductible = taxDeductible.plus(new Decimal(invoice.taxamount));
          }
        });
      }

      return {
        rno: rno,
        seq: o.seq,
        expcode: expenseFields.expcode,
        expname: expenseFields.expname,
        senarioname: expenseFields.senarioname,
        deptid: o.attribDept,
        payeeid: o.payeeId,
        payeename: o.payeeName,
        payeedeptid: o.payeeDeptid,
        bank: o.bankName,
        location: o.startingPlace,
        city: o.cityOnBusiness,
        rdate: formatDateOnly(o.feeDate) ?? o.feeDate,
        cartype: o.carType == null ? 0 : o.carType,
        journey: o.kil,
        summary: o.digest,
        gotime: o.startingTime,
        backtime: o.backTime,
        currency: o.curr,
        basecurr: this.curr ?? companyWithCurrency.baseCurrency,
        amount1: Number(o.expenseAmt),
        rate: o.exchangeRate,
        baseamt: this.formatService.roundMoneyByCurrency(Number(o.toLocalAmt), this.curr),
        acctcode: sceneExtra.accountcode,
        acctname: sceneExtra.accountname,
        amount: Number(amount),
        senarioid: expenseFields.senarioid,
        taxexpense: this.selectedArea === 'MX'
          ? Number(o.taxexpense)
          : Number(taxDeductible.toDecimalPlaces(2).toNumber()), // MX 地區使用輸入的稅額，其他地區使用可抵扣稅額
        invoice: o.invoice,
        retentionIVA: Number(o.retentionIVA),
        retentionISR: Number(o.retentionISR),
        advanceRno: this.selectedRno ?? '',//批量报销多笔费用用同一张预支金
        advanceamount: Number(o.advanceAmount),
        advancecurrency: o.advanceCurrency,
        projectcode: this.headForm.controls.projectCode.value,
      };
    });
    formData.append('detail', JSON.stringify(listData));

    let indx = 0;
    this.fileList.map((o) => {
      o.index = null;
    });
    let detailData = this.headForm.controls.invoiceDetailList.value.map((o) => {
      o.index = ++indx;
      if (o.disabled)
        this.fileList.filter((f) => o.uid == f.uid)[0].index = indx;
      return {
        seq: 1,
        item: Number(o.index),
        invcode: o.invoiceCode,
        invno: o.invoiceNo,
        amount: o.amount,
        taxloss: o.taxLoss == null ? 0 : Number(o.taxLoss),
        curr: o.curr,
        undertaker: o.affordPartyValue,
        invdate: o.invdate,
        taxamount: o.taxamount,
        oamount: o.oamount,
        invstat: o.invstat,
        abnormalamount: o.abnormalamount,
        paymentName: o.paymentName,
        paymentNo: o.paymentNo,
        collectionName: o.collectionName,
        collectionNo: o.collectionNo,
        expdesc: o.expdesc,
        expcode: o.exTips,
        invdesc: o.invdesc,
        invtype: o.invtype,
        invtypecode: o.invtypecode,
        reason: o.reason,
        abnormal: o.invabnormalreason ? 'Y' : 'N',
        underwriter: o.underwriter,
        invoiceid: o.invoiceid,
        invabnormalreason: o.invabnormalreason,
      };
    });
    this.fileList
      .filter((o) => o.index == null)
      .map((o) => {
        o.index = ++indx;
      });
    formData.append('inv', JSON.stringify(detailData));
    let invoiceFileData = this.fileList.map((o) => {
      return {
        rno: rno,
        seq: 1,
        item: o.index,
        filetype: o.type,
        filename: o.name,
        ishead: 'Y',
        status: 'I',
        key: o.uid,
      };
    });
    indx = 0;
    let attachFileData = this.attachList.map((o) => {
      return {
        rno: rno,
        seq: 1,
        item: ++indx,
        filetype: o.type,
        filename: o.name,
        category: o.category,
        ishead: 'Y',
        status: 'F',
        key: o.uid,
      };
    });
    indx = 0;
    let attachmentData = this.attachmentList.map((o) => {
      return {
        rno: rno,
        seq: 0,
        item: ++indx,
        filetype: o.type,
        filename: o.name,
        ishead: 'Y',
        status: 'F',
        key: o.uid,
      };
    });
    formData.append(
      'file',
      JSON.stringify(attachmentData.concat(attachFileData))
    );

    let amountData = {
      rno: rno,
      currency: this.curr ?? companyWithCurrency.baseCurrency,
      amount: this.formatService.roundMoneyByCurrency(
        Number(this.headForm.controls.appliedTotal.value.toString().replace(/,/g, '')),
        this.curr
      ),
      actamt: this.formatService.roundMoneyByCurrency(Number(this.headForm.controls.actualTotal.value), this.curr),
    };
    formData.append('amount', JSON.stringify(amountData));

    this.attachList.forEach((file: any) => {
      formData.append(file.uid, file.originFileObj);
    });
    this.attachmentList.forEach((file: any) => {
      formData.append(file.uid, file.originFileObj);
    });
    //#endregion
    return formData;
  }

  // 根據選擇的公司更新表格欄位
  updateTableColumn(companyCode: string): void {
    this.commonSrv.CheckAppconfigByCompany('SmartERS', companyCode).subscribe((result) => {
      const allColumns = DetailTableColumn;
      if (result) {
        this.detailListTableColumn = allColumns.filter((column) => column.columnKey !== 'invoiceCode');
      } else {
        this.detailListTableColumn = allColumns;
      }
    });

    // 是否顯示分攤部門是否有人力
    this.commonSrv.CheckAppconfigByCompany('NeedShareCompany', companyCode).subscribe((result) => {
      this.shareCompany = result;
    });
  }

  updateSelectedArea() {
    this.selectedArea = '';
    // 清空部门列表数据，确保切换公司后显示正确的部门
    this.deptList = [];

    if (this.headForm.controls.companyCode.value) {
      this.companyList.forEach((o) => {
        if (o.companyCategory == this.headForm.controls.companyCode.value) {
          this.selectedArea = o.area;
          return;
        }
      });

      // 切换公司后，重置部门值
      if (this.listForm.controls.attribDept) {
        this.listForm.controls.attribDept.setValue(null);
      }
    }
  }
  /**
   * 根据id获取报账场景
   * @param id 报账场景id
   * @returns 报账场景
   */
  async getSenarioById(id: string): Promise<any> {
    return firstValueFrom(
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioById + id,
        null
      )
    );
  };
  async getGetCostDeptid(deptid: string, company: string): Promise<any> {
    // 构造 HttpParams
    let params = new HttpParams()
      .set('deptid', deptid)
      .set('company', company);
    return firstValueFrom(
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCostDeptid + '?deptid=' + deptid + '&company=' + company,
        null
      )
    );
  }

  /**
   * WTX公司檢查vcfcode是否存在
   */
  async checkVcfcodeSubmit() {
    for (const item of this.listTableData) {
      const [vendercodeByVcf, vcfIsExit] = await Promise.all([
        firstValueFrom(this.commonSrv.CheckAppconfigByCompany('getVendorCodeByVcf', this.headForm.controls.companyCode.value)),
        firstValueFrom(this.VcfCodeIsExit(this.headForm.controls.companyCode.value, item.payeeId))
      ]);
      if (vendercodeByVcf && !vcfIsExit) {
        await this.getVCFMaintainGroup(this.headForm.controls.companyCode.value);
        return false;
      }
    }
    return true;
  }
  // 获取维护vcfcode的群组
  getVCFMaintainGroup(company: string) {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetVCFCodeMaintainGroup,
      { company: company }
    ).subscribe(async (res) => {
      if (res && res.status === 200) {
        if (res.body.status == 1) {
          this.vcfcodeShowGroup = res.body.data;
          this.vcfcodeSampleUrl = res.body.message;
        } else {
          this.vcfcodeShowGroup = null;
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }
  VcfCodeIsExit(company: string, payeeId: string): Observable<boolean> {
    const url = `${this.EnvironmentconfigService.authConfig.ersUrl}${URLConst.GetVendorCodeByVcf}?company=${company}&payeeId=${payeeId}`;

    return this.Service.Post(url, null).pipe(
      map((res) => {
        if (res?.status === 200) {
          return res.body;
        } else {
          return false;
        }
      })
    );
  }

  onExpenseSenarioChange(value): void {
    if ((this.headForm.controls.companyCode.value === 'WHQ' || this.headForm.controls.companyCode.value === 'WIH') && !!value) {
      //添加发票时，台湾发票需要根据报销情景的是否为VAT，来决定是否带出税额，税率相关栏位
      this.selectedScenario = value;

    }
  }

  formatter = (value: number | null | undefined): string => {
    if (value !== undefined && value !== null) {
      return value.toLocaleString();
    }
  };

  /**
   * 取得待沖抵資料（charge against）
   */
  async getChargeAgainstTableData(check: boolean = false): Promise<any> {
    this.Service.Post(
      URLConst.GetDefferredData + `/${this.userInfo?.emplid}` + `/${this.headForm.controls.companyCode.value}`,
      null
    ).toPromise().then((res) => {
      this.chargeAgainstTableData = [];
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          res.body.data?.map((o) => {
            this.chargeAgainstTableData.push({
              companyCode: o.company,
              applicantName: o.cname,
              applicantId: o.cuser,
              payeeName: o.payeename,
              payeeId: o.payeeid,
              advanceFundRno: o.rno,
              digest: o.remark,
              appliedAmt: o.amount,
              notChargeAgainstAmt: o.actamt,
              openDays: o.opendays,
              delayTimes: o.delay,
              sceneCode: o.expcode,
              scenarioTypeName: this.commonSrv.resolveScenarioTypeName(o),
              file: o.file,
              disabled: false,
              senarioid: o.senarioid,
              currency: o.currency,
            });
          });
          if (this.chargeAgainstTableData.length > 0) {
            this.chargeAgainstTableData = [...this.chargeAgainstTableData];
            if (!this.headForm.controls.rno.value) {
              this.showChargeAgainstModal();
            }
          }
          if (check) {
            this.checkDetailAdvanceAmount();
          }
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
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
  * 顯示沖抵彈窗並處理選擇
  */
  showChargeAgainstModal(manualClick: boolean = false) {
    if (!this.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), {
        nzDuration: 6000,
      });
      return;
    }
    let rnoList = this.listTableData.map((o) => {
      return o.advanceRno;
    });
    if (this.selectedRno && rnoList.indexOf(this.selectedRno) === -1) {
      rnoList.push(this.selectedRno);
    }
    this.chargeAgainstTableData.map((o) => {
      o.disabled =
        o.companyCode !== this.headForm.controls.companyCode.value ||
        rnoList.indexOf(o.advanceFundRno) !== -1;
    });
    this.chargeAgainstShowTableData = this.chargeAgainstTableData;
    if (this.chargeAgainstTableData.length > 0) {
      this.showChargeAgainst = true;
    } else {
      if (this.advanceRemindCompany.indexOf(this.headForm.controls.companyCode.value) !== -1 || manualClick) {
        this.message.info(this.translate.instant('no-advance-detail'));
      }
    }
  }

  /**
  * 获取预支提醒公司信息
  */
  async GetAdvanceRemindCompanyInfo(): Promise<any> {
    return firstValueFrom(
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetAdvanceRemindCompanyInfo,
        null
      )
    );
  }
  /**
   * 選擇 RNO 後的處理
   */
  selectRnoOnChange(rno: string, value) {
    if (value) {
      if (rno != this.selectedRno) this.selectedRno = rno;
    } else {
      if (rno == this.selectedRno) {
        this.selectedRno = null;
        this.headForm.controls.scene.enable({ emitEvent: false });
      }
      //没有引用预支金时，清空明细表的预支金相关字段
      if (this.listTableData.length > 0) {
        this.listTableData.map((o) => {
          o.advanceAmount = null;
          o.advanceCurrency = null;
          o.advanceRno = null;
        });
      }
    }
  }
  /**
   * 新增沖抵項目
   */
  addChargeAgainstItem(): void {
    this.addloading = true;
    if (this.selectedRno == null) {
      this.message.error(this.translate.instant('select-one-item'), {
        nzDuration: 6000,
      });
      this.addloading = false;
      return;
    }
    let rnoList = [];
    this.listTableData.map((o) => {
      if (o.advanceRno && rnoList.indexOf(o.advanceRno) === -1) {
        rnoList.push(o.advanceRno);
      }
    });
    if (rnoList.length > 0 && rnoList.indexOf(this.selectedRno) === -1) {
      this.message.error(this.translate.instant('only-select-one'), {
        nzDuration: 6000,
      });
      this.selectedRno = rnoList[0];
      this.addloading = false;
      return;
    }
    let advanceFormData = this.chargeAgainstTableData.filter(
      (o) => o.advanceFundRno == this.selectedRno
    )[0];
    if (!!advanceFormData) {
      let sceneData = this.sceneList.filter(
        (o) => o.senarioname == advanceFormData.scenarioTypeName && o.category === 'reimbursement'
      )[0];
      if (!sceneData) {
        this.message.error(this.translate.instant('tips.scene-not-existed'), {
          nzDuration: 6000,
        });
        this.addloading = false;
        return;
      }

      this.listForm.controls.advanceRno.disable({ emitEvent: false });
      this.headForm.controls.scene.setValue(sceneData.id);
      this.headForm.controls.scene.disable({ emitEvent: false });
    }
    if (this.listTableData.length > 0) {
      let notChargeAmtDec = advanceFormData.notChargeAgainstAmt;
      let selfAmt = 0;
      this.headForm.controls.invoiceDetailList.value
        ?.forEach((f) => {
          if (f.affordPartyValue == 'self') {
            selfAmt += Number(f.amount * this.taxRate);
          }
        });
      this.listTableData.map((o) => {
        let actualAmt = o.toLocalAmt;
        o.advanceRno = this.selectedRno;

        notChargeAmtDec = notChargeAmtDec < 0 ? 0 : notChargeAmtDec;
        let actualAmtDec = new Decimal(actualAmt ?? 0);
        const advanceAmountDec = Decimal.min(actualAmtDec, new Decimal(notChargeAmtDec));
        notChargeAmtDec = notChargeAmtDec - Number(advanceAmountDec.toFixed(2));
        o['advanceAmount'] = Number(advanceAmountDec.toFixed(2));
        o['advanceCurrency'] = advanceFormData?.currency || null;
      });
    }
    this.addloading = false;
    this.showChargeAgainst = false;

  }

  /**
   * 重設新增明細表單
   */
  async resetlistFormData(customData: any = null) {
    this.keyId++;
    this.expname = '';
    this.sceneKeyword = '';
    let deptId = null;
    await this.getDeptList(this.costdeptid);
    deptId = this.costdeptid;
    if (!!customData) {
      let advanceFormData = this.chargeAgainstTableData.filter(
        (o) => o.advanceFundRno == this.selectedRno
      )[0];
      let sceneData = this.sceneList.filter(
        (o) => o.senarioname == advanceFormData.scenarioTypeName && o.category === 'reimbursement'
      )[0];
      this.listForm.reset({
        attribDept: deptId,
        id: this.keyId,
        curr: this.curr,
        advanceRno: this.selectedRno ?? '',
        advanceAmount: null, // 預支金金額將在 setListTableData() 中計算
        advanceCurrency: null, // 預支金幣別將在 setListTableData() 中設置
        scene: sceneData.id,
        senarioid: sceneData?.id,
        digest: customData.digest,
        attribDeptList: [],
        attachList: [],
        fileList: [],
        invoiceDetailList: [],
        disabled: false,
        expenseAmt: advanceFormData.notChargeAgainstAmt,

      });
    } else {
      this.listForm.reset({
        attribDept: deptId,
        id: this.keyId,
        curr: this.curr,
        advanceAmount: null,
        advanceCurrency: null,
        attribDeptList: [],
        attachList: [],
        fileList: [],
        invoiceDetailList: [],
        disabled: false,
      });
    }
    this.setDetailTableShowData();
    this.isAllUpload = true;
    this.fileList = [];
    this.attachList = [];
    this.totalInvoiceDetailList = [];
    if (this.listTableData.length > 0) {
      this.listTableData
        .map((o) => {
          return o.invoiceDetailList;
        })
        .forEach(
          (o) =>
          (this.totalInvoiceDetailList =
            this.totalInvoiceDetailList.concat(o))
        );
    }
  }

  /** CN：僅下列發票類型代碼之 taxamount 可計入明細 taxexpense */
  private static readonly cnTaxExpenseInvTypeCodes = new Set<string>([
    'INV040',
    'INV043',
    'INV044',
    'INV046',
    'INV047',
    'INV050',
    'INV051',
  ]);

  private shouldIncludeInvoiceTaxInTaxexpense(invoice: { invtypecode?: string }): boolean {
    if (this.selectedArea !== ERSConstants.Area.CN) {
      return true;
    }
    const code = invoice?.invtypecode;
    if (code == null || code === '') {
      return false;
    }
    return RQ501Component.cnTaxExpenseInvTypeCodes.has(String(code));
  }

  DownloadInvs() {
    let totalDetailTableData = [];
    this.detailTableShowData.map((o) => {

      o.scenarioTypeName = this.sceneList.find(x => x.id === this.headForm.controls.scene.value)?.senarioname;

      totalDetailTableData = totalDetailTableData.concat(o);
    });
    this.commonSrv.DownloadInvs(totalDetailTableData);
  }
  compareFn = (o1: Approver, o2: Approver): boolean => o1 && o2 && o1.emplid === o2.emplid && o1.name === o2.name && o1.nameA === o2.nameA && o1.display === o2.display;
  /**
  * 选择收款人
  */
  selectedUser(event: any) {
    this.isSpinning = false;
    this.listForm.controls.payeeId.setValue(event?.emplid);
    this.listForm.controls.payeeName.setValue(event?.name);
  }

  /** 明細有發票內容時，幣別欄位唯讀（新增/編輯彈窗皆適用） */
  get isCurrencyReadOnly(): boolean {
    const list = this.headForm?.get('invoiceDetailList')?.value;
    return Array.isArray(list) && list.length > 0;
  }

  /*
  被回退的單據檢查沖銷的預支金是否有發生變化是否還能符合沖銷金額
  */
  checkDetailAdvanceAmount() {
    if (this.listTableData?.length > 0) {
        //檢查重新送出的單據沖銷預支金的金額與可沖銷金額
        let abnormalChargeAgainst = false;
        this.listTableData.forEach(x => {
          if (x.advanceRno) {
            const advanceData = this.chargeAgainstTableData.filter(
              (f) => f.advanceFundRno == x.advanceRno
            )[0];
            if (advanceData) {
              const notChargeAmtDec = advanceData?.notChargeAgainstAmt ?? 0;
              if (notChargeAmtDec < x.toLocalAmt) {
                //预支金可冲销金额小于原本单据申请的金额时，更新明细的可冲销金额
                x.advanceAmount = notChargeAmtDec;
                abnormalChargeAgainst = true;
              }
            } else {
              //明细使用的预支金单已不在可选冲销单里面,清空这笔明细的预支金内容
              x.advanceAmount = null;
              x.advanceRno = null
              abnormalChargeAgainst = true;
            }
          }
        });
        if (abnormalChargeAgainst) {
          this.setStatistic();
          this.message.warning(this.translate.instant('abnormalChargeAgainst'));
          this.isSpinning = false;
          this.isSaveLoading = false;
          return;
        }
    }
  }

  checkTotalAmtAndInvAmtBeforeSubmit(key: string) {
    let totalInvAmt = 0;
    let totalAmt = 0;
    this.headForm.controls.invoiceDetailList.value?.forEach(inv => {
      totalInvAmt = (inv.oamount * this.exchangeRate) + totalInvAmt;
    });

    this.listTableData?.forEach(item => {
      totalAmt = item.toLocalAmt  + totalAmt;
    });

    if (totalAmt !== totalInvAmt) {
        this.modal.confirm({
              nzTitle: this.translate.instant('submitCheck'),
              nzContent: this.translate.instant('different-total-amount'),
              nzOkText: this.translate.instant('yes'),
              nzCancelText: this.translate.instant('no'),
              nzOnOk: () => {
                // 在这里执行确认后的逻辑
                if (key === 'save') {
                  this.save();
                } else {
                  this.submit();
                }
              },
              nzOnCancel: () => {
              this.isSpinning = false;
              this.isSaveLoading = false;
                return;
                // 在这里执行取消后的逻辑
              }
            });
    } else {
      if (key === 'save') {
        this.save();
      } else {
        this.submit();
      }
    }
  }

  print(){
    this.commonSrv.print(new Set<string>([this.headForm.controls.rno.value]))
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

