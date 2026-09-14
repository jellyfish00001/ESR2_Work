import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from 'src/app/shared/service/environmentconfig.service';
import { AuthService } from 'src/app/shared/service/auth.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { TranslateService } from '@ngx-translate/core';
import { format } from 'date-fns';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, UploadFilter } from 'ng-zorro-antd/upload';
import { Observable, Observer } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import { BdaccountInfoTableColumn } from './classes/table-column';
import { detailInfo, treelevelInfo } from './classes/data-item';

@Component({
  standalone: false,
  selector: 'app-bdsignlevel',
  templateUrl: './bdsignlevel.component.html',
  styleUrls: ['./bdsignlevel.component.scss']
})
export class BdsignlevelComponent implements OnInit {
  isSpinning = true;
  userInfo: any;
  queryForm: UntypedFormGroup;
  listForm: UntypedFormGroup;
  total: any;
  queryCompanyList: any[] = [];
  companyList: any[] = [];
  currList: any[] = [];
  itemList: any[] = [];
  treelevelList: treelevelInfo[] = [];
  signlevelSelection: any[] = [];
  isQueryLoading = false;
  isEdit = false;
  pageIndex: number = 1;
  pageSize: number = 10;
  queryParam: any;
  index: number = 0;
  addloading = false;
  deleteloading = false;
  listTableData: detailInfo[] = [];
  screenWidth: any;
  showModal: boolean = false;
  showTestModal: boolean = false;
  batchUploadModal: boolean = false;
  isSaveLoading: boolean = false;
  batchUploadList: NzUploadFile[] = [];
  showTable = false;
  setOfCheckedId = new Set<string>();
  checked = false;
  indeterminate = false;
  listOfCurrentPageData: any[] = [];
  listTableColumn = BdaccountInfoTableColumn;
  currentLang: string = this.translate.currentLang

  constructor(
    private EnvironmentconfigService: EnvironmentconfigService,
    private authService: AuthService,
    private commonSrv: CommonService,
    private message: NzMessageService,
    public translate: TranslateService,
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
  ) { }

  ngOnInit(): void {
    this.authService.CheckPermissionByRoleAndRedirect(['Admin', 'FinanceAdmin']);
    this.screenWidth = window.innerWidth < 700 ? window.innerWidth * 0.9 + 'px' : '700px';
    this.userInfo = this.commonSrv.getUserInfo;
    this.isSpinning = false;
    this.currList = [];
    this.queryForm = this.fb.group({
      companyCode: [""],
      currency: [null],
      item: [null]
    });

    // 监听公司代码变化，更新item列表
    this.queryForm.get('companyCode').valueChanges.subscribe(value => {
      if (value) {
        this.getItemList(value);
      }
    });

    this.listForm = this.fb.group({
      company: [null, [Validators.required]],
      deptid: [null],
      item: [null, [Validators.required]],
      signlevel: [null, [Validators.required]],
      money: [null, [Validators.required]],
      currency: [null, [Validators.required]]
    })

    this.getCompanyData();
    this.getCurrency();
    this.getItemList();
    this.loadAndProcessData();
  }

  loadContentBasedOnLanguage(lang: string) {
    this.currentLang = lang;
    this.listTableData.forEach((item) => {
      item.signlevelLabel = this.transSignlevelLable(item.signlevel);
    });
  }

  getCompanyData() {
    this.commonSrv.getAuthCompanys().subscribe(res => {
      this.queryCompanyList = res;
      this.companyList = res;
      this.isSpinning = false;
    });
  }

  getCurrency() {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.GetCurrencyList,
      null
    ).subscribe((res) => {
      if (res && res.status === 200) {
        this.currList = res.body.map((item) => item.currency);
      } else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }

  getItemList(company: string = '') {
    this.Service.doGet(URLConst.GetAuditLevelCode + `?company=${company}`, {})
      .pipe(
        map((res) => res.body.data as any[]),
        catchError((err, caught) => {
          console.log(err);
          this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
          throw err;
        }),
      )
      .subscribe((res) => {
        if (res && Array.isArray(res)) {
          this.itemList = [...res];
        } else {
          this.itemList = [];
        }
        this.isSpinning = false;
      });
  }

  //取得簽核層級對照表
  async getTreelevelData() {
    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryBDTreelevelAll, null).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        let result: treelevelInfo[] = [];
        this.index = 0;
        if (!!res.body.data) {
          res.body.data.map(o => {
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

  async loadAndProcessData() {
    try {
      await this.getTreelevelData();
    } catch (err) {
      console.error('Error loading data', err);
    }
  }

  queryResultWithCompany(initial: boolean = false) {
    if (!this.queryForm.valid) {
      Object.values(this.queryForm.controls).forEach(control => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('exist-invalid-field'));
      return;
    }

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
        companyList: !this.queryForm.get('companyCode').value ? this.companyList.filter(o => o != '') : [this.queryForm.get('companyCode').value],
        currency: paramValue.currency,
        item: paramValue.item,
        language: this.currentLang
      }
    }

    this.Service.Post(URLConst.QueryBDSignlevelList, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: detailInfo[] = [];
        this.index = 0;
        if (!!res.body.data) {
          res.body.data.forEach(o => {
            result.push({
              id: o.id,
              index: ++this.index,
              company: o.company,
              deptid: o.deptid,
              item: o.item,
              signlevel: o.signlevel,
              signlevelLabel: o.signlevel == null ? "" : this.transSignlevelLable(o.signlevel),
              money: o.money,
              currency: o.currency,
              muser: o.muser,
              mdate: !o.mdate ? null : format(new Date(o.mdate), "yyyy/MM/dd HH:mm:ss")
            })
          });
        }
        this.listTableData = result;
        this.showTable = true;
        this.isQueryLoading = false;
      }
    });
  }

  addRow() {
    this.showModal = true;
    this.listForm.reset();
    this.listForm.controls.company.enable();
    this.listForm.controls.item.enable();
    this.listForm.controls.signlevel.enable();

    // 监听公司变化，更新item列表
    this.listForm.get('company').valueChanges.subscribe(value => {
      if (value) {
        this.getItemList(value);
      }
    });

    this.signlevelSelection = []; // 清空 signlevelSelection
    this.treelevelList.forEach((item) => {
      this.signlevelSelection.push({
        label: this.transSignlevelLable(item.levelnum),
        value: item.levelnum
      });
    });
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

  editRow(item: detailInfo) {
    this.isSpinning = true;
    this.isEdit = true;

    // 先获取该公司的审批项目列表
    if (item.company) {
      this.getItemList(item.company);
    }

    this.listForm.reset(item);
    this.listForm.controls.company.disable();
    this.listForm.controls.item.disable();
    this.listForm.controls.signlevel.disable();
    this.signlevelSelection = []
    this.signlevelSelection.push({
      label: this.transSignlevelLable(this.listForm.get('signlevel').value),
      value: this.listForm.get('signlevel').value
    });
    this.isSpinning = false;
    this.showModal = true;
  }

  deleteRow(item: detailInfo = null) {
    this.isQueryLoading = true;

    let params: any = [];
    if (item == null) {
      params = Array.from(this.setOfCheckedId);

      this.Service.Delete(URLConst.DeleteByIdBDSignlevelList, params).subscribe((res) => {
        if (res && res.status === 200 && res.body != null) {
          if (res.body.status == 1) {
            this.message.success(this.translate.instant('operate-successfully'));
            this.queryResultWithCompany();
          }
          else this.message.error(this.translate.instant('operate-failed') + (res.body.message == null ? '' : res.body.message));
        }
        else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
        this.isQueryLoading = false;
      });
      return;
    }


    this.Service.Delete(URLConst.AddEditDeleteQueryBDSignlevelList, item).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('operate-successfully'));
          this.queryResultWithCompany();
        }
        else this.message.error(this.translate.instant('operate-failed') + (res.body.message == null ? '' : res.body.message));
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.isQueryLoading = false;
    });
  }

  pageIndexChange(value) {
    this.pageIndex = value;
    this.queryResultWithCompany();
  }

  pageSizeChange(value) {
    this.pageSize = value;
    this.queryResultWithCompany();
  }

  handleCancel(): void {
    this.showModal = false;
    this.addloading = false;
    this.isEdit = false;
  }

  handleOk(): void {
    this.isSpinning = true;
    this.isQueryLoading = true;
    if (!this.listForm.valid) {
      Object.values(this.listForm.controls).forEach(control => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('fill-inform'));
      this.isSpinning = false;
      this.isQueryLoading = false;
      return;
    }
    let listFormData = this.listForm.getRawValue();
    var param = {
      company: listFormData.company,
      deptid: listFormData.deptid,
      item: listFormData.item,
      signlevel: String(listFormData.signlevel),
      money: listFormData.money,
      currency: listFormData.currency
    }
    if (!this.isEdit) this.addItem(param);
    else this.editItem(param);
    this.isEdit = false;
  }

  addItem(params: any) {
    this.Service.Post(URLConst.AddEditDeleteQueryBDSignlevelList, params).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.queryResultWithCompany(true);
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
    this.Service.Post(URLConst.EditDeleteQueryBDSignlevelList, params).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.queryResultWithCompany();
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

  DownloadFile() {
    this.queryParam.data.language = this.currentLang;
    this.Service.doPost(URLConst.DownloadBDSignlevel, this.queryParam, true).subscribe((res) => {
      this.commonSrv.downloadFlow(res, `Signlevel.xlsx`);
    });
  }



  DownloadTemplate() {
    this.Service.doPost(URLConst.DownloadBDSignlevelTemp, null, true).subscribe((res) => {
      if (res.size > 0) {
        const blob = new Blob([res], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
        const objectUrl = URL.createObjectURL(blob);
        const a = document.createElement('a');
        document.body.appendChild(a);
        a.setAttribute('style', 'display:none');
        a.setAttribute('href', objectUrl);
        a.setAttribute('download', "upload-signlevel-sample.xlsx");
        a.click();
        URL.revokeObjectURL(objectUrl);
      }
    });
  }

  UploadFile() {
    this.batchUploadList = [];
    this.batchUploadModal = true;
  }
  filters: UploadFilter[] = [
    {
      name: 'type',
      fn: (fileList: NzUploadFile[]) => {
        const filterFiles = fileList.filter(w =>
          ~['application/vnd.ms-excel'].indexOf(w.type) ||
          ~['application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'].indexOf(w.type));
        if (filterFiles.length !== fileList.length) {
          this.message.error(this.translate.instant('file-format-erro-excel'));
          return filterFiles;
        }
        return fileList;
      }
    }
  ];

  handlePreview = async (file: NzUploadFile): Promise<void> => {
    const objectUrl = URL.createObjectURL(file.originFileObj);
    const a = document.createElement('a');
    document.body.appendChild(a);
    a.setAttribute('style', 'display:none');
    a.setAttribute('href', objectUrl);
    a.setAttribute('download', file.name);
    a.click();
    URL.revokeObjectURL(objectUrl);
  };

  clickBatchUpload(): void {
    this.batchUploadList = [];
    this.batchUploadModal = true;
  }

  beforeUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      let upload = !(this.batchUploadList.length > 0);
      if (!upload) this.message.error(this.translate.instant('can-upload-only-one-item'));
      observer.next(upload);
      observer.complete();
    });
  };

  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
  };

  handleFileChange(info: NzUploadChangeParam): void {
    let fileList = [...info.fileList];
    fileList = fileList.map(file => {
      file.status = "done";
      file.url = !file.url ? '...' : file.url;
      return file;
    });
    this.batchUploadList = fileList;
  }
  /**
   * 上傳批量文件
   */
  handleBatchUpload() {
    this.addloading = true;
    const formData = new FormData();
    this.batchUploadList.forEach((file: any) => { formData.append('excelFile', file.originFileObj); });
    this.Service.Post(URLConst.BatchUploadBDSignlevel, formData).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('operate-successfully'));
          this.queryResultWithCompany();
          this.batchUploadModal = false;
        }
        else this.message.error(this.translate.instant('operate-failed') + (res.body.message == null ? '' : res.body.message));
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.addloading = false;
      this.isQueryLoading = false;
      this.isSpinning = false;
    });
  }

  onCurrentPageDataChange(listOfCurrentPageData: detailInfo[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }

  refreshCheckedStatus(): void {
    const listOfEnabledData = this.listOfCurrentPageData.filter(({ disabled }) => !disabled);
    this.checked = listOfEnabledData.every(({ id }) => this.setOfCheckedId.has(id));
    this.indeterminate = listOfEnabledData.some(({ id }) => this.setOfCheckedId.has(id)) && !this.checked;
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

  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData.filter(({ disabled }) => !disabled).forEach(({ id }) => this.updateCheckedSet(id, checked));
    this.refreshCheckedStatus();
  }
}

