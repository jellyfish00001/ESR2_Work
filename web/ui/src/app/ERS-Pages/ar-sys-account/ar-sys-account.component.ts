import { Component, OnInit,Injector } from '@angular/core';
import { Validators } from '@angular/forms';
import { URLConst } from 'src/app/shared/const/url.const';
import { AuthService } from 'src/app/shared/service/auth.service';

import { BaseComponent } from '../base.component';
import { detailInfo } from './classes/data-item'
import { arSysAccountInfoTableColumn } from './classes/table-column'


@Component({
  standalone: false,
  selector: 'app-ar-sys-account',
  templateUrl: './ar-sys-account.component.html',
  styleUrls: ['./ar-sys-account.component.scss']
})

export class ArSysAccountComponent extends BaseComponent implements OnInit {
  isSpinning = false;
  isQueryLoading = false;
  total: any;
  companyList: any[] = [];
  isEdit = false;
  pageIndex: number = 1;
  pageSize: number = 10;
  queryParam: any;
  index: number = 0;
  addloading = false;
  showModal: boolean = false;
  showTable = false;

  // 表格欄位
  listTableData: detailInfo[] = [];
  listTableColumn = arSysAccountInfoTableColumn;

  constructor(
    protected injector: Injector,
    private authService: AuthService,) {
    super(injector);
  }

  ngOnInit(): void {
    this.isSpinning = true;

    this.authService.CheckPermissionByRoleAndRedirect(['Admin', 'AR_FinanceAdmin']);
    this.getEmployeeInfo();

    this.infoForm = this.fb.group({
      acctcode: [null],
      acctname: [null],
      companyCode: ['']
    });

    this.editForm = this.fb.group({
      company: [null, [Validators.required]],
      acctcode: [null, [Validators.required]],
      acctname: [null, [Validators.required]]
    })
    this.getCompanyData();
  }

  protected getCompanyData(): void {
    this.service.doGet(URLConst.GetArCategoryListByUserId, null).subscribe((res) => {
      if (res && res.status === 200 && res.body?.data) {
        this.companyList = res.body.data;
        this.isSpinning = false;
      }
    });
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
    this.isSpinning = true;
    this.isQueryLoading = true;
    let paramValue = this.infoForm.getRawValue();
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        acctcode: paramValue.acctcode,
        acctname: paramValue.acctname,
        companyList: !paramValue.companyCode ? this.companyList.filter(o => o != '') : [paramValue.companyCode],
      }
    }
    this.service.Post(URLConst.QueryArSysAccountList, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: detailInfo[] = [];
        this.index = 0;
        if (!!res.body.data) {
          res.body.data.map(o => {
            result.push({
              index: ++this.index,
              acctcode: o.acctcode,
              acctname: o.acctname,
              seq: o.seq,
              stat: o.stat,
              company: o.company,
              cdate: o.cdate?.split(' ')[0] ?? '',
              cuser: o.cuser,
              muser: o.muser,
              mdate: o.mdate?.split(' ')[0] ?? '',
            })
          });
        }
        this.listTableData = result;
        this.showTable = true;
        this.isQueryLoading = false;
        this.isSpinning = false;
      }
    });
  }

  handleCancel(): void {
    this.showModal = false;
    this.addloading = false;
    this.isEdit = false;
  }

  handleOk(): void {
    this.isSpinning = true;
    this.isQueryLoading = true;
    if (!this.editForm.valid) {
      Object.values(this.editForm.controls).forEach(control => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('fill-in-form'));
      this.isSpinning = false;
      this.isQueryLoading = false;
      return;
    }
    let listFormData = this.editForm.getRawValue();
    var param = {
      acctcode: listFormData.acctcode,
      acctname: listFormData.acctname,
      company: listFormData.company,
    }
    if (!this.isEdit) this.addItem(param);
    else this.editItem(param);
    this.isEdit = false;
  }

  addItem(params: any) {
    this.service.Post(URLConst.AddEditDeleteArSysAccount, params).subscribe((res) => {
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
      this.isQueryLoading = false;
      this.isSpinning = false;
    })
  }

  editItem(params: any) {
    this.service.Post(URLConst.EditDeleteArSysAccount, params).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.queryResultWithParam();
        }
        else this.message.error(this.translate.instant('save-failed') + (res.body.message == null ? '' : res.body.message));
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.addloading = false;
      this.isQueryLoading = false;
      this.isSpinning = false;
      this.showModal = false;
    })
  }

  addRow() {
    this.showModal = true;
    this.editForm.reset();
    this.editForm.controls.company.enable();
    this.editForm.controls.acctcode.enable();
  }

  deleteRow(item: detailInfo) {
    this.isQueryLoading = true;
    this.service.Delete(URLConst.AddEditDeleteArSysAccount, item).subscribe((res) => {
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

  editRow(item: detailInfo) {
    this.isSpinning = true;
    this.isEdit = true;
    this.editForm.reset(item);
    this.editForm.controls.company.disable();
    this.editForm.controls.acctcode.disable();
    this.isSpinning = false;
    this.showModal = true;
  }

  DownloadFile() {
    let paramValue = this.infoForm.getRawValue();
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        acctcode: paramValue.acctcode,
        acctname: paramValue.acctname,
        companyList: !paramValue.companyCode ? this.companyList.filter(o => o != '') : [paramValue.companyCode],
      }
    };
    this.service.doPost(URLConst.DownloadArSysAccount, this.queryParam, true).subscribe((res) => {
      this.commonSrv.downloadFlow(res, `ar-sys-account.xlsx`);
    });
  }


}
