import { Item } from 'angular2-multiselect-dropdown';
import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { UntypedFormBuilder, FormControl, UntypedFormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { AuthService } from 'src/app/shared/service/auth.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { BDInfoTableColumn } from './classes/table-column';
import { AccountantInfo, Approver, treelevelInfo } from './classes/data-item';
import { format } from 'date-fns';
import { CommonService } from 'src/app/shared/service/common.service';
import { Guid } from 'guid-typescript';
import { catchError, debounceTime, filter, map, switchMap } from 'rxjs/operators';
import { Observable } from 'rxjs';
import { Router } from '@angular/router';
import { ERSConstants } from "src/app/common/constant";
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
@Component({
  standalone: false,
  selector: 'app-bd002',
  templateUrl: './bd002.component.html',
  styleUrls: ['./bd002.component.scss']
})

export class BD002Component implements OnInit {
  navigationSubscription;

  //#region 参数
  nzFilterOption = () => true;
  screenWidth: any;
  queryForm: UntypedFormGroup;
  listForm: UntypedFormGroup;
  queryCompanyList: any[] = [];
  companyList: any[] = [];
  stepnameList: any[] = [];
  categoryList: any[] = [];
  filteredStepnameList = this.stepnameList;

  employeeList: Approver[] = [];
  showModal: boolean = false;
  isSaveLoading: boolean = false;
  listTableColumn = BDInfoTableColumn;
  listTableData: AccountantInfo[] = [];
  signlevelSelection: any[] = [];
  treelevelList: treelevelInfo[] = [];
  isSpinning = false;
  queryParam: any;
  userInfo: any;
  total: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  showTable = false;
  isQueryLoading = false;
  isFirstLoading: boolean = true;
  addloading = false;
  editloading = false;
  deleteloading = false;
  categoryDic: { [key: string]: string } = {};
  stepNameDic: { [key: string]: string } = {};
  //#endregion
  currentLang: string = this.translate.currentLang

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private authService: AuthService,
    private modal: NzModalService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    public commonSrv: CommonService,
    private router: Router,
  ) { }

  ngOnInit(): void {
    this.authService.CheckPermissionByRoleAndRedirect(['Admin', 'FinanceAdmin']);
    this.isSpinning = true;
    this.isFirstLoading = false;
    this.screenWidth = window.innerWidth < 580 ? window.innerWidth * 0.9 + 'px' : '580px';

    this.queryForm = this.fb.group({
      category: [null],
      step_name: [null],
      company: [""]
    });

    this.listForm = this.fb.group({
      id: [null],
      company: [null, [Validators.required]],
      category: [null, [Validators.required]],
      step_name: [null, [Validators.required]],
      plant: [null],
      approver_emplid: [null, [Validators.required]],
      signlevel: [null, [Validators.required]]
    });
    this.getEmployeeInfo();
    this.getCompanyData();
    this.getTreelevelData();
    this.getCategoryListList();
    this.getStepNameListList();

    this.queryForm.valueChanges.subscribe(value => {
      this.showTable = false;
    });
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    }
  };

  ResetQueryParams(): void {
    this.isSpinning = true;
    this.showTable = false;
    this.isSpinning = false;
    this.queryForm = this.fb.group({
      category: [null],
      step_name: [null],
      company: [""]
    });
  }

  getCategoryLocalizedName(value: string): string {
    // 查找匹配的类别项
    const item = this.categoryList.find(item => item.value === value);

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

  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
  }

  getCompanyData() {
    this.commonSrv.getAuthCompanys().subscribe(res => {
      this.companyList = res;
      this.queryCompanyList = res;
      this.isSpinning = false;
    });
  }

  getCategoryListList() {
    if (this.categoryList.length === 0) {
      this.Service.doGet(URLConst.GetDataDictionary + `?category=${ERSConstants.DataDictionary.FinApproverCategory}`, null).subscribe((res) => {
        if (res && res.status === 200) {
          this.categoryList = res.body.data;
          this.categoryList.forEach(item => {
            this.categoryDic[item.value] = item.value;
          });
        }
        else { this.message.error(res.message); }
      });
    }
  }

  getStepNameListList() {
    if (this.stepnameList.length === 0) {
      this.Service.doGet(URLConst.GetDataDictionary + `?category=${ERSConstants.DataDictionary.FinApprovalStepName}`, null).subscribe((res) => {
        if (res && res.status === 200) {
          this.stepnameList = res.body.data;
          this.stepnameList.forEach(item => {
            this.stepNameDic[item.value] = item.value;
          });
        }
        else { this.message.error(res.message); }
      });
    }
  }

  getEmployeeList(value) {
    this.newGetEmployeeList(value).subscribe(res => this.employeeList = res);
  }

  pageIndexChange(value) {
    this.pageIndex = value;
    this.queryResultWithParam();
  }

  pageSizeChange(value) {
    this.pageSize = value;
    this.queryResultWithParam();
  }

  queryResultWithParam(initial: boolean = false) {
    this.isQueryLoading = true;
    let paramValue = this.queryForm.getRawValue();

    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
      this.setOfCheckedId.clear();
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        id: null,
        companyList: paramValue.company == '' ? this.companyList.filter(o => o != '') : [paramValue.company],
        company: paramValue.companyCode,
        plant: "",
        category: paramValue.category == null ? "-1" : paramValue.category,
        step_name: paramValue.step_name == null ? "-1" : paramValue.step_name,
      }
    }

    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryBd002, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: AccountantInfo[] = [];
        res.body.data?.map(o => {
          result.push({
            id: o.id,
            company: o.company,
            category: o.category,
            step_name: o.step_name,//this.translate.instant("rv1") : this.translate.instant("rv2"),
            approver_emplid: o.approver_emplid,
            companyCode: o.company_code,
            plant: o.plant,
            creator: o.cuser,
            signlevel: o.signlevel,
            emplid_level: o.approver_emplid,
            signlevelLabel: o.signlevel == null ? "" : this.transSignlevelLable(o.signlevel),
            createDate: o.cdate == null ? null : format(new Date(o.cdate), "yyyy/MM/dd"),
            updateUser: o.muser,
            updateDate: o.mdate == null ? null : format(new Date(o.mdate), "yyyy/MM/dd HH:mm:ss"),
            disabled: false,
          })
        });
        this.listTableData = result;
        this.showTable = true;
        this.isQueryLoading = false;
      }
    });
  }

  addRow(): void {
    this.addloading = true;
    this.listForm.reset();
    this.signlevelSelection = this.treelevelList.map(tree => ({
      label: this.transSignlevelLable(tree.levelnum),
      value: tree.levelnum
    }));
    this.showModal = true;
  }

  transSignlevelLable(levelnum) {
    const treeLevel = this.treelevelList.find(level => level.levelnum === Number(levelnum));
    let levelName = levelnum;
    if (treeLevel) {
      switch (this.currentLang) {
        case 'zh_TW':
          levelName = treeLevel.leveltwname;
          break;
        case 'zh_CN':
          levelName = treeLevel.levelcnname;
          break;
        case 'en':
          levelName = treeLevel.levelname;
          break;
        default:
          levelName = levelnum;
      }
    }
    return levelName + " (" + levelnum + ")";
  }

  //取得簽核層級對照表
  async getTreelevelData() {
    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryBDTreelevelAll, null).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        let result: treelevelInfo[] = [];
        if (!!res.body.data) {
          res.body.data
            .filter((o) => [9, 7].includes(o.levelnum))
            .map(o => {
              result.push({
                levelname: o.levelname,
                leveltwname: o.leveltwname,
                levelcnname: o.levelcnname,
                levelnum: o.levelnum
              })

            });
        }
        this.treelevelList = result.sort((a, b) => a.levelnum - b.levelnum);
      }
    });
  }

  hasRequiredValidator(controlName: string): boolean {
    const control = this.listForm.get(controlName);
    return control?.hasValidator(Validators.required) ?? false;
  }

  onCategoryChange(category: string): void {
    if (category === 'post_payment') {
      // 過濾 stepnameList
      this.filteredStepnameList = this.stepnameList.filter(item =>
        ['Post Review', 'Payment Review', 'Reverse Review'].includes(item.value)
      );
      // 更新表單驗證規則
      this.listForm.get('approver_emplid')?.clearValidators();
      this.listForm.get('approver_emplid')?.updateValueAndValidity();
      this.listForm.get('signlevel')?.setValidators([Validators.required]);
      this.listForm.get('signlevel')?.updateValueAndValidity();
    } else if (category === 'uber') {
      // 如果类别为uber，展示General Affairs选项
      this.filteredStepnameList = this.stepnameList.filter(item =>
        ["Shuttle Available","Shuttle Unavailable", "General Transit Fare", "Late-night Overtime"].includes(item.value)
      );
      // 如果需要，可以在这里添加特定的表单验证规则
      this.listForm.get('approver_emplid')?.setValidators([Validators.required]);
      this.listForm.get('approver_emplid')?.updateValueAndValidity();
      this.listForm.get('signlevel')?.clearValidators();
      this.listForm.get('signlevel')?.updateValueAndValidity();
    }
    else {
      // 恢復完整 stepnameList
      this.filteredStepnameList = this.filteredStepnameList = this.stepnameList.filter(item =>
        ['Finance 1', 'Finance 2'].includes(item.value)
      );
      // 恢復原始驗證規則
      this.listForm.get('approver_emplid')?.setValidators([Validators.required]);
      this.listForm.get('approver_emplid')?.updateValueAndValidity();
      this.listForm.get('signlevel')?.clearValidators();
      this.listForm.get('signlevel')?.updateValueAndValidity();
    }
    // 重置 step_name 以避免無效選擇
    this.listForm.get('step_name')?.reset();
  }

  editRow(item): void {
    this.isSpinning = true;
    this.editloading = true;
    this.onCategoryChange(item.category);
    this.signlevelSelection = this.treelevelList.map(tree => ({
      label: this.transSignlevelLable(tree.levelnum),
      value: tree.levelnum
    }));
    this.listForm.reset({
      ...item,
      signlevel: Number(item.signlevel)
    });
    this.employeeList = [];
    this.employeeList.push({ emplid: item.approver_emplid, name: '', nameA: '', display: item.approver_emplid });
    this.isSpinning = false;
    this.showModal = true;
  }

  handleOk(): void {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.listForm.valid) {
      const invalidControls = [];
      Object.keys(this.listForm.controls).forEach(key => {
        const control = this.listForm.controls[key];
        if (control.invalid) {
          invalidControls.push({
            name: key,
            errors: control.errors
          });
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      console.log('Invalid controls:', invalidControls); // 輸出無效欄位及錯誤
      this.message.error(this.translate.instant('fill-in-form') + ': ' + JSON.stringify(invalidControls));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    let listFormData = this.listForm.getRawValue();
    if (listFormData.plant == null || listFormData.plant == '') {
      this.message.error('Please input plant');
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    if (listFormData.category != "post_payment")
      listFormData.signlevel = null; // 如果不是報銷/預支，則清除簽核層級

    let params = {
      Id: listFormData.id,
      company: listFormData.company,
      category: listFormData.category,
      plant: listFormData.plant,
      approver_emplid: listFormData.approver_emplid ? listFormData.approver_emplid.split("/")[0].trim() : null,
      step_name: listFormData.step_name,
      signlevel: listFormData.signlevel ? String(listFormData.signlevel) : null,
    };

    if (!this.editloading) this.addItem(params);
    else this.editItem(params);
  }

  addItem(params: any) {
    params.Id = null;
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.MaintainBd002, params).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.queryResultWithParam(true);
          this.showModal = false;
        }
        else this.message.error(this.translate.instant('save-failed') + (res.body.message == null ? '' : res.body.message));
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.addloading = false;
      this.isSaveLoading = false;
      this.isSpinning = false;
    });
  }

  editItem(params: any) {
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.EditBd002, params).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.queryResultWithParam();
        }
        else this.message.error(this.translate.instant('save-failed') + (res.body.message == null ? '' : res.body.message));
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.editloading = false;
      this.isSaveLoading = false;
      this.isSpinning = false;
      this.showModal = false;
    });
  }

  handleCancel(): void {
    this.showModal = false;
    this.addloading = false;
    this.editloading = false;
  }

  deleteRow(id: string = null): void {
    this.deleteloading = true;
    let params: any = [];
    if (id == null) {   //多选操作
      params = Array.from(this.setOfCheckedId);
      this.setOfCheckedId.clear();
    }
    else {
      params.push(id);
      this.setOfCheckedId.delete(id);
    }
    this.Service.Delete(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.MaintainBd002, params).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('operate-successfully'));
          this.queryResultWithParam();
        }
        else this.message.error(this.translate.instant('operate-failed') + (res.body.message == null ? '' : res.body.message));
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.deleteloading = false;
    });
  }

  ////////带选择框表
  checked = false;
  indeterminate = false;
  listOfCurrentPageData: AccountantInfo[] = [];
  setOfCheckedId = new Set<string>();
  updateCheckedSet(id: string, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(id);
    } else {
      this.setOfCheckedId.delete(id);
    }
  }

  onCurrentPageDataChange(listOfCurrentPageData: AccountantInfo[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }

  refreshCheckedStatus(): void {
    const listOfEnabledData = this.listOfCurrentPageData.filter(({ disabled }) => !disabled);
    this.checked = listOfEnabledData.every(({ id }) => this.setOfCheckedId.has(id));
    this.indeterminate = listOfEnabledData.some(({ id }) => this.setOfCheckedId.has(id)) && !this.checked;
  }

  onItemChecked(id: string, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
  }

  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData.filter(({ disabled }) => !disabled).forEach(({ id }) => this.updateCheckedSet(id, checked));
    this.refreshCheckedStatus();
  }

  newGetEmployeeList(userId: string): Observable<Approver[]> {
    return this.Service
      .doGet(URLConst.QueryEmployeeInfos + `?keyword=${userId}`, null)
      .pipe(
        catchError((err, caught) => {
          console.log(err);
          throw err;
        }),
        map((res: any) => res.body.data),
        map((list: Approver[]) => list?.map((item: any) => {
          const nameA = lodashTrim(item.nameA);
          const displayName = (!nameA || lodashIsEmpty(nameA)) ? (item.name || '未知姓名') : nameA;
          return {
            emplid: item.emplid,
            name: item.name,
            nameA: item.nameA,
            display: item.emplid + "/" + displayName,
          } as Approver;
        })
        ),
      );
  }
}
