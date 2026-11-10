import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormControl, UntypedFormBuilder, UntypedFormControl, UntypedFormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, UploadFilter } from 'ng-zorro-antd/upload';
import { OverdueChargeAgainstDetail, AdvanceFundInfo } from './classes/data-item';
import { format } from 'date-fns';
import { formatDateOnly } from 'src/app/shared/service/date';
import { Guid } from 'guid-typescript';
import { BehaviorSubject, catchError, debounceTime, filter, firstValueFrom, map, Observable, Observer, switchMap } from 'rxjs';
import { CommonService } from 'src/app/shared/service/common.service';
import { FormatService } from 'src/app/shared/service/format.service';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { Approver } from 'src/app/shared/models/assign-step';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { HttpParams } from '@angular/common/http';
import { ERSConstants } from 'src/app/common/constant';
import { AuthService } from 'src/app/shared/service/auth.service';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item';
import { ChargeAgainstTableColumn, AdvanceTableColumn } from './classes/table-column';
@Component({
  standalone: false,
  selector: 'app-rq401',
  templateUrl: './rq401.component.html',
  styleUrls: ['./rq401.component.scss']
})

export class RQ401Component implements OnInit, OnDestroy {
  navigationSubscription;
  chargeAgainstTableColumn = ChargeAgainstTableColumn;
  AdvanceTableColumn = AdvanceTableColumn;

  nzFilterOption = (input, option) => {
    if (option.nzLabel.toLowerCase().indexOf(input.toLowerCase()) >= 0) { return true; }
    let data = this.advanceSceneList.filter(o => o.id == option.nzValue)[0];
    let keyword = data?.keyword;
    if (!!keyword && keyword.toLowerCase().indexOf(input.toLowerCase()) >= 0) {
      return true;
    }
    let senarioname = data?.senarioname;
    if (!!senarioname && senarioname.toLowerCase().indexOf(input.toLowerCase()) >= 0) {
      return true;
    }
    let expname = data?.expname;
    if (!!expname && expname.toLowerCase().indexOf(input.toLowerCase()) >= 0) {
      return true;
    }
    return false;
  }
  screenWidth: any;
  headForm: UntypedFormGroup;
  listForm: UntypedFormGroup;
  companyList = [] as BDcompanyCategory[];
  projectCodeList: any[] = [];
  currList: any[] = [];
  advanceSceneList: any[] = [];
  paymentList: any[] = [];
  curr: string;
  showModal: boolean = false;
  isSaveLoading: boolean = false;
  showChargeAgainst: boolean = false;
  overdueTableColumn = this.chargeAgainstTableColumn;
  listTableColumn = this.AdvanceTableColumn;
  chargeAgainstTableData: OverdueChargeAgainstDetail[] = [];
  listTableData: AdvanceFundInfo[] = [];
  keyId: number = 0;
  isSpinning = false;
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
  showPicList: boolean = false;
  isFirstLoading: boolean = true;
  frameSrc: SafeResourceUrl;
  drawerVisible: boolean = false;
  applicantInfo: any;
  userInfo: any;
  sceneKeyword: string = '';
  userIdList: string[] = [];
  expname: string = '';
  expensecodeList: any[] = [];
  vcfcodeShowGroup: string = '';
  vcfcodeSampleUrl: string = '';
  cuser: string;
  searchChange$ = new BehaviorSubject('');
  isLoading = false;
  employeeInfoList: Approver[] = [];

  isrequirespaperattachment: boolean = false;
  isrequiresattachment: boolean = false;
  isdescriptionnotice: string = '';

  /**
   * 處理搜尋輸入
   */
  onSearch(value: string): void {
    this.searchChange$.next(value);
  }
  selectedArea: string = '';
  taxLossInfo: string = '';
  selectedVatrate: number = 0;
  sceneExtraArr: any[] = [];
  authCashReceiver: boolean = false;
  vcfTipModel: boolean = false;
  selectedCompanySap: string = '';
  applicantCompany: string = '';
  advanceRemindCompany: string = '';
  canSave: boolean = true;
  advanceRemarkText: boolean = true;
  digestTips: string = this.translate.instant('digestLimitedTips');
  unCheckBankCompanyLs: string[] = [];
  isReturned: boolean = false;
  checkPayeePass = true;
  payeeInfo: any;
  payeeCompanyList: any[] = [];

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private authService: AuthService,
    private modal: NzModalService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    public commonSrv: CommonService,
    private formatService: FormatService,
    private router: Router,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
    public domSanitizer: DomSanitizer,
  ) {
    // 取得員工資訊列表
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

    this.navigationSubscription = this.router.events.subscribe((event: any) => {
      if (event instanceof NavigationEnd) {
        this.dataInitial();
      }
    });
  }

  async ngOnInit() {
    this.isSpinning = true;
    this.isFirstLoading = false;
    this.screenWidth = window.innerWidth < 580 ? window.innerWidth * 0.9 + 'px' : '580px';
    this.headForm = this.fb.group({
      applicantEmplid: [{ value: null, disabled: true }],
      applicantName: [{ value: null, disabled: true }],
      dept: [{ value: null, disabled: true }],
      rno: [{ value: null, disabled: true }],
      ext: [null],
      applicationReason: [null],
      projectCode: [null],
      companyCode: [null, [Validators.required]],
      payeeEmplid: [{ value: null, disabled: false }],
      payeeDept: [{ value: null, disabled: true }],
      payeeName: [{ value: null, disabled: true }],
      totalAmt: [{ value: 0, disabled: true }],
      actualAmt: [{ value: 0, disabled: true }],
      totalCost: [{ value: 0, disabled: true }],
      selectedUser: [null],
      curr: [null],
      paymentWay: [null, [Validators.required]],
      status: [{ value: null, disabled: true }],
    });
    this.listForm = this.fb.group({
      id: [this.keyId],
      advanceScene: [null, [Validators.required]],
      scenarioTypeName: [null],
      requiredPaymentDate: [null, [this.dateValidator]],
      digest: [null, [Validators.required]],
      advanceDate: [null, [this.dateMonthValidator]],
      requestPayment: [null, [Validators.required]],
      curr: [null, [Validators.required]],
      appliedAmt: [null, [Validators.required]],
      toLocalAmt: [null],
      exchangeRate: [null],
      remark: [null],
      fileCategory: [null],
      fileRequstTips: [null],
      fileList: [[]],
      disabled: [false],
      senarioid: [null],
      seq: [null]
    });

    this.userInfo = this.commonSrv.getUserInfo;
    // 先設置欄位監聽器，這樣當 getCategoryList 設置 companyCode 時會觸發監聽器載入預支情景列表
    this.columnSubscribe();
    // 載入公司列表，完成後會自動觸發 companyCode.valueChanges 監聽器載入預支情景列表
    this.getCategoryList(this.userInfo.emplid);
    let res = await this.GetAdvanceRemindCompanyInfo();
    this.advanceRemindCompany = res?.body?.data
    let unCheckBankCompany = await this.commonSrv.getNoNeedCheckBankCompany();
    this.unCheckBankCompanyLs = unCheckBankCompany?.body?.data?.split(',') || [];
    this.getApplyCompany(this.userInfo?.emplid);
    if (!this.userInfo) { this.message.error('Can not get user information. Please refresh the page...', { nzDuration: 6000 }); }

    this.getRnoInfo();
    this.authService.CheckPermissionByRole([ERSConstants.AuthRole.CashReceiver]).subscribe(hasPermission => {
      this.authCashReceiver = hasPermission;
    });

    this.getCurrency();
    this.GetExpenseList();
  }
  /**
   * 監聽表單變化
   */
  columnSubscribe() {
    console.log("columnSubscribe()");
    this.headForm.controls.payeeEmplid.valueChanges.subscribe(value => {
      if (!!value && this.headForm.controls.payeeEmplid.enabled && !this.isSpinning && !this.headForm.controls.rno.value) {
        this.commonSrv.getEmployeeInfoById(value).subscribe(res => {
          this.isSpinning = true;
          this.applicantInfo = res;
          this.payeeInfo = res;
          this.commonSrv.getCompanyList(value).toPromise().then(
            (data) => {
              this.payeeCompanyList = data
            });
          this.getEmployeeInfo();
          this.getChargeAgainstTableData();
          if (this.headForm.controls.applicantEmplid.value !== value && this.unCheckBankCompanyLs && this.headForm.controls.companyCode.value && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1) {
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

      if (!!value) {
        if (this.unCheckBankCompanyLs && this.unCheckBankCompanyLs.indexOf(value) === -1 && this.headForm.controls.payeeEmplid.value && this.headForm.controls.applicantEmplid.value && this.headForm.controls.applicantEmplid.value !== this.headForm.controls.payeeEmplid.value) {
          if (!this.payeeInfo?.isaccount) {
            this.checkPayeePass = false;
          } else {
            this.checkPayeePass = true;
          }
          if (!this.checkPayeePass) {
            this.message.error(this.translate.instant('tips.illegal-payee'));
          }
        }
        this.headForm.controls.projectCode.reset();
        // 如果有 companyList，從列表中查找；否則使用已設置的值
        if (this.companyList && this.companyList.length > 0) {
          this.selectedArea = this.companyList.find(x => x.companyCategory === value)?.area || '';
          this.selectedCompanySap = this.companyList.find((o) => o.companyCategory == value)?.companySap || '';
          this.curr = this.companyList.find((o) => o.companyCategory == value)?.baseCurrency || '';
        }
        // 只有在 companyCode 啟用時才載入預支情景列表（避免在組裝資料時觸發）
        if (this.headForm.controls.companyCode.enabled) {
          await this.getAllAdvanceSceneList();
        }
      }
    });
    this.listForm.controls.advanceScene.valueChanges.subscribe(async (value) => {
      if (value != null) {
        let selectedScene = this.advanceSceneList.filter(o => o.id == value)[0];
        if (!selectedScene) {
          this.message.error(this.translate.instant('Invalid data, please contact the administrator.'), { nzDuration: 6000 });
          this.listForm.controls.advanceScene.reset();
        }
        else {
          if (selectedScene.datelevel == "Y") {
            this.listForm.controls.advanceDate.setValidators(this.dateMonthValidator)
            this.listForm.controls.advanceDate.markAsDirty();
          } else {
            this.listForm.controls.advanceDate.setValidators(Validators.required)
            this.listForm.controls.advanceDate.markAsDirty();
          }
          this.listForm.controls.advanceDate.updateValueAndValidity();
          this.expname = selectedScene?.expensecode
            ? '(' + selectedScene.expensecode + ')' + this.commonSrv.getExpenseNameByArea(
              this.selectedArea,
              this.expensecodeList.find(item => item.expcode === selectedScene.expensecode)
            )
            : '';
          this.listForm.controls.scenarioTypeName.setValue(selectedScene?.senarioname);

          const res = await this.getSenarioById(selectedScene.id);//this.sceneList.filter((o) => o.expensecode == value)[0];
          let sceneDataExtra: any = res?.body?.data;
          if (this.sceneExtraArr.filter(x => x.id === sceneDataExtra?.id).length === 0) {
            this.sceneExtraArr.push(sceneDataExtra);
          }
          if (sceneDataExtra) {
            let fileCategoryTips = sceneDataExtra.requiresattachment === true ? (sceneDataExtra.attachmentname?.replace(/\bbpm/gi, '')) : '';
            this.listForm.controls.fileCategory.setValue(fileCategoryTips);
            this.listForm.controls.fileRequstTips.setValue(sceneDataExtra.attachmentnotice);

            this.isdescriptionnotice = sceneDataExtra.descriptionnotice ?? '';
            this.isrequirespaperattachment = sceneDataExtra.requirespaperattachment;
            this.isrequiresattachment = sceneDataExtra.requiresattachment;

          } else {
            this.listForm.controls.fileCategory.reset();
          }
          this.listForm.controls.senarioid.setValue(selectedScene?.id);
        }

      }
      else {
        this.expname = '';
        this.listForm.controls.fileCategory.reset();
        this.listForm.controls.fileRequstTips.reset();
      }
    });
    this.listForm.controls.requiredPaymentDate.valueChanges.subscribe(value => {
      if (value != null && !!this.listForm && !!this.listForm.controls.advanceDate.value) {
        this.listForm.get('advanceDate')!.markAsDirty();
        this.listForm.get('advanceDate')!.updateValueAndValidity();
      }
    });
  }
  /**
   * Component 銷毀時取消訂閱
   */
  ngOnDestroy() {
    if (this.navigationSubscription) {
      this.navigationSubscription.unsubscribe();
    }
  }
  /**
   * 重置並初始化組件資料
   */
  dataInitial(): void {
    if (!this.isFirstLoading) {
      this.companyList = [];
      this.projectCodeList = [];
      this.currList = [];
      this.paymentList = [];
      this.curr = null;
      this.listTableData = [];
      this.keyId = 0;
      this.isSpinning = false;
      this.exchangeRate = 1;
      this.attachmentList = [];
      this.checked = false;
      this.indeterminate = false;
      this.listOfCurrentPageData = [];
      this.setOfCheckedId = new Set<number>();
      this.ngOnInit();
    }
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-past-date'),
      overrange: this.translate.instant('can-not-later-a-month'),
      early: this.translate.instant('tips.cannot-earlier-than-payment')
    }
  };
  /**
   * 表單驗證日期規則
   */
  dateValidator = (control: FormControl): { [s: string]: boolean } => {
    if (!!control.value) {
      if (control.value < (new Date()).setHours(0, 0, 0, 0)) {
        return { date: true, error: true };
      }
      if (!!this.listForm.controls.advanceDate.value) { this.listForm.controls.advanceDate!.updateValueAndValidity(); }
    }
    else { return { error: true, required: true }; }
  };

  /**
   * 表單驗證月份規則
   */
  dateMonthValidator = (control: UntypedFormControl): { [s: string]: boolean } => {
    let requiredPaymentDate;
    if (this.listForm != null && this.listForm.controls.requiredPaymentDate.value != null) {
      requiredPaymentDate = new Date(this.listForm.controls.requiredPaymentDate.value);
    }
    if (!control.value) {
      return { error: true, required: true };
    }
    else if (new Date(control.value).setHours(0, 0, 0, 0) < (new Date()).setHours(0, 0, 0, 0)) {
      return { date: true, error: true };
    }
    else if (!!requiredPaymentDate && (new Date(control.value).setHours(0, 0, 0, 0) < new Date(requiredPaymentDate).setHours(0, 0, 0, 0))) {
      return { early: true, error: true };
    }
    else if (!!requiredPaymentDate && (new Date(control.value).setHours(0, 0, 0, 0) > new Date(requiredPaymentDate.setMonth((requiredPaymentDate).getMonth() + 1)).setHours(0, 0, 0, 0))) {
      return { overrange: true, error: true };
    }
  };
  /**
   * 解析路由參數並載入單據資訊
   */
  getRnoInfo() {
    this.actRoute.queryParams.subscribe((res) => {
      if (res && res.data && JSON.parse(res.data)) {
        let data = JSON.parse(res.data);
        if (!!data.rno) {
          let rno: string = this.crypto.decrypt(data.rno);
          this.headForm.controls.rno.setValue(rno);
          // 获取单据信息
          this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetFormData, { rno: rno }).subscribe(res => {
            if (res != null && res.status === 200 && !!res.body) {
              if (res.body.status == 1) {
                this.isSpinning = true;
                this.assembleFromData(res.body.data);
                this.isSpinning = false;
              }
              else { this.message.error(res.body.message, { nzDuration: 6000 }); }
            }
            else { this.message.error(res.message ?? this.translate.instant('server-error'), { nzDuration: 6000 }); }
          });
        }
      }
      else {
        // 如果沒有 rno，columnSubscribe 已經在 ngOnInit 中設置，這裡不需要重複設置
        //预设收款人为申请人工号
        console.log("getRnoInfo()，没有 rno")
        this.headForm.controls.payeeDept.setValue(this.userInfo?.deptid);
        let defaultUser: Approver = { emplid: this.userInfo?.emplid, name: this.userInfo?.cname, nameA: this.userInfo?.ename, display: this.userInfo?.ename };
        this.employeeInfoList.push(defaultUser);
        this.headForm.controls.selectedUser.setValue(this.employeeInfoList[0]);
        this.headForm.controls.ext.setValue(this.userInfo?.phone);
      }
    });
  }
  /**
   * 根據後端回傳組裝表頭、明細、附件等資料到表單
   */
  async assembleFromData(value): Promise<void> {
    console.log("assembleFromData(value)")
    let headData = value.head;
    let listData = value.detail;
    let attachmentList = value.file;
    let summaryAtmData = value.amount;
    if (headData != null) {
      if (!['temporary', 'rejected', 'canceled'].includes(headData.status)) {
        this.canSave = false;
      }
      if (headData.status == 'returned') {
        this.isReturned = true;
        this.headForm.get('ext').disable();
        this.headForm.controls.status.setValue(headData.status);
      }
      this.applicantInfo = { company: headData.company, emplid: headData.cuser, deptid: headData.deptid, cname: headData.cname, phone: headData.ext, curr: headData.currency, costdeptid: headData.costdeptid, isaccount: true };
      this.cuser = headData.cuser;
      this.getChargeAgainstTableData();
      this.headForm.controls.payeeEmplid.setValue(headData.payeeId);
      await this.commonSrv.getCompanyList(value).toPromise().then(
        (data) => {
          this.payeeCompanyList = data
        });
      this.headForm.controls.payeeName.setValue(headData.payeename);
      this.headForm.controls.payeeDept.setValue(headData.payeedeptid);
      this.headForm.controls.companyCode.setValue(headData.company);
      this.headForm.controls.applicantEmplid.setValue(headData.cuser);
      this.headForm.controls.applicantName.setValue(headData.cname);
      this.headForm.controls.dept.setValue(headData.deptid);
      this.headForm.controls.ext.setValue(headData.ext);
      this.headForm.controls.curr.setValue(headData.currency);
      this.headForm.controls.paymentWay.setValue(headData.paymentway);
      this.headForm.controls.applicationReason.setValue(headData?.applicationReason ?? '');
      this.curr = headData.currency;
      this.selectedCompanySap = headData?.companysap;
      this.headForm.controls.payeeEmplid.setValue(headData.payeeId);
      let defaultUser: Approver = { emplid: headData.payeeId, name: headData.payeename, nameA: headData.payeename, display: headData.payeename };
      this.employeeInfoList.push(defaultUser);
      this.headForm.controls.selectedUser.setValue(this.employeeInfoList[0]);

      if (headData.projectcode != null) {
        this.projectCodeList.push(headData.projectcode);
        this.headForm.controls.projectCode.setValue(headData.projectcode);
      }
      // 檢查公司別是否為 MX
      this.checkCompanyWMX(headData.company);
    }
    if (summaryAtmData != null) {
      this.headForm.controls.totalCost.setValue(summaryAtmData.amount);
    }

    if (listData != null) {
      // 先取得所有情境的額外資料（包含 accountcode）
      const senarioIds = [...new Set(listData.map(o => o.senarioid).filter(id => !!id))];
      for (const senarioId of senarioIds) {
        const res = await this.getSenarioById(String(senarioId));
        const sceneDataExtra: any = res?.body?.data;
        if (sceneDataExtra && this.sceneExtraArr.filter(x => x.id === sceneDataExtra.id).length === 0) {
          this.sceneExtraArr.push(sceneDataExtra);
        }
      }
      listData.map(o => {
        let fileList = o.fileList.sort((a, b) => b.item - a.item).map(f => {
          return {
            id: f.seq,
            uid: Guid.create().toString(),
            name: f.filename,
            status: 'done',
            url: this.commonSrv.changeDomain(f.url),
            type: f.filetype,
            category: f.category,
            source: '', //TODO:获取标记
            originFileObj: null,
          }
        });

        // 從 sceneExtraArr 取得對應的 accountcode 和 accountname
        const sceneExtra = this.sceneExtraArr.find(x => x.id === o.senarioid);

        this.listTableData.push({
          seq: o.seq,
          id: o.seq,
          scenarioTypeName: o.senarioname,
          advanceScene: o.senarioid,
          requiredPaymentDate: formatDateOnly(o.rdate),
          digest: o.summary,
          advanceDate: format(new Date(o.revsdate), 'yyyy/MM/dd'),
          requestPaymentName: o.payname,
          requestPayment: o.paytyp,
          curr: o.currency,
          appliedAmt: o.amount1,
          toLocalAmt: this.selectedArea === 'TW' ? Math.round(Number(o.baseamt)) : o.baseamt,
          exchangeRate: o.rate,
          remark: o.remarks,
          fileCategory: o.fileList.length > 0 ? o.fileList[0].category : null,
          fileList: fileList,
          disabled: false,
          senarioid: o.senarioid,
          acctcode: o.acctcode || sceneExtra?.accountcode,
          acctname: o.acctname || sceneExtra?.accountname,
        });
      });
      // 组装文件
      attachmentList.map(o => {
        this.attachmentList.push({
          uid: o.item.toString(),
          name: o.filename,
          status: 'done',
          url: this.commonSrv.changeDomain(o.url),
          type: o.filetype,
        });
      });
      this.keyId = this.listTableData.sort((a, b) => b.id - a.id)[0].id;
      // 重新編排 seq 順序並同步檔案
      let totalFileList: any[] = [];
      this.listTableData.forEach(detail => {
        totalFileList = totalFileList.concat(detail.fileList || []);
      });
      this.commonSrv.reorderSeq('seq', this.listTableData, totalFileList);
      if (this.listTableData.length > 0) {
        this.headForm.controls.applicantEmplid.disable({ emitEvent: false });
        this.headForm.controls.selectedUser.disable({ emitEvent: false });
        this.headForm.controls.companyCode.disable({ emitEvent: false });
      }
      this.listTableData = this.listTableData.sort((a, b) => a.id - b.id);
      this.listTableData = [...this.listTableData];
      this.attachmentList = [...this.attachmentList];
    }
    this.listTableData.map(f => {
      f.fileList.map(async o => { o.originFileObj = await this.commonSrv.getFileData(o.url, o.name, o.type); })
    });
    this.attachmentList.map(async o => {
      o.originFileObj = await this.commonSrv.getFileData(o.url, o.name, o.type);
    });
    //加载完表单栏位内容后再打开栏位监听，以免原有的值被监听栏位逻辑覆盖
    this.columnSubscribe();
    //这里为了触发获取公司别、报销情境列表
    // 先載入公司列表，完成後再載入預支情景列表
    // 確保在 companyCode 設置完成後再載入預支情景列表
    this.getCategoryList(headData.cuser, () => {
      // 在 companyList 載入完成後，確保 companyCode 有值，再載入預支情景列表
      const currentCompanyCode = this.headForm.controls.companyCode.value;
      if (currentCompanyCode) {
        this.getAllAdvanceSceneList(this.listTableData.length > 0 ? this.listTableData[0].scenarioTypeName : null);
      }
    });
  }
  /**
   * 取得可沖帳項目資料
   */
  getChargeAgainstTableData() {
    this.isSpinning = true;
    this.Service.Post(URLConst.GetChargeAgainstData + `/${this.applicantInfo.emplid}`, null).subscribe((res) => {
      this.chargeAgainstTableData = [];
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          res.body.data?.map(o => {
            this.chargeAgainstTableData.push({
              companyCode: o.company,
              applicantName: o.username,
              applicantId: o.user,
              payeeName: o.payee,
              payeeId: o.payeeuser,
              advanceFundRno: o.rno,
              digest: o.remark,
              appliedAmt: o.amount,
              notChargeAgainstAmt: o.actamt,
              openDays: o.opendays,//Math.ceil((Number(new Date()) - Number(new Date(o.cdate))) / (1000 * 3600 * 24)),
              delayTimes: o.delay,
            });
          });
          if (this.chargeAgainstTableData.length > 0) {
            this.chargeAgainstTableData = [...this.chargeAgainstTableData];
            if (!this.headForm.controls.rno.value && this.advanceRemindCompany.indexOf(this.headForm.controls.companyCode.value) !== -1)
              this.showChargeAgainst = true
          };
        }
        else { this.message.error(res.body.message, { nzDuration: 6000 }); }
      }
      else { this.message.error(res.message ?? this.translate.instant('server-error'), { nzDuration: 6000 }); }
      this.isSpinning = false;
    });
  }
  /**
   * 顯示沖帳彈窗（有資料時）
   */
  showChargeAgainstModal() {
    if (!this.applicantInfo.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), { nzDuration: 6000 });
      return;
    }
    if (this.chargeAgainstTableData.length > 0) this.showChargeAgainst = true;
    else this.message.info(this.translate.instant('no-charge-against-data'));
  }
  /**
   * 取得所有預付情境清單
   */
  getAllAdvanceSceneList(name: string = null) {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioByExpenseCode,
      { Companycategory: this.headForm.controls.companyCode.value, Category: "advance", Keyword: this.listForm.controls.advanceScene.value ? this.listForm.controls.advanceScene.value : '' }
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.advanceSceneList = res.body.data;
          this.advanceSceneList = this.advanceSceneList.sort((a, b) => a.expensecode.localeCompare(b.expensecode));

          if (name !== null) {
            this.getexpname(name);
          }
        }
        else { this.message.error(res.body.message, { nzDuration: 6000 }); }
      }
      else { this.message.error(res.message ?? this.translate.instant('server-error'), { nzDuration: 6000 }); }
    });
  }
  /**
   * 根據輸入取得預付情境候選清單
   */
  getAdvanceSceneList(value) {
    if (value.length > 0) {
      this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetAdvanceSceneList, { input: value, company: this.headForm.controls.companyCode.value }).subscribe((res) => {
        if (res && res.status === 200 && !!res.body) {
          if (res.body.status == 1) {
            this.advanceSceneList = res.body.data;
            this.advanceSceneList = this.advanceSceneList.sort((a, b) => a.expensecode.localeCompare(b.expensecode));
            if (!this.showModal) { this.listForm.controls.advanceScene.setValue(this.advanceSceneList[0].id); }
          }
          else { this.message.error(res.body.message, { nzDuration: 6000 }); }
        }
        else { this.message.error(res.message ?? this.translate.instant('server-error'), { nzDuration: 6000 }); }
      });
    }
  }
  /**
   * 預覽檔案（圖片、PDF 或下載其他類型）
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
    }
    else {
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
        const filterFiles = fileList.filter(w =>
          ~['image/jpeg'].indexOf(w.type) ||
          ~['image/png'].indexOf(w.type) ||
          ~['image/bmp'].indexOf(w.type) ||
          ~['application/pdf'].indexOf(w.type));
        if (filterFiles.length !== fileList.length) {
          this.message.error(this.translate.instant('file-format-erro-inv'), { nzDuration: 6000 });
          return filterFiles;
        }
        return fileList;
      }
    }
  ];
  /**
   * 取得收款人/申請人資訊並填入表單
   */
  getEmployeeInfo() {
    console.log("getEmployeeInfo()");
    if (!this.applicantInfo) {
      this.applicantInfo = this.userInfo;
    }
    this.userIdList = this.commonSrv.getUserInfo?.proxylist ?? [];
    if (this.userIdList.indexOf(this.applicantInfo.emplid) == -1) { this.userIdList.push(this.applicantInfo.emplid); }
    if (!this.headForm.controls.rno.value) {
      this.headForm.controls.applicantEmplid.setValue(this.userInfo?.emplid); //申请人
      this.headForm.controls.applicantName.setValue(this.userInfo?.cname); //申请人姓名
      this.headForm.controls.dept.setValue(this.userInfo?.deptid); //申请人部门
    }

    this.headForm.controls.payeeName.setValue(this.applicantInfo?.cname);
    this.headForm.controls.payeeDept.setValue(this.applicantInfo?.deptid);

    if (!this.applicantInfo.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), { nzDuration: 6000 });
      this.isSpinning = false;
      return;
    }
  }
  /**
   * 根據公司與輸入取得專案代碼候選清單
   */
  getProjectCode(value) {
    if (!this.headForm.controls.companyCode.value) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }
    if (value.length > 0) {
      const params = {
        code: value,
        company: this.headForm.controls.companyCode.value
      };
      this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetProjectCode, params).subscribe((res) => {
        if (res && res.status === 200) {
          this.projectCodeList = res.body.map(item => `${item.code}-${item.description}`);
        }
        else {
          this.message.error(res.message, { nzDuration: 6000 });
        }
      });
    }
    else
      this.projectCodeList = [];
  }
  /**
   * 取得幣別清單
   */
  getCurrency() {
    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCurrencyList, null).subscribe((res) => {
      if (res && res.status === 200) {
        this.currList = res.body.map(item => item.currency);
      }
      else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }

  /**
   * 檢視指定明細的檔案清單
   */
  checkFileDetail(id: number): void {
    if (this.listTableData.filter(o => o.id == id).length > 0) {
      this.fileList = this.listTableData.filter(o => o.id == id)[0].fileList;
    }
  }
  /**
   * 新增明細項目
   */
  addItem(): void {
    this.addloading = true;
    if (!this.applicantInfo.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), { nzDuration: 6000 });
      this.addloading = false;
      return;
    }
    if (this.chargeAgainstTableData.length > 0) {
      this.message.error(this.translate.instant('exist-not-charge-against-data'), { nzDuration: 6000 });
      this.addloading = false;
      return;
    }
    if (this.listTableData.length > 0) {
      this.message.error(this.translate.instant('can-add-only-one-item'), { nzDuration: 6000 });
      this.addloading = false;
      return;
    }
    this.keyId++;
    this.expname = '';
    this.listForm.reset({
      disabled: false,
      id: this.keyId,
      curr: this.curr,
      fileList: [],
      requestPayment: this.headForm.controls.paymentWay.value || 'T'
    });
    this.fileList = [];
    this.showModal = true;
    console.log("addItem this.curr", this.curr);
  }
  /**
   * 編輯明細行
   */
  editRow(id: number): void {
    this.editloading = true;
    let rowFormData = this.listTableData.filter(d => d.id == id)[0];
    this.listForm.reset(rowFormData);
    this.fileList = rowFormData.fileList;
    this.showModal = true;
  }
  /**
   * 刪除明細行（支援單筆或多選刪除）
   */
  deleteRow(id: number = -1): void {
    this.deleteloading = true;
    if (id == -1) {   //多选操作
      this.listTableData = this.listTableData.filter(d => !this.setOfCheckedId.has(d.id));
      this.setOfCheckedId.clear();
    }
    else {
      this.listTableData = this.listTableData.filter(d => d.id != id);
      this.setOfCheckedId.delete(id);
    }
    // 重新編排 seq 順序並同步檔案
    let totalFileList: any[] = [];
    this.listTableData.forEach(detail => {
      totalFileList = totalFileList.concat(detail.fileList || []);
    });
    this.commonSrv.reorderSeq('seq', this.listTableData, totalFileList);
    if (this.listTableData.length > 0) {
      this.headForm.controls.applicantEmplid.disable({ emitEvent: false });
      this.headForm.controls.companyCode.disable({ emitEvent: false });
    } else {
      this.headForm.controls.applicantEmplid.enable({ emitEvent: false });
      this.headForm.controls.companyCode.enable({ emitEvent: false });
    }

    this.defaultUpload();
    this.deleteloading = false;
  }
  /**
   * 點擊對話框確定加入明細
   */
  handleOk(): void {
    this.isSpinning = true;
    this.isSaveLoading = true;
    // 新增校验：WTX公司+现金+金额>100禁止新增
    const company = this.headForm?.controls?.companyCode?.value;
    const payWay = this.headForm?.controls?.paymentWay?.value;
    const validamount = this.listForm.controls.appliedAmt?.value;
    const exchangeRate = this.exchangeRate || 1;
    const validbaseAmt = validamount * exchangeRate;
    if (company === 'WTX' && payWay === '8' && validbaseAmt > 100) {
      this.message.error(this.translate.instant('WTX-cash-payment-limit'), { nzDuration: 6000 });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    Object.keys(this.listForm.controls).forEach(key => {
      if (this.listForm.controls[key].invalid) {
      }
    });
    if (!this.listForm.valid) {
      Object.values(this.listForm.controls).forEach(control => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('fill-in-form'), { nzDuration: 6000 });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    let amount = this.listForm.controls.appliedAmt.value;
    if (amount == 0) {
      this.message.error(this.translate.instant('amount-zero-error'), { nzDuration: 6000 });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    console.log("handleOk this.curr", this.curr);

    this.exchangeRate = 1;
    if (this.curr != this.listForm.controls.curr.value) {
      this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetExchangeRate, { ccurfrom: this.listForm.controls.curr.value, ccurto: this.curr }).subscribe((res) => {
        if (res && res.status === 200) {
          this.exchangeRate = res.body;
          this.setListTableData();
        } else {
          this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'), { nzDuration: 6000 });
          this.exchangeRate = 0;
        }
      });
    }
    else this.setListTableData();
  }
  /**
   * 將新增/編輯的明細寫入列表並更新總計
   */
  setListTableData(): void {
    let amount = this.listForm.controls.appliedAmt.value;
    this.listForm.controls.exchangeRate.setValue(this.exchangeRate);
    const toLocalRaw = amount * this.exchangeRate;
    // TW 地區：折算本位幣四捨五入到整數；非 TW 保留兩位小數
    const toLocalAmtValue = this.selectedArea === 'TW'
      ? Math.round(toLocalRaw)
      : Number(toLocalRaw.toFixed(2));
    this.listForm.controls.toLocalAmt.setValue(toLocalAmtValue);

    let requiredPaymentDateType = typeof this.listForm.controls.requiredPaymentDate.value;    //转换日期格式
    let advanceDateType = typeof this.listForm.controls.advanceDate.value;
    if (this.listForm.controls.requiredPaymentDate.value != null && requiredPaymentDateType != "string") {
      let requiredPaymentDate = this.listForm.controls.requiredPaymentDate.value == null ? null : format(this.listForm.controls.requiredPaymentDate.value, 'yyyy/MM/dd');
      this.listForm.controls.requiredPaymentDate.setValue(requiredPaymentDate);
    }
    if (this.listForm.controls.advanceDate.value != null && advanceDateType != "string") {
      let advanceDate = this.listForm.controls.advanceDate.value == null ? null : format(this.listForm.controls.advanceDate.value, 'yyyy/MM/dd');
      this.listForm.controls.advanceDate.setValue(advanceDate);
    }
    let rowId = this.listForm.controls.id.value;
    const existingItem = this.listTableData.find(o => o.id === rowId);
    this.listTableData = this.listTableData.filter(o => o.id != rowId);
    let formData = this.listForm.getRawValue();
    // 新增設置 seq；編輯，保留原有 seq
    if (!existingItem) {
      // 新增
      formData['seq'] = this.listTableData.length + 1;
    } else {
      // 編輯
      formData['seq'] = existingItem.seq || this.listTableData.length + 1;
    }
    formData.scenarioTypeName = this.advanceSceneList.filter(t => t.id == formData.advanceScene).map(t => t.senarioname)[0];
    formData.requestPaymentName = this.paymentList.filter(t => t.value == formData.requestPayment).map(t => this.commonSrv.getLocalizedName(t.name, t.nameZhcn, t.nameZhtw, t.nameEs, t.nameVn, t.nameCz))[0];
    formData.senarioid = this.listForm.controls.senarioid.value;

    // 從 sceneExtraArr 取得 accountcode 和 accountname（如果表單中沒有）
    if (!formData.acctcode || !formData.acctname) {
      const sceneExtra = this.sceneExtraArr.find(x => x.id === formData.advanceScene);
      if (sceneExtra) {
        formData.acctcode = formData.acctcode || sceneExtra.accountcode;
        formData.acctname = formData.acctname || sceneExtra.accountname;
      }
    }

    this.listTableData.push(formData);

    let total = 0;   // 计算费用总计
    this.listTableData.map(item => total += Number(item.toLocalAmt));

    // 如果當前地區是 TW 把金額做整數處理
    if (this.selectedArea === ERSConstants.Area.TW) {
      total = Math.round(total);
    }
    this.headForm.controls.totalCost.setValue(total);

    this.listTableData = this.listTableData.sort((a, b) => a.id - b.id);
    this.listTableData = [...this.listTableData];   // 刷新表格
    if (this.listTableData.length > 0) {
      {
        this.headForm.controls.applicantEmplid.disable({ emitEvent: false });
        this.headForm.controls.companyCode.disable({ emitEvent: false });
      }
    } else {
      this.headForm.controls.applicantEmplid.enable({ emitEvent: false });
      this.headForm.controls.companyCode.enable({ emitEvent: false });
    }

    this.showModal = false;
    this.isSaveLoading = false;
    this.addloading = false;
    this.editloading = false;
    this.isSpinning = false;

    console.log("this.headForm.controls.totalCost.value:" + this.headForm.controls.totalCost.value);
    console.log("setListTableData this.curr", this.curr);
  }
  /**
   * 關閉新增/編輯對話框
   */
  handleCancel(): void {
    this.showModal = false;
    this.addloading = false;
    this.editloading = false;
  }

  ////////带选择框表
  checked = false;
  addloading = false;
  editloading = false;
  deleteloading = false;
  indeterminate = false;
  listOfCurrentPageData: AdvanceFundInfo[] = [];
  setOfCheckedId = new Set<number>();
  /**
   * 更新選取集合（勾選/取消勾選單一項）
   */
  updateCheckedSet(id: number, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(id);
    } else {
      this.setOfCheckedId.delete(id);
    }
  }
  /**
   * 當分頁資料改變時更新當前頁列表並重算勾選狀態
   */
  onCurrentPageDataChange(listOfCurrentPageData: AdvanceFundInfo[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }
  /**
   * 根據當前頁資料重算全選/半選狀態
   */
  refreshCheckedStatus(): void {
    const listOfEnabledData = this.listOfCurrentPageData.filter(({ disabled }) => !disabled);
    this.checked = listOfEnabledData.every(({ id }) => this.setOfCheckedId.has(id));
    this.indeterminate = listOfEnabledData.some(({ id }) => this.setOfCheckedId.has(id)) && !this.checked;
  }
  /**
   * 處理單筆項目勾選事件
   */
  onItemChecked(id: number, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
  }
  /**
   * 處理全選/反選事件
   */
  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData.filter(({ disabled }) => !disabled).forEach(({ id }) => this.updateCheckedSet(id, checked));
    this.refreshCheckedStatus();
  }
  /**
   * 上傳前檢查（過濾重複或格式）
   */
  beforeUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      let uploadedFile;
      if (this.showModal) uploadedFile = this.fileList.filter(o => o.originFileObj.name == file.name);
      else uploadedFile = this.attachmentList.filter(o => o.originFileObj.name == file.name);
      let upload = uploadedFile.length == 0;
      if (!upload) this.message.error(this.commonSrv.FormatString(this.translate.instant('has-been-uploaded-that'), uploadedFile[0].originFileObj.name, uploadedFile[0].name), { nzDuration: 6000 });
      observer.next(upload);
      observer.complete();
    });
  };
  /**
   * 移除上傳檔案時的處理
   */
  removeFile = (file: NzUploadFile) => {
    return new Observable((observer: Observer<boolean>) => {
      this.listForm.controls.fileList.setValue(this.fileList);
      observer.next(true);
      observer.complete();
    });
  }
  /**
   * 處理上傳列表變化（標記狀態、分派屬性）
   */
  handleChange(info: NzUploadChangeParam): void {
    let fileList = [...info.fileList];
    fileList = fileList.map(file => {
      file.status = "done";
      file.url = !file.url ? '...' : file.url;
      if (this.showModal) {
        file.id = this.listForm.controls.id.value;
        file.source = 'upload';
        file.category = this.listForm.controls.fileCategory.value;
      }
      return file;
    });
    if (this.showModal) {
      this.fileList = fileList;
      this.listForm.controls.fileList.setValue(this.fileList);
    }
    else this.attachmentList = fileList;
  }
  /**
   * 提交前參數檢查（檢查帳戶、表頭有效性及明細存在性）
   */
  checkParam(sendType: string): boolean {
    if (!this.applicantInfo.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'), { nzDuration: 6000 });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    if (this.chargeAgainstTableData.length > 0) {
      this.message.error(this.translate.instant('exist-not-charge-against-data'), { nzDuration: 6000 });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    if (!this.headForm.valid) {
      Object.values(this.headForm.controls).forEach(control => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('fill-in-form'), { nzDuration: 6000 });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    if (this.listTableData.length == 0) {
      this.message.error(this.translate.instant('fill-in-detail'), { nzDuration: 6000 });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }

    if (!this.attachmentList.length && this.isrequiresattachment && sendType == "submit") {
      this.isSaveLoading = false;
      this.isSpinning = false;
      this.message.error(this.translate.instant('upload-attachment-required'));
      return false;
    }

    return true;
  }
  /**
   * 提交或儲存前的最終檢查與提示處理
   */
  commit(sendType: string): void {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.checkParam(sendType)) return;

    if (!this.checkPayeePass) {
      this.message.error(this.translate.instant('tips.illegal-payee'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    this.Service.Post(URLConst.ChangePayeeTips + `?amount=${this.headForm.controls.totalCost.value}&company=${this.headForm.controls.companyCode.value}`, null).subscribe((res) => {
      if (res && res.status === 200 && !!res.body && !!res.body.data) {
        if (res.body.data.ischange && res.body.data.changeid != this.headForm.controls.payeeEmplid.value) {
          let tips = res.body.message
          this.modal.success({
            nzTitle: this.translate.instant('submit-successfully'),
            nzContent: `<p>${tips}</p>`,
            nzOnOk: () => this.sendForm(sendType, true, { payeeEmplid: res.body.data.changeid, payeeName: res.body.data.changename }),
            nzOnCancel: () => { this.isSpinning = false; this.isSaveLoading = false; }
          });
        }
        else {
          this.sendForm(sendType, res.body.data.ischange)
        };
      }
      else if (res.status !== 200) {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }
  /**
   * 關閉 vcf 提示視窗並恢復按鈕狀態
   */
  handleVcfTipClose() {
    this.isSaveLoading = false;
    this.isSpinning = false;
    this.vcfTipModel = false;
  }
  /**
   * 儲存或提交表單（含錯誤處理與 vcf 檢查）
   */
  async sendForm(sendType: string, isChange: boolean, payeeInfo: any = null): Promise<void> {
    let formData = this.SetParam();
    if (sendType == 'save') {  //暫存表單
      this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SaveRq401, formData).subscribe((res) => {
        if (res && res.status === 200 && res.body.status === 1) {
          this.message.success(this.translate.instant('save-successfully') + `Request NO: ${res.body.data.rno}`);
          this.headForm.controls.rno.setValue(res.body.data.rno);
          if (!this.cuser) { this.cuser = this.userInfo?.emplid; }
        }
        else this.message.error(this.translate.instant('save-failed') + (res.status === 200 ? res.body.message : this.translate.instant('server-error')), { nzDuration: 6000 });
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
    else if (sendType == 'submit') {   // 提交表單
      // 先校验判断是否是WTX（此公司的vendercode从vcf抓取），判断收款人是否存在vcfcode
      const isValid = await this.checkVcfcodeSubmit();
      if (!isValid) {
        this.isSaveLoading = false;
        this.vcfTipModel = true;
        return;
      }
      //检查当前收款人变更时是否有当前公司别权限
      if (this.headForm.controls.payeeEmplid.value !== this.headForm.controls.applicantEmplid.value) {
        let mapCompany = this.payeeCompanyList.find(x => x.companyCategory === this.headForm.controls.companyCode.value);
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

      this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SubmitRq401, formData).subscribe((res) => {
        if (res && res.status === 200 && res.body.status === 1) {
          let tips = res.body.message;
          this.modal.success({
            nzTitle: this.translate.instant('submit-successfully'),
            nzContent: `<p>Request NO: ${res.body.data.rno}</p>`,
            nzOkText: this.translate.instant('createNew'),
            nzClosable: false,
            nzOnOk: () => this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
              this.router.navigate(['/ers/rq401']);
            })   // reset form data
          });
        }
        else
          this.message.error(this.translate.instant('submit-failed') + (res.status === 200 ? res.body.message : this.translate.instant('server-error')), { nzDuration: 6000 });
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
   * 將表單資料組裝成 FormData 並包含檔案
   */
  SetParam(): FormData {
    const formData = new FormData();
    let rno = this.headForm.controls.rno.value
    const payeeId = this.headForm.controls.payeeEmplid.value;
    const payeename = this.headForm.controls.payeeName.value;
    let headData = {
      rno: rno,
      cuser: this.headForm.controls.applicantEmplid.value,
      cname: this.headForm.controls.applicantName.value,
      deptid: this.headForm.controls.dept.value,
      ext: this.headForm.controls.ext.value,
      company: this.headForm.controls.companyCode.value,
      projectcode: this.headForm.controls.projectCode.value,
      applicationReason: this.headForm.controls.applicationReason.value,
      payeeId: payeeId,
      payeename: payeename,
      currency: this.curr,
      companySap: this.selectedCompanySap,
      paymentway: this.headForm.controls.paymentWay.value,
      status: this.headForm.controls.status.value,
    }
    formData.append('head', JSON.stringify(headData));

    let fileList = [];
    let listData = this.listTableData.map(o => {
      fileList = fileList.concat(o.fileList);
      let sceneData = this.advanceSceneList.filter(i => i.id == o.advanceScene)[0];
      let sceneExtra = this.sceneExtraArr.filter(i => i.id == sceneData?.id)[0];
      const expenseItem = this.expensecodeList.find(item => item.expcode === sceneData?.expensecode);
      return {
        rno: rno,
        seq: o.seq,
        expname: this.commonSrv.getExpenseNameByArea(this.selectedArea, expenseItem),
        expcode: sceneData?.expensecode,
        senarioname: sceneData?.senarioname,
        rdate: o.requiredPaymentDate,
        summary: o.digest,
        revsdate: o.advanceDate,
        payname: o.requestPaymentName,
        paytyp: this.headForm.controls.paymentWay.value,
        currency: o.curr,
        amount1: Number(o.appliedAmt),
        baseamt: this.formatService.roundMoneyByCurrency(Number(o.toLocalAmt), this.curr),
        rate: o.exchangeRate,
        remarks: o.remark,
        basecurr: this.curr,
        deptid: this.headForm.controls.dept.value,
        payeedeptid: this.headForm.controls.payeeDept.value,
        acctcode: o.acctcode || sceneExtra?.accountcode,
        acctname: o.acctname || sceneExtra?.accountname,
        senarioid: o.senarioid,
        projectcode: this.headForm.controls.projectCode.value,
        payeeid: payeeId,
        payeename: payeename,
      }
    });
    formData.append('detail', JSON.stringify(listData))

    let indx = 0;
    let detailFileData = fileList.map(o => {
      return {
        rno: rno,
        seq: o.seq,
        item: indx++,
        category: o.category,
        filetype: o.type,
        filename: o.name,
        ishead: "N",
        status: 'F',
        key: o.uid,
      }
    });
    indx = 0;
    let attachmentData = this.attachmentList.map(o => {
      return {
        rno: rno,
        seq: 0,
        item: indx++,
        category: null,
        filetype: o.type,
        filename: o.name,
        ishead: "Y",
        status: 'F',
        key: o.uid,
      }
    });
    formData.append('file', JSON.stringify(detailFileData.concat(attachmentData)))

    let total = 0;   // 计算费用总计
    this.listTableData.map(item => total += Number(item.toLocalAmt));
    this.headForm.controls.totalCost.setValue(total);

    let amountData = {
      rno: rno,
      currency: this.curr,
      amount: this.formatService.roundMoneyByCurrency(Number(this.headForm.controls.totalCost.value), this.curr),
      actamt: this.formatService.roundMoneyByCurrency(Number(this.headForm.controls.totalCost.value), this.curr),
    }
    formData.append('amount', JSON.stringify(amountData));

    console.log('amount:', JSON.stringify(amountData));

    fileList.forEach((file: any) => {
      formData.append(file.uid, file.originFileObj);
    });
    this.attachmentList.forEach((file: any) => {
      formData.append(file.uid, file.originFileObj);
    });
    return formData;
  }
  /**
   * 比對 select 的物件相等邏輯
   */
  compareFn = (o1: Approver, o2: Approver): boolean => o1 && o2 && o1.emplid === o2.emplid && o1.name === o2.name && o1.nameA === o2.nameA && o1.display === o2.display;
  /**
   * 選擇使用者後的處理（設置 payeeEmplid）
   */
  selectedUser(event: any) {
    this.isSpinning = false;
    this.headForm.controls.payeeEmplid.setValue(event?.emplid);
    this.headForm.controls.payeeName.setValue(event?.name);
  }
  /**
   * 非同步取得成本部門 ID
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
   * 根據使用者取得公司別與相關參數（area、vatrate 等）
   */
  getCategoryList(userId: string, callback?: () => void) {
    this.selectedArea = '';
    this.selectedVatrate = 0;
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryCategoryListByUserId, { userId: userId }).subscribe((res) => {
        this.companyList = [] as BDcompanyCategory[];
        if (res && res.status === 200 && res.body != null) {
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
            if (this.companyList[0].primary) {
              console.log("this.applicantInfo.company: " + this.applicantInfo?.company);

              const matchedCompany = this.companyList.find(
                c => c.companyCategory === this.applicantInfo?.company
              );
              if (matchedCompany) {
                console.log("matchedCompany.baseCurrency:" + matchedCompany.baseCurrency);

                this.headForm.controls.companyCode.setValue(this.applicantInfo.company);
                this.curr = matchedCompany.baseCurrency;
                this.selectedArea = matchedCompany.area;
                this.selectedVatrate = matchedCompany.vatrate;
                this.selectedCompanySap = matchedCompany.companySap;

              } else {
                console.log("this.companyList[0].baseCurrency:" + this.companyList[0].baseCurrency);

                this.headForm.controls.companyCode.setValue(this.companyList[0].companyCategory);
                this.curr = this.companyList[0].baseCurrency;
                this.selectedArea = this.companyList[0].area;
                this.selectedVatrate = this.companyList[0].vatrate;
                this.selectedCompanySap = this.companyList[0].companySap;
                this.listForm.controls.curr.setValue(this.curr);
              }
              // 檢查是否為 MX 公司
              this.checkCompanyWMX(this.headForm.controls.companyCode.value);
              // 有公司地區後才取得付款的下拉
              this.getPaymentList_new();
            }
            //暂存单据根据公司别带入所选区域，金额取整判断要用
            this.selectedArea = this.companyList.find((o) => o.companyCategory == this.headForm.controls.companyCode.value)?.area;
          }
        }
        // 在所有處理完成後執行回調
        if (callback) {
          callback();
        }
        console.log("getCategoryList this.curr", this.curr);
      });
  }
  /**
   * 取得支付方式
   */
  getPaymentList_new() {
    const queryParam = {
      pageIndex: 1,
      pageSize: 100,
      data: { category: 'payment_method' },
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryDataDictionary,
      queryParam
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.paymentList = res.body.data;
        this.paymentList.map((o) => {
          if (!this.headForm.controls.rno.value) {
            this.headForm.controls.paymentWay.setValue(o.value);
          }
        })
        // 只有 companyCode 不为 US,MX 且沒有權限時才过滤掉 value 为 '8' 現金
        if (!this.authCashReceiver &&
          this.selectedArea != ERSConstants.Area.MX &&
          this.selectedArea != ERSConstants.Area.US) {
          this.paymentList = this.paymentList.filter(o => o.value !== '8');
        }
      }
    });
  }
  /**
   * 根據 id 非同步取得情境資料
   */
  async getSenarioById(id: string): Promise<any> {
    return firstValueFrom(
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioById + id,
        null
      )
    );
  }
  /**
   * 获取申请人所属公司别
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
   * 檢查 WTX 公司提交時是否需要 vcf code，並驗證是否存在
   */
  async checkVcfcodeSubmit() {
    if (this.headForm.controls.paymentWay.value != '8') {
      const [vendercodeByVcf, vcfIsExit] = await Promise.all([
        firstValueFrom(this.commonSrv.CheckAppconfigByCompany('getVendorCodeByVcf', this.headForm.controls.companyCode.value)),
        firstValueFrom(this.VcfCodeIsExit(this.headForm.controls.companyCode.value, this.headForm.controls.payeeEmplid.value))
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
  /**
   * 透過 API 檢查 vcf code 是否存在
   */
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
   * 取得預付公司提醒資訊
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
   * 数字格式化显示千分位
   */
  formatter = (value: number | string | null | undefined): string => {
    // 如果是字符串类型，先转换成数字
    if (typeof value === 'string') {
      const cleanedValue = value.replace(/[^0-9.-]/g, ''); // 清理非法字符，保留数字、小数点和负号
      const parsedValue = Number(cleanedValue); // 转换为数字

      // 如果转换失败，则直接返回原始的清理后的字符串
      if (isNaN(parsedValue)) {
        return cleanedValue;
      }

      // 如果地区是 TW，进行四舍五入
      if (this.selectedArea === ERSConstants.Area.TW) {
        const roundedValue = Math.round(parsedValue); // 四舍五入
        return roundedValue.toLocaleString(); // 转换为格式化字符串并返回
      }

      // 如果不是 TW 地区，直接格式化返回
      return parsedValue.toLocaleString();
    }

    // 如果 value 是数字类型，直接处理
    if (typeof value === 'number') {
      // 如果地区是 TW，进行四舍五入
      if (this.selectedArea === ERSConstants.Area.TW) {
        const roundedValue = Math.round(value); // 四舍五入
        return roundedValue.toLocaleString(); // 转换为格式化字符串并返回
      }

      // 如果不是 TW 地区，直接格式化返回
      return value.toLocaleString();
    }
  };


  /**
   * WMX要顯示
   */
  checkCompanyWMX(value: string) {
    if (value == "WMX" || value == "WMXUSD" || value == "WIMX") {
      this.advanceRemarkText = false;
    }
  }

  /**
   * 重置上傳參數
   */
  defaultUpload() {
    this.isrequiresattachment = false;
    this.isrequirespaperattachment = false;
    this.listForm.controls.fileCategory.setValue('');
    this.listForm.controls.fileRequstTips.setValue('');
  }

  getexpname(name: string) {
    const data = this.advanceSceneList.find(x => x.senarioname === name)
    if (data) {
      this.listForm.controls.fileCategory.setValue(data.attachmentname?.replace(/\bbpm/gi, ''));
      this.listForm.controls.fileRequstTips.setValue(data.attachmentnotice);
      this.isdescriptionnotice = data.descriptionnotice ?? '';
      this.isrequirespaperattachment = data.requirespaperattachment;
      this.isrequiresattachment = data.requiresattachment;
    }
  }

  print() {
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
