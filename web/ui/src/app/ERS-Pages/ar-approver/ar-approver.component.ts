import { Component, Injector, OnInit } from '@angular/core';
import { Validators } from '@angular/forms';
import { ERSConstants } from 'src/app/common/constant';
import { URLConst } from 'src/app/shared/const/url.const';
import { BaseComponent } from '../base.component';
import { ArApproverInfo, Approver, treelevelInfo } from './classes/data-item';
import { arApproverTableColumn } from './classes/table-column';
import { EmplidData } from '../../shared/classes/data-item'
import { AuthService } from 'src/app/shared/service/auth.service';
import { catchError, map } from 'rxjs/operators';
import { Observable } from 'rxjs';

@Component({
  standalone: false,
  selector: 'app-ar-approver',
  templateUrl: './ar-approver.component.html',
  styleUrls: ['./ar-approver.component.scss']
})
export class ArApproverComponent extends BaseComponent implements OnInit {
  isSpinning = false;
  isQueryLoading = false;
  showTable = false;
  showModal = false;
  addloading = false;
  editloading = false;
  deleteloading = false;
  isSaveLoading = false;
  showSignLevel = true;
  total = 0;
  pageIndex = 1;
  pageSize = 10;
  queryParam: any;
  companyList: string[] = [];
  queryCompanyList: any[] = [];
  categoryList: any[] = [];
  stepnameList: any[] = [];
  treelevelList: treelevelInfo[] = [];
  filteredStepnameList = this.stepnameList;
  signlevelSelection: any[] = [];
  categoryDic: { [key: string]: string } = {};
  stepNameDic: { [key: string]: string } = {};
  selectedApprover: EmplidData | null = null;
  listTableData: ArApproverInfo[] = [];
  listTableColumn = arApproverTableColumn;
  checked = false;
  indeterminate = false;
  listOfCurrentPageData: ArApproverInfo[] = [];
  setOfCheckedId = new Set<string>();
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    }
  };
  queryForm: any;
  nzFilterOption = () => true;
  employeeList: Approver[] = [];
  currentLang: string = this.translate.currentLang;
  screenWidth: any;

  constructor(
    protected injector: Injector,
    private authService: AuthService) {
    super(injector);
  }

  ngOnInit(): void {
    this.authService.CheckPermissionByRoleAndRedirect(['Admin', 'AR_FinanceAdmin']);
    this.isSpinning = true;
    this.screenWidth = window.innerWidth < 580 ? window.innerWidth * 0.9 + 'px' : '580px';
    this.getEmployeeInfo();

    this.queryForm = this.fb.group({
      company: [''],
      category: [null],
      step_name: [null],
    });

    this.editForm = this.fb.group({
      id: [null],
      company: [null, [Validators.required]],
      plant: [null],
      approver_emplid: [null, [Validators.required]],
      approver_name: [null],
      category: [null, [Validators.required]],
      step_name: [null, [Validators.required]],
      signlevel: [null, [Validators.required]],
    });

    this.getCompanyData();
    this.getTreelevelData();
    this.getCategoryListList();
    this.getStepNameListList();

    this.editForm.get('category')?.valueChanges.subscribe((value: string) => {
      this.onCategoryChange(value);
    });

    this.editForm.get('approver_emplid')?.valueChanges.subscribe((emplid: string) => {
      if (emplid && this.employeeList && Array.isArray(this.employeeList) && this.employeeList.length > 0) {
        const employee = this.employeeList.find(item => item.emplid === emplid);
        if (employee) {
          this.editForm.patchValue({ approver_name: employee.name || employee.nameA }, { emitEvent: false });
        }
      } else {
        // 如果employeeList為空或沒有emplid，清空approver_name
        this.editForm.patchValue({ approver_name: '' }, { emitEvent: false });
      }
    });

    this.queryForm.valueChanges.subscribe(() => {
      this.showTable = false;
    });
  }

  protected getCompanyData(): void {
    this.service.doGet(URLConst.GetArCategoryListByUserId, null).subscribe((res) => {
      if (res && res.status === 200 && res.body?.data) {
        this.companyList = res.body.data || [];
        this.queryCompanyList = res.body.data || [];
        this.isSpinning = false;
      }
    });
  }

  ResetQueryParams(): void {
    this.isSpinning = true;
    this.showTable = false;
    this.isSpinning = false;
    this.queryForm = this.fb.group({
      company: [''],
      category: [null],
      step_name: [null],
    });
  }

  getCategoryLocalizedName(value: string): string {
    const item = this.categoryList.find((row) => row.value === value);
    if (item) {
      return this.commonSrv.getLocalizedName(
        item.name,
        item.nameZhcn,
        item.nameZhtw,
        item.nameEs,
        item.nameVn,
        item.nameCz
      );
    }
    return value;
  }

  getCategoryListList() {
    if (this.categoryList.length === 0) {
      this.service.doGet(URLConst.GetDataDictionary + `?category=${ERSConstants.DataDictionary.ArApproverCategory}`, null).subscribe((res) => {
        if (res && res.status === 200) {
          this.categoryList = res.body.data || [];
          this.categoryList.forEach((item) => {
            this.categoryDic[item.value] = item.value;
          });
        }
      });
    }
  }

  getStepNameListList() {
    if (this.stepnameList.length === 0) {
      this.service.doGet(URLConst.GetDataDictionary + `?category=${ERSConstants.DataDictionary.ArApprovalStepName}`, null).subscribe((res) => {
        if (res && res.status === 200) {
          this.stepnameList = res.body.data || [];
          this.filteredStepnameList = [...this.stepnameList];
          this.stepnameList.forEach((item) => {
            this.stepNameDic[item.value] = item.value;
          });
        }
      });
    }
  }

  getEmployeeList(value: any) {
    this.newGetEmployeeList(value).subscribe(res => {
      this.employeeList = res || [];  // 確保永遠是陣列，不會是 undefined
    });
  }

  hasRequiredValidator(controlName: string): boolean {
    const control = this.editForm.get(controlName);
    return control?.hasValidator(Validators.required) ?? false;
  }

  onCategoryChange(category: string): void {
    if (category === 'payment') {
      // 過濾 stepnameList
      this.filteredStepnameList = this.stepnameList.filter(item =>
        ['Treasure'].includes(item.value)
      );
      this.showSignLevel = false;
      // 如果需要，可以在这里添加特定的表单验证规则
      this.editForm.patchValue({approver_emplid: null, signlevel: null });
      this.editForm.get('approver_emplid')?.setValidators([Validators.required]);
      this.editForm.get('approver_emplid')?.updateValueAndValidity();
      this.editForm.get('signlevel')?.clearValidators();
      this.editForm.get('signlevel')?.updateValueAndValidity();

    } else if (category === 'post') {
      this.showSignLevel = true;
      // 如果类别为post，展示Post Review和Reverse Review选项
      this.filteredStepnameList = this.stepnameList.filter(item =>
        ['Post Review', 'Reverse Review'].includes(item.value)
      );
      // 更新表單驗證規則
      this.editForm.patchValue({approver_emplid: null, signlevel: null });
      this.editForm.get('approver_emplid')?.clearValidators();
      this.editForm.get('approver_emplid')?.updateValueAndValidity();
      this.editForm.get('signlevel')?.setValidators([Validators.required]);
      this.editForm.get('signlevel')?.updateValueAndValidity();
    }
    else {
      // 恢復完整 stepnameList
      this.filteredStepnameList = this.stepnameList;

      this.showSignLevel = true;
      // 恢復原始驗證規則
      this.editForm.get('approver_emplid')?.setValidators([Validators.required]);
      this.editForm.get('approver_emplid')?.updateValueAndValidity();
      this.editForm.get('signlevel')?.clearValidators();
      this.editForm.get('signlevel')?.updateValueAndValidity();
    }
    // 重置 step_name 以避免無效選擇
    this.editForm.get('step_name')?.reset();
  }

  pageIndexChange(value: number) {
    this.pageIndex = value;
    this.queryResultWithParam();
  }

  pageSizeChange(value: number) {
    this.pageSize = value;
    this.queryResultWithParam();
  }

  queryResultWithParam(initial: boolean = false) {
    this.isQueryLoading = true;
    let paramValue = this.queryForm.getRawValue();
    console.log(paramValue);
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
        companyList: paramValue.company
          ? this.companyList.filter(company => company === paramValue.company)
          : this.companyList,
        stepnameList: this.stepnameList
          .filter(item => !paramValue.step_name || item.value === paramValue.step_name)
          .map(item => item.name),
        signlevelList: this.categoryList
          .filter(item => !paramValue.category || item.value === paramValue.category)
          .map(item => item.name)
      }
    };

    this.service.Post(URLConst.QueryArApproverList, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        this.listTableData = res.body.data.map((item: any) => ({
          ...item,
          approver: item.approver_emplid
             ? `${item.approver_emplid}/${item.approver_name}`
             : ''
        }));
        this.showTable = true;
        this.isQueryLoading = false;
      }
    });
  }

  addRow(): void {
    this.addloading = true;
    this.editForm.reset();
    this.employeeList = [];
    this.signlevelSelection = this.treelevelList.map(tree => ({
      label: this.transSignlevelLable(tree.levelnum),
      value: tree.levelnum
    }));
    this.showModal = true;
  }

  editRow(item: ArApproverInfo): void {
    this.isSpinning = true;
    this.editloading = true;
    this.onCategoryChange(item.category);
    this.signlevelSelection = this.treelevelList.map(tree => ({
      label: this.transSignlevelLable(tree.levelnum),
      value: tree.levelnum
    }));
    this.editForm.reset({
      ...item,
      signlevel: Number(item.signlevel)
    });
    this.employeeList = [];
    this.employeeList.push({ 
      emplid: item.approver_emplid, 
      name: item.approver_name, nameA: '', 
      display: item.approver_emplid + '/' + item.approver_name
    });
    this.editForm.get('approver_emplid')?.setValue(item.approver_emplid);
    this.isSpinning = false;
    this.showModal = true;
  }

  handleCancel(): void {
    this.showModal = false;
    this.addloading = false;
    this.editloading = false;
  }

  transSignlevelLable(levelnum: any) {
    const treeLevel = this.treelevelList.find(level => level.levelnum === Number(levelnum));
    let levelName = levelnum;
    if (treeLevel) {
      switch (this.translate.currentLang) {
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
    return levelName + ' (' + levelnum + ')';
  }

  async getTreelevelData() {
    this.service.doGet(this.environmentConfig.authConfig.ersUrl + URLConst.QueryBDTreelevelAll, null).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        let result: treelevelInfo[] = [];
        if (!!res.body.data) {
          res.body.data
            .filter((o: any) => [9, 7].includes(o.levelnum))
            .map((o: any) => {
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

  handleOk(): void {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.editForm.valid) {
      const invalidControls: any[] = [];
      Object.keys(this.editForm.controls).forEach(key => {
        const control = this.editForm.controls[key];
        if (control.invalid) {
          invalidControls.push({
            name: key,
            errors: control.errors
          });
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      console.log('Invalid controls:', invalidControls);
      this.message.error(this.translate.instant('fill-in-form') + ': ' + JSON.stringify(invalidControls));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    let editFormData = this.editForm.getRawValue();
    if (editFormData.plant == null || editFormData.plant == '') {
      this.message.error('Please input plant');
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    // 確保approver_name被設置
    let approverName = editFormData.approver_name;
    if (!approverName && editFormData.approver_emplid && this.employeeList && this.employeeList.length > 0) {
      const employee = this.employeeList.find(item => item.emplid === editFormData.approver_emplid);
      if (employee) {
        approverName = employee.name;
      }
    }

    let params = {
      Id: editFormData.id,
      company: editFormData.company,
      category: editFormData.category,
      plant: editFormData.plant,
      approver_emplid: editFormData.approver_emplid,
      approver_name: approverName,
      step_name: editFormData.step_name,
      signlevel: editFormData.signlevel ? String(editFormData.signlevel) : null,
    };

    if (!this.editloading) this.addItem(params);
    else this.editItem(params);
  }

  addItem(params: any) {
    params.Id = null;
    this.service.Post(URLConst.AddEditArApprover, params).subscribe((res) => {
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
    this.service.Post(URLConst.EditDeleteArApprover, params).subscribe((res) => {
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

  deleteRow(id: string | null = null): void {
    this.deleteloading = true;
    let params: any = [];
    if (id == null) {
      params = Array.from(this.setOfCheckedId);
      this.setOfCheckedId.clear();
    }
    else {
      params.push(id);
      this.setOfCheckedId.delete(id);
    }
    this.service.Post(URLConst.DeleteArApprover, params).subscribe((res) => {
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

  deleteSelectedRows(): void {
    if (this.setOfCheckedId.size === 0) {
      return;
    }
    this.deleteRow(null);
  }

  updateCheckedSet(id: string, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(id);
    } else {
      this.setOfCheckedId.delete(id);
    }
  }

  onCurrentPageDataChange(listOfCurrentPageData: ArApproverInfo[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }

  refreshCheckedStatus(): void {
    const listOfEnabledData = this.listOfCurrentPageData.filter(({ id }) => !!id);
    this.checked = listOfEnabledData.every(({ id }) => this.setOfCheckedId.has(id || ''));
    this.indeterminate = listOfEnabledData.some(({ id }) => this.setOfCheckedId.has(id || '')) && !this.checked;
  }

  onItemChecked(id: string, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
  }

  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData.filter(({ id }) => !!id).forEach(({ id }) => this.updateCheckedSet(id || '', checked));
    this.refreshCheckedStatus();
  }

  getEmployeeNameByEmplid(emplid: string): string {
    if (!this.employeeList || this.employeeList.length === 0) {
      return '';
    }
    const employee = this.employeeList.find(item => item.emplid === emplid);
    return employee ? employee.name : '';
  }

  newGetEmployeeList(userId: string): Observable<Approver[]> {
    return this.service
      .doGet(URLConst.QueryEmployeeInfos + `?keyword=${userId}`, null)
      .pipe(
        catchError((err, caught) => {
          console.log(err);
          return [];  // 返回空陣列而不是拋出錯誤，確保不會是 undefined
        }),
        map((res: any) => {
          if (!res || !res.body || !res.body.data) {
            return [];  // 如果返回值無效，返回空陣列
          }
          return res.body.data;
        }),
        map((list: any[]) => {
          if (!Array.isArray(list)) {
            return [];  // 確保一定是陣列
          }
          return list.map((item: any) => {
            return {
              emplid: item.emplid || '',
              name: item.name || '',
              nameA: item.nameA || '',
              display: (item.emplid || '') + '/' + (item.nameA || item.name || ''),
            } as Approver;
          });
        }),
      );
  }
}
