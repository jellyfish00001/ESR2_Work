import { Component, OnInit } from '@angular/core';
import { FormArray, FormGroup, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { URLConst } from 'src/app/shared/const/url.const';
import { CommonService } from 'src/app/shared/service/common.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { format } from 'date-fns';
import { AuthService } from 'src/app/shared/service/auth.service';
import { NzModalService } from 'ng-zorro-antd/modal';
import { NzShowUploadList, NzUploadFile, UploadFilter } from 'ng-zorro-antd/upload';
import { BehaviorSubject, Observable, Observer, catchError, debounceTime, filter, map, of, switchMap, tap } from 'rxjs';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashMap from 'lodash-es/map';
import lodashTrim from 'lodash-es/trim';
import lodashUniqWith from 'lodash-es/uniqWith';
import { Approver, AssignStep } from 'src/app/shared/models/assign-step';
import { formAtLeastRequiredCheckValidator } from 'src/app/shared/validators/validators';
import { DetailInfo } from "./classes/data-item";
import { InfoTableColumn } from "./classes/table-column";
import { ERSConstants } from "src/app/common/constant";
import { firstValueFrom } from "rxjs";

@Component({
  standalone: false,
  selector: 'app-bd-expense-senario',
  templateUrl: './bd-expense-senario.component.html',
  styleUrls: ['./bd-expense-senario.component.scss']
})
export class BdExpenseSenarioComponent implements OnInit {
  queryForm: UntypedFormGroup;
  listForm: UntypedFormGroup;
  companyList: any[] = [];
  invTypeList: any[] = [];
  subjectList: any[] = [];
  acctcodeList: any[] = [];
  expensecodeList: any[] = [];
  auditLevelCodeList: any[] = [];
  senarioCategoryList: any[] = [];
  calmethodList: any[] = [];
  extraformcodeList: any[] = [];
  isSpinning = false;
  total: any;
  screenWidth: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  isQueryLoading = false;
  isAdd = false;
  isEdit = false;
  isView = false;
  addloading = false;
  downloadloading = false;
  listTableData: DetailInfo[] = [];
  showModal: boolean = false;
  showTable = false;
  index: number = 0;
  queryParam: any;
  userInfo: any;

  listTableColumn = InfoTableColumn;
  isSaveLoading: boolean = false;
  searchChange$ = new BehaviorSubject('');
  optionList: string[] = [];
  employeeInfoList: Approver[] = [];
  isLoading = false;
  listOfSelectedValue: any[] = [];
  categoryList: any[] = [];
  extraModeTips: any[] = [];
  /**
   * 彈窗開啟後資料回填中(含重新查詢員工資訊)的遮罩狀態
   */
  isModalHydrating = false;

  private readonly requiredValidator = [Validators.required];

  get assignStepList() {
    return this.listForm.get('assignSteps') as FormArray;
  }

  onSearch(value: string): void {
    this.isLoading = true;
    this.searchChange$.next(value);
  }

  /**
   * 工號字串正規化
   */
  private normalizeEmplid(value: any): string {
    return String(value ?? '').trim();
  }

  /**
   * 從下拉值取出工號
   */
  private extractEmplid(value: any): string | null {
    if (value == null) return null;
    const maybeObjId = this.normalizeEmplid(value?.emplid);
    if (maybeObjId) return maybeObjId;
    const maybeStrId = this.normalizeEmplid(value);
    if (maybeStrId) return maybeStrId;
    return null;
  }

  /**
   * 依工號查詢員工資訊，組成下拉顯示
   */
  private async loadEmployeeByEmplid(emplid: string): Promise<Approver | null> {
    const id = this.normalizeEmplid(emplid);
    if (!id) return null;
    try {
      const res: any = await firstValueFrom(this.Service.doGet(URLConst.QueryEmployeeInfos + `?keyword=${encodeURIComponent(id)}`, null));
      const list = (res?.body?.data ?? []) as any[];
      if (!Array.isArray(list) || list.length === 0) return null;

      const exact = list.find(x => this.normalizeEmplid(x?.emplid) === id) ?? list[0];
      const nameA = String(exact?.nameA ?? '').trim();
      const name = String(exact?.name ?? '').trim();
      const display = nameA ? nameA : name;

      return {
        emplid: this.normalizeEmplid(exact?.emplid) || id,
        name: name,
        nameA: nameA,
        display: display || id,
      } as Approver;
    } catch (e) {
      return null;
    }
  }

  /**
   * 編輯/檢視：依 DB 內容回填 payroll 的授權/被授權人
   */
  private async hydratePayrollApproversFromDbItem(item: DetailInfo): Promise<void> {
    // 只有 payroll 才需要回填授權/被授權人
    if (String((item as any)?.category ?? '').trim() !== 'payroll') {
      return;
    }
    const authorizerRaw = (item as any)?.authorizer;
    const authorizedId = this.normalizeEmplid((item as any)?.authorized);

    const patches: any = {};
    const authorizerIds = this.parseEmplidList(authorizerRaw);
    if (authorizerIds.length > 0) {
      // 多個工號並行查詢，加速回填
      const loaded = await Promise.all(authorizerIds.map(id => this.loadEmployeeByEmplid(id)));
      const approvers: Approver[] = [];
      authorizerIds.forEach((id, idx) => {
        const a = loaded[idx];
        if (a) {
          approvers.push(a);
        } else {
          // 查不到時仍保留工號，避免回填成空
          const fallback = this.toApproverFromEmplid(id);
          if (fallback) approvers.push(fallback);
        }
      });
      patches.authorizer = approvers;
    }
    if (authorizedId) {
      patches.authorized = (await this.loadEmployeeByEmplid(authorizedId)) ?? this.toApproverFromEmplid(authorizedId);
    }

    if (Object.keys(patches).length > 0) {
      this.listForm.patchValue(patches, { emitEvent: false });
    }
  }

  /**
   * 解析 DB 工號 ; 字串為工號清單
   */
  private parseEmplidList(value: any): string[] {
    const raw = String(value ?? '').trim();
    if (!raw) return [];

    // 主要分隔符號：;（同時相容歷史資料用 :）
    const parts = raw
      .replace(/:/g, ';')
      .split(';')
      .map(s => this.normalizeEmplid(s))
      .filter(s => !!s);

    // 去重但保留順序
    const seen = new Set<string>();
    const result: string[] = [];
    parts.forEach(id => {
      if (!seen.has(id)) {
        seen.add(id);
        result.push(id);
      }
    });
    return result;
  }

  /**
   * 將多選下拉值用 ; 序列化為 DB 存入字串
   */
  private serializeEmplidList(values: any): string {
    const arr = Array.isArray(values) ? values : [];
    const ids: string[] = [];
    arr.forEach(v => {
      const id = this.extractEmplid(v);
      if (id) ids.push(id);
    });
    return ids.join(';');
  }

  constructor(
    private fb: UntypedFormBuilder,
    public commonSrv: CommonService,
    private Service: WebApiService,
    public translate: TranslateService,
    private message: NzMessageService,
    private authService: AuthService,
    private modal: NzModalService,
  ) {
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
        filter((keyword: string) => !lodashIsEmpty(lodashTrim(keyword)) && keyword.length >= 3),
        debounceTime(300),
        switchMap(getEmployeeInfoList)
      );

    employeeInfoList$.subscribe(data => {
      this.employeeInfoList = data;
      this.isLoading = false;
    });
  }

  ngOnInit(): void {
    this.authService.CheckPermissionByRoleAndRedirect(['Admin', 'FinanceAdmin']);
    this.isAdd = false;
    this.isEdit = false;
    this.isSpinning = true;
    this.screenWidth = window.innerWidth < 700 ? window.innerWidth * 0.9 + 'px' : '700px';
    this.queryForm = this.fb.group({
      companyCode: [''],
      senarioname: [null],
      category: [null], //分类
      expcode: [null], //to-remove
    });

    this.listForm = this.fb.group({
      id: [null],
      companycategory: [null, [Validators.required]],
      category: [null, [Validators.required]], //分类
      senarioname: [null, [Validators.required, Validators.maxLength(100)]],
      expcode: [null, [Validators.required]],
      acctcode: [null, [Validators.required]],
      auditlevelcode: [null, [Validators.required]],
      descriptionnotice: [null, [Validators.maxLength(100)]],
      attachmentnotice: [null, [Validators.maxLength(500)]],
      keyword: [null],
      requirespaperattachment: [null],
      extraformcode: [null], //报销模块
      requiresinvoice: [null],
      requiresattachment: [null],
      isvatdeductable: [null],
      canbypassfinanceapproval: [null],
      attachmentname: [null, [Validators.maxLength(50)]],
      departday: [null],
      sectionday: [null],
      calmethod: [null],
      costcenter: [null],
      assignment: [null],
      pjcode: [null],
      datelevel: [null],
      authorizer: [[]],
      authorized: [null],
      sdate: [null],
      edate: [null],
      assignSteps: this.fb.array([]),
      invtypecode: [null],
    });
    // push default assign step
    this.assignStepList.push(this.createStepForm(true));

    this.userInfo = this.commonSrv.getUserInfo;
    this.listForm.controls.departday.setValue(0);
    this.listForm.controls.sectionday.setValue(0);
    this.getCompanyData();
    this.GetExpenseList();
    this.getSenarioCategoryList();

    this.queryForm.valueChanges.subscribe(value => {
      this.showTable = false;
    });

    this.listForm.controls.companycategory.valueChanges.subscribe(value => {
      // 編輯／檢視 hydrate 時勿清空 acctcode／auditlevelcode（否則 reset 觸發 valueChanges 後必填失效）
      if (!this.isModalHydrating) {
        this.listForm.controls.acctcode.setValue('');
        this.listForm.controls.auditlevelcode.setValue('');
      }
      if (!!value) {
        this.getAuditLevelCode(value);
        this.getAccountantSubject(value);
      } else if (value == '' && !!this.listForm.controls.acctcode.value) {
        this.acctcodeList = [];
        this.auditLevelCodeList = [];
      }
    });

    this.listForm.controls.category.valueChanges.subscribe(value => {
      if (!!value && value == "advance") {
        this.listForm.controls.datelevel.setValidators([Validators.required]);
      }
      else {
        this.listForm.controls.datelevel.clearValidators();
      }
    });

  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    }
  };


  getCompanyData() {
    this.commonSrv.getAuthCompanys().subscribe(res => {
      this.companyList = res;
      this.isSpinning = false;
    });
  }

  getAuditLevelCode(company: string) {
    this.Service.doGet(URLConst.GetAuditLevelCode + `?company=${company}`, {})
      .pipe(
        map((res) => res.body.data),
        catchError((err, caught) => {
          console.log(err);
          this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
          throw err;
        }),
      )
      .subscribe((res) => {
        this.auditLevelCodeList = [...res];
        if (lodashIsEmpty(res)) {
          this.listForm.controls.auditlevelcode.setValue(null);
        }
        this.isSpinning = false;
      });
  }

  getAccountantSubject(company: string) {
    this.Service.doGet(URLConst.AccountantSubject + `?company=${company}`, {}).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          const data = res.body.data;

          this.acctcodeList = [...data];
          if (!this.acctcodeList.includes(this.listForm.controls.acctcode.value))
            this.listForm.controls.acctcode.setValue('');
        }
        else { this.message.error(res.body.message, { nzDuration: 6000 }); }
      }
      else { this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 }); }
      this.isSpinning = false;
    });
  }

  GetExpenseList() {
    this.expensecodeList = [];
    this.Service.doGet(URLConst.GetExpenseList, null).subscribe((res) => {
      if (res && res.status === 200) {
        this.expensecodeList = res.body.data;
      }
      else { this.message.error(res.message); }
      this.isSpinning = false;
    });
  }

  getSenarioCategoryList() {
    if (this.senarioCategoryList.length === 0) {
      this.Service.doGet(URLConst.GetDataDictionary + `?category=${ERSConstants.DataDictionary.SenarioCategory}`, null).subscribe((res) => {
        if (res && res.status === 200) {
          this.senarioCategoryList = res.body.data;
        }
        else { this.message.error(res.message); }
      });
    }
  }

  getCalmethodList() {
    if (this.calmethodList.length === 0) {
      this.Service.doGet(URLConst.GetDataDictionary + `?category=${ERSConstants.DataDictionary.CalMethod}`, null).subscribe((res) => {
        if (res && res.status === 200) {
          this.calmethodList = res.body.data;
        }
        else { this.message.error(res.message); }
      });
    }
  }

  getExtraFormCodeList() {
    if (this.extraformcodeList.length === 0) {
      this.Service.doGet(URLConst.GetDataDictionary + `?category=${ERSConstants.DataDictionary.ExtraFormCode}`, null).subscribe((res) => {
        if (res && res.status === 200) {
          this.extraformcodeList = res.body.data;
          let msg = '';
          this.extraformcodeList.forEach(item => {
            if (item.value == 1) {
              msg = this.commonSrv.FormatString(
                this.translate.instant('extraModeTips'),
                this.commonSrv.getLocalizedName(item.name, item.nameZhcn, item.nameZhtw, item.nameEs, item.nameVn, item.nameCz),
                this.translate.instant('city-on-business') + ',' + this.translate.instant('start-time') + ',' + this.translate.instant('back-time')
              );
              this.extraModeTips.push(msg);
            }
            if (item.value == 2) {
              msg = this.commonSrv.FormatString(
                this.translate.instant('extraModeTips'),
                this.commonSrv.getLocalizedName(item.name, item.nameZhcn, item.nameZhtw, item.nameEs, item.nameVn, item.nameCz),
                this.translate.instant('starting-place') + ',' + this.translate.instant('vehicle-type') + ',' + this.translate.instant('kil')
              );
              this.extraModeTips.push(msg);
            }

          })
        }
        else { this.message.error(res.message); }
      });
    }
  }

  pageIndexChange(value) {
    this.pageIndex = value;
    this.queryResultWithParam();
  }

  pageSizeChange(value) {
    this.pageSize = value;
    this.queryResultWithParam();
  }

  addRow() {
    this.addloading = true;
    this.showModal = true;
    this.isAdd = true;
    this.isEdit = false;
    this.listForm.reset({
      category: 1, flag: '0', invoiceflag: "0", type: "0", special: "N", iszerotaxinvter: "N", requiresinvoice: "N", requiresattachment: "N",
      isvatdeductable: "N", canbypassfinanceapproval: "N", calmethod: 0, extraformcode: 0, datelevel: "Y", requirespaperattachment: "N"
    });
    this.acctcodeList = [];
    this.expensecodeList = [];
    this.auditLevelCodeList = [];

    this.getCalmethodList();
    this.getExtraFormCodeList();
    this.GetExpenseList();

    // reset assign step
    this.assignStepList.clear();
    this.assignStepList.push(this.createStepForm(true));

  }

  async showRow(item: DetailInfo) {
    this.isSpinning = true;
    this.isModalHydrating = true;
    this.isView = true;
    this.listForm.reset(item);
    this.showModal = true;

    this.getCalmethodList();
    this.getExtraFormCodeList();
    this.GetExpenseList();
    this.getAssignSteps(item);

    this.listForm.disable({ emitEvent: false });
    try {
      await this.hydratePayrollApproversFromDbItem(item);
    } finally {
      this.isModalHydrating = false;
      this.isSpinning = false;
    }
  }

  async editRow(item: DetailInfo) {
    this.isSpinning = true;
    this.isModalHydrating = true;
    this.isAdd = false;
    this.isEdit = true;

    this.getCalmethodList();
    this.getExtraFormCodeList();
    this.GetExpenseList();

    this.listForm.reset(item);
    this.showModal = true;

    this.getAssignSteps(item);
    this.getInvTypeListByCompany(this.listForm.controls.companycategory.value);

    try {
      await this.hydratePayrollApproversFromDbItem(item);
    } finally {
      this.isModalHydrating = false;
      this.isSpinning = false;
    }
  }

  // reset assign step and add assign step from item
  private getAssignSteps(item: DetailInfo) {
    if (!lodashIsEmpty(item.assignSteps)) {
      this.assignStepList.clear();

      const sortedSteps = [...item.assignSteps].sort((a, b) => {
        const orderA = Number(a?.order ?? 0);
        const orderB = Number(b?.order ?? 0);
        if (orderA !== orderB) {
          return orderA - orderB;
        }
        const positionRank = (position: string) => {
          if (position === 'Before') {
            return 0;
          }
          if (position === 'After') {
            return 1;
          }
          return 2;
        };
        const positionCompare = positionRank(a?.position) - positionRank(b?.position);
        if (positionCompare !== 0) {
          return positionCompare;
        }
        return String(a?.name ?? '').localeCompare(String(b?.name ?? ''));
      });

      sortedSteps.forEach((step, index) => {
        step.approverList = lodashMap(step.approverList, (o) => {
          return {
            emplid: o.emplid,
            name: o.name,
            nameA: o.nameA,
            display: lodashIsEmpty(lodashTrim(o.nameA)) ? o.name : o.nameA,
          } as Approver;
        });

        this.assignStepList.push(this.createStepForm(index === 0, step, index));
      });
    } else {
      // reset assign step
      this.assignStepList.clear();
      this.assignStepList.push(this.createStepForm(true));
    }
  }

  deleteRow(item: DetailInfo) {
    this.isQueryLoading = true;
    this.Service.Delete(URLConst.DeleteExpSenario + `?id=${item.id}`, null).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('operate-successfully'));
          this.queryResultWithParam();
        }
        else this.message.error(this.translate.instant('operate-failed') + (res.body.message == null ? '' : res.body.message));
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.isQueryLoading = false;
    });
  }

  queryResultWithParam(initial: boolean = false) {
    if (!this.queryForm.valid) {
      Object.values(this.queryForm.controls).forEach(control => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('exist-invalid-field'));
      return;
    }
    this.isQueryLoading = true;
    let paramValue = this.queryForm.getRawValue();
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        companyList: paramValue.companyCode == '' ? this.companyList.filter(o => o != '') : [paramValue.companyCode],
        expcode: paramValue.expcode,
        senarioname: paramValue.senarioname,
        category: paramValue.category,
      }
    }
    this.Service.Post(URLConst.QueryExpSenarioList, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: DetailInfo[] = [];
        res.body.data?.map(o => {
          result.push({
            id: o.id,
            companycategory: o.companycategory,
            category: o.category,
            expcode: o.expcode,
            expname: o.expname,
            senarioname: o.senarioname,
            keyword: o.keyword,
            auditlevelcode: o.auditlevelcode,
            acctcode: o.acctcode,
            description: o.description,
            requirespaperattachment: o.requirespaperattachment ? ERSConstants.BooleanDisplayValue.Y : ERSConstants.BooleanDisplayValue.N,
            assignment: o.assignment,
            costcenter: o.costcenter,
            pjcode: o.pjcode,
            requiresinvoice: o.requiresinvoice ? ERSConstants.BooleanDisplayValue.Y : ERSConstants.BooleanDisplayValue.N,
            requiresattachment: o.requiresattachment ? ERSConstants.BooleanDisplayValue.Y : ERSConstants.BooleanDisplayValue.N,
            attachmentname: o.attachmentname,
            isvatdeductable: o.isvatdeductable ? ERSConstants.BooleanDisplayValue.Y : ERSConstants.BooleanDisplayValue.N,
            canbypassfinanceapproval: o.canbypassfinanceapproval ? ERSConstants.BooleanDisplayValue.Y : ERSConstants.BooleanDisplayValue.N,
            departday: o.departday,
            sectionday: o.sectionday,
            calmethod: o.calmethod,
            extraformcode: o.extraformcode,
            cuser: o.cuser,
            cdate: o.cdate == null ? null : format(new Date(o.cdate), "yyyy/MM/dd"),
            muser: o.muser,
            mdate: o.mdate == null ? null : format(new Date(o.mdate), "yyyy/MM/dd"),
            datelevel: o.datelevel,
            authorized: o.authorized,
            authorizer: o.authorizer,
            sdate: o.sdate == null ? null : format(new Date(o.sdate), "yyyy/MM/dd"),
            edate: o.edate == null ? null : format(new Date(o.edate), "yyyy/MM/dd"),
            assignSteps: o.assignSteps,
            descriptionnotice: o.descriptionnotice,
            attachmentnotice: o.attachmentnotice,
            invtypecode: o.invtypecode,
          })
        });
        this.listTableData = result;
        this.showTable = true;
        this.isQueryLoading = false;
      }
    });
  }

  resetQueryForm(): void {
    this.queryForm.reset({
      companyCode: '',
      senarioname: null,
      expcode: null
    });
    this.showTable = false;
  }

  handleCancel(): void {
    this.showModal = false;
    this.addloading = false;
    this.isAdd = false;
    this.isEdit = false;
    if (this.isView) {
      this.isView = false;
      this.listForm.enable({ emitEvent: false });
    }
  }

  handleOk(): void {
    if (this.isModalHydrating) {
      return;
    }
    // 需要檢查assign step彼此之間是否有重複。若加簽名稱、加簽位置與順序一樣，則視為重複。
    // check this.listForm.controls.assignSteps.value has duplicate with the same name, position and order in the list
    const assignSteps = this.listForm.controls.assignSteps.value;
    console.log("assignSteps: ", assignSteps);
    const isDuplicate = lodashUniqWith(assignSteps, (a: any, b: any) => !lodashIsEmpty(a.name) && !lodashIsEmpty(b.name) && !lodashIsEmpty(a.position) && !lodashIsEmpty(b.position) && a.name === b.name && a.position === b.position && a.order === b.order).length !== assignSteps.length;
    if (isDuplicate) {
      this.message.error(this.translate.instant('assign-step-duplicate'));
      return;
    }

    if (this.isView) {
      this.isView = false;
      this.showModal = false;
      this.listForm.enable({ emitEvent: false });
      return;
    }
    this.isSpinning = true;
    this.isQueryLoading = true;
    if (!this.listForm.valid) {
      Object.keys(this.listForm.controls).forEach(key => {
        const control = this.listForm.get(key);
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      // 加簽 FormArray 巢狀欄位也需標示，避免只報「必填未完成」卻看不到是加簽哪一列
      this.assignStepList.controls.forEach((stepCtrl) => {
        if (stepCtrl.invalid && stepCtrl instanceof FormGroup) {
          Object.keys(stepCtrl.controls).forEach((field) => {
            const fieldCtrl = stepCtrl.get(field);
            if (fieldCtrl?.invalid) {
              fieldCtrl.markAsDirty();
              fieldCtrl.updateValueAndValidity({ onlySelf: true });
            }
          });
        }
      });

      this.message.error(this.translate.instant('fill-in-form'));
      this.isSpinning = false;
      this.isQueryLoading = false;
      return;
    }

    let listFormData = this.listForm.getRawValue();
    var param = {
      Id: listFormData.id,
      companycategory: listFormData.companycategory,
      category: listFormData.category,
      expcode: listFormData.expcode,
      keyword: listFormData.keyword,
      auditlevelcode: listFormData.auditlevelcode,
      acctcode: listFormData.acctcode,
      requiresinvoice: listFormData.requiresinvoice,
      requiresattachment: listFormData.requiresattachment,
      attachmentname: listFormData.attachmentname,
      flag: listFormData.flag,
      type: listFormData.type,
      invter: listFormData.invter,
      senarioname: listFormData.senarioname,
      wording: listFormData.wording,
      special: listFormData.special,
      requirespaperattachment: listFormData.requirespaperattachment,
      assignment: listFormData.assignment,
      costcenter: listFormData.costcenter,
      pjcode: listFormData.pjcode,
      isvatdeductable: listFormData.isvatdeductable,
      canbypassfinanceapproval: listFormData.canbypassfinanceapproval,
      departday: Number(listFormData.departday),
      sectionday: Number(listFormData.sectionday),
      calmethod: Number(listFormData.calmethod),
      extraformcode: Number(listFormData.extraformcode),
      datelevel: listFormData.category == 'advance' ? listFormData.datelevel : '',
      sdate: listFormData.sdate == null ? null : format(new Date(listFormData.sdate), "yyyy-MM-dd"),
      edate: listFormData.edate == null ? null : format(new Date(listFormData.edate), "yyyy-MM-dd"),
      // payroll：下拉選 Approver，送出時只傳工號(emplid)
      authorized: this.extractEmplid(listFormData.authorized),
      authorizer: this.serializeEmplidList(listFormData.authorizer),
      assignSteps: this.checkAssignSteps(listFormData.assignSteps),
      descriptionnotice: listFormData.descriptionnotice,
      attachmentnotice: listFormData.attachmentnotice,
      invtypecode: listFormData.invtypecode,
    }
    if (this.isAdd) this.addItem(param);
    else
      if (this.isEdit) this.editItem(param);
  }

  checkAssignSteps(assignSteps: AssignStep[]) {
    // 代表沒有填寫，則傳null到後端，代表不需要填寫；但後端仍需要做檢查並更新。
    if (assignSteps.length == 1 && lodashIsEmpty(assignSteps[0].name)) {
      return null;
    }
    return assignSteps;
  }

  addItem(params: any) {
    this.Service.Post(URLConst.AddEditExpSenario, params).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.queryResultWithParam(true);
          this.showModal = false;
        }
        else this.message.error(res.body.message);
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.addloading = false;
      this.isQueryLoading = false;
      this.isSpinning = false;
    });
  }

  editItem(params: any) {
    this.Service.Post(URLConst.EditExpSenario, params).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.queryResultWithParam();
        }
        else this.message.error(res.body.message);
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.addloading = false;
      this.isQueryLoading = false;
      this.isSpinning = false;
      this.showModal = false;
    });
  }

  DownloadFile() {
    this.downloadloading = true;
    let paramValue = this.queryForm.getRawValue();
    const data = {
      companyList: paramValue.companyCode == '' ? this.companyList.filter(o => o != '') : [paramValue.companyCode],
      expcode: paramValue.expcode,
      senarioname: paramValue.senarioname,
    };
    this.Service.Download(URLConst.DownloadExpSenario, data, `ExpenseScenario.xlsx`);
    this.downloadloading = false;
  }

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

  handlePreview = async (file: NzUploadFile): Promise<void> => {
    const objectUrl = URL.createObjectURL(file.originFileObj);
    const a = document.createElement('a');
    document.body.appendChild(a);
    a.setAttribute('style', 'display:none');
    a.setAttribute('href', objectUrl);
    a.setAttribute('download', file.name);
    a.click();
    URL.revokeObjectURL(objectUrl);
  };

  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
  };

  onAdd() {
    this.assignStepList.push(this.createStepForm());
  }

  onDeleteItem(item) {
    this.assignStepList.removeAt(item);
  }

  createStepForm(isFirst: boolean = false, step?: AssignStep, index?: number) {
    if (!lodashIsEmpty(step?.approverList)) {
      this.listOfSelectedValue[index] = step.approverList;
    }

    let defaultOrder: number | null = null;
    if (step?.order != null) {
      defaultOrder = step.order;
    } else if (!isFirst) {
      defaultOrder = this.assignStepList.length;
    }

    return this.fb.group({
      name: [step?.name ?? null, isFirst ? null : this.requiredValidator],
      position: [step?.position ?? null, isFirst ? null : this.requiredValidator],
      order: [defaultOrder, isFirst ? null : this.requiredValidator],
      approverList: [lodashIsEmpty(step?.approverList) ? null : [...step.approverList], isFirst ? null : this.requiredValidator],
    }, { validators: [formAtLeastRequiredCheckValidator()] });
  }

  compareFn = (o1: Approver, o2: Approver): boolean => !!o1 && !!o2 && o1.emplid === o2.emplid;

  private toApproverFromEmplid(emplid: any): Approver | null {
    const id = String(emplid ?? '').trim();
    if (!id) return null;
    return {
      emplid: id,
      name: '',
      nameA: '',
      display: id,
    } as Approver;
  }

  getApproverOptionLabel(value: any): string {
    const emplid = String(value?.emplid ?? value ?? '').trim();
    const display = String(value?.display ?? '').trim();
    if (!emplid) return '';
    if (!display) return emplid;
    return `${emplid}(${display})`;
  }

  getCategoryLocalizedName(value: string): string {
    // 查找匹配的类别项
    const item = this.senarioCategoryList.find(item => item.value === value);

    if (item) {
      // 使用 commonSrv 的多语言方法
      return this.commonSrv.getLocalizedName(
        item.name,
        item.nameZhcn,
        item.nameZhtw,
        item.nameEs,
        item.nameVn,
        item.nameCz
      );
    }

    // 如果找不到匹配项，返回原始值
    return value;
  }

  getExpenseCategoryLocalizedName(expcode: string): string {
    const item = this.expensecodeList.find(item => item.expcode === expcode);

    if (item) {
      // 使用 commonSrv 的多语言方法
      return this.commonSrv.getLocalizedName(
        item.expname,
        item.expnamezhcn,
        item.expnamezhtw,
        item.expnamees,
        item.expnamevn,
        item.expnamecz
      );
    }

    // 如果找不到匹配项，返回原始值
    return expcode;
  }




  /**
   * 获取发票类型列表
   */
  async getInvTypeList(companyArea: string) {
    const params = { area: companyArea };
    try {
      const res = await firstValueFrom(this.Service.doGet(URLConst.GetAllInvTypes, params));

      if (res && res.status === 200) {
        this.invTypeList = res.body.data?.map(o => ({
          invTypeCode: o.invtypecode,
          invType: o.invtype,
          category: o.category,
          area: o.area,
        }));
      } else {
        this.message.error(res.message || '取得發票類型失敗');
      }
    } catch (error) {
      this.message.error('無法取得發票類型，請稍後再試');
      console.error('Error fetching invoice types:', error);
    }
  }

  /**
   * 处理公司别变化的方法
   */
  onCompanyChange(value): void {
    if (!!value) {
      this.listForm.controls.invtypecode.setValue(null);
      this.getInvTypeListByCompany(value);
    }
  }

  getInvTypeListByCompany(company: string): void {
    this.invTypeList = [];
    this.queryParam = {
      data: {
        CompanyList: [company],
      }
    }
    this.Service.Post(URLConst.QueryCompany, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null && res.body.status == 1) {
        if (res.body.data.length > 0) {
          this.getInvTypeList(res.body.data[0].area);
        };
      }
      else {
        this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
        this.isQueryLoading = false;
      }
    });
  }

  /**
   * 加簽步驟名稱變更：僅 BG 自動帶工號／位置；離開 BG 時才清空。
   * 一般名稱輸入時不可清掉已選的加簽人與位置（否則 formAtLeast 與 required 會誤失敗）。
   */
  onStepChange(index: number): void {
    const stepGroup = this.assignStepList.at(index) as FormGroup;
    let stepName = stepGroup.get('name')?.value;
    if (stepName && stepName.trim().toLowerCase() === 'bg') {
      stepGroup.get('name')?.setValue('BG', { emitEvent: false });
    }

    stepName = stepGroup.get('name')?.value;
    if (stepName === 'BG') {
      // 如果加签步骤等于 BG，自动设置加签工号为 N/A，加签位置为主管之后
      stepGroup.get('approverList')?.setValue([{ emplid: 'N/A', name: 'N/A', nameA: 'N/A', display: 'N/A' }]);
      stepGroup.get('position')?.setValue('After');
      stepGroup.get('approverList')?.disable();
      stepGroup.get('position')?.disable();
    } else {
      // 僅從 BG 切回一般步驟時清空；其餘名稱變更不應覆寫已填內容
      const wasBgMode = stepGroup.get('approverList')?.disabled || stepGroup.get('position')?.disabled;
      stepGroup.get('approverList')?.enable();
      stepGroup.get('position')?.enable();
      if (wasBgMode) {
        stepGroup.get('approverList')?.setValue(null);
        stepGroup.get('position')?.setValue(null);
      }
    }
  }
}
