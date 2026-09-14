import { Component, Injector, OnInit } from '@angular/core';
import { Validators } from '@angular/forms';
import { ERSConstants } from 'src/app/common/constant';
import { URLConst } from 'src/app/shared/const/url.const';
import { BaseComponent } from '../base.component';
import { ArApproverInfo } from './classes/data-item';
import { arApproverTableColumn } from './classes/table-column';
import { EmplidData } from '../../shared/classes/data-item'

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
  isEdit = false;
  addloading = false;
  total = 0;
  pageIndex = 1;
  pageSize = 10;
  queryParam: any;
  companyList: string[] = [];
  queryCompanyList: any[] = [];
  categoryList: any[] = [];
  stepnameList: any[] = [];
  filteredStepnameList: any[] = [];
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

  constructor(protected injector: Injector) {
    super(injector);
  }

  ngOnInit(): void {
    this.isSpinning = true;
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
    this.getCategoryListList();
    this.getStepNameListList();

    this.queryForm.get('category')?.valueChanges.subscribe((value: string) => {
      this.onCategoryChange(value, 'query');
    });

    this.editForm.get('category')?.valueChanges.subscribe((value: string) => {
      this.onCategoryChange(value, 'edit');
    });

    this.queryForm.valueChanges.subscribe(() => {
      this.showTable = false;
    });
  }

  getCompanyData() {
    this.commonSrv.getAuthCompanys().subscribe((res) => {
      this.companyList = res || [];
      this.queryCompanyList = res || [];
      this.isSpinning = false;
    });
  }

  ResetQueryParams(): void {
    this.showTable = false;
    this.queryForm.reset({
      company: '',
      category: null,
      step_name: null,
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

  // 模糊查詢簽核人：選取後直接帶入工號與姓名
  onSelectedUserChange(user: EmplidData | null): void {
    this.selectedApprover = user;
    this.editForm.patchValue({
      approver_emplid: user?.emplid || '',
      approver_name: user?.name || user?.nameA || '',
    });
    this.editForm.get('approver_emplid')?.markAsDirty();
    this.editForm.get('approver_emplid')?.updateValueAndValidity();
  }

  onCategoryChange(category: string, source: 'query' | 'edit' = 'edit'): void {
    const paymentOptions = ['Treasure'];
    const postOptions = ['Post Review', 'Reverse Review'];

    if (!category) {
      this.filteredStepnameList = [...this.stepnameList];
    } else if (category === 'payment') {
      this.filteredStepnameList = this.stepnameList.filter((item) => paymentOptions.includes(item.value) || paymentOptions.includes(item.name));
    } else if (category === 'post') {
      this.filteredStepnameList = this.stepnameList.filter((item) => postOptions.includes(item.value) || postOptions.includes(item.name));
    } else {
      this.filteredStepnameList = [...this.stepnameList];
    }

    if (source === 'query') {
      this.queryForm.get('step_name')?.reset();
    } else {
      this.editForm.get('step_name')?.reset();
    }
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
    const paramValue = this.queryForm.getRawValue();

    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
    }

    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        company: paramValue.company || '',
        category: paramValue.category || '',
        step_name: paramValue.step_name || '',
      }
    };

    this.service.Post(URLConst.QueryArApproverList, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        const data = res.body.data || [];
        this.total = res.body.total || data.length;
        this.listTableData = (data as ArApproverInfo[]).map((item) => ({
          ...item,
          approver: `${item.approver_emplid || ''}/${item.approver_name || ''}`,
        }));
        this.showTable = true;
      } else {
        this.listTableData = [];
        this.showTable = true;
        this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      }

      this.isQueryLoading = false;
      this.isSpinning = false;
    });
  }

  addRow() {
    this.isEdit = false;
    this.showModal = true;
    this.selectedApprover = null;
    this.editForm.reset({
      company: this.companyList[0] || null,
      plant: 'ALL',
      approver_emplid: '',
      approver_name: '',
      category: '',
      step_name: '',
      signlevel: '',
    });
  }

  editRow(item: ArApproverInfo) {
    this.isEdit = true;
    this.showModal = true;
    this.selectedApprover = {
      emplid: item.approver_emplid,
      name: item.approver_name,
      nameA: '',
      display: `${item.approver_emplid}/${item.approver_name || ''}`,
    };
    this.editForm.reset({
      id: item.id,
      company: item.company,
      plant: item.plant,
      approver_emplid: item.approver_emplid,
      approver_name: item.approver_name,
      category: item.category,
      step_name: item.step_name,
      signlevel: item.signlevel,
    });
  }

  handleCancel() {
    this.showModal = false;
    this.addloading = false;
    this.isEdit = false;
    this.selectedApprover = null;
    this.editForm.reset();
  }

  handleOk() {
    if (!this.editForm.valid) {
      Object.values(this.editForm.controls).forEach((control) => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('fill-in-form'));
      return;
    }

    const formData = this.editForm.getRawValue();
    const param = {
      id: formData.id,
      company: formData.company,
      plant: formData.plant,
      approver_emplid: formData.approver_emplid,
      approver_name: formData.approver_name,
      category: formData.category,
      step_name: formData.step_name,
      signlevel: formData.signlevel,
    };

    if (this.isEdit) {
      this.editItem(param);
    } else {
      this.addItem(param);
    }
  }

  addItem(params: any) {
    this.addloading = true;
    this.service.Post(URLConst.AddEditDeleteArApprover, params).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status === 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.queryResultWithParam(true);
          this.showModal = false;
        } else {
          this.message.error(this.translate.instant('save-failed') + (res.body.message || ''));
        }
      } else {
        this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      }
      this.addloading = false;
    });
  }

  editItem(params: any) {
    this.addloading = true;
    this.service.Post(URLConst.EditDeleteArApprover, params).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status === 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.queryResultWithParam();
          this.showModal = false;
        } else {
          this.message.error(this.translate.instant('save-failed') + (res.body.message || ''));
        }
      } else {
        this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      }
      this.addloading = false;
    });
  }

  deleteRow(item: ArApproverInfo) {
    this.isSpinning = true;
    this.service.Delete(URLConst.AddEditDeleteArApprover, item).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status === 1) {
          this.message.success(this.translate.instant('operate-successfully'));
          this.queryResultWithParam();
        } else {
          this.message.error(this.translate.instant('operate-failed') + (res.body.message || ''));
        }
      } else {
        this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      }
      this.isSpinning = false;
    });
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
    this.checked = listOfEnabledData.length > 0 && listOfEnabledData.every(({ id }) => this.setOfCheckedId.has(id || ''));
    this.indeterminate = listOfEnabledData.some(({ id }) => this.setOfCheckedId.has(id || '')) && !this.checked;
  }

  onItemChecked(id: string, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
  }

  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData.forEach(({ id }) => this.updateCheckedSet(id || '', checked));
    this.refreshCheckedStatus();
  }

  deleteSelectedRows(): void {
    if (this.setOfCheckedId.size === 0) {
      return;
    }

    const keys = Array.from(this.setOfCheckedId);
    this.isSpinning = true;

    const deleteBatch = keys.map((id) => {
      const item = this.listTableData.find((row) => row.id === id);
      if (!item) {
        return null;
      }
      return this.service.Delete(URLConst.AddEditDeleteArApprover, item);
    }).filter(Boolean);

    if (deleteBatch.length === 0) {
      this.isSpinning = false;
      return;
    }

    Promise.all(deleteBatch.map((request) => request.toPromise ? request.toPromise() : Promise.resolve(request))).then(() => {
      this.setOfCheckedId.clear();
      this.message.success(this.translate.instant('operate-successfully'));
      this.queryResultWithParam();
      this.isSpinning = false;
    }).catch(() => {
      this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.isSpinning = false;
    });
  }
}
