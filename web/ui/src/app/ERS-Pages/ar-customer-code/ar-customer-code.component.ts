import { Component, Injector, OnInit } from '@angular/core';
import { URLConst } from 'src/app/shared/const/url.const';
import { BaseComponent } from '../base.component';
import { detailInfo } from './classes/data-item';
import { arCustomerCodeTableColumn } from './classes/table-column';

/**
 * Customer Code主檔：查詢／分頁列表／下載
 */
@Component({
  standalone: false,
  selector: 'app-ar-customer-code',
  templateUrl: './ar-customer-code.component.html',
  styleUrls: ['./ar-customer-code.component.scss']
})
export class ArCustomerCodeComponent extends BaseComponent implements OnInit {
  /** 全頁 loading */
  isSpinning = false;
  /** 查詢按鈕 loading */
  isQueryLoading = false;
  /** 是否顯示結果區（含下載與表格） */
  showTable = false;
  /** 符合條件總筆數（後端回傳） */
  total = 0;
  /** 目前頁碼 */
  pageIndex = 1;
  /** 每頁筆數 */
  pageSize = 10;
  /** 最近一次查詢參數（保留給分頁重查） */
  queryParam: any;
  /** 當頁列表資料 */
  listTableData: detailInfo[] = [];
  /** 表格欄位定義 */
  listTableColumn = arCustomerCodeTableColumn;
  /** 公司別下拉（客戶主檔 company_code 取唯一） */
  companyList: string[] = [];

  constructor(protected injector: Injector) {
    super(injector);
  }

  ngOnInit(): void {
    this.infoForm = this.fb.group({
      customer_code: [null],
      customer_name: [null],
      company_code: [null]
    });
    this.loadCompanyList();
  }

  /**
   * 載入公司別下拉選項
   */
  loadCompanyList(): void {
    this.service.doGet(URLConst.GetArSysVcfCustomerCompanies, null).subscribe((res) => {
      if (res && res.status === 200 && res.body?.status === 1) {
        this.companyList = res.body.data || [];
      }
    });
  }

  /**
   * 分頁：切換頁碼後依目前條件重查
   */
  pageIndexChange(value: number): void {
    this.pageIndex = value;
    this.queryResultWithParam();
  }

  /**
   * 分頁：變更每頁筆數後依目前條件重查
   */
  pageSizeChange(value: number): void {
    this.pageSize = value;
    this.queryResultWithParam();
  }

  /**
   * 查詢主表；initial=true 時重置為第 1 頁
   */
  queryResultWithParam(initial: boolean = false): void {
    this.isSpinning = true;
    this.isQueryLoading = true;
    const paramValue = this.infoForm.getRawValue();
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        customer_code: paramValue.customer_code,
        customer_name: paramValue.customer_name,
        company_code: paramValue.company_code
      }
    };
    this.service.Post(URLConst.QueryArSysVcfCustomerList, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        const result: detailInfo[] = [];
        if (!!res.body.data) {
          res.body.data.forEach((o: detailInfo) => {
            result.push({ ...o });
          });
        }
        this.listTableData = result;
        this.showTable = true;
      }
      this.isQueryLoading = false;
      this.isSpinning = false;
    }, () => {
      this.isQueryLoading = false;
      this.isSpinning = false;
    });
  }

  /**
   * 依目前查詢條件下載全部資料（非僅當頁）
   */
  DownloadFile(): void {
    const downloadParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: this.infoForm.getRawValue()
    };
    this.service.doPost(URLConst.DownloadArSysVcfCustomer, downloadParam, true).subscribe((res) => {
      this.commonSrv.downloadFlow(res, this.getExcelFileName());
    });
  }

  /**
   * 下載檔名與選單 title 一致（非法字元去除）
   */
  private getExcelFileName(): string {
    const title = this.translate.instant('menu.ar-customer-code');
    return title.replace(/[\\/:*?"<>|]/g, '') + '.xlsx';
  }
}
