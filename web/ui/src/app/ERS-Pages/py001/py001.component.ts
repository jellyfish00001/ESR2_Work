import { Component, OnInit } from '@angular/core';
import { FormControl, UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { format } from 'date-fns';
import { NzModalService } from 'ng-zorro-antd/modal';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { Router } from '@angular/router';
import { CommonService } from 'src/app/shared/service/common.service';
import { AccountForm, AccountQueryForm } from './classes/data-item';
import { QueryDetailListTableColumn, AccountDetailListTableColumn } from './classes/table-column';
@Component({
  standalone: false,
  selector: 'app-py001',
  templateUrl: './py001.component.html',
  styleUrls: ['./py001.component.scss']
})
export class Py001Component implements OnInit {
  queryForm: UntypedFormGroup;
  accountListForm: UntypedFormGroup;
  companyList: any[] = [];
  banks: any[] = [];
  isSpinning = false;
  showModal: boolean = false;
  isQueryLoading = false;
  isSaveLoading: boolean = false;
  indeterminate = false;
  indeterminate1 = false;
  checked = false;
  checked1 = false;
  QueryDetailTableData: AccountQueryForm[] = [];
  AccountDetailTableData: AccountForm[] = [];
  QueryDetailListTableColumn = QueryDetailListTableColumn;
  AccountDetailListTableColumn = AccountDetailListTableColumn;
  QueryDetailTotal: number;
  AccountDetailTotal: number;
  pageIndex1: number = 1;
  pageSize1: number = 10;
  pageIndex: number = 1;
  pageSize: number = 10;
  selectSaveAccountRno = new Set<string>();
  selectSaveAccountRno1 = new Set<string>();
  userInfo: any;
  // 不拋轉 SAP 公司別清單
  NoSAPCompanyList: string[] = [];

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private EnvironmentconfigService: EnvironmentconfigService,
    public translate: TranslateService,
    private modal: NzModalService,
    private crypto: CryptoService,
    private router: Router,
    private message: NzMessageService,
    private commonSrv: CommonService,
  ) { }

  ngOnInit(): void {
    this.isSpinning = true;
    this.init();
    this.isSpinning = false;
    // 取設定檔資訊
    this.getNotToSAPCompanyList();
  }
  /**
   * @description 初始化表單
   */
  init() {
    this.queryForm = this.fb.group({
      accountant: [this.userInfo?.emplid],
      banks: [this.banks],
      companyCode: [this.companyList],
    });
    this.queryForm.controls.banks.setValue('');
    // 新增彈窗查詢表單
    this.accountListForm = this.fb.group({
      rno: [null],
      accountant: [this.userInfo?.emplid],
      startDate: [null, [this.startDateValidator]],
      endDate: [null, [this.endDateValidator]],
    })
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-future-date'),
      startdate: this.translate.instant('can-not-later-than-end-date'),
      enddate: this.translate.instant('can-not-earlier-than-start-date'),
    }
  };

  startDateValidator = (control: FormControl): { [s: string]: boolean } => {
    if (!!control.value) {
      if (control.value > new Date())
        return { date: true, error: true };
      if (!!this.accountListForm.controls.endDate.value && new Date(control.value).setHours(0, 0, 0, 0) > (new Date(this.accountListForm.controls.endDate.value)).setHours(0, 0, 0, 0))
        return { startdate: true, error: true };
      if (!this.accountListForm.controls.endDate.pristine) {
        this.accountListForm.controls.endDate!.markAsPristine();
        this.accountListForm.controls.endDate!.updateValueAndValidity();
      }
    }
  };
  endDateValidator = (control: FormControl): { [s: string]: boolean } => {
    if (!!control.value) {
      if (control.value > new Date())
        return { date: true, error: true };
      if (!!this.accountListForm.controls.startDate.value && new Date(control.value).setHours(0, 0, 0, 0) < (new Date(this.accountListForm.controls.startDate.value)).setHours(0, 0, 0, 0))
        return { enddate: true, error: true };
      if (!this.accountListForm.controls.startDate.pristine) {
        this.accountListForm.controls.startDate!.markAsPristine();
        this.accountListForm.controls.startDate!.updateValueAndValidity();;
      }
    }
  };

  /**
   * @description 獲取公司別列表
   */
  getCompanyData(NoSAPCompanyList: string[] = []) {
    this.commonSrv.getAuthCompanys().subscribe(res => {
      let allCompanies = res;
      // 只取沒拋SAP的公司別
      if (NoSAPCompanyList.length > 0) {
        this.companyList = allCompanies.filter(item => NoSAPCompanyList.includes(item));
      }
    });
  }
  /**
     * @description 當公司別變更時，觸發銀行列表的更新
     */
  ChangeBank() {
    this.GetBanksData(this.queryForm.controls.companyCode.value);
  }
  /**
   * @description 根據公司別獲取銀行列表
   */
  GetBanksData(company: string) {
    if (company == null || company == '') { return; }
    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetBanks + `?company=${company}`, null).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.banks = res.body.data;
          if (!this.banks.includes(this.queryForm.controls.banks.value))
            this.queryForm.controls.banks.setValue('');
        }
        else { this.message.error(res.body.message, { nzDuration: 6000 }); }
      }
      else { this.message.error(res.message ?? this.translate.instant('server-error'), { nzDuration: 6000 }); }
      this.isSpinning = false;
    });
  }
  pageIndexChange1(value) {
    this.pageIndex1 = value;
    this.QueryDetailList();
  }

  pageSizeChange1(value) {
    this.pageSize1 = value;
    this.QueryDetailList();
  }
  pageIndexChange(value) {
    this.pageIndex = value;
    this.QueryAccountList();
  }

  pageSizeChange(value) {
    this.pageSize = value;
    this.QueryAccountList();
  }
  deleteRow(value: string): void {
    this.isSpinning = true;
    var queryParam = [value];
    this.DeleteAccountList(queryParam);
  }

  deleteSelect(): void {
    this.isSpinning = true;
    this.DeleteAccountList(Array.from(this.selectSaveAccountRno));
  }
  DeleteAccountList(queryParam: string[]) {
    this.Service.Delete(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.DeleteAccountList, queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          queryParam.map((o) => {
            this.AccountDetailTableData = this.AccountDetailTableData.filter(i => i.rno != o);
          });
          this.message.success(this.translate.instant('tips-delete-success'));
        }
        else {
          this.message.error(res.body.message);
        }
        this.AccountDetailTableData = [...this.AccountDetailTableData];
        this.isSpinning = false;
        this.isSaveLoading = false;
      }
    });
  }

  onItemChecked(rno: string, checked: boolean): void {
    this.updateCheckedSet(rno, checked);
    this.refreshCheckedStatus();
  }
  onItemChecked1(rno: string, checked: boolean): void {
    this.updateCheckedSet1(rno, checked);
    this.refreshCheckedStatus1();
  }
  updateCheckedSet(rno: string, checked: boolean): void {
    if (checked) {
      this.selectSaveAccountRno.add(rno);
    } else {
      this.selectSaveAccountRno.delete(rno);
    }
  }
  updateCheckedSet1(rno: string, checked: boolean): void {
    if (checked) {
      this.selectSaveAccountRno1.add(rno);
    } else {
      this.selectSaveAccountRno1.delete(rno);
    }
  }
  refreshCheckedStatus(): void {
    this.checked = this.AccountDetailTableData.every(({ rno }) => this.selectSaveAccountRno.has(rno));
    this.indeterminate = this.AccountDetailTableData.some(({ rno }) => this.selectSaveAccountRno.has(rno)) && !this.checked;
  }
  refreshCheckedStatus1(): void {
    this.checked1 = this.QueryDetailTableData.every(({ rno }) => this.selectSaveAccountRno1.has(rno));
    this.indeterminate1 = this.QueryDetailTableData.some(({ rno }) => this.selectSaveAccountRno1.has(rno)) && !this.checked1;
  }
  onAllChecked(checked: boolean): void {
    this.AccountDetailTableData.forEach(({ rno }) => this.updateCheckedSet(rno, checked));
    this.refreshCheckedStatus();
  }
  onAllChecked1(checked: boolean): void {
    this.QueryDetailTableData.forEach(({ rno }) => this.updateCheckedSet1(rno, checked));
    this.refreshCheckedStatus1();
  }
  onCurrentPageDataChange(AccountDetailTableData: AccountForm[]): void {
    this.AccountDetailTableData = AccountDetailTableData;
    this.refreshCheckedStatus();
  }
  onCurrentPageDataChange1(QueryDetailTableData: AccountQueryForm[]): void {
    this.QueryDetailTableData = QueryDetailTableData;
    this.refreshCheckedStatus1();
  }
  /**
   * @description 新增打開彈窗
   */
  addItem(): void {
    this.isSpinning = true;
    this.getCompanyData(this.NoSAPCompanyList);
    this.QueryDetailTableData = [];
    this.QueryDetailTableData = [...this.QueryDetailTableData];
    this.showModal = true;
  }
  /**
   * @description 彈窗取消
   */
  handleCancel(): void {
    this.showModal = false;
    this.isSpinning = false;
  }
  /**
   * @description 彈窗確定，送出勾選單據建立入帳單
   */
  handleOk(): void {
    this.isSaveLoading = true;
    var queryParam = {
      company: this.queryForm.controls.companyCode.value == '' ? "" : this.queryForm.controls.companyCode.value,
      cemplid: this.queryForm.controls.accountant.value,
      bank: this.queryForm.controls.banks.value,
      rno: Array.from(this.selectSaveAccountRno1)
    }
    // 呼叫 API 進行入帳
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.UpdateAccountList, queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status != 1) {
          this.message.error(res.body.message, { nzDuration: 6000 });
        } else {
          this.modal.success({
            nzTitle: this.translate.instant('submit-successfully'),
            nzContent: `<p>Request NO: ${res.body.data}</p>`,
            nzOnOk: () => this.QueryAccountList(true, res.body.data)
          });
          this.showModal = false;
        }
      }
      else if (res?.status !== 200) {
        this.message.error(res.message, { nzDuration: 6000 })
      }
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }
  /**
    * @description 查詢(彈窗內)
    */
  QueryDetailList(initial: boolean = false): void {
    if (initial) {
      this.selectSaveAccountRno1.clear();
      this.pageIndex1 = 1;
      this.pageSize1 = 10;
    }
    this.isQueryLoading = true;
    var queryParam = {
      pageIndex: this.pageIndex1,
      pageSize: this.pageSize1,
      data: {
        // 不拋轉 SAP 公司別清單
        companyList: this.queryForm.controls.companyCode.value == '' ? this.companyList : [this.queryForm.controls.companyCode.value],
        cemplid: this.queryForm.controls.accountant.value,
        bank: this.queryForm.controls.banks.value,
      }
    }
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCanAccountList, queryParam).subscribe((res) => {
      this.QueryDetailTableData = [];
      if (res && res.status === 200 && res.body != null) {
        this.QueryDetailTotal = res.body.total;
        if (res.body.total == 0) {
          this.message.success(this.translate.instant('noData'), { nzDuration: 5000 });
        } else {
          res.body.data?.map(i => {
            this.QueryDetailTableData.push({
              rno: i.rno,
              formname: i.formname,
              cuser: i.cuser,
              cname: i.cname,
              cdate: format(new Date(i.cdate), "yyyy/MM/dd"),
              amount: i.actamt,
              currency: i.currency,
              company: i.company,
              signAccount: i.cemplid,
              bank: i.bank,
              apid: i.apid
            })
          });
        }

        this.QueryDetailTableData = [...this.QueryDetailTableData];
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    });
  }
  /**
   * @description 查詢(主畫面)
   */
  QueryAccountList(initial: boolean = false, RequestNo: string = '') {
    if (!this.accountListForm.valid) {
      Object.values(this.accountListForm.controls).forEach(control => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('exist-invalid-field'), { nzDuration: 6000 });
      return;
    }
    this.isQueryLoading = true;
    if (initial) {
      this.selectSaveAccountRno.clear();
      this.accountListForm.controls.rno.setValue(RequestNo);
      this.pageIndex = 1;
      this.pageSize = 10;
    }
    var queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        // 不拋轉 SAP 公司別清單
        companyList: this.queryForm.controls.companyCode.value == '' ? this.companyList : [this.queryForm.controls.companyCode.value],
        carryno: this.accountListForm.controls.rno.value,
        acctant: this.accountListForm.controls.accountant.value,
        startpostdate: this.accountListForm.controls.startDate.value,
        endpostdate: this.accountListForm.controls.endDate.value,
      }
    }
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetAccountList, queryParam).subscribe((res) => {
      this.AccountDetailTableData = [];
      if (res && res.status === 200 && res.body != null) {
        this.AccountDetailTotal = res.body.total;
        if (res.body.total == 0) {
          this.message.success(this.translate.instant('noData'), { nzDuration: 5000 });
        } else {
          res.body.data?.map(i => {
            this.AccountDetailTableData.push({
              rno: i.carryno,
              date: format(new Date(i.postdate), "yyyy/MM/dd"),
              signAccount: i.acctantanme
            })
          });
        }

        this.AccountDetailTableData = [...this.AccountDetailTableData];
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    });
  }
  /**
   * @description 下載入帳表
   */
  DownloadFile(item) {
    this.Service.Download(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.DownloadAccountList + `?carryno=${item.rno}`, {}, `${item.rno}_AccountList.xlsx`);
  }
  /**
   * @description 跳至原單據頁面
   */
  skipForm(item) {
    let data = {
      rno: this.crypto.encrypt(item.rno)
    };
    let target = item.apid.toLowerCase();
    this.router.navigate([`ers/${target}`], { queryParams: { data: JSON.stringify(data), preUrl: 'py001' } })
  }
  /**
     * 获取付款方式列表
     */
  getNotToSAPCompanyList() {
    const queryParam = {
      pageIndex: 1,
      pageSize: 10,
      data: { key: 'not_toSap' },
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryAppconfig,
      queryParam
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1 && res.body.data.length > 0) {
          // 取締一筆的數據並根據逗號分隔轉成陣列
          this.NoSAPCompanyList = res.body.data[0].value.split(',');
          this.getCompanyData(this.NoSAPCompanyList);
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }
}
