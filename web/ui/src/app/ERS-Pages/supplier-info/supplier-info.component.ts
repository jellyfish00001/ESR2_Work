import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { CommonService } from 'src/app/shared/service/common.service';
import { BDInfoTableColumn } from './classes/table-column';
import { VenderInfo } from './classes/data-item';
import { NzMessageService } from 'ng-zorro-antd/message';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { format } from 'date-fns';
import { NzModalService } from 'ng-zorro-antd/modal';

@Component({
  standalone: false,
  selector: 'app-supplier-info',
  templateUrl: './supplier-info.component.html',
  styleUrls: ['./supplier-info.component.scss']
})
export class SupplierInfoComponent implements OnInit {

  isSpinning = false;
  isQueryLoading = false;
  queryForm: UntypedFormGroup;
  showTable = false;
  listTableData: VenderInfo[] = [];
  total: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  checked = false;
  indeterminate = false;
  listTableColumn = BDInfoTableColumn;
  userInfo: any;
  listOfCurrentPageData: VenderInfo[] = [];
  setOfCheckedId = new Set<string>();
  showModal = false;
  addloading = false;
  editloading = false;
  deleteloading = false;
  adjustStatusLoading = false;
  showAdjustStatusModal = false;
  screenWidth: any;
  isSaveLoading: boolean = false;
  listForm: UntypedFormGroup;
  queryParam: any;
  invalidStatusOptions = [
    { label: 'valid-status-valid', value: 'valid' },
    { label: 'invalid-label', value: 'invalid' },
    { label: 'skip-invalid-label', value: 'skip' },
  ];

  constructor(public translate: TranslateService,
    private fb: UntypedFormBuilder,
    private commonSrv: CommonService,
    private message: NzMessageService,
    private Service: WebApiService,
    private modal: NzModalService,
  ) { }

  ngOnInit(): void {
    this.queryForm = this.fb.group({
      unifyCode: [null],
      venderCode: [null],
      venderName: [null],
      invalidStatus: [null],
    });
    this.listForm = this.fb.group({
      Id: [null],
      UnifyCode: [null, [Validators.required]],
      VenderCode: [null, [Validators.required]],
      VenderName: [null, [Validators.required]],
      VendorTax: [null],
    });
  }

  search(resetPage: boolean = false) {
    if (resetPage) {
      this.pageIndex = 1;
      this.setOfCheckedId.clear();
    }
    this.isQueryLoading = true;
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: this.buildQueryData(),
    }
    this.Service.doPost(URLConst.QuerySupplier, this.queryParam).subscribe({
      next: (body) => {
        if (body?.status === 2) {
          this.message.error(body.message ?? this.translate.instant('server-error'), { nzDuration: 6000 });
          this.isQueryLoading = false;
          return;
        }
        this.total = body?.total ?? 0;
        const result: VenderInfo[] = [];
        body?.data?.forEach(o => {
          result.push({
            Id: o.id,
            UnifyCode: o.unifyCode,
            VenderName: o.venderName,
            VenderCode: o.venderCode,
            VendorTax: o.vendorTax || '',
            Iscarry: o.iscarry,
            cuser: o.cuser,
            cdate: o.cdate == null ? null : format(new Date(o.cdate), 'yyyy/MM/dd'),
            muser: o.muser,
            mdate: o.mdate == null ? null : format(new Date(o.mdate), 'yyyy/MM/dd'),
            disabled: false,
            PassInvalid: !!o.passInvalid,
            IsInvalid: !!o.isInvalid,
          });
        });
        this.listTableData = result;
        this.showTable = true;
        this.refreshCheckedStatus();
        this.isQueryLoading = false;
      },
      error: (err) => {
        const detail = err?.status ? `${err.status} ${err.statusText || ''}`.trim() : '';
        this.message.error(
          this.translate.instant('operate-failed') + (detail || this.translate.instant('server-error')),
          { nzDuration: 6000 }
        );
        this.isQueryLoading = false;
      },
    });
  }

  create() {
    this.addloading = true;
    this.listForm.reset({ iscarry: 'N' });
    if (!this.listForm.controls.UnifyCode.enabled) this.listForm.controls.UnifyCode.enable();
    this.showModal = true;
  }

  update(item) {
    this.isSpinning = true;
    this.editloading = true;
    this.listForm.reset(item);
    this.isSpinning = false;
    this.showModal = true;
  }

  pageIndexChange(value) {
    this.pageIndex = value;
    this.search();
  }

  pageSizeChange(value) {
    this.pageSize = value;
    this.search(true);
  }

  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
  }

  onCurrentPageDataChange(listOfCurrentPageData: VenderInfo[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }

  refreshCheckedStatus(): void {
    const listOfEnabledData = this.listOfCurrentPageData.filter(({ disabled }) => !disabled);
    if (listOfEnabledData.length === 0) {
      this.checked = false;
      this.indeterminate = false;
      return;
    }
    this.checked = listOfEnabledData.every(({ Id }) => this.setOfCheckedId.has(Id));
    this.indeterminate = listOfEnabledData.some(({ Id }) => this.setOfCheckedId.has(Id)) && !this.checked;
  }

  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData.filter(({ disabled }) => !disabled).forEach(({ Id }) => this.updateCheckedSet(Id, checked));
    this.refreshCheckedStatus();
  }

  updateCheckedSet(id: string, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(id);
    } else {
      this.setOfCheckedId.delete(id);
    }
  }

  onItemChecked(id: string, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
  }

  handleCancel(): void {
    this.showModal = false;
    this.addloading = false;
    this.editloading = false;
  }

  handleOk(): void {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.listForm.valid) {
      Object.values(this.listForm.controls).forEach(control => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('fill-in-form'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    if (!((this.listForm.get('UnifyCode').value || '').trim()) || !((this.listForm.get('VenderCode').value || '').trim()) || !((this.listForm.get('VenderName').value || '').trim())) {
      this.message.error(this.translate.instant('fill-in-form'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    let listFormData = this.listForm.getRawValue();
    let params = {
      Id: listFormData.Id,
      UnifyCode: listFormData.UnifyCode,
      VenderCode: listFormData.VenderCode,
      VenderName: listFormData.VenderName,
      VendorTax: listFormData.VendorTax || '',
    }
    if (!this.editloading) this.addItem(params);
    else this.editItem(params);
  }

  addItem(params: any) {
    params.Id = null;
    this.Service.Post(URLConst.AddSupplier, params).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.setOfCheckedId.clear();
          this.search();
          this.showModal = false;
        }
        else this.message.error((res.body.message == null ? '' : res.body.message));
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.addloading = false;
      this.isSaveLoading = false;
      this.isSpinning = false;
    });
  }

  editItem(params: any) {
    this.Service.Post(URLConst.EditSupplier, params).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.setOfCheckedId.clear();
          this.search();
        }
        else this.message.error((res.body.message == null ? '' : res.body.message));
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.editloading = false;
      this.isSaveLoading = false;
      this.isSpinning = false;
      this.showModal = false;
    });
  }

  delete(ids: string[]) {
    this.deleteloading = true;
    this.Service.Delete(URLConst.DeleteSupplier, ids).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('delete-successfully'));
          this.setOfCheckedId.clear();
          this.search();
        }
        else this.message.error(this.translate.instant('delete-failed') + (res.body.message == null ? '' : res.body.message));
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.deleteloading = false;
      this.editloading = false;
      this.isSaveLoading = false;
      this.isSpinning = false;
      this.showModal = false;
    });
  }

  deleteConfirm(id: string): void {
    this.modal.confirm({
      nzTitle: this.translate.instant('delete-confirm'),
      nzContent: '',
      nzOnOk: () => {
        this.delete([id]);
      }
    });
  }

  batchDeleteConfirm(): void {
    if (this.setOfCheckedId.size === 0) {
      this.message.error(this.translate.instant('please-select-items-to-delete'));
      return;
    }
    const deleteCount = this.setOfCheckedId.size;
    this.modal.confirm({
      nzTitle: this.translate.instant('delete-confirm'),
      nzContent: `${this.translate.instant('confirm-batch-delete-message')} ${deleteCount} ${this.translate.instant('items')}?`,
      nzOnOk: () => {
        this.delete(Array.from(this.setOfCheckedId));
      }
    });
  }

  batchAdjustStatusConfirm(): void {
    if (this.setOfCheckedId.size === 0) {
      this.message.error(this.translate.instant('please-select-items-to-adjust'));
      return;
    }
    this.showAdjustStatusModal = true;
  }

  /**
   * 批量調整 PassInvalid：提醒=false，不提醒=true
   */
  updatePassInvalidStatus(passInvalid: boolean): void {
    this.adjustStatusLoading = true;
    const params = Array.from(this.setOfCheckedId).map(id => ({
      Id: id,
      PassInvalid: passInvalid,
    }));
    this.Service.doPost(URLConst.UpdateSupplierPassInvalid, params).subscribe({
      next: (body) => {
        if (body?.status === 2) {
          this.message.error(body.message ?? this.translate.instant('operate-failed'));
          this.adjustStatusLoading = false;
          return;
        }
        this.message.success(this.translate.instant('save-successfully'));
        this.showAdjustStatusModal = false;
        this.setOfCheckedId.clear();
        this.search();
        this.adjustStatusLoading = false;
      },
      error: () => {
        this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
        this.adjustStatusLoading = false;
      },
    });
  }

  DownloadFile() {
    this.queryParam = {
      data: this.buildQueryData(),
    }
    this.Service.doPost(URLConst.DownloadSupplier, this.queryParam).subscribe((body) => {
      if (body != null) {
        this.exportSupplierExcel(body.data);
      }
    });
  }

  /**
   * 將供應商列表匯出為 Excel
   */
  exportSupplierExcel(flow: any[]) {
    const title: string[] = [
      this.translate.instant('unifyCode'),
      this.translate.instant('venderCode'),
      this.translate.instant('venderName'),
      this.translate.instant('vendorTax'),
    ];
    const rows = (flow || []).map((item) => [
      item.unifyCode,
      item.venderCode,
      item.venderName,
      item.vendorTax || ''
    ]);
    this.commonSrv.exportTable(title, rows, 'SupplierInfo.xlsx');
  }

  /**
   * 組裝查詢參數；有效性條件未選擇時不帶 InvalidStatus。
   */
  buildQueryData(): Record<string, string> {
    const data: Record<string, string> = {
      UnifyCode: (this.queryForm.get('unifyCode').value || '').trim(),
      VenderCode: (this.queryForm.get('venderCode').value || '').trim(),
      VenderName: (this.queryForm.get('venderName').value || '').trim(),
    };
    const invalidStatus = this.queryForm.get('invalidStatus').value;
    if (invalidStatus) {
      data.InvalidStatus = invalidStatus;
    }
    return data;
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    }
  };
}
