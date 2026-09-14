import { Component, OnInit,Injector } from '@angular/core';
import { Validators } from '@angular/forms';
import { BaseComponent } from 'src/app/ERS-Pages/base.component';
import { URLConst } from 'src/app/shared/const/url.const';
import { debounceTime } from 'rxjs';
import { contactWindowList } from './classes/data-item'
import { contactTableColumn } from './classes/table-column'
import { BDcompanyCategory } from 'src/app/shared/classes/data-item'

@Component({
  standalone: false,
  selector: 'app-bd-contact-window',
  templateUrl: './bd-contact-window.component.html',
  styleUrls: ['./bd-contact-window.component.scss']
})
export class BdContactWindowComponent extends BaseComponent implements OnInit {

  // 元件控制
  isQueryLoading: boolean = false;
  showTable: boolean = false;
  checked: boolean = false;

  // 基本變數
  listTableData: contactWindowList[];
  listTableColumn = contactTableColumn;
  companyList = [] as BDcompanyCategory[];
  peopleList: { id: string; name: string; englistname: string }[] = [];
  total: any;
  listOfCurrentPageData: any[] = [];
  pageIndex: number = 1;
  pageSize: number = 10;
  setOfCheckedId = new Set<string>();

  constructor(injector: Injector) {
    super(injector);
  }

  ngOnInit(): void {
    this.isSpinning = false;
    this.infoForm = this.fb.group({
      companycode: [null],
    });

    this.getEmployeeInfo();
    this.getCompanyData();
  }

  // 查詢 IT 窗口
  queryResultWithParam(initial: boolean = false) {
    this.isQueryLoading = true;
    let paramValue = this.infoForm.getRawValue();
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
      this.setOfCheckedId.clear();
    }

    const queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        companyList: (() => {
          if (Array.isArray(paramValue.companycode) && paramValue.companycode.length > 0) {
            return paramValue.companycode;
          }
          if (typeof paramValue.companycode === 'string' && paramValue.companycode.trim() !== '') {
            return [paramValue.companycode];
          }
          return this.companyList.map(item => item.company).filter(company => company.trim() !== '');
        })(),
      }
    }

    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.QueryContactWindowList, queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {

        this.total = res.body.total;
        this.listTableData = res.body.data || [] as contactWindowList[];
        this.showTable = true;
        this.isQueryLoading = false;
      }
    });
  }

  // 公司別清單
  getCompanyData() {
    this.commonSrv.getCompanyList(this.userInfo.emplid).subscribe({
      next: (data) => {
        this.companyList = (data || []) as BDcompanyCategory[];
      },
      error: (err) => {
        this.message.error(err.message ?? this.translate.instant('server-error'), {
          nzDuration: 6000,
        });
      },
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

  onCurrentPageDataChange(listOfCurrentPageData: contactWindowList[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
  }
}
