import { Component, EventEmitter, Input, OnDestroy, OnInit, OnChanges, SimpleChanges, Output, ViewChild, } from '@angular/core';
import { UntypedFormBuilder, UntypedFormControl, UntypedFormGroup, Validators, } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, UploadFilter, } from 'ng-zorro-antd/upload';
import { ExceptionDetail, ExpenseInfo } from '../classes/data-item';
import { format } from 'date-fns';
import { Guid } from 'guid-typescript';
import { async, BehaviorSubject, catchError, debounceTime, filter, firstValueFrom, map, Observable, Observer, switchMap } from 'rxjs';
import { CommonService } from 'src/app/shared/service/common.service';
import { FormatService } from 'src/app/shared/service/format.service';
import { ActivatedRoute, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { Approver } from 'src/app/shared/models/assign-step';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { HttpParams } from '@angular/common/http';
import { ERSConstants } from 'src/app/common/constant';
import { AuthService } from 'src/app/shared/service/auth.service';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item'
import { DetailTableColumn } from '../classes/table-column';
import { LocalDateTimeService } from 'src/app/shared/service/localDateTime.service';
import { dateToString2, convertToAsiaTime, formatDateOnly } from 'src/app/shared/service/date';
import { SignOffTemplateComponent } from '../../_components/sign-off/sign-off.component';
import { SignPreviewList } from '../../_components/sign-preview/classes/data-item';
import { SignPreviewTemplateComponent } from '../../_components/sign-preview/sign-preview.component';
import { VenderInfo } from '../../supplier-info/classes/data-item';
@Component({
  standalone: false,
  selector: 'app-rq201a-form',
  templateUrl: './rq201a-form.component.html',
  styleUrls: ['./rq201a-form.component.scss'],
})
export class RQ201AFormComponent implements OnInit, OnDestroy, OnChanges {
  @ViewChild(SignOffTemplateComponent) signOffComponent: SignOffTemplateComponent;
  @ViewChild('signPreviewComp') signPreviewComp!: SignPreviewTemplateComponent;
  private normalizeInvoiceDate(value: unknown): string | null {
    if (value == null || value === '') {
      return null;
    }

    const parsed = value instanceof Date ? value : new Date(String(value).trim());
    if (Number.isNaN(parsed.getTime())) {
      return null;
    }

    return dateToString2(convertToAsiaTime(convertToAsiaTime(new Date(parsed), false), false))
      .replace(/\//g, '-');
  }
  // @memberof RQ201AFormComponent
  @Input() auditMode: boolean = false;
  @Input() showPicList: boolean = false;
  @Input() isSignMember: boolean = false;
  @Input() isFinance1Pending: boolean = false;
  @Input() canEditAmountArea: boolean = false;
  @Input() triggerReload: boolean = false;
  @Input() showUploadButton: boolean = true;
  @Output() getExTotalTips = new EventEmitter();
  @Output() getData = new EventEmitter();
  @Output() getFileData = new EventEmitter();
  @Output() company = new EventEmitter();
  @Output() cashFile = new EventEmitter();
  @Output() amountData = new EventEmitter<{ actualAmt: number, actualExpenseAmt: number }>();
  @Output() area = new EventEmitter();
  // 表單變更輸出
  @Output() formDataChange = new EventEmitter<any>();
  navigationSubscription;
  //#region  参数
  nzFilterOption = (input, option) => {
    let name = this.customerList.filter((o) => o.nickname == option.nzValue)[0]
      ?.name;
    if (!!name)
      return (
        name.toLowerCase().indexOf(input.toLowerCase()) >= 0 ||
        option.nzValue.toLowerCase().indexOf(input.toLowerCase()) >= 0
      );
    else return false;
  };
  formId: string;
  screenHeight: any;
  screenWidth: any;
  radioParam1 = 'self-' + this.translate.instant('individual-afford');
  radioParam2 = 'company-' + this.translate.instant('company-afford');
  headForm: UntypedFormGroup;
  detailForm: UntypedFormGroup;
  companyList = [] as BDcompanyCategory[];
  projectCodeList: any[] = [];
  currList: any[] = [];
  deptList: any[] = [];
  customerList: any[] = [];
  comTopList: any[] = [];
  copOtherMember: any[] = [];
  curr: string;
  costdeptid: any = { deptId: null, deptName: null, deptLabel: null };
  exceptionModal: boolean = false;
  tipModal: boolean = false;
  isSaveLoading: boolean = false;
  detailListTableColumn = DetailTableColumn;
  detailTableData: any[] = [];
  detailTableShowData: ExceptionDetail[] = [];
  keyId: number = 0; // TODO:待将list的id与detail的id以seq&item的逻辑拆分开来
  exInfo: any[] = [];
  exWarning: string[] = [];
  exTip: string = '';
  tipAffordParty = '';
  isSpinning = false;
  isAllUpload = true;
  vcfTipModel: boolean = false;
  canConfirm = this.translate.instant('confirm');
  invoiceParty: ExceptionDetail;
  timeDifferModal: boolean = false;
  isReasonRequired: boolean = false;
  exchangeRate = 1;
  fileList: NzUploadFile[] = [];
  attachmentList: NzUploadFile[] = [];
  previewImage: string | undefined = '';
  previewVisible = false;
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
  };
  isFirstLoading: boolean = true;
  isAuditMode: boolean;
  exTotalWarning: any[] = [];
  frameSrc: SafeResourceUrl;
  drawerVisible: boolean = false;
  isAssemble: boolean = false;
  applicantInfo: any;
  userInfo: any;
  userIdList: string[] = [];
  cuser: string;
  amountList: any = {
    insideSupervisor: 3000,
    insideElse: 1800,
    outsideSupervisor: 3000,
    outsideElse: 1800,
  };
  taxRate: number = 0.25;
  isLoading: boolean = false;
  searchChange$ = new BehaviorSubject('');
  onSearch(value: string): void {
    this.searchChange$.next(value);
  }
  employeeInfoList: Approver[] = [];
  selectedArea: string = '';
  selectedVatrate: number = 0;
  paymentWayList: any[] = [];
  showTypeHostObj = false;
  formCustomerName: string = '';
  authCashReceiver: boolean = false;
  selectedCompanySap: string = '';
  applicantCompany: string = '';
  showDuplicateExpenseModal: boolean = false;
  duplicateExpenseDigest: string = '';
  digestTips: string = this.translate.instant('digestLimitedTips');
  dupExpenseMsg: string = '';
  action: string = '';
  canSave = true;
  checkInvMsg: string = '';
  senarioInfo: any;
  showOffsite = false;
  dictionary: { [key: string]: string } = {
    "2": "notetable-content4",
    "1": "notetable-content2",
    "0": "notetable-business-group-supervisor"
  };

  // 紀錄原始金額以便對算匯率
  totalBudget: number = 0;
  actualAmt: number = 0;
  exceededAmt: number = 0;
  actualExpenseAmt: number = 0;
  actualAmtNew: number = 0;
  showDigest: boolean = true;

  // 默認不必填欄位
  HeadFromNzRequired: { [key: string]: boolean } = {
    cusOtherMember: false,
    comOtherMember: false,
  };
  unCheckBankCompanyLs: string[] = [];
  isReturned: boolean = false;

  isrequirespaperattachment: boolean = false;
  isrequiresattachment: boolean = false;
  isrequiresinvoice: boolean = false;
  fileCategory: string = '';
  fileRequstTips: string = '';
  vcfcodeShowGroup: string = '';
  vcfcodeSampleUrl: string = '';
  sceneList: any[] = [];
  selectedInvs: any[] = [];
  showExpTips: boolean = true;
  // 發票編輯
  showInvoiceEditModal: boolean = false;
  currentInvoiceList: any[] = [];
  currentEditRowId: number | null = null;
  isFinUser: boolean = false;
  signPreviewModal: boolean = false;
  signPreviewList: SignPreviewList[] = [];
  checkPayeePass = true;
  payeeInfo: any;
  CompanysCanExpandByInvoices: string = '';
  banquetCategoryId: number = null;
  payeeCompanyList: any[] = [];
  //#endregion

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private authService: AuthService,
    private modal: NzModalService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    public commonSrv: CommonService,
    public formatService: FormatService,
    private router: Router,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
    public domSanitizer: DomSanitizer,
    private localDateTimeService: LocalDateTimeService,
  ) {
    /**
     * 取得員工資料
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
              phone: item.phone,
            } as Approver;
          })
          ),
        );
    /**
     * 取得員工資料
     */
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
   * 初始化
   */
  async ngOnInit() {
    this.defaultMoney();
    this.dataInitial();
    this.isSpinning = true;
    this.isFirstLoading = false;
    this.isAuditMode = this.auditMode;
    this.headForm = this.fb.group({
      emplid: [{ value: null, disabled: true }],
      dept: [{ value: null, disabled: true }],
      rno: [{ value: null, disabled: true }],
      payee: [{ value: null, disabled: this.isAuditMode }],
      ext: [{ value: null, disabled: this.isAuditMode }],
      projectCode: [{ value: null, disabled: this.isAuditMode }],
      companyCode: [{ value: null, disabled: this.isAuditMode }, Validators.required],
      isPriorApproval: [{ value: null, disabled: this.isAuditMode }, [Validators.required]],
      noApprovalReason: [{ value: null, disabled: this.isAuditMode }],
      banquetTimespan: [{ value: null, disabled: this.isAuditMode }, [Validators.required],],
      customerName: [{ value: null, disabled: this.isAuditMode }, [Validators.required],],
      inputCustomerName: [{ value: null, disabled: this.isAuditMode },],
      restaurantName: [{ value: null, disabled: this.isAuditMode }, [Validators.required],],
      attribDept: [{ value: null, disabled: this.isAuditMode }, [Validators.required],],
      banquetDate: [{ value: null, disabled: this.isAuditMode }, [this.dateValidator],],
      curr: [{ value: this.curr, disabled: this.isAuditMode }, [Validators.required]],
      cusTop: [{ value: null, disabled: this.isAuditMode }, [Validators.required],],
      cusOtherMember: [{ value: null, disabled: this.isAuditMode }],
      cusAllPeopleNum: [{ value: null, disabled: this.isAuditMode }, [Validators.required],],
      comTop: [{ value: null, disabled: this.isAuditMode }, [Validators.required],],
      comTopCategory: [{ value: null, disabled: true }, [Validators.required]],
      comOtherMember: [{ value: null, disabled: this.isAuditMode }],
      comAllPeopleNum: [{ value: null, disabled: this.isAuditMode }, [Validators.required]],
      isAccordPeopleRule: [{ value: null, disabled: true }, [Validators.required],],
      totalBudget: [{ value: null, disabled: true }, [Validators.required]],
      actualAmt: [{ value: null, disabled: this.isAuditMode }, [Validators.required],],
      actualAmtCurr: [null],//实际支出栏位的币别，给签核页面用的
      basecurr: [null],//本位币别，给签核页面用的
      basecurr2: [{ value: this.curr, disabled: true }],//给填单时用的
      isAccordExpenseRule: [{ value: null, disabled: true }, [Validators.required],],
      exceededAmt: [{ value: null, disabled: true }, [Validators.required]],
      actualExpenseAmt: [{ value: null, disabled: true }, [Validators.required],],
      timeDifferReason: [{ value: null, disabled: this.isAuditMode }, [this.reasonValidator],],
      comTopBudget: [{ value: null, disabled: this.isAuditMode }],
      selectedUser: [null, [Validators.required]],
      applicantName: [{ value: null, disabled: true }],
      paymentWay: [null, [Validators.required]],
      payeename: [{ value: null, disabled: true }],
      applicationReason: [{ value: null, disabled: this.isAuditMode }],
      digest: [null],
      status: [{ value: null, disabled: true }],
      notaccordreason: [null],
      seq: [null],
      needPaper: [{ value: null, disabled: this.isAuditMode }],
      rate: [{ value: this.exchangeRate, disabled: true }],
      selectedOtherMember: [{ value: null, disabled: this.isAuditMode }],
    });

    this.detailForm = this.fb.group({
      invoiceCode: [null],
      invoiceNo: [null],
      amount: [0, [Validators.required]],
      curr: [{ value: null, disabled: true }],
      reason: [null, [Validators.required]],
      taxLoss: [{ value: 0, disabled: true }],
      affordParty: [null, [Validators.required]],
      disabled: [false],
      id: [this.keyId],
      toLocalTaxLoss: [0],
      affordPartyValue: [null],
      exTips: [null],
    });
    let tryCount = 0;
    while (!this.commonSrv.getUserInfo && tryCount < 20) {
      await new Promise(res => setTimeout(res, 200));
      tryCount++;
    }
    this.userInfo = this.commonSrv.getUserInfo;
    this.getApplyCompany(this.userInfo?.emplid);
    this.getCategoryList(this.userInfo?.emplid);
    if (!this.userInfo) {
      this.message.error(
        'Can not get user information. Please refresh the page...',
        { nzDuration: 6000 }
      );
    }
    let unCheckBankCompany = await this.commonSrv.getNoNeedCheckBankCompany();
    this.unCheckBankCompanyLs = unCheckBankCompany?.body?.data?.split(',') || [];
    this.getRnoInfo();
    this.getCurrency();
    this.authService.CheckPermissionByRole([ERSConstants.AuthRole.CashReceiver]).subscribe(hasPermission => {
      this.authCashReceiver = hasPermission;
      this.getPaymentList();
    });

    await this.CheckAppconfigByCompany(this.headForm.controls.companyCode.value);
    this.commonSrv.GetValueByKey('NeedExpandByInvoices').subscribe((result) => {
      this.CompanysCanExpandByInvoices = result;
    });
    // 监听某个控件的值变化
    this.headForm.get('companyCode')?.valueChanges.subscribe((value) => {
      // 判斷是顯示园区外
      this.commonSrv.CheckAppconfigByCompany('ShowOffsiteCompany', value).subscribe((result) => {
        this.showOffsite = result;
      });
      this.getMealCost(value);
      this.updateTableColumn(value);
    });

    this.headForm.controls.customerName.valueChanges.subscribe((value) => {
      if (value) {
        this.hostObjChange();
      }
    });
    let res = await this.checkIsFinUser();
    this.isFinUser = res.body.data;
  }
  /**
   * 销毁
   */
  ngOnDestroy() {
    if (this.navigationSubscription) {
      this.navigationSubscription.unsubscribe();
    }
  }
  /**
   * 获取餐费
   */
  getMealCost(company: string) {
    if (company) {
      this.Service.doGet(URLConst.getMealCost, { company: company }).subscribe(
        (res) => {
          if (res && res.status === 200 && !!res.body && res.body.status == 1) {
            var temp = res.body.data;
            this.amountList.insideSupervisor = temp.filter(
              (i) => i.categoryid == 1 && i.area == 'in'
            )[0]?.budget;
            this.amountList.outsideSupervisor = temp.filter(
              (i) => i.categoryid == 1 && i.area == 'out'
            )[0]?.budget;
            this.amountList.insideElse = temp.filter(
              (i) => i.categoryid == 2 && i.area == 'in'
            )[0]?.budget;
            this.amountList.outsideElse = temp.filter(
              (i) => i.categoryid == 2 && i.area == 'out'
            )[0]?.budget;
          }
        }
      );
    }
  }
  /**
   * 根據選擇的公司更新表格欄位
   */
  updateTableColumn(companyCode: string): void {
    this.commonSrv.CheckAppconfigByCompany('SmartERS', companyCode).subscribe((result) => {
      const allColumns = DetailTableColumn;
      if (result) {
        this.detailListTableColumn = allColumns.filter((column) => column.columnKey !== 'invoiceCode');
      } else {
        this.detailListTableColumn = allColumns;
      }
    });
  }
  /**
   * 数据初始化
   */
  dataInitial(): void {
    if (!this.isFirstLoading) {
      this.companyList = [] as BDcompanyCategory[];
      this.projectCodeList = [];
      this.currList = [];
      this.deptList = [];
      this.comTopList = [];
      this.copOtherMember = [];
      this.curr = null;
      this.costdeptid = { deptId: null, deptName: null, deptLabel: null };
      this.exceptionModal = false;
      this.tipModal = false;
      this.isSaveLoading = false;
      this.detailTableData = [];
      this.detailTableShowData = [];
      this.keyId = 0;
      this.exInfo = [];
      this.exWarning = [];
      this.exTip = '';
      this.tipAffordParty = '';
      this.isSpinning = false;
      this.isAllUpload = true;
      this.canConfirm = this.translate.instant('confirm');
      this.invoiceParty = null;
      this.timeDifferModal = false;
      this.isReasonRequired = false;
      this.exchangeRate = 1;
      this.fileList = [];
      this.attachmentList = [];
      this.previewImage = '';
      this.previewVisible = false;
      this.checked = false;
      this.addloading = false;
      this.editloading = false;
      this.deleteloading = false;
      this.indeterminate = false;
      this.listOfCurrentPageData = [];
      this.setOfCheckedId = new Set<string>();
    }
  }
  /**
   * 上传过滤
   */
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
          this.message.error(this.translate.instant('file-format-erro-inv'));
          return filterFiles;
        }
        return fileList;
      },
    },
  ];
  /**
   * 获取单据信息
   */
  getRnoInfo() {
    this.isAssemble = true;
    this.actRoute.queryParams.subscribe((res) => {
      if (this.isAssemble) {
        if (res && res.data && JSON.parse(res.data)) {
          let data = JSON.parse(res.data);
          if (!!data.user) {
            this.commonSrv.getEmployeeInfoById(data.user).subscribe((res) => {
              this.isAssemble = true;
              this.applicantInfo = res;
              if (!!data.newCompany) {
                this.headForm.controls.companyCode.setValue(data.newCompany);
              }
              this.isAssemble = false;
            });
          }
          if (!!data.rno) {
            let rno: string = this.crypto.decrypt(data.rno);
            this.headForm.controls.rno.setValue(rno);
            //if (!data.user && !data.newCompany) {
            // 获取单据信息
            this.Service.Post(
              this.EnvironmentconfigService.authConfig.ersUrl +
              URLConst.GetFormData,
              { rno: rno }
            ).subscribe((res) => {
              this.isAssemble = false;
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
          } else {
            this.monitorFormField();
            //rno不存在，说明是新建单据
            //预设收款人为申请人工号
            this.isAssemble = false;
            this.headForm.controls.payee.setValue(this.userInfo?.emplid);
            this.headForm.controls.payeename.setValue(this.userInfo?.cname);
            let defaultUser: Approver = { emplid: this.userInfo?.emplid, name: this.userInfo?.cname, nameA: this.userInfo?.ename, display: this.userInfo?.ename };
            this.employeeInfoList.push(defaultUser);
            this.headForm.controls.selectedUser.setValue(this.employeeInfoList[0]);
            this.headForm.controls.ext.setValue(this.userInfo?.phone);

          }
        } else {
          this.monitorFormField();
          //res.data不存在，说明是新建单据
          //预设收款人为申请人工号
          this.isAssemble = false;
          let defaultUser: Approver = { emplid: this.userInfo?.emplid, name: this.userInfo?.cname, nameA: this.userInfo?.ename, display: this.userInfo?.ename };
          this.employeeInfoList.push(defaultUser);
          this.headForm.controls.selectedUser.setValue(this.employeeInfoList[0]);
          this.headForm.controls.ext.setValue(this.userInfo?.phone);
          this.getEmployeeInfo();
        }
      }
    });
  }
  /**
   * 组装数据
   */
  async assembleFromData(value) {
    let headData = value.head;
    let infoData = value.detail;
    let attachmentList = value.file;
    let summaryAtmData = value.amount;
    let invList = value.invList;
    if (headData != null) {
      //开单后除暂存/取消单以外状态都不显示异常信息，以免与签核组织重复显示
      if (!['temporary', 'canceled'].includes(headData.status)) {
        this.showExpTips = false;
      }
      if (!['temporary', 'rejected', 'canceled'].includes(headData.status)) {
        this.canSave = false;
        // 全部不可编辑
        Object.keys(this.headForm.controls).forEach(key => {
          this.headForm.controls[key].disable();
        });
        Object.keys(this.detailForm.controls).forEach(key => {
          this.detailForm.controls[key].disable();
        });
      }
      if (headData.status == 'returned') {
        this.isReturned = true;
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
        isaccount: true,
      };
      this.cuser = headData.cuser;
      this.getEmployeeInfo();
      //带出收款人内容
      let defaultUser: Approver = { emplid: headData.payeeId, name: headData.payeename, nameA: headData.payeename, display: headData.payeename };
      this.employeeInfoList.push(defaultUser);
      this.headForm.controls.selectedUser.setValue(this.employeeInfoList[0]);
      this.headForm.controls.payee.setValue(headData?.payeeId);
      await this.commonSrv.getCompanyList(headData?.payeeId).toPromise().then(
        (data) => {
          this.payeeCompanyList = data
        });
      if (headData.status !== ERSConstants.FormStatus.Temporary) {
        this.headForm.controls.payee.disable();
        this.headForm.controls.selectedUser.disable();
        this.headForm.controls.paymentWay.disable();
      }
      this.curr = headData.currency;
      this.headForm.controls.basecurr.setValue(headData?.currency);
      this.headForm.controls.basecurr2.setValue(this.curr);
      this.headForm.controls.emplid.setValue(headData?.cuser);
      this.headForm.controls.applicantName.setValue(headData?.cname);
      this.headForm.controls.dept.setValue(headData.deptid);
      this.headForm.controls.ext.setValue(headData.ext);
      this.headForm.controls.companyCode.setValue(headData.company);
      this.getScene();
      this.headForm.controls.paymentWay.setValue(headData.paymentway);
      this.headForm.controls.applicationReason.setValue(headData?.applicationReason ?? '');
      this.headForm.controls.isPriorApproval.setValue(headData.whetherapprove);
      this.headForm.controls.noApprovalReason.setValue(headData.approvereason);
      this.selectedCompanySap = headData?.companysap;
      this.headForm.controls.needPaper.setValue(headData.needPaper ?? '');
      if (headData.projectcode != null) {
        this.projectCodeList.push(headData.projectcode);
        this.headForm.controls.projectCode.setValue(headData.projectcode);
      }
      this.company.emit(headData.company);
      this.area.emit(headData.area);
    }
    let assignment = '';
    if (infoData != null) {
      this.headForm.controls.rate.setValue(infoData?.[0].rate);
      if (infoData?.[0].expDigest) {
        this.exTotalWarning.push(infoData?.[0].expDigest);
      }
      let exInfoList: any = [];
      let invoiceFileList: any = [];
      infoData.map((o) => {
        if (o.deptid != null) { this.deptList.push(o.deptid) };

        if (o.keep != null) {
          this.commonSrv.getManagerList(o.keep).subscribe((res) => {
            this.comTopList = res;

            if (!this.comTopList || this.comTopList.length === 0) {
              this.commonSrv.getResignationList(o.keep).subscribe((res2) => {
                this.comTopList = res2;
              });
            }
          });
        }

        this.headForm.controls.rno.setValue(o.rno);
        this.headForm.controls.banquetTimespan.setValue(o.flag.toString());
        this.headForm.controls.banquetDate.setValue(formatDateOnly(o.rdate));
        this.headForm.controls.curr.setValue(o.currency);//这里是发票的币别
        this.headForm.controls.totalBudget.setValue(o.amount2);
        this.headForm.controls.attribDept.setValue(o.deptid);
        this.headForm.controls.customerName.setValue(o.object);
        this.formCustomerName = o.object;
        this.headForm.controls.comTop.setValue(o.keep);
        this.headForm.controls.actualAmt.setValue(o.actualexpense);
        this.headForm.controls.actualAmtCurr.setValue(o.currency);//实际支出栏位的币别，给签核页面用的
        this.headForm.controls.cusAllPeopleNum.setValue(o.objectsum);
        this.headForm.controls.restaurantName.setValue(o.treataddress);
        this.headForm.controls.cusOtherMember.setValue(o.otherobject);
        this.headForm.controls.comTopCategory.setValue(o.keepcategory);
        this.banquetCategoryId = o.keepcategory ? Number(o.keepcategory?.substring(0, 1)) : null;
        this.headForm.controls.comOtherMember.setValue(o.otherkeep);
        if (o.otherkeep) {
          let copOtherMemberList = o.otherkeep.split(';');
          let otherMembers: any[] = [];
          copOtherMemberList.forEach(e => {
            this.commonSrv
              .getEmployeeInfoById(e)
              .subscribe((res) => {
                if (res.emplid) {
                  if (this.copOtherMember.findIndex(i => i.emplid === res.emplid) === -1) {
                    let item = {
                      emplid: res.emplid,
                      name: res.cname,
                      ename: res.ename
                    }
                    this.copOtherMember.push(item);
                  }
                } else {
                  if (this.copOtherMember.findIndex(i => i.emplid === res.emplid) === -1) {
                    let item = {
                      emplid: e,
                      name: null,
                      ename: null
                    }
                    this.copOtherMember.push(item);
                  }
                }


                otherMembers.push(e);
                this.headForm.controls.selectedOtherMember.setValue(otherMembers);
              });
          });


        }

        this.headForm.controls.comAllPeopleNum.setValue(o.keepsum);
        this.headForm.controls.isAccordPeopleRule.setValue(o.isaccordnumber);
        this.headForm.controls.timeDifferReason.setValue(o.datediffreason);
        this.headForm.controls.actualExpenseAmt.setValue(o.paymentexpense);
        this.headForm.controls.isAccordExpenseRule.setValue(o.isaccordcost);
        this.headForm.controls.exceededAmt.setValue(o.overbudget);
        this.headForm.controls.notaccordreason.setValue(o.notaccordreason);
        this.headForm.controls.digest.setValue(o.summary);
        if (!this.selectedArea) {
          this.selectedArea = this.companyList.filter(c => this.headForm.controls.companyCode.value == c.companyCategory)[0]?.area || '';
        }
        if ([ERSConstants.Area.TW, ERSConstants.Area.CN].includes(this.selectedArea)) {
          this.showDigest = false
        } else {
          this.showDigest = true
        }
        this.headForm.controls.cusTop.setValue(o.custsuperme);
        assignment = o.assignment;
        if (!!o.datediffreason) { this.isReasonRequired = true };
        exInfoList = exInfoList.concat(o.invList);
        invoiceFileList = invoiceFileList.concat(o.fileList);

        this.totalBudget = o.amount2;
        this.actualAmt = o.actualexpense;
        this.exceededAmt = o.overbudget;
        this.actualExpenseAmt = o.paymentexpense;
      });

      exInfoList.map((o) => {
        if (o.expcode != null && o.expcode != '') {
          this.exTotalWarning.push(o.expcode);
        }
        this.detailTableData.push({
          seq: o.seq,
          item: o.item,
          invoiceRowId: o.id,
          invoiceCode: o.invcode,
          invoiceNo: o.invno,
          amount: o.amount,
          taxLoss: o.taxloss,
          curr: o.curr,
          affordParty:
            o.undertaker == 'self'
              ? this.translate.instant('individual-afford')
              : o.undertaker == 'company'
                ? this.translate.instant('company-afford')
                : '',
          disabled: o.abnormal == 'N',
          id: o.seq, // seq == item (201a)
          exTips: o.expcode,
          toLocalTaxLoss: o.taxloss,
          affordPartyValue: o.undertaker,
          reason: o.reason,
          invdate: this.normalizeInvoiceDate(o.invdate),
          taxamount: o.taxamount,
          oamount: o.oamount,
          invstat: o.invstat,
          abnormalamount: o.abnormalamount,
          paymentName: o.paymentName,
          paymentNo: o.paymentNo,
          collectionName: o.collectionName,
          collectionNo: o.collectionNo,
          expdesc: o.expdesc,
          expcode: o.expcode,
          invdesc: o.invdesc,
          invtype: o.invtype,
          invoiceid: o.invoiceid,
          invabnormalreason: o.invabnormalreason,
          fileurl: o.fileurl,
          uid: o.uid,
          isAbnormal: o.expdesc != null ? this.translate.instant('yes') : this.translate.instant('no'),
          invtypecode: o.invtypecode,
          invcode: o.invcode,
          invno: o.invno,
          invtypename: o.invtypename,
          rno: o.rno,
          ocrid: o.ocrid,
          existpool: o.existpool,
          ocrInvoiceNo: o.ocrDetail?.invoiceNo,
          ocrAmount: o.ocrDetail?.amount,
          ocrOamount: o.ocrDetail?.oamount,
          ocrTaxAmount: o.ocrDetail?.taxamount
        });
      });
      // 组装文件
      invoiceFileList.map((o) => {
        this.fileList.push({
          id: o.item,
          uid: Guid.create().toString(),
          name: o.filename,
          filename: o.tofn,
          status: 'done',
          url: this.commonSrv.changeDomain(o.url),
          upload: true,
          type: o.filetype,
          category: o.category,
          invno: o.invoiceno,
        });
      });
      attachmentList.map((o) => {
        this.attachmentList.push({
          id: o.id,
          uid: o.id,
          name: o.filename,
          filename: o.tofn,
          status: 'done',
          url: this.commonSrv.changeDomain(o.url),
          type: o.filetype,
        });
      });
      if (this.detailTableData.length > 0)
        this.keyId = this.detailTableData.sort((a, b) => b.id - a.id)[0].id;
      // rq201a 的明細是發票清單，不需要重新編排 seq 順序
      this.setDetailTableShowData();
      this.fileList = [...this.fileList];
      this.attachmentList = [...this.attachmentList];
      this.cashFile.emit(this.attachmentList);
    }
    this.isSpinning = false;
    this.fileList.map(async (o) => {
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
    let individualAffordAmt = 0;
    let companyAffordAmt = 0;
    this.detailTableData.map((o) => {
      if (o.affordPartyValue == 'self')
        individualAffordAmt += Number(o.toLocalTaxLoss);
      else if (o.affordPartyValue == 'company')
        companyAffordAmt += Number(o.toLocalTaxLoss);
    });
    this.getFileData.emit(invList);
    this.getData.emit([
      {
        selfAffordAmt: individualAffordAmt,
        companyAffordAmt: companyAffordAmt,
        whiteRemark: assignment,
        company: this.headForm.controls.companyCode.value,
      },
    ]);
    this.getExTotalTips.emit(this.exTotalWarning);
    // 簽核載入（rq204a）：cash_amount 已有資料時沿用 actamt，不以匯率即時重算
    if (this.isAuditMode && this.hasPersistedCashAmount(summaryAtmData)) {
      this.applyPersistedCashAmountFromSummary(summaryAtmData);
    } else {
      // 若表單幣別為外幣，取得匯率並重算「折算本位幣」，避免載入後仍顯示原幣金額
      this.fetchRateAndRecalcActualExpenseAmt();
    }
    //加载完表单栏位内容后再打开栏位监听，以免原有的值被监听栏位逻辑覆盖
    this.monitorFormField();
    //这里为了触发获取公司别列表
    this.getCategoryList(this.headForm.controls.emplid.value);
    this.getAllCustomerList(false);
    // 資料載入完成後發出金額事件
    setTimeout(() => {
      this.emitAmountData();
      this.updateActualExpenseAmtEditPermission(); // 初始化編輯權限
    }, 100);
  }
  /**
   * 获取税率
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
            taxRate: o.incomeTaxRate ? o.incomeTaxRate : null,
            area: o.area,
            timezone: o.timezone,
            timezoneName: null,
            creator: o.cuser,
            createDate:
              o.cdate == null ? null : format(new Date(o.cdate), 'yyyy/MM/dd'),
            updateUser: o.muser,
            updateDate:
              o.mdate == null ? null : format(new Date(o.mdate), 'yyyy/MM/dd'),
            disabled: false,
          });
        });
        this.taxRate = result[0]?.taxRate;
      }
    });
  }
  /**
   * 监听表单字段
   */
  monitorFormField() {
    this.headForm.controls.payee.valueChanges.subscribe((value) => {
      if (
        (value || '').trim() && this.headForm.controls.payee.enabled && !this.isAssemble && !this.isAuditMode
      ) {
        this.isSpinning = true;
        this.commonSrv.getEmployeeInfoById(value).subscribe(async (res) => {
          this.applicantInfo = res;
          this.payeeInfo = res;
          this.commonSrv.getCompanyList(value).toPromise().then(
            (data) => {
              this.payeeCompanyList = data
            });
          this.costdeptid = { deptId: null, deptName: null, deptLabel: null };
          let costDeptInfo = await this.getGetCostDeptid(this.applicantInfo?.deptid, this.applicantInfo?.company);
          if (costDeptInfo) this.applicantInfo.costdeptid = costDeptInfo?.body?.data;
          this.costdeptid.deptId = this.applicantInfo.costdeptid;
          if (this.headForm.controls.companyCode.value) {
            this.getDeptList(this.costdeptid.deptId);
          }
          this.getEmployeeInfo();
          this.isSpinning = false;
          if (this.headForm.controls.emplid.value !== value && this.unCheckBankCompanyLs && this.headForm.controls.companyCode.value && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1) {
            if (!this.payeeInfo.isaccount) {
              this.checkPayeePass = false;
            } else {
              this.checkPayeePass = true;
            }
            if (!this.checkPayeePass) {
              this.message.error(this.translate.instant('tips.illegal-payee'));
            }
          }
        });
      }
    });
    this.headForm.controls.companyCode.valueChanges.subscribe(async (value) => {

      if (value && !this.isAuditMode && !this.isAssemble) {
        if (this.unCheckBankCompanyLs && this.unCheckBankCompanyLs.indexOf(value) === -1 && this.headForm.controls.payee.value && this.headForm.controls.emplid.value && this.headForm.controls.emplid.value !== this.headForm.controls.payee.value) {
          if (!this.payeeInfo?.isaccount) {
            this.checkPayeePass = false;
          } else {
            this.checkPayeePass = true;
          }
          if (!this.checkPayeePass) {
            this.message.error(this.translate.instant('tips.illegal-payee'));

          }
        }
        let rno = this.headForm.controls.rno.value;
        let data = {
          rno: !!rno ? this.crypto.encrypt(rno) : null,
          user: this.headForm.controls.emplid.value,
          newCompany: value,
        };
        this.selectedArea = this.companyList.find(x => x.companyCategory === value)?.area || '';
        this.selectedCompanySap = this.companyList.find((o) => o.companyCategory == value)?.companySap || '';
        this.curr = this.companyList.find((o) => o.companyCategory == value)?.baseCurrency || '';
        this.headForm.controls.curr.setValue(this.curr);
        this.headForm.controls.basecurr2.setValue(this.curr);

        // 摘要欄位依據地區是否顯示
        if ([ERSConstants.Area.TW, ERSConstants.Area.CN].includes(this.selectedArea)) {
          this.showDigest = false
        }
        else {
          this.showDigest = true
        }

        await this.getAllCustomerList();
        await this.getScene();
      }

      await this.getTaxRate(value);
      // 判斷是顯示园区外
      this.commonSrv.CheckAppconfigByCompany('ShowOffsiteCompany', this.headForm.controls.companyCode.value).subscribe((result) => {
        this.showOffsite = result;
      });

      if (this.costdeptid?.deptId) this.getDeptList(this.costdeptid.deptId);
    });
    this.detailForm.get('amount').valueChanges.subscribe((value) => {
      this.detailForm.controls.taxLoss.setValue(
        Number((value * this.taxRate * this.exchangeRate).toFixed(2))
      );
    });
    this.headForm.controls.isPriorApproval.valueChanges.subscribe((value) => {
      if (value == 'N') {
        this.headForm
          .get('noApprovalReason')!
          .setValidators(Validators.required);
        this.headForm.get('noApprovalReason')!.markAsDirty();
      } else {
        this.headForm.get('noApprovalReason')!.clearValidators();
        this.headForm.get('noApprovalReason')!.markAsPristine();
      }
      this.headForm.get('noApprovalReason')!.updateValueAndValidity();
    });
    this.headForm.controls.banquetDate.valueChanges.subscribe((value) => {
      this.isReasonRequired = false;
      if (
        value != null &&
        this.invoiceParty != null &&
        this.invoiceParty.invdate &&
        this.invoiceParty.invdate?.toString().substring(0, 10) !=
        format(new Date(value), 'yyyy-MM-dd')
      ) {
        this.timeDifferModal = true;
      }

      if (value != null && this.isReasonRequired == false) {
        const formData = new FormData();
        let dateString: string;
        if (value instanceof Date) {
          // Date 物件 → ISO 格式
          dateString = value.toISOString();
        } else {
          // 字串 → 轉成 Date 再轉 ISO
          dateString = new Date(value).toISOString();
        }
        formData.append('company', this.headForm.controls.companyCode.value);
        formData.append('date', dateString);
        this.commonSrv.checkToday(formData).subscribe((isHoliday) => {
          if (isHoliday === true) {
            this.headForm.controls.banquetTimespan.setValue("1");
          } else {
            this.headForm.controls.banquetTimespan.setValue("0");
          }
        });
      }

    });
    this.headForm.controls.curr.valueChanges.subscribe(async (value) => {
      let amount = this.detailForm.controls.amount.value;
      if (!!value && value != this.curr) {
        //获取汇率
        const params = {
          ccurfrom: value,
          ccurto: this.curr,
        };
        await this.Service.doGet(
          this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetExchangeRate, params).toPromise().then((res) => {
            if (res && res.status === 200) {
              this.exchangeRate = res.body;
            } else {
              this.message.error(res.message, { nzDuration: 6000 });
              this.exchangeRate = 0;
            }
            this.detailForm.controls.taxLoss.setValue(
              Number((amount * this.taxRate * this.exchangeRate).toFixed(2))
            );
          });
      } else if (value === this.curr) {
        this.exchangeRate = 1;
        this.detailForm.controls.taxLoss.setValue(
          Number((amount * this.taxRate * this.exchangeRate).toFixed(2))
        );
      } else if (!value && !!this.detailForm.controls.taxLoss.value) {
        this.detailForm.controls.taxLoss.reset();
      }
      this.onCurrencyChange(this.exchangeRate);
    });
    this.headForm.controls.banquetTimespan.valueChanges.subscribe((value) => {
      if (!!value && !!this.headForm.controls.comTop.value) {
        let comTop = this.headForm.controls.comTop.value;
        this.Service.doGet(
          this.EnvironmentconfigService.authConfig.ersUrl +
          URLConst.GetManagerCategory,
          {
            userId: comTop,
            category: value,
            company: this.headForm.controls.companyCode.value,
          }
        ).subscribe((res) => {
          if (res && res.status === 200) {
            let categoryname = this.dictionary[res.body.data?.categoryid] || res.body.data?.categoryname;
            let category = res.body.data?.categoryid + '-' + this.translate.instant(categoryname);
            this.banquetCategoryId = res.body.data?.categoryid;
            this.headForm.controls.comTopCategory.setValue(category);
            this.headForm.controls.comTopBudget.setValue(res.body.data?.budget);
            if (
              this.headForm.controls.cusAllPeopleNum.value != null &&
              this.headForm.controls.comAllPeopleNum.value != null
            ) {
              this.getBudget();
            }
          } else {
            this.message.error(res.message, { nzDuration: 6000 });
          }
        });
      }
    });
    this.headForm.controls.comTop.valueChanges.subscribe((value) => {
      let banquetTimespan = this.headForm.controls.banquetTimespan.value;
      if (value != null) {
        if (banquetTimespan == null) {
          this.message.error(
            this.translate.instant('tips.choose-banquet-timespan')
          );
          this.headForm.controls.comTop.reset();
        } else {
          this.Service.doGet(
            this.EnvironmentconfigService.authConfig.ersUrl +
            URLConst.GetManagerCategory,
            {
              userId: value,
              category: banquetTimespan,
              company: this.headForm.controls.companyCode.value,
            }
          ).subscribe((res) => {
            if (res && res.status === 200) {
              if (res.body.status == 2) {
                this.message.error(res.body.message);
                this.headForm.controls.comTop.reset();
              } else {
                let categoryname = this.dictionary[res.body.data?.categoryid] || res.body.data?.categoryname;
                let category = res.body.data?.categoryid + '-' + this.translate.instant(categoryname);
                this.banquetCategoryId = res.body.data?.categoryid;
                this.headForm.controls.comTopCategory.setValue(category);
                this.headForm.controls.comTopBudget.setValue(res.body.data?.budget);
                if (
                  this.headForm.controls.cusAllPeopleNum.value != null &&
                  this.headForm.controls.comAllPeopleNum.value != null
                ) {
                  this.getBudget();
                }
              }
            } else {
              this.message.error(res.message, { nzDuration: 6000 });
            }
          });
        }
      } else {
        this.headForm.controls.comTopCategory.reset();
        this.headForm.controls.comTopBudget.reset();
        if (
          this.headForm != null &&
          this.headForm.controls.totalBudget.value != null
        ) {
          this.headForm.controls.totalBudget.reset();
          this.headForm.controls.isAccordPeopleRule.reset();
        }
      }
    });

    // 客户参加人员 總人數
    this.headForm.controls.cusAllPeopleNum.valueChanges.subscribe((value) => {
      if (value != null && value != '') {
        if (value > 1) {
          this.HeadFromNzRequired['cusOtherMember'] = true;
          this.headForm.controls.cusOtherMember.setValidators([Validators.required]);
          this.headForm.controls.cusOtherMember.updateValueAndValidity();
        }
        else {
          this.HeadFromNzRequired['cusOtherMember'] = false;
          this.headForm.controls.cusOtherMember.clearValidators();
          this.headForm.controls.cusOtherMember.updateValueAndValidity();
        }
        if (this.headForm.controls.comAllPeopleNum.value != null && this.headForm.controls.comTopBudget.value != null) {
          this.getBudget();
        }
      }
      else if (this.headForm != null && this.headForm.controls.totalBudget.value != null) {
        this.headForm.controls.totalBudget.reset();
        this.headForm.controls.isAccordPeopleRule.reset();
      }
      else {
        this.HeadFromNzRequired['cusOtherMember'] = false;
        this.headForm.controls.cusOtherMember.clearValidators();
        this.headForm.controls.cusOtherMember.updateValueAndValidity();
      }
    });

    // 公司參加人員 總人數
    this.headForm.controls.comAllPeopleNum.valueChanges.subscribe((value) => {
      if (value != null && value != '') {
        if (value > 1) {
          this.HeadFromNzRequired['comOtherMember'] = true;
          this.headForm.controls.comOtherMember.setValidators([Validators.required]);
          this.headForm.controls.comOtherMember.updateValueAndValidity();
        }
        else {
          this.HeadFromNzRequired['comOtherMember'] = false;
          this.headForm.controls.comOtherMember.clearValidators();
          this.headForm.controls.comOtherMember.updateValueAndValidity();
        }
        if (
          this.headForm.controls.cusAllPeopleNum.value != null &&
          this.headForm.controls.comTopBudget.value != null
        ) {
          this.getBudget();
        }
      } else if (
        this.headForm != null &&
        this.headForm.controls.totalBudget.value != null
      ) {
        this.headForm.controls.totalBudget.reset();
        this.headForm.controls.isAccordPeopleRule.reset();
      } else {
        this.HeadFromNzRequired['comOtherMember'] = false;
        this.headForm.controls.comOtherMember.clearValidators();
        this.headForm.controls.comOtherMember.updateValueAndValidity();
      }
    });

    this.headForm.controls.totalBudget.valueChanges.subscribe((value) => {
      if (value != null) {
        if (this.headForm.controls.actualAmt.value != null && this.headForm.controls.actualAmt.value != '') {
          if ((this.headForm.controls.actualAmt.value * this.exchangeRate) > value) {
            const rawExceeded = (this.headForm.controls.actualAmt.value * this.exchangeRate) - value;
            this.headForm.controls.exceededAmt.setValue(
              this.formatService.roundMoneyByCurrency(rawExceeded, this.curr)
            );
            this.headForm.controls.isAccordExpenseRule.setValue('N');
          } else {
            this.headForm.controls.exceededAmt.setValue(0);
            this.headForm.controls.isAccordExpenseRule.setValue('Y');
          }
        }
      } else {
        this.headForm.controls.isAccordExpenseRule.reset();
        this.headForm.controls.exceededAmt.reset();
      }
      this.emitFormData();
    });
    // 实际支出
    this.headForm.controls.actualAmt.valueChanges.subscribe((value) => {
      // 新增：WTX公司现金支付金额校验
      const company = this.headForm?.controls?.companyCode?.value;
      const payWay = this.headForm?.controls?.paymentWay?.value;
      if (company === 'WTX' && payWay === '8' && value > 100) {
        this.message.error(this.translate.instant('WTX-cash-payment-limit'), { nzDuration: 6000 });
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }

      if (value != null && value != '') {
        if (this.headForm.controls.totalBudget.value != null && this.headForm.controls.totalBudget.value != 0) {
          if (this.headForm.controls.totalBudget.value < (value * this.exchangeRate)) {
            const rawExceeded = (value * this.exchangeRate) - this.headForm.controls.totalBudget.value;
            this.headForm.controls.exceededAmt.setValue(
              this.formatService.roundMoneyByCurrency(rawExceeded, this.curr)
            );
            this.headForm.controls.isAccordExpenseRule.setValue('N');
          } else {
            this.headForm.controls.exceededAmt.setValue(0);
            this.headForm.controls.isAccordExpenseRule.setValue('Y');
          }
        }
        // baseamt/amount1 不再扣除 taxloss，直接使用實際支出金額；折算本位幣依幣別取整
        this.headForm.controls.actualExpenseAmt.setValue(this.formatService.roundMoneyByCurrency(this.exchangeRate * (value || 0), this.curr));
        this.headForm.controls.rate.setValue(this.exchangeRate);

        // 金額變更
        this.emitAmountData();
      } else {
        this.headForm.controls.isAccordExpenseRule.reset();
        this.headForm.controls.exceededAmt.reset();
        this.emitAmountData();
      }

      this.emitFormData();
    });
    // 監聽實際報銷金額
    this.headForm.controls.actualExpenseAmt.valueChanges.subscribe((value) => {
      // 金額變更
      this.emitAmountData();
      this.emitFormData();
    });

    // 不符合人數規定原因
    this.headForm.controls.isAccordPeopleRule.valueChanges.subscribe((value) => {
      if (value === 'N') {
        this.headForm.controls.notaccordreason.setValidators([Validators.required, Validators.maxLength(200)]);
      } else {
        this.headForm.controls.notaccordreason.clearValidators();
      }
      this.headForm.controls.notaccordreason.updateValueAndValidity();
    });


    this.headForm.controls.selectedOtherMember.valueChanges.subscribe((value) => {
      if (value) {
        this.headForm.controls.comOtherMember.setValue(value.join(';'));
      } else {
        this.headForm.controls.comOtherMember.setValue(null);
      }
    });

  }
  /**
   * 自动提示
   */
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-future-date'),
    },
  };
  /**
   * 日期验证
   */
  dateValidator = (control: UntypedFormControl): { [s: string]: boolean } => {
    if (!control.value) {
      return { error: true, required: true };
    } else if (control.value > new Date()) {
      return { date: true, error: true };
    }
    return {};
  };
  /**
   * 原因验证
   */
  reasonValidator = (control: UntypedFormControl): { [s: string]: boolean } => {
    if (this.isReasonRequired && !control.value) {
      return { error: true, required: true };
    }
    return {};
  };
  /**
   * 预览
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
  /**
   * 获取员工信息
   */
  getEmployeeInfo() {
    if (!this.applicantInfo) {
      this.applicantInfo = this.userInfo;
    }
    this.userIdList = this.commonSrv.getUserInfo?.proxylist;
    if (this.userIdList?.indexOf(this.applicantInfo.emplid) == -1) {
      this.userIdList.push(this.applicantInfo.emplid);
    }
    this.costdeptid.deptId = this.applicantInfo.costdeptid;
    if (!this.headForm.controls.rno.value) {
      this.headForm.controls.emplid.setValue(this.userInfo.emplid);
      this.headForm.controls.applicantName.setValue(this.userInfo.cname);
      this.headForm.controls.dept.setValue(this.userInfo.deptid);
    }
    this.detailForm.controls.curr.setValue(this.curr);
    if (!this.isAuditMode && !this.applicantInfo.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'));
      return;
    }
  }
  /**
   * 获取公司列表
   */
  getCompanyData() {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.GetCompanyByArea,
      null
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.companyList = this.commonSrv.excludeWHKHFromFormCompanyList(res.body.data || []);
          if (
            !this.companyList.includes(this.headForm.controls.companyCode.value)
          )
            this.headForm.controls.companyCode.setValue('');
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
   * 获取项目代码
   */
  getProjectCode(value) {
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!');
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
        } else {
          this.message.error(res.message, { nzDuration: 6000 });
        }
      });
    } else this.projectCodeList = [];
  }
  /**
   * 获取部门列表
   */
  getDeptList(value) {
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!');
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
      ).subscribe((res) => {
        if (res && res.status === 200) {
          this.deptList = res.body.map(
            (item) => `${item.deptid} : ${item.descr}`
          );
          if (!this.headForm.controls.rno.value) {
            this.headForm.controls.attribDept.setValue(this.deptList[0]?.split(' : ')[0]);
          }
        } else {
          this.message.error(res.message, { nzDuration: 6000 });
        }
      });
    } else this.deptList = [];
  }


  /**
   * 获取客户列表
   */
  getAllCustomerList(isNewForm: boolean = true) {
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!');
      return;
    }
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.GetAllCustomerName,
      { company: this.headForm.controls.companyCode.value }
    ).subscribe((res) => {
      if (res && res.status === 200) {
        this.customerList = res.body;
        if (this.selectedArea !== ERSConstants.Area.CN) {
          this.customerList.push({ nickname: 'Other', name: 'Other' });
        }

        if (!isNewForm && this.selectedArea !== ERSConstants.Area.CN) {
          //表单的客户名称不在列表中，则归属Other，并把表单的客户名称放到输入框
          if (!this.customerList.find(x => x.nickname === this.headForm.controls.customerName.value)) {
            this.headForm.controls.customerName.setValue('Other');
            this.headForm.controls.inputCustomerName.setValue(this.formCustomerName);
            this.showTypeHostObj = true;
          }
        }
      } else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }
  /**
   * 获取管理员列表
   */
  getComTopList(value) {
    this.commonSrv
      .getManagerList(value)
      .subscribe((res) => (this.comTopList = res));
  }

  getEmployeeList(value) {
    this.commonSrv
      .getManagerList(value)
      .subscribe((res) => (this.copOtherMember = res));
  }
  /**
   * 获取货币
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
      this.isSpinning = false;
    });
  }
  /**
   * 获取预算
   */
  getBudget() {

    // totalBudget 清除
    this.totalBudget = 0;

    let param = {
      customernum: this.headForm.controls.cusAllPeopleNum.value,
      employeenum: this.headForm.controls.comAllPeopleNum.value,
      budget: this.headForm.controls.comTopBudget.value,
    };
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetBudget,
      param
    ).subscribe((res) => {
      if (res && res.status === 200) {
        this.headForm.controls.totalBudget.setValue(res.body.budget);
        this.totalBudget = res.body.budget;
        this.headForm.controls.isAccordPeopleRule.setValue(
          res.body.stat ? 'Y' : 'N'
        );
      } else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }
  ////////带选择框表
  checked = false;
  addloading = false;
  editloading = false;
  deleteloading = false;
  indeterminate = false;
  listOfCurrentPageData: ExpenseInfo[] = [];
  setOfCheckedId = new Set<string>();
  updateCheckedSet(id: string, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(id);
    } else {
      this.setOfCheckedId.delete(id);
    }
  }
  /**
   * 刷新勾选状态
   */
  onCurrentPageDataChange(listOfCurrentPageData: ExpenseInfo[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }
  /**
   * 刷新勾选状态
   */
  refreshCheckedStatus(): void {
    const listOfEnabledData = this.listOfCurrentPageData;
    this.checked = listOfEnabledData.every(({ uid }) =>
      this.setOfCheckedId.has(uid)
    );
    this.indeterminate =
      listOfEnabledData.some(({ uid }) => this.setOfCheckedId.has(uid)) &&
      !this.checked;
  }
  /**
   * 勾择
   */
  onItemChecked(uid: string, checked: boolean): void {
    this.updateCheckedSet(uid, checked);
    this.refreshCheckedStatus();
  }
  /**
   * 全选
   */
  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData
      .forEach(({ uid }) => this.updateCheckedSet(uid, checked));
    this.refreshCheckedStatus();
  }
  /**
   * 删除
   */
  deleteRow(id: string = ''): void {
    this.deleteloading = true;

    this.headForm.controls.banquetDate.reset();
    this.headForm.controls.banquetTimespan.reset(); // 重置宴请日期
    if (id == '') {
      //多选操作
      this.detailTableData = this.detailTableData.filter(
        (d) => !this.setOfCheckedId.has(d.uid)
      );
      this.setDetailTableShowData();
      this.setOfCheckedId.clear();
    } else {
      this.detailTableData = this.detailTableData.filter((d) => d.uid != id);
      this.setDetailTableShowData();
      this.setOfCheckedId.delete(id);
    }
    // rq201a 的明細是發票清單，不需要重新編排 seq 順序
    if (this.setOfCheckedId.size === 0) {
      const amt = Number(this.headForm.controls.actualAmt?.value) || 0;
      this.headForm.controls.actualExpenseAmt.setValue(
        this.formatService.roundMoneyByCurrency(this.exchangeRate * amt, this.curr)
      );
      // 發出金額變更事件
      this.emitAmountData();
    }
    this.exTotalWarning = [];
    let idx = 0;
    this.detailTableData.map((o) => {
      if (!!o.exTips || !o.disabled) {
        this.exTotalWarning.push(++idx + '. ' + o.exTips);
      }
    });
    this.deleteloading = false;
    if (this.detailTableData.length > 0) {
      this.headForm.controls.companyCode.disable();
    } else {
      this.headForm.controls.companyCode.enable();
    }
  }
  /**
   * 添加
   */
  addExceptionItem(): void {
    let id = ++this.keyId;
    this.detailForm.reset({ disabled: false, id: id, curr: this.curr });
    this.exceptionModal = true;
  }
  /**
   * 变更
   */
  handleExOk(): void {
    this.isSaveLoading = true;
    // 校验WTX现金金额限制
    if (!this.checkWTXCashLimit()) {
      this.isSaveLoading = false;
      return;
    }
    if (!this.detailForm.valid) {
      Object.values(this.detailForm.controls).forEach((control) => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('fill-in-form'));
      this.isSaveLoading = false;
      return;
    }
    if (this.detailForm.controls.amount.value == 0) {
      this.message.error(this.translate.instant('ex-amount-zero-error'));
      this.isSaveLoading = false;
      return;
    }
    let affordParty = this.detailForm.controls.affordParty.value;
    affordParty = affordParty.split('-');
    if (affordParty.length > 1)
      this.detailForm.controls.affordParty.setValue(affordParty[1]);
    this.detailForm.controls.affordPartyValue.setValue(affordParty[0]);
    // 增加异常提示
    let detailFormData = this.detailForm.getRawValue();
    detailFormData['invoiceNo'] =
      detailFormData['invoiceNo'] == null
        ? this.translate.instant('null')
        : detailFormData['invoiceNo'];
    const baseCurrencyTaxLossRaw = (detailFormData['taxLoss'] || 0) * (this.exchangeRate || 1);
    const baseCurrencyTaxLoss = this.formatService.roundMoneyByCurrency(baseCurrencyTaxLossRaw, this.curr);
    let exTips = this.commonSrv.FormatString(
      this.translate.instant('manual-exception-warning-sample'),
      detailFormData['invoiceNo'],
      detailFormData['amount'],
      detailFormData['curr'],
      detailFormData['reason'],
      baseCurrencyTaxLoss,
      detailFormData['affordParty']
    );
    this.detailForm.controls.exTips.setValue(exTips);

    let taxLoss = this.detailForm.controls.taxLoss.value; // 税金转换统一币别
    this.detailForm.controls.toLocalTaxLoss.setValue(taxLoss);
    let item = this.detailForm.getRawValue();
    // 明細 oamount 不再自動減去 taxloss，直接使用 amount
    item['oamount'] = item.amount;
    item['isAbnormal'] = item.reason != null ? this.translate.instant('yes') : this.translate.instant('no');
    this.detailTableData.push(item);
    this.setDetailTableShowData();
    // 重新计算实际金额，baseamt/amount1 不再扣除 taxloss；折算本位幣依幣別取整
    let amount = this.headForm.controls.actualAmt.value;
    if (!!amount) {
      this.headForm.controls.actualExpenseAmt.setValue(this.formatService.roundMoneyByCurrency(this.exchangeRate * amount, this.curr));
      this.headForm.controls.rate.setValue(this.exchangeRate);
    }
    this.isSaveLoading = false;
    this.exceptionModal = false;

    // 重新計算後發出金額變更事件
    this.emitAmountData();
  }
  /**
   * 发票变更取消
   */
  handleExCancel(): void {
    this.exceptionModal = false;
  }
  /**
   * 上传发票
   */
  uploadInvoice(): void {
    this.isSaveLoading = true;
    this.isSpinning = true;
    const formData = new FormData();
    this.fileList
      .filter((o) => !o.upload)
      .forEach((file: any) => {
        formData.append(file.id, file.originFileObj);
      });
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.PostFileToRead,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200) {
        this.exInfo = res.body.list; // 读出来的发票信息
        this.exWarning = [];
        let exInfoWarning = this.exInfo.filter(
          (o) => o['expcode'] != '' && o['expcode'] != null
        ); // 异常发票信息
        if (this.exInfo.length > 0) {
          this.exInfo.forEach((item) => {
            // 改文件名
            item['curr'] = this.curr; // 默认币别与所选币别一致
            var aList = document
              .getElementById('invoiceUpload')
              .getElementsByClassName('ant-upload-list-item-name');
            for (var i = 0; i < aList.length; i++) {
              let title = this.fileList.filter((o) => o.id == item.item)[0]
                .name;
              if (aList[i].getAttribute('title') == title) {
                aList[i].innerHTML = item.invdesc;
                aList[i].setAttribute('title', item.invdesc);
              }
            }
            this.fileList.filter((o) => o.id == item.item)[0].name =
              item.invdesc;
            this.fileList.filter((o) => o.id == item.item)[0].filename =
              item.invdesc;
          });
          if (exInfoWarning.length > 0) {
            let canExpenseList = exInfoWarning.filter((o) => o.paymentStat); // 若异常报销发票都为无法请款发票，则先存正常及未识别出来的文件及数据
            if (canExpenseList.length == 0) {
              this.canConfirm = null;
              this.saveExInfo();
            } else this.canConfirm = this.translate.instant('confirm');

            exInfoWarning.map((o) => {
              this.exWarning.push(o['expcode']);
            });
            this.exTip =
              this.canConfirm != null
                ? this.commonSrv.FormatString(
                  this.translate.instant('exception-tip'),
                  res.body.amount
                )
                : '';
            this.tipAffordParty = '';
            this.tipModal = true;
          } else this.saveExInfo(); // 全部无异常
        } else {
          this.fileList.map((o) => {
            o.upload = true;
            o.url = !o.url ? '...' : o.url;
          }); // 全部读不出
          this.isAllUpload = true;
        }
      } else {
        this.message.error('Failed to upload, please try it again.');
      }
      this.fileList = [...this.fileList];
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }
  /**
   * 上传附件
   */
  beforeUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      this.keyId++;
      file.id = this.keyId;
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
          )
        );
      observer.next(upload);
      observer.complete();
    });
  };
  /**
   * 上传附件
   */
  beforeUploadAtt = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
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
          )
        );
      observer.next(upload);
      observer.complete();
    });
  };
  /**
   * 删除附件
   */
  removeFile = (file: NzUploadFile) => {
    return new Observable((observer: Observer<boolean>) => {
      this.detailTableData = this.detailTableData.filter(
        (o) => o.id != file.id
      );
      this.setDetailTableShowData();
      this.invoicePartyChange();
      observer.next(true);
      observer.complete();
    });
  };
  /**
   * 发票变更
   */
  handleChange(info: NzUploadChangeParam): void {
    let fileList = [...info.fileList];
    fileList = fileList.map((file) => {
      file.status = 'done';
      file.id = !file.id ? file.originFileObj['id'] : file.id;
      file.upload = file.upload ? true : false;
      file.url = file.upload ? (!file.url ? '...' : file.url) : null;
      return file;
    });
    this.exWarning = [];
    this.fileList = fileList;
    this.isAllUpload = this.fileList.filter((o) => !o.upload).length == 0;
  }
  /**
   * 附件变更
   */
  handleAttachChange(info: NzUploadChangeParam): void {
    let fileList = [...info.fileList];
    fileList = fileList.map((file) => {
      file.status = 'done';
      file.url = !file.url ? '...' : file.url;
      return file;
    });
    this.attachmentList = fileList;
  }
  /**
   * 发票变更确认
   */
  handleTipOk(): void {
    this.isSaveLoading = true;
    if (this.tipAffordParty == '' && this.canConfirm != null) {
      this.message.error(this.translate.instant('afford-party-cannot-be-null'));
      this.isSaveLoading = false;
      return;
    }
    this.saveExInfo();
    this.isSaveLoading = false;
    this.tipModal = false;
  }
  /**
   * 添加发票
   */
  async addInvoice(value) {
    this.detailTableData = [];
    this.fileList = [];

    //新增逻辑 当选择一张发票时，自动带出宴请日期，并判断 是否为工作日
    if (value.length == 1) {
      if (this.headForm.controls.companyCode.value != null) {
        if (value[0].invdate)
          this.isWeekday(value[0]?.invdate.toString(), this.headForm.controls.companyCode.value)
      }
      if (value[0].invdate) {
        this.headForm.controls.banquetDate.setValue(format(new Date(value[0].invdate), 'yyyy-MM-dd'))
      }
    }
    // 選擇發票時自動帶入發票幣別（發票資料可能為 curr 或 currency）
    const firstInvCurr = value != null && value.length > 0 ? (value[0].curr ?? value[0].currency) : null;
    if (firstInvCurr != null && firstInvCurr !== '') {
      this.headForm.controls.curr.setValue(firstInvCurr);
      this.headForm.controls.curr.updateValueAndValidity({ emitEvent: true });
    }
    let id = 1;
    value.forEach((o) => {
      o.id = id++;
      o.invdate = this.normalizeInvoiceDate(o.invdate);
      let item = o;
      item.isAbnormal = item.expdesc != null ? this.translate.instant('yes') : this.translate.instant('no');
      this.detailTableData.push(item);
      this.fileList.push({
        id: o.id,
        uid: o.invoiceid,
        url: o.fileurl,
        name: o.invtype + o.oamount,
        upload: true,
      });
      let selfAmt = 0;
      if (o.affordPartyValue == 'self') {
        selfAmt += Number(o.amount * this.exchangeRate * this.taxRate);
      }
      o.taxloss = o.expdesc ? Number((o.amount * this.taxRate).toFixed(2)) : 0;
      o.taxLoss = o.taxloss;
      const baseCurrencyTaxLossRaw = (o.taxLoss || 0) * (this.exchangeRate || 1);
      const baseCurrencyTaxLoss = this.formatService.roundMoneyByCurrency(baseCurrencyTaxLossRaw, this.curr);
      o.exTips = o.expdesc ? this.commonSrv.FormatString(
        this.translate.instant('manual-exception-warning-sample'),
        o.invoiceNo == null ? this.translate.instant('null') : o.invoiceNo,
        o.amount.toLocaleString(),
        this.headForm.controls.curr.value,
        o.expdesc,
        baseCurrencyTaxLoss?.toLocaleString(),
        o.affordParty
      ) : null;

      if (this.selectedInvs.find((inv) => inv.id === o.id) == null) {
        this.selectedInvs.push({ id: o.id, amount: o.amount, taxamount: o.taxamount, oamount: o.oamount });
      }
    });

    //處理餐廳名稱[S]  先檢查發票的賣方名稱，拿賣方稅號去bd_vendor比對供應商名稱
    let foundVenderName = false;

    for (const o of value) {
      // 已找到就停止
      if (foundVenderName || (o.collectionName?.trim() !== '' && o.collectionName?.trim() != null)) {
        this.headForm.controls.restaurantName.setValue(o.collectionName);
        foundVenderName = true;
        break;
      }

      if (o.collectionNo?.trim()) {
        const results = await firstValueFrom(this.search(o.collectionNo));

        if (results?.length > 0 && results[0].VenderName?.trim()) {
          this.headForm.controls.restaurantName.setValue(results[0].VenderName);
          foundVenderName = true;
        }
      }
    }

    if (foundVenderName === false) {
      this.headForm.controls.restaurantName.setValue(''); // 未找到，清空
    }
    //處理餐廳名稱[E]



    let sceneInfo = this.sceneList?.find(s => s.category === 'default-entertainment-A1-2');
    let res = await this.getSenarioById(sceneInfo?.id);
    let sceneExtra = res?.body.data;
    if (this.selectedArea === ERSConstants.Area.TW) {
      if (!sceneExtra?.isvatdeductable) {
        this.detailTableData.forEach(o => {
          o.amount = o.oamount;//税后金额清空
          o.taxamount = 0;//税额清空
        });
      } else {
        let incomeTaxRate = this.companyList.find(x => x.companyCategory === this.headForm.controls.companyCode.value)?.incomeTaxRate;
        if (incomeTaxRate && incomeTaxRate > 0) {
          this.detailTableData.forEach(o => {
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
      if (!!o.exTips || !o.disabled) {
        this.exTotalWarning.push(++idx + '. ' + o.exTips);
      }
    });

    this.setDetailTableShowData();
    // 選擇發票後再次帶入發票幣別，確保單據上 col.currency 顯示正確（發票可能為 curr 或 currency）
    if (this.detailTableData.length > 0) {
      const invCurr = this.detailTableData[0].curr ?? this.detailTableData[0].currency;
      if (invCurr != null && invCurr !== '') {
        this.headForm.patchValue({ curr: invCurr });
      }
    }
    // 重新计算实际金额，baseamt/amount1 不再扣除 taxloss
    let amount = this.headForm.controls.actualAmt.value;
    if (!!amount) {
      this.headForm.controls.actualExpenseAmt.setValue(this.formatService.roundMoneyByCurrency(this.exchangeRate * amount, this.curr));
      this.headForm.controls.rate.setValue(this.exchangeRate);
    }
    this.invoicePartyChange();
    this.isAllUpload = true;
    // 重新計算後發出金額變更事件
    this.emitAmountData();
    if (this.detailTableData.length > 0) {
      this.headForm.controls.companyCode.disable();
    } else {
      this.headForm.controls.companyCode.enable();
    }
  }

  //尋找供應商資訊
  search(unifyCode: string): Observable<VenderInfo[]> {
    var queryParam = {
      pageIndex: 1,
      pageSize: 10,
      data: {
        UnifyCode: unifyCode.trim(),
        VenderCode: "",
        VenderName: "",
      }
    }
    return this.Service.Post(URLConst.QuerySupplier, queryParam).pipe(
      map((res: any) => {
        if (res && res.status === 200 && res.body?.data) {
          return res.body.data.map((o: any) => ({
            Id: o.id,
            UnifyCode: o.unifyCode,
            VenderName: o.venderName,
            VenderCode: o.venderCode,
            VendorTax: o.vendorTax || '',
            Iscarry: o.iscarry,
            cuser: o.cuser,
            cdate: o.cdate == null ? null : format(new Date(o.cdate), "yyyy/MM/dd"),
            muser: o.muser,
            mdate: o.mdate == null ? null : format(new Date(o.mdate), "yyyy/MM/dd"),
            disabled: false,
          }));
        }
        this.message.error(
          this.translate.instant('operate-failed') +
          this.translate.instant('server-error')
        );
        return [];  // 失敗時回空陣列
      }),
      catchError(err => {
        console.error('搜尋供應商失敗', err);
        this.message.error('查詢供應商發生錯誤');
        return [];  // 錯誤時回空陣列
      })
    );
  }

  /**
   * 保存异常信息
   */
  saveExInfo() {
    //删除无法请款的文件及item
    let cannotExpenseUid = this.exInfo
      .filter((o) => !o.paymentStat)
      .map((o) => o.item);
    if (cannotExpenseUid.length > 0) {
      this.fileList = this.fileList.filter(
        (o) => cannotExpenseUid.indexOf(Number(o.id)) == -1
      );
    }
    this.exInfo = this.exInfo.filter((o) => o.paymentStat);
    if (this.exInfo.length > 0) {
      this.exInfo.forEach((item) => {
        this.detailTableData.push({
          invoiceCode: item['invcode'],
          invoiceNo: item['invno'],
          amount: item['amount'],
          taxLoss: item['taxloss'],
          curr: item['curr'],
          affordParty:
            item['expcode'] != '' && item['expcode'] != null
              ? this.tipAffordParty.split('-')[1]
              : null,
          disabled: true,
          id: item['item'],
          exTips: item['expcode'],
          toLocalTaxLoss: item['taxloss'],
          affordPartyValue:
            item['expcode'] != '' && item['expcode'] != null
              ? this.tipAffordParty.split('-')[0]
              : null,
          reason: item['reason'],
          invdate: this.normalizeInvoiceDate(item['invdate']),
          taxamount: item['taxamount'],
          oamount: item['oamount'],
          invstat: item['invstat'],
          abnormalamount: item['abnormalamount'],
          paymentName: item['paymentName'],
          paymentNo: item['paymentNo'],
          collectionName: item['collectionName'],
          collectionNo: item['collectionNo'],
          expdesc: item['expdesc'],
          expcode: item['expcode'],
          invdesc: item['invdesc'],
          invtype: item['invtype'],
          invoiceid: null,
          invabnormalreason: null,
          fileurl: null,
          uid: item['uid'],
          isAbnormal: item['expdesc'] != null ? this.translate.instant('yes') : this.translate.instant('no'),
          invtypecode: item['invtypecode'],
        });
      });
      this.setDetailTableShowData();
      // 重新计算实际金额，baseamt/amount1 不再扣除 taxloss
      let amount = this.headForm.controls.actualAmt.value;
      if (!!amount) {
        this.headForm.controls.actualExpenseAmt.setValue(this.formatService.roundMoneyByCurrency(this.exchangeRate * amount, this.curr));
        this.headForm.controls.rate.setValue(this.exchangeRate);
      }
    }
    this.fileList.map((o) => {
      o.upload = true;
      o.url = !o.url ? '...' : o.url;
    });
    this.invoicePartyChange();
    this.isAllUpload = true;
    this.fileList = [...this.fileList];
    // 重新計算後發出金額變更事件
    this.emitAmountData();
  }
  /**
   * 设置发票变更数据
   */
  setDetailTableShowData() {
    this.detailTableShowData = this.detailTableData;
    this.detailTableShowData = [...this.detailTableShowData]; // 刷新表格
  }
  /**
   * 发票变更取消
   */
  handleTipCancel(): void {
    this.exInfo = [];
    this.fileList = this.fileList.filter((o) => o.upload);
    this.isAllUpload = true;
    this.detailTableData = this.detailTableData.filter(
      (o) => !o.disabled || this.fileList.map((t) => t.id).indexOf(o.id) != -1
    );
    this.tipModal = false;
  }
  /**
   * 发票变更
   */
  invoicePartyChange(): void {
    let invoice = this.detailTableData
      .filter((o) => o.disabled)
      .sort((a, b) => b.amount - a.amount)[0];
    if (invoice == null) {
      this.isReasonRequired = false;
      this.headForm.controls.timeDifferReason.reset();
      this.invoiceParty = invoice;
      return;
    }
    if (
      this.invoiceParty != null &&
      invoice != this.invoiceParty &&
      this.headForm.controls.banquetDate.value != null
    ) {
      this.isReasonRequired = false;
      if (
        invoice.invdate !=
        format(new Date(this.headForm.controls.banquetDate.value), 'yyyy-MM-dd')
      ) {
        console.log('时间不一致', format(new Date(this.headForm.controls.banquetDate.value), 'yyyy-MM-dd'));
        this.timeDifferModal = true;
      }
    }
    this.invoiceParty = invoice;
    if (this.invoiceParty.collectionName != null)
      this.headForm.controls.restaurantName.setValue(
        this.invoiceParty.collectionName
      );
  }
  /**
   * 时间不一致弹窗确认
   */
  handleTDOk(): void {
    if (
      this.headForm.controls.timeDifferReason.value == null ||
      this.headForm.controls.timeDifferReason.value == ' '
    ) {
      this.isReasonRequired = false;
      this.message.error(this.translate.instant('fill-in-form'));
    } else {
      this.isReasonRequired = true;
      this.timeDifferModal = false;
    }
  }
  /**
   * 时间不一致弹窗取消
   */
  handleTDCancel(): void {
    this.isReasonRequired = false;
    this.headForm.controls.timeDifferReason.reset();
    this.headForm.controls.banquetDate.reset();
    this.timeDifferModal = false;
  }
  /**
   * 检查参数
   */
  checkParam(action: string): boolean {
    if (!this.headForm.valid && !this.headForm.disabled) {
      Object.values(this.headForm.controls).forEach((control) => {
        if (control.invalid) {
          control.markAsTouched();
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('fill-in-form'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    if (this.detailTableShowData.length === 0) {
      this.message.error(this.translate.instant('upload-invoice-required'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    //檢查申請金額與發票總金額大小
    let invTotalAmt = 0;
    this.detailTableData.map((o) => { invTotalAmt += invTotalAmt + o.oamount });
    invTotalAmt = this.formatService.roundMoneyByCurrency(Number(invTotalAmt), this.curr);
    const roundedActualExpenseAmt = this.formatService.roundMoneyByCurrency(Number(this.headForm.controls.actualExpenseAmt.value), this.curr);
    if (
      Number(Number(invTotalAmt * this.exchangeRate).toFixed(2)) <
      Number(Number(roundedActualExpenseAmt).toFixed(2))
    ) {
      this.message.error(
        this.commonSrv.FormatString(
          this.translate.instant('amount-error-ex-ap'),
          roundedActualExpenseAmt.toLocaleString(),
          this.formatService.roundMoneyByCurrency(Number(invTotalAmt * this.exchangeRate), this.curr).toLocaleString()
        ),
        { nzDuration: 6000 }
      );
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }


    if (this.detailTableData.length == 0 && this.fileList.length == 0) {
      this.message.error(this.translate.instant('add-invoice-required'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    if (
      this.headForm.controls.banquetTimespan.value == '2' &&
      this.attachmentList.length == 0
    ) {
      this.message.error(this.translate.instant('add-attachment-required'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }

    // 紙本附件 & 佐證文件
    if (action == 'submit') {
      if (!this.attachmentList.length && this.isrequiresattachment) {
        this.message.error(this.translate.instant('upload-attachment-required'));
        this.isSpinning = false;
        this.isSaveLoading = false;
        return false;
      }
    }


    let totalExAmount: number = 0;
    let invoiceExAmount = 0;
    let hasCurrencyError = false;
    let actualAmt: number = this.headForm.controls.actualAmt.value;
    const firstCurr = this.detailTableData[0]?.curr?.trim() ?? '';
    this.detailTableData.map((o, index) => {
      if (o.curr?.trim() !== firstCurr) {
        hasCurrencyError = true;
      }
      if (o.disabled) {
        invoiceExAmount = Number((invoiceExAmount + Number(o.oamount.toFixed(2))).toFixed(2));
        totalExAmount = Number((totalExAmount + Number(o.oamount.toFixed(2))).toFixed(2));
      } else totalExAmount = Number((totalExAmount + Number(o.oamount.toFixed(2))).toFixed(2));

    });

    if (hasCurrencyError && this.headForm.controls.curr !== firstCurr) {
      this.message.error(this.translate.instant('curr-inconsistent2'))
    }

    if (invoiceExAmount > 0) {
      if ((totalExAmount * this.exchangeRate) < (actualAmt * this.exchangeRate)) {
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('amount-error'),
            (this.selectedArea === ERSConstants.Area.TW ? Math.round(actualAmt * this.exchangeRate) : actualAmt * this.exchangeRate).toLocaleString(),
            (this.selectedArea === ERSConstants.Area.TW ? Math.round(totalExAmount * this.exchangeRate) : totalExAmount * this.exchangeRate).toLocaleString()
          )
        );
        this.isSpinning = false;
        this.isSaveLoading = false;
        return false;
      }
    } else {
      if (totalExAmount != 0 && totalExAmount != actualAmt) {
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('amount-error-not-equal'),
            actualAmt.toLocaleString(),
            totalExAmount.toLocaleString()
          )
        );
        this.isSpinning = false;
        this.isSaveLoading = false;
        return false;
      }
    }

    return true;
  }

  handleVcfTipClose() {
    this.isSaveLoading = false;
    this.isSpinning = false;
    this.vcfTipModel = false;
  }
  closeSignPreviewModal(): void {
    this.signPreviewModal = false;
    this.signPreviewList = [];
  }
  /**
       * 送出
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
    let formData = this.SetParam();
    //增加簽核流程
    formData.append('sign', JSON.stringify(this.signPreviewList));
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SubmitRq201a,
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
            this.router.navigate(['/ers/rq201a']);
          }), // reset form data
        });
      } else
        this.message.error(
          this.translate.instant('submit-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error'))
        );
      this.isSpinning = false;
      this.isSaveLoading = false;
    }, (error) => {
      // 捕获 HTTP 403 错误
      console.error('HTTP Error:', error);
      if (error && error.status === 403) {
        this.message.error(this.translate.instant('system.permission-denied'), { nzDuration: 6000 });
      }
      else {
        this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
      }
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }
  /**
   * 送出
   */
  async submit(type: string): Promise<void> {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.checkParam('submit')) return;

    if (!this.checkPayeePass) {
      this.message.error(this.translate.instant('tips.illegal-payee'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    // 先校验判断是否是WTX（此公司的vendercode从vcf抓取），判断收款人是否存在vcfcode
    // 如果支付方式是现金，不需要做以下判断
    const isValid = await this.checkVcfcodeSubmit();
    this.getVCFMaintainGroup(this.headForm.controls.companyCode.value);
    if (!isValid) {
      this.isSaveLoading = false;
      this.vcfTipModel = true;
      return;
    }

    //检查当前收款人变更时是否有当前公司别权限
    if (this.headForm.controls.payee.value !== this.headForm.controls.emplid.value) {
      let mapCompany = this.payeeCompanyList?.find(x => x.companyCategory === this.headForm.controls.companyCode.value);
      if (!mapCompany) {
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('differentCompanyWarning'),
            this.headForm.controls.companyCode.value
          ),
          { nzDuration: 6000 }
        );
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }
    }

    let formData = this.SetParam();
    if (type == "PreviewApprovalProcess") {
      formData.append('formCode', "CASH_2A");
      // 提交表單
      this.Service.Post(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SignPreviewApi,
        formData
      ).subscribe((res) => {
        if (res && res.status === 200 && res.body.status === 1) {
          res.body.data.map(i => {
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
            })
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
      }, (error) => {
        // 捕获 HTTP 403 错误
        console.error('HTTP Error:', error);
        if (error && error.status === 403) {
          this.message.error(this.translate.instant('system.permission-denied'), { nzDuration: 6000 });
        }
        else {
          this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
        }
        this.isSpinning = false;
        this.isSaveLoading = false;
      });

    } else {
      this.Service.Post(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SubmitRq201a,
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
              this.router.navigate(['/ers/rq201a']);
            }), // reset form data
          });
        } else
          this.message.error(
            this.translate.instant('submit-failed') +
            (res.status === 200
              ? res.body.message
              : this.translate.instant('server-error'))
          );
        this.isSpinning = false;
        this.isSaveLoading = false;
      }, (error) => {
        // 捕获 HTTP 403 错误
        console.error('HTTP Error:', error);
        if (error && error.status === 403) {
          this.message.error(this.translate.instant('system.permission-denied'), { nzDuration: 6000 });
        }
        else {
          this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
        }
        this.isSpinning = false;
        this.isSaveLoading = false;
      });
    }

  }
  /**
   * 保存
   */
  save(): void {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.checkParam('save')) return;

    if (!this.checkPayeePass) {
      this.message.error(this.translate.instant('tips.illegal-payee'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    let formData = this.SetParam();
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SaveRq201a,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        this.headForm.controls.rno.setValue(res.body.data.rno);
        this.message.success(
          this.translate.instant('save-successfully') + `Request NO: ${res.body.data.rno}`
        );
        if (!this.cuser) {
          this.cuser = this.userInfo?.emplid;
        }
      } else
        this.message.error(
          this.translate.instant('save-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error'))
        );
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }
  /**
   * 组装数据
   */
  SetParam(): FormData {
    const formData = new FormData();
    let rno = this.headForm.controls.rno.value;
    let headData = {
      rno: rno,
      cname: this.headForm.controls.applicantName.value,
      deptid: this.headForm.controls.dept.value,
      ext: this.headForm.controls.ext.value,
      company: this.headForm.controls.companyCode.value,
      projectcode: this.headForm.controls.projectCode.value,
      currency: this.curr,
      payeeId: this.headForm.controls.payee.value,
      payeename: this.headForm.controls.payeename.value,
      whetherapprove: this.headForm.controls.isPriorApproval.value,
      approvereason: this.headForm.controls.noApprovalReason.value,
      paymentway: this.headForm.controls.paymentWay.value,
      applicationReason: this.headForm.controls.applicationReason.value,
      companySap: this.selectedCompanySap,
      status: this.headForm.controls.status.value,
    };
    formData.append('head', JSON.stringify(headData));

    const roundedActualExpenseAmt = this.formatService.roundMoneyByCurrency(Number(this.headForm.controls.actualExpenseAmt.value), this.curr);
    let exclusiveTaxAmt = 0;
    if (Array.isArray(this.detailTableData) && this.detailTableData.length > 0) {
      this.detailTableData.forEach((row) => {
        const raw = Number(row?.amount);
        if (!Number.isNaN(raw)) {
          exclusiveTaxAmt = exclusiveTaxAmt + raw;
        }
      });
      exclusiveTaxAmt = this.formatService.roundMoneyByCurrency(exclusiveTaxAmt, this.curr);
    }
    let infoData = [
      {
        rno: rno,
        seq: 1,
        rdate: this.headForm.controls.banquetDate.value,
        currency: this.headForm.controls.curr.value,
        amount2: this.headForm.controls.totalBudget.value,//存放总预算金额
        amount1: roundedActualExpenseAmt,
        exclusiveTaxAmt: exclusiveTaxAmt,
        deptid: this.headForm.controls.attribDept.value,
        object: this.headForm.controls.customerName.value !== 'Other' ? this.headForm.controls.customerName.value : this.headForm.controls.inputCustomerName.value,
        keep: this.headForm.controls.comTop.value,
        basecurr: this.curr,
        basecurr2: this.curr,
        baseamt: roundedActualExpenseAmt,
        rate: this.exchangeRate,
        treataddress: this.headForm.controls.restaurantName.value,
        otherobject: this.headForm.controls.cusOtherMember.value,
        objectsum: this.headForm.controls.cusAllPeopleNum.value,
        keepcategory: this.headForm.controls.comTopCategory.value,
        otherkeep: this.headForm.controls.comOtherMember.value,
        keepsum: this.headForm.controls.comAllPeopleNum.value,
        isaccordnumber: this.headForm.controls.isAccordPeopleRule.value,
        notaccordreason: this.headForm.controls.notaccordreason.value,
        datediffreason: this.headForm.controls.timeDifferReason.value,
        actualexpense: this.headForm.controls.actualAmt.value,
        paymentexpense: this.headForm.controls.actualExpenseAmt.value,
        isaccordcost: this.headForm.controls.isAccordExpenseRule.value,
        overbudget: this.formatService.roundMoneyByCurrency(Number(this.headForm.controls.exceededAmt.value), this.curr),
        custsuperme: this.headForm.controls.cusTop.value,
        treattime:
          this.headForm.controls.banquetTimespan.value == '0'
            ? this.translate.instant('lunch-on-weekdays')
            : this.headForm.controls.banquetTimespan.value == '1'
              ? this.translate.instant('dinner-or-weekends-lunch')
              : this.translate.instant('outside-lunch'),
        flag: Number(this.headForm.controls.banquetTimespan.value),//this.selectedArea === ERSConstants.Area.TW ? Number(this.headForm.controls.banquetTimespan.value) : 0,
        amount: roundedActualExpenseAmt,
        senarioid: '',
        expDigest: this.duplicateExpenseDigest ? ((this.dupExpenseMsg ?? '') + (this.checkInvMsg ?? '') + this.commonSrv.FormatString(this.translate.instant('dupExpenseTips'), this.duplicateExpenseDigest)) : null,
        summary: this.headForm.controls.digest.value,
        projectcode: this.headForm.controls.projectCode.value,
        payeeId: this.headForm.controls.payee.value,
        payeename: this.headForm.controls.payeename.value,
      },
    ];
    formData.append('detail', JSON.stringify(infoData));

    let detailData = this.detailTableData.map((o) => {
      return {
        rno: rno,
        seq: 1,
        item: Number(o.id),
        invcode: o.invoiceCode,
        invno: o.invoiceNo,
        amount: o.amount,
        taxloss: Number(o.taxLoss ?? 0),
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
        abnormal: o.disabled ? 'N' : 'Y',
        invoiceid: o.invoiceid,
        invabnormalreason: o.invabnormalreason,
        sellerTaxId: o.collectionNo,
        filepath: o.filepath,
        source: o.source,
      };
    });
    formData.append('inv', JSON.stringify(detailData));

    let invoiceFileData = this.fileList.map((o) => {
      return {
        rno: rno,
        seq: 1,
        item: Number(o.id),
        filetype: o.type,
        filename: o.name,
        ishead: 'N',
        key: o.uid,
      };
    });
    let indx = 0;
    let attachmentData = this.attachmentList.map((o) => {
      return {
        rno: rno,
        seq: 0,
        item: indx++,
        filetype: o.type,
        filename: o.name,
        status: 'F',
        ishead: 'Y',
        key: o.uid,
      };
    });
    // formData.append('file', JSON.stringify(invoiceFileData.concat(attachmentData)))
    formData.append('file', JSON.stringify(attachmentData));

    let amountData = {
      rno: rno,
      currency: this.curr,
      amount: this.formatService.roundMoneyByCurrency(Number(this.headForm.controls.actualAmt.value), this.headForm.controls.curr.value),
      actamt: this.formatService.roundMoneyByCurrency(Number(this.headForm.controls.actualExpenseAmt.value), this.curr),
    };
    formData.append('amount', JSON.stringify(amountData));

    this.fileList.forEach((file: any) => {
      formData.append(file.uid, file.originFileObj);
    });
    this.attachmentList.forEach((file: any) => {
      formData.append(file.uid, file.originFileObj);
    });
    return formData;
  }
  /**
   * 选择申请人
   */
  compareFn = (o1: Approver, o2: Approver): boolean => o1 && o2 && o1.emplid === o2.emplid && o1.name === o2.name && o1.nameA === o2.nameA && o1.display === o2.display;
  /**
   * 选择申请人
   */
  selectedUser(event: any) {
    this.isSpinning = false;
    this.headForm.controls.payee.setValue(event?.emplid);
    this.headForm.controls.payeename.setValue(event?.name);
  }
  /**
   * 获取分类列表
   */
  getCategoryList(userId: string) {
    if (!userId) {
      return;
    }
    this.selectedArea = '';
    this.selectedVatrate = 0;
    this.companyList = [];
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryCategoryListByUserId, { userId: userId }).subscribe((res) => {
        if (res && res.status === 200 && res.body != null) {
          this.isAssemble = false;
          this.companyList = this.commonSrv.excludeWHKHFromFormCompanyList(res.body.data || [] as BDcompanyCategory[]);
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
            if ((this.companyList.length === 1 || this.companyList[0].primary) && !this.headForm.controls.rno.value) {
              this.headForm.controls.companyCode.setValue(this.companyList[0].companyCategory);
              this.curr = this.companyList[0].baseCurrency;
              this.selectedArea = this.companyList[0].area;
              this.selectedVatrate = this.companyList[0].vatrate;
              this.selectedCompanySap = this.companyList[0].companySap;
              this.headForm.controls.curr.setValue(this.curr);
              this.headForm.controls.basecurr2.setValue(this.curr);
            }
            //暂存单据根据公司别带入所选区域，金额取整判断要用
            this.selectedArea = this.companyList.find((o) => o.companyCategory == this.headForm.controls.companyCode.value)?.area;
            // 設定地區編輯權限 - TW 或 MY 地區可以編輯
            this.canEditAmountArea = (
              this.selectedArea == ERSConstants.Area.TW ||
              this.selectedArea == ERSConstants.Area.MY ||
              this.selectedArea == ERSConstants.Area.SG ||
              this.selectedArea == ERSConstants.Area.PH
            );
          }
        }
      });
  }
  /**
   * 获取成本部門
   */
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
   * 获取支付方式列表
   */
  getPaymentList() {
    const queryParam = {
      pageIndex: 1,
      pageSize: 10,
      data: { category: 'payment_method' },
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryDataDictionary,
      queryParam
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.paymentWayList = res.body.data;
        this.paymentWayList.map((o) => {
          if (o.value === 'T' && !this.headForm.controls.paymentWay.value && !this.headForm.controls.rno.value) {
            this.headForm.controls.paymentWay.setValue(o.value);
          }
        })
        // 只有 companyCode 不为 'WTX' 且没有权限时才过滤掉 value 为 '8'
        const companyCode = this.headForm.controls.companyCode.value;
        if (!this.authCashReceiver && companyCode !== 'WTX') {
          this.paymentWayList = this.paymentWayList.filter(o => o.value !== '8');
        }
      }
    });
  }
  /**
   * 宴客客戶/宴客名稱
   */
  hostObjChange() {
    if (this.headForm.controls.customerName.value === 'Other') {
      this.showTypeHostObj = true;
      this.headForm.controls.inputCustomerName.setValidators([Validators.required]);
      this.headForm.controls.inputCustomerName.markAsDirty();
    } else {
      this.showTypeHostObj = false;
      this.headForm.controls.inputCustomerName.setValue('');
      this.headForm.controls.inputCustomerName.clearValidators();
    }
    // 更新验证器状态
    this.headForm.controls.inputCustomerName.updateValueAndValidity();
  }
  /**
   * 获取申请公司
   */
  getApplyCompany(userId: string) {
    if (!userId) {
      return;
    }
    let companyList = [] as BDcompanyCategory[];

    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryCategoryListByUserId, { userId: userId }).subscribe((res) => {
        if (res && res.status === 200 && res.body != null) {
          this.companyList = this.commonSrv.excludeWHKHFromFormCompanyList(res.body.data || [] as BDcompanyCategory[]);
          if (companyList.length > 0) {
            companyList.forEach(element => {
              if (element.primary) {
                this.applicantCompany = element.companyCategory;
                return;
              }
            });
          }
        }
      });
  }
  /**
   * 發出金額資料變更事件
   */
  private emitAmountData(): void {
    const actualAmt = Number(this.headForm.controls.actualAmt.value) || 0;
    const actualExpenseAmt = Number(this.headForm.controls.actualExpenseAmt.value) || 0;
    this.amountData.emit({ actualAmt, actualExpenseAmt });
  }
  /**
   * 變更
   */
  ngOnChanges(changes: SimpleChanges): void {
    if (changes['isSignMember'] || changes['isFinance1Pending'] || changes['canEditAmountArea']) {
      this.updateActualExpenseAmtEditPermission();
    }
    if (this.triggerReload) {
      this.reloadCashFile(this.headForm.controls.rno.value);
    }
  }
  /**
   * 更新實際報銷金額欄位的編輯權限
   */
  private updateActualExpenseAmtEditPermission(): void {
    if (!this.headForm) return; // 確保表單已初始化

    const canEdit = this.isSignMember && this.isFinance1Pending && this.canEditAmountArea;
    if (canEdit) {
      this.headForm.controls.actualExpenseAmt.enable();
    } else {
      this.headForm.controls.actualExpenseAmt.disable();
    }
  }
  /**
   * 檢查重複開單
   */
  checkDuplicateExpenseDigest() {
    if (!(this.duplicateExpenseDigest || '').trim()) {
      this.message.error(this.translate.instant('fill-in-form'), {
        nzDuration: 6000,
      });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    this.showDuplicateExpenseModal = false;
    if (this.action === 'save') {
      this.save();
    } else {
      this.submit("");
    }
  }
  /**
   * 檢查重複開單
   */
  async checkDuplicateExpenseBeforeSubmit() {
    //检查是否有重复开单
    let detailDtos = [
      {
        keep: null,
        rdate: format(new Date(this.headForm.controls.banquetDate.value,), 'yyyy/MM/dd'),
        expcode: null,
        amount1: this.headForm.controls.actualAmt.value,
        formcode: ERSConstants.FormCode.CASH_2A,
        company: this.headForm.controls.companyCode.value,
        rno: this.headForm.controls.rno.value,
        payeeid: this.headForm.controls.emplid.value,
        costdeptid: this.headForm.controls.attribDept.value,
        collectionNo: this.detailTableData[0]?.collectionNo,
      }
    ];
    this.dupExpenseMsg = '';
    let checkRes = await this.commonSrv.getDuplicateFormInfo(detailDtos);
    if (checkRes.body.data) {
      let idx = 1;
      checkRes.body.data.some(d => {
        if (formatDateOnly(d.rdate) === formatDateOnly(this.headForm.controls.banquetDate.value) && d.amount1 === this.headForm.controls.actualAmt.value) {
          // 有重复
          this.dupExpenseMsg += this.commonSrv.FormatString(
            this.translate.instant('duplicateExpenseWarning'),
            idx,
            d.rno,
            d.cuser,
          ) + '<br>';
          return true;
        }
      });
    }
  }
  /**
   * 檢查保存和提交
   */
  async checkBeforeSaveAndSubmit(action: string) {
    this.action = action;
    this.isSpinning = true;
    this.isSaveLoading = true;

    //WTX的单据检查费用归属部门，如果是C开头的，则projectcode必填
    if (this.headForm.controls.companyCode.value === ERSConstants.CompanyList.WTX) {
      let projectCodeRequired = false;

      if (this.headForm.controls.attribDept.value?.toUpperCase().startsWith('C')) {
        projectCodeRequired = true;
      }
      if (projectCodeRequired) {
        this.headForm.get('projectCode').setValidators(Validators.required);
        this.headForm.get('projectCode').markAsDirty();
        this.headForm.get('projectCode').updateValueAndValidity();
      } else {
        this.headForm.get('projectCode').clearValidators();
        this.headForm.get('projectCode').updateValueAndValidity();
      }
    }

    if (this.selectedArea === ERSConstants.Area.TW) {
      await this.checkDuplicateExpenseBeforeSubmit();
    }
    await this.checkInvocie();
    if (this.dupExpenseMsg || this.checkInvMsg) {
      this.showDuplicateExpenseModal = true;
      this.isSpinning = false;
      this.isSaveLoading = false;
    } else {
      if (action === 'save') {
        this.save();
      }
      else if (action === 'PreviewApprovalProcess') {
        this.submit("PreviewApprovalProcess");
      }
      else {
        this.submit("submit");
      }
    }
  }
  /**
   * 檢查發票
   */
  async checkInvocie() {
    this.checkInvMsg = '';
    if (this.selectedArea === ERSConstants.Area.TW) {
      let invs = this.detailTableData.map((o) => {
        return {
          invno: o.invno,
          costDept: this.headForm.controls.attribDept.value,
          projectCode: this.headForm.controls.projectCode.value,
        }

      });
      if (invs) {
        let checkRes = await this.commonSrv.getInvoiceInfo(invs);
        if (checkRes.body.data) {
          let idx = 1;
          this.detailTableData.map((o) => {
            let mapInv = checkRes.body.data.filter(d => d.originalInvno === o.invno);
            if (mapInv?.length === 1) {
              this.checkInvMsg += this.commonSrv.FormatString(
                this.translate.instant('checkInvnoWarning'),
                idx,
                mapInv[0].originalInvno,
                mapInv[0].invno,
                '',
                mapInv[0].rno,
                '',
              ) + '<br>';
              return true;
            }
            if (mapInv && mapInv.length >= 2) {
              this.checkInvMsg += this.commonSrv.FormatString(
                this.translate.instant('checkInvnoWarning'),
                idx,
                mapInv[0].originalInvno,
                mapInv[0].invno,
                mapInv[1].invno,
                mapInv[0].rno,
                mapInv[1].rno,
              ) + '<br>';
              return true;
            }
            idx++;
          });
        }
      }
    }
  }

  /**
   * WTX公司檢查vcfcode是否存在
   */
  async checkVcfcodeSubmit() {
    if (this.headForm.controls.paymentWay.value != '8') {
      const [vendercodeByVcf, vcfIsExit] = await Promise.all([
        firstValueFrom(this.commonSrv.CheckAppconfigByCompany('getVendorCodeByVcf', this.headForm.controls.companyCode.value)),
        firstValueFrom(this.VcfCodeIsExit(this.headForm.controls.companyCode.value, this.headForm.controls.payee.value))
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
  /**
   * 格式化數字(千分位)
   */
  formatter = (value: number) => {
    if (value != undefined && value != null) {
      const curr = this.headForm.controls.curr.value ?? '';
      return `${curr}: ${value.toLocaleString()}`;
    }
  };

  /**
   * 數字解析函數（使用格式化服務）
   */
  parser = this.formatService.formatNumberParser;

  /**
   * 變更
   */
  onExpenseSenarioChange(value): void {
    if ((this.headForm.controls.companyCode.value === 'WHQ' || this.headForm.controls.companyCode.value === 'WIH') && !!value) {
      //添加发票时，台湾发票需要根据报销情景的是否为VAT，来决定是否带出税额，税率相关栏位
      this.senarioInfo = value;
    }
  }
  /**
   * 取得情景
   */
  getScene() {
    if (!this.headForm.controls.companyCode.value) {
      return;
    }
    this.isrequiresattachment = false;
    this.isrequirespaperattachment = false;
    this.isrequiresinvoice = false;

    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioByExpenseCode,
      { Companycategory: this.headForm.controls.companyCode.value, Category: ERSConstants.SenarioCategory.Banquet }
    ).subscribe(async (res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          let allSceneList = res.body.data;
          this.sceneList = res.body.data;
          if (allSceneList) {
            this.onExpenseSenarioChange(allSceneList[0]);

            // 附件或佐證文件必傳檢核
            this.isrequiresattachment = allSceneList.some(item => item.requiresattachment === true);
            this.isrequiresinvoice = allSceneList.some(item => item.requiresinvoice === true);
            this.isrequirespaperattachment = allSceneList.some(item => item.requirespaperattachment === true);

            // 佐證類型 & 佐證提示
            this.fileCategory = (allSceneList[0].attachmentname?.replace(/\bbpm/gi, ''));
            this.fileRequstTips = allSceneList[0].attachmentnotice;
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
 * 校验WTX公司现金支付金额不得超过100
 * @returns boolean 是否通过校验
 */
  checkWTXCashLimit(): boolean {
    const company = this.headForm?.controls?.companyCode?.value;
    const payWay = this.headForm?.controls?.paymentWay?.value;
    const actualAmt = this.headForm?.controls?.actualAmt?.value;
    if (company === 'WTX' && payWay === '8' && actualAmt > 100) {
      this.message.error(this.translate.instant('WTX-cash-payment-limit'), { nzDuration: 6000 });
      return false;
    }
    return true;
  }
  /**
   * 監聽表單欄位變更，發出表單資料
   */
  private emitFormData(): void {
    this.formDataChange.emit(this.headForm);
  }

  /**
   * 重新抓取附件
   */
  reloadCashFile(rno: string): void {
    this.commonSrv.getCashFile(rno).subscribe((data: any[]) => {
      this.attachmentList = data;
      this.attachmentList.map(i => i.url = this.commonSrv.changeDomain(i.url));
      this.attachmentList = [...this.attachmentList];
    });
  }


  /**
   * 判斷 cash_amount 是否已有持久化資料（簽核載入時優先使用 actamt）
   */
  private hasPersistedCashAmount(summaryAtmData: any): boolean {
    if (!summaryAtmData) {
      return false;
    }
    const rno = (summaryAtmData.rno ?? '').toString().trim();
    return rno.length > 0;
  }

  /**
   * 簽核載入：以 cash_amount.actamt 填入實際報銷金額（折算本位幣）
   */
  private applyPersistedCashAmountFromSummary(summaryAtmData: any): void {
    const actamt = Number(summaryAtmData.actamt);
    const rounded = this.formatService.roundMoneyByCurrency(
      Number.isNaN(actamt) ? 0 : actamt,
      this.curr
    );
    this.headForm.controls.actualExpenseAmt.setValue(rounded);
    this.actualExpenseAmt = rounded;
  }

  /**
   * 載入表單後若為外幣，取得匯率並重算折算本位幣（避免只顯示原幣數字）
   */
  fetchRateAndRecalcActualExpenseAmt(): void {
    const documentCurr = (this.headForm?.controls?.curr?.value ?? '').toString().trim();
    if (!documentCurr || documentCurr === this.curr) {
      if (documentCurr === this.curr) this.exchangeRate = 1;
      return;
    }
    const params = { ccurfrom: documentCurr, ccurto: this.curr };
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetExchangeRate,
      params
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.exchangeRate = Number(res.body);
        const amt = Number(this.headForm.controls.actualAmt.value) || 0;
        this.headForm.controls.actualExpenseAmt.setValue(
          this.formatService.roundMoneyByCurrency(amt * this.exchangeRate, this.curr)
        );
        this.headForm.controls.rate.setValue(this.exchangeRate);
      }
    });
  }

  /**
   * 幣別自動換算金額
   */
  onCurrencyChange(changeRate: number): void {
    // 以表單當前報銷金額重算，不依賴 blur 才更新的 this.actualAmt
    const actualAmtValue = Number(this.headForm.controls.actualAmt.value) || 0;
    const convertedBase = actualAmtValue * changeRate;
    const totalBudget = Number(this.headForm.controls.totalBudget.value) || 0;
    const rawExceeded = totalBudget > 0 && convertedBase > totalBudget
      ? convertedBase - totalBudget
      : 0;
    const exceededAmt = rawExceeded > 0 ? this.formatService.roundMoneyByCurrency(rawExceeded, this.curr) : 0;

    this.headForm.controls.exceededAmt.setValue(exceededAmt);

    // 折算本位幣 = 報銷金額(原幣) × 匯率，依本位幣取整
    this.headForm.controls.actualExpenseAmt.setValue(this.formatService.roundMoneyByCurrency(convertedBase, this.curr));
  }

  onInputBlur(): void {
    const value = this.headForm.controls.actualAmt.value;
    if (!!value) {
      this.actualAmt = this.headForm?.controls?.actualAmt?.value;

      this.exceededAmt = this.headForm?.controls?.exceededAmt?.value;

      // baseamt/amount1 不再扣除 taxloss，直接使用實際支出金額；折算本位幣依幣別取整
      this.headForm.controls.actualExpenseAmt.setValue(this.formatService.roundMoneyByCurrency(this.exchangeRate * this.actualAmt, this.curr));
      this.headForm.controls.rate.setValue(this.exchangeRate);
      this.actualExpenseAmt = this.headForm?.controls?.actualExpenseAmt?.value;
    }
  }

  /**
   * 清除預設金額
   */
  defaultMoney() {
    this.totalBudget = 0;
    this.actualAmt = 0;
    this.exceededAmt = 0;
    this.actualExpenseAmt = 0;
    this.actualAmtNew = 0;
  }

  /**
   * 获取宴客日期是否为工作日
   */
  isWeekday(banquetDate: string, company: string) {
    const queryParam = {
      banquetDate: banquetDate,
      company: company
    };
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.isWeekday,
      queryParam
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {

        if (res.body.data === true) {
          this.headForm.controls.banquetTimespan.setValue("1");
        } else {
          this.headForm.controls.banquetTimespan.setValue("0");
        }
      } else
        this.message.error(
          this.translate.instant('save-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error'))
        );
    });
  }

  /**
   * 根据场景ID获取场景信息
   */
  async getSenarioById(id: string): Promise<any> {
    return firstValueFrom(
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioById + id,
        null
      )
    );
  }

  DownloadInvs() {
    let totalDetailTableData = [];
    this.detailTableData.map((o) => {
      o.scenarioTypeName = this.sceneList.find(x => x.category === 'default-entertainment-A1-2')?.senarioname;
      totalDetailTableData = totalDetailTableData.concat(o);
    });
    this.commonSrv.DownloadInvs(totalDetailTableData);
  }

  /**
   * 點發票明細
   */
  checkInvoiceDetail(invoiceid: string): void {
    this.fileList = this.detailTableData.filter((o) => o.invoiceid == invoiceid);

  }

  /**
   * 修改發票資料
   */
  modifiedInvList(value: any) {
    // 将每次更新的invoice内容更新回detailTableData里的invoiceDetailList
    this.fileList = value;
    //api 更新invoiceDetailList
    let params: any[] = [];
    this.fileList.forEach((item) => {
      let param = {
        id: item.id,
        amount: item.amount,
        oamount: item.oamount,
        sellerTaxId: item.paymentNo,
        taxamount: item.taxamount,
        invno: item.invno,
        invtype: item.invtype,
      };
      params.push(param);
    })
    const formData = new FormData();
    formData.append('data', JSON.stringify(params));
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.UpdateInvoiceData,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          //更新成功后刷新资料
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
   * 檢查是否有發票號碼
   */
  hasInvoiceNo(): boolean {
    if (!this.detailTableShowData || this.detailTableShowData.length === 0) {
      return false;
    }
    return this.detailTableShowData.some(inv => {
      const invno = inv.invoiceNo || '';
      return invno && invno.trim() !== '';
    });
  }
  /**
   * 發票編輯
   */
  editInvoice(): void {
    // rq204a 的發票清單以整體 fileList 呈現，直接帶入
    this.currentEditRowId = 0; // 單一清單，僅用於控制狀態
    this.currentInvoiceList = (this.detailTableShowData || []).map((inv) => {
      const payload: any = {
        invoiceid: inv.invoiceid,
        sellertaxid: inv.collectionNo || '',
        invno: inv.invoiceNo || '',
        invdate: inv.invdate || '',
        ...inv,
      };
      payload['id'] = inv.invoiceRowId;
      return payload;
    });
    this.showInvoiceEditModal = true;
  }
  /**
 * 檢查是否為財務角色
 */
  async checkIsFinUser(): Promise<any> {
    return firstValueFrom(
      this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.CheckIsAccount, null)
    );
  }

  /**
   * 發票編輯彈窗顯示/隱藏
   */
  handleInvoiceEditVisibleChange(visible: boolean): void {
    this.showInvoiceEditModal = visible;
    if (!visible) {
      this.currentInvoiceList = [];
      this.currentEditRowId = null;
    }
  }
  /**
   * 發票批量儲存成功後，更新前端快取
   */
  handleInvoiceEditSaved(updatedInvoices: any[]): void {
    if (this.currentEditRowId !== null) {
      const toMapKey = (row: any) => `${row.invoiceid}_${row.item}`;
      let invoiceRows = updatedInvoices;
      if (invoiceRows == null) {
        invoiceRows = [];
      }
      const updatedMap = new Map(invoiceRows.map((row) => [toMapKey(row), row]));
      const mergeInvoiceRow = (row: any) => {
        const newer = updatedMap.get(toMapKey(row));
        if (!newer) {
          return row;
        }
        return {
          ...row,
          sellerTaxId: newer.sellerTaxId,
          sellertaxid: newer.sellertaxid,
          collectionNo: newer.collectionNo,
          paymentNo: newer.paymentNo,
          invoiceNo: newer.invno,
          invno: newer.invno,
          invdate: this.normalizeInvoiceDate(newer.invdate),
          rdate: newer.rdate
        };
      };
      this.detailTableData = (this.detailTableData || []).map((row) =>
        mergeInvoiceRow(row)
      );
      this.detailTableShowData = (this.detailTableShowData || []).map((row) =>
        mergeInvoiceRow(row)
      );
      this.setDetailTableShowData();

      // 交際費單頭「宴客日期」與明細 rdate 連動，財務修正發票日期後同步表單
      if (invoiceRows.length > 0) {
        const firstInv = invoiceRows[0];
        if (firstInv != null && firstInv.invdate != null) {
          this.headForm.controls.banquetDate.setValue(formatDateOnly(firstInv.invdate));
        }
      }

      // 重新載入簽核流程以取得最新的流程和簽核意見
      if (this.signOffComponent) {
        this.signOffComponent.refreshSignLog();
      }
    }
    this.currentInvoiceList = [];
    this.currentEditRowId = null;
    this.showInvoiceEditModal = false;
  }
  /**
   * 發票編輯彈窗取消
   */
  handleInvoiceEditCancel(): void {
    this.currentInvoiceList = [];
    this.currentEditRowId = null;
  }

  /**
   * 查看發票圖片
   */
  viewInvoiceImage(id: string): void {
    this.fileList = this.detailTableData.filter((o) => o.invoiceid == id);
    if (this.fileList.length > 0) {
      this.fileList.forEach(item => {
        if (item.fileurl?.toString().length > 0)
          window.open(item.fileurl, '_blank');
        else
          this.message.warning(this.translate.instant('fileNotExists'), { nzDuration: 6000 });
      });
    }
    else {
      this.message.warning(
        this.translate.instant('fileNotExists'),
        { nzDuration: 6000 }
      );
    }
  }

  /**
   * 工作日
   */
  CheckAppconfigByCompany(company: string): void {
    // 判斷是顯示园区外
    this.commonSrv.CheckAppconfigByCompany('ShowOffsiteCompany', company).subscribe((result) => {
      this.showOffsite = result;
    });
    this.getMealCost(company);
    this.updateTableColumn(company);
  }

  /** 明細有發票內容時，幣別欄位唯讀（新增/編輯彈窗皆適用）TW & VN 除外 */
  get isCurrencyReadOnly(): boolean {
    return Array.isArray(this.detailTableData) && this.detailTableData.length > 0 && this.selectedArea !== ERSConstants.Area.TW && this.selectedArea !== ERSConstants.Area.VN && (!this.headForm.controls.rno.value || ['temporary', 'rejected', 'canceled'].includes(this.headForm.controls.status.value));
  }

  //填单、暂存、退回、取消单据，以及当前签核站点时fin1的可签人员可以编辑报销金额，
  disableEidtAmount() {
    if ((this.isSignMember && this.isFinance1Pending && this.canEditAmountArea) || ((!this.headForm.controls.rno.value || ['temporary', 'rejected', 'canceled'].includes(this.headForm.controls.status.value)))) {
      return false
    }
    return true
  }

  print() {
    this.commonSrv.print(new Set<string>([this.headForm.controls.rno.value]))
  }
}
