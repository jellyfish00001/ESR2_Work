import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { DomSanitizer } from '@angular/platform-browser';
import { Router } from '@angular/router';
import { EnvironmentconfigService } from 'src/app/shared/service/environmentconfig.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { TranslateService } from '@ngx-translate/core';
import { TableColumnModel } from 'src/app/shared/models';
import { ButtonComponent } from 'src/app/shared/components';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { debounceTime } from 'rxjs';

@Component({
  standalone: false,
  selector: 'app-proxy',
  templateUrl: './proxy.component.html',
  styleUrls: ['./proxy.component.scss']
})
export class ProxyComponent implements OnInit {
  // 初始設定
  total: any;
  addloading = false;
  listForm: UntypedFormGroup;
  pageIndex: number = 1;
  pageSize: number = 10;
  checked = false;
  showTable = false;
  indeterminate = false;
  showModal: boolean = false;
  listOfCurrentPageData: any[] = [];
  isSpinning = false
  isSaveLoading: boolean = false;
  screenWidth: any;

  //資料和form相關
  setOfCheckedId = new Set<string>();
  listTableData: ProxyList[] = [];
  peopleList: { id: string; name: string; englistname: string }[] = [];
  queryParam: any;
  userInfo: any;

  //表格設定
  bdaccountInfoTableColumn: TableColumnModel[] = [
    {
      title: this.translate.instant('system'),
      columnKey: 'system',
      columnWidth: '',
      align: 'center',
      sortFn: (a: ProxyList, b: ProxyList) =>
        a.system.localeCompare(b.system),
    },
    {
      title: this.translate.instant('proxy-reques-id'),
      columnKey: 'requesid',
      columnWidth: '',
      align: 'center',
      sortFn: (a: ProxyList, b: ProxyList) =>
        a.requesid.localeCompare(b.requesid)
    },
    {
      title: this.translate.instant('proxy-reques-name'),
      columnKey: 'requesName',
      columnWidth: '',
      align: 'center',
      sortFn: (a: ProxyList, b: ProxyList) =>
        a.requesName.localeCompare(b.requesName)
    },
    {
      title: this.translate.instant('proxy-id'),
      columnKey: 'proxyid',
      columnWidth: '',
      align: 'center',
      sortFn: (a: ProxyList, b: ProxyList) =>
        a.proxyid.localeCompare(b.proxyid),
    },
    {
      title: this.translate.instant('proxy-name'),
      columnKey: 'proxyName',
      columnWidth: '',
      align: 'center',
      sortFn: (a: ProxyList, b: ProxyList) =>
        a.proxyName.localeCompare(b.proxyName)
    },
    {
      title: this.translate.instant('date-start'),
      columnKey: 'dateStart',
      columnWidth: '',
      align: 'center',
      sortFn: (a: ProxyList, b: ProxyList) =>
        a.dateStart.localeCompare(b.dateStart)
    },
    {
      title: this.translate.instant('date-end'),
      columnKey: 'dateEnd',
      columnWidth: '',
      align: 'center',
      sortFn: (a: ProxyList, b: ProxyList) =>
        a.dateEnd.localeCompare(b.dateEnd)
    },
  ];

  listTableColumn = this.bdaccountInfoTableColumn;
  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private sanitizer: DomSanitizer,
    private EnvironmentconfigService: EnvironmentconfigService,
    private router: Router,
    private commonSrv: CommonService,
    private message: NzMessageService,
    public translate: TranslateService,
  ) { }

  // 新增代理人Button
  addRow(): void {
    this.addloading = true;
    this.listForm.reset({
      system: { value: 'ERS', disabled: true },
    });
    this.showModal = true;
  }

  // 確認新增按鈕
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
    let listFormData = this.listForm.getRawValue();
    if (listFormData.proxyid == 0 && (listFormData.company == null || listFormData.company == '')) {
      this.message.error('Please input ProxyPeople');
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    if (listFormData.sdate == 0 && (listFormData.sdate == null || listFormData.sdate == '')) {
      this.message.error('Please input Start Proxy Time');
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    if (listFormData.edate == 0 && (listFormData.edate == null || listFormData.edate == '')) {
      this.message.error('Please input End Proxy Time');
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    let params = {
      system: listFormData.system,
      proxyid: listFormData.proxySearch,
      sdate: new Date(listFormData.sdate).toLocaleString('en-US', { timeZone: 'Asia/Taipei' }),
      edate: new Date(listFormData.edate).toLocaleString('en-US', { timeZone: 'Asia/Taipei' })
    };

    this.addItem(params);
  }

  // 新增並更新 Table 表
  addItem(params: any) {
    params.Id = null;
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.AddQueryProxyConfiguration, params).subscribe((res) => {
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

  // 自動抓取資料
  queryResultWithParam(initial: boolean = false) {
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
      this.setOfCheckedId.clear();
    }

    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryProxyConfigurationList, {}).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: ProxyList[] = [];
        res.body.data?.map(o => {
          result.push({
            id: o.id,
            system: o.system,
            requesid: o.requesid,
            requesName: o.requesName,
            proxyid: o.proxyid,
            proxyName: o.proxyName,
            dateStart: this.formatDate(o.sdate),
            dateEnd: this.formatDate(o.edate),
            disabled: o.isproxy,
          });
        });

        this.listTableData = result;
        this.showTable = true;
        this.isSpinning = false;
      }
    });
  }

  // 取消按鈕
  handleCancel(): void {
    this.showModal = false;
    this.addloading = false;
  }

  // 刪除資料
  deleteRow(id: string = null): void {
    let params: any = [];
    if (id == null) {   //多选操作
      params = Array.from(this.setOfCheckedId);
      this.setOfCheckedId.clear();
    }
    else {
      params.push(id);
      this.setOfCheckedId.delete(id);
    }
    this.Service.Delete(URLConst.DeleteQueryProxyConfiguration, params).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('operate-successfully'));
          this.queryResultWithParam();
        }
        else this.message.error(this.translate.instant('operate-failed') + (res.body.message == null ? '' : res.body.message));
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
    });
  }

  // 搜索代理名單（按下 Enter 鍵觸發）
  fetchPeopleList(keyword: string) {
    if (keyword) {
      this.isSpinning = true; // 加載開始
      this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryProxyPeopleList, { information: keyword }).subscribe({
        next: (res) => {
          if (res && res.status === 200 && res.body != null) {
            this.peopleList = res.body.data?.map((o: any) => ({
              id: o.emplid,
              name: o.name,
              name_a: o.name_a
            })) ?? [];
          } else {
            this.peopleList = [];
          }
          this.isSpinning = false;
        },
        error: (err) => {
          console.error('獲取代理名單失敗:', err);
          this.peopleList = [];
          this.isSpinning = false;
        }
      });
    }
  }

  // 選擇代理後更新表單
  onProxyChange(proxyId: string) {
    const selectedProxy = this.peopleList.find(proxy => proxy.id === proxyId);
    if (selectedProxy) {
      this.listForm.patchValue({
        proxySelection: selectedProxy.id.toString(), // 如果沒檢查 `selectedProxy` 或 `.id`，將導致錯誤
      });
    }
  }

  // 日期轉換
  formatDate(dateString: string): string {
    return dateString.split('T')[0];
  }

  // 監聽開關切換的事件
  onToggle(event: boolean, id: string): void {
    const newValue = event;
    const editData = {
      Id: id,
      isproxy: newValue,
    };
    this.updateDisableStateToBackend(editData);
  }

  // 同步更新到後端邏輯（假設有服務層）
  updateDisableStateToBackend(editData: { Id: string; isproxy: boolean }): void {
    this.isSpinning = true;
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.EditQueryProxyConfigurationStatus, editData).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
        }
        else this.message.error(this.translate.instant('save-failed') + (res.body.message == null ? '' : res.body.message));
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.isSpinning = false;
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

  onCurrentPageDataChange(listOfCurrentPageData: ProxyList[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }

  refreshCheckedStatus(): void {
    const listOfEnabledData = this.listOfCurrentPageData.filter(({ disabled }) => !disabled);
    this.checked = listOfEnabledData.every(({ id }) => this.setOfCheckedId.has(id));
    this.indeterminate = listOfEnabledData.some(({ id }) => this.setOfCheckedId.has(id)) && !this.checked;
  }

  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData.filter(({ disabled }) => !disabled).forEach(({ id }) => this.updateCheckedSet(id, checked));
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

  ngOnInit(): void {
    this.isSpinning = true;
    this.screenWidth = window.innerWidth < 580 ? window.innerWidth * 0.9 + 'px' : '580px';
    this.queryResultWithParam();
    this.userInfo = this.commonSrv.getUserInfo;
    this.init();

    this.listForm.get('proxySearch')?.valueChanges
      .pipe(debounceTime(300)) // 300 毫秒防抖
      .subscribe(keyword => this.fetchPeopleList(keyword));
  }

  init() {
    this.listForm = this.fb.group({
      system: [{ value: 'ERS', disabled: true }],
      proxySearch: [null, [Validators.required]],
      sdate: [null, [Validators.required]],
      edate: [null, [Validators.required]],
    })
  }

}

export interface ProxyList {
  id: string;
  system: string;
  requesid: string;
  requesName: string;
  proxyid: string;
  proxyName: string;
  dateStart: string;
  dateEnd: string;
  disabled: string;
}
