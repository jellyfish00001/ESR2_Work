import { Component } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { BDInfoTableColumn } from './classes/table-column';
import { TranslateService } from '@ngx-translate/core';
import { CommonService } from 'src/app/shared/service/common.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { DataInfo } from './classes/data-item';
import { format } from 'date-fns';

@Component({
  standalone: false,
  selector: 'app-corporate-registration-info',
  templateUrl: './corporate-registration-info.component.html',
  styleUrls: ['./corporate-registration-info.component.scss']
})
export class CorporateRegistrationInfoComponent {

  isSpinning = false;
  queryForm: UntypedFormGroup;
  isQueryLoading = false;
  showTable = false;
  pageIndex: number = 1;
  pageSize: number = 10;
  listTableData: DataInfo[] = [];
  total: any;
  listTableColumn = BDInfoTableColumn;
  userInfo: any;
  showModal = false;
  listOfCurrentPageData: DataInfo[] = [];
  setOfCheckedId = new Set<string>();
  checked = false;
  indeterminate = false;
  queryParam: any;

  constructor(public translate: TranslateService,
    private fb: UntypedFormBuilder,
    private commonSrv: CommonService,
    private message: NzMessageService,
    private Service: WebApiService,
    private modal: NzModalService,
  ) { }

  ngOnInit(): void {
    this.queryForm = this.fb.group({
      unifyNo: [null],
      name: [null],
    });

  }

  search() {
    this.isQueryLoading = true;
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        unifyNo: (this.queryForm.get('unifyNo').value || '').trim(),
        name: (this.queryForm.get('name').value || '').trim(),
      }
    }
    this.Service.Post(URLConst.GetCorporateRegistration, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: DataInfo[] = [];
        res.body.data?.map(o => {
          result.push({
            Id: o.id,
            UnifiedNo: o.unifiedNo,
            Name: o.name,
            UsesInvoice: o.usesInvoice,
            cuser: o.cuser,
            cdate: o.cdate == null ? null : format(new Date(o.cdate), "yyyy/MM/dd"),
            muser: o.muser,
            mdate: o.mdate == null ? null : format(new Date(o.mdate), "yyyy/MM/dd"),
            disabled: false,
          })
        });
        this.listTableData = result;
        this.showTable = true;
        this.isQueryLoading = false;
      }
      else {
        this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
        this.isQueryLoading = false;
      }
    });
  }
  create() { }
  DownloadFile() { }

  pageIndexChange(value) {
    this.pageIndex = value;
    this.search();
  }

  pageSizeChange(value) {
    this.pageSize = value;
    this.search();
  }

  onCurrentPageDataChange(listOfCurrentPageData: DataInfo[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }

  update(item) {
    this.isSpinning = true;
    this.isSpinning = false;
    this.showModal = true;
  }

  delete(id: string) {
    let ids: string[] = []
    ids.push(id);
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
      this.isSpinning = false;
      this.showModal = false;
    });
  }

  refreshCheckedStatus(): void {
    const listOfEnabledData = this.listOfCurrentPageData.filter(({ disabled }) => !disabled);
    this.checked = listOfEnabledData.every(({ Id }) => this.setOfCheckedId.has(Id));
    this.indeterminate = listOfEnabledData.some(({ Id }) => this.setOfCheckedId.has(Id)) && !this.checked;
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    }
  };
}
