import { Component, OnInit, Injector, ChangeDetectorRef } from '@angular/core';
import { BaseComponent } from '../base.component';
import { UserCompanyTableColumn } from './classes/table-column';
import { AuthUserCompany } from './classes/data-item';
import { URLConst } from 'src/app/shared/const/url.const';
import { Validators } from '@angular/forms';
import { debounceTime } from 'rxjs';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item'
import { use } from 'echarts';
import { AuthService } from 'src/app/shared/service/auth.service';
import { ERSConstants } from 'src/app/common/constant';
@Component({
  standalone: false,
  selector: 'app-auth-user-company',
  templateUrl: './auth-user-company.component.html',
  styleUrls: ['./auth-user-company.component.scss']
})
export class AuthUserCompanyComponent extends BaseComponent implements OnInit{

  isSpinning: boolean;
  isQueryLoading: boolean = false;
  action: string = '';

  // 彈跳視窗
  isModalVisible = false; // 控制 Modal 彈窗顯示

  // 分頁變數
  pageIndex: number = 1;
  pageSize: number = 10;
  total: number = 0;

  // 表格欄位
  userCompanyTableData: AuthUserCompany[] = [];
  userCompanyTableColumn = UserCompanyTableColumn;
  payeeList: any = [];
  companyList: any[] = [];
  moduleList: any[] = ['Application','Others','Uber', 'AR_Application'];
  filteredEditModuleList: any[] = [];
  filteredInfoModuleList: any[] = [];
  isARAdmin: boolean = false;
  userRoleData: any[] = [];
  defaultCompany: string = '';

  constructor(
    protected injector: Injector,
    private cdr: ChangeDetectorRef,
    private authService: AuthService,) {
    super(injector);
  }

  async ngOnInit() {
    this.isSpinning = true;
    this.getEmployeeInfo();
    let queryParam = {
      pageIndex: this.pageIndex,
      pageSize: 10000,
      data: {
        userKey: null,
        roleKey: null,
        company: null,
      }
    }

    this.infoForm = this.fb.group({
      company: [null],
      module: [null],
      userkey: [null],
    });

    this.editForm = this.fb.group({
      id: [null],
      company: [null, [Validators.required]],
      module: [null, [Validators.required]],
      userkey: [null, [Validators.required]],
    });

    
    await this.service.Post(URLConst.AuthuserRoleQuery, queryParam).toPromise().then((res) => {
      if (res && res.status === 200 && res.body != null && res.body.status == 1) {
        this.userRoleData = (res.body.data || []) as any[];
        
        this.userRoleData = this.userRoleData.filter(role => role.userkey === this.userInfo?.emplid);
        console.log('userRoleData:', this.userRoleData);
      }
    });

    await this.getCompanyData();
    this.Query();
    // 監聽 userkey 輸入變化以獲取付款人列表
    this.editForm.controls.userkey?.valueChanges.pipe(debounceTime(150))
      .subscribe(keyword => this.getPayeeList(keyword));

    this.infoForm.controls.userkey?.valueChanges.pipe(debounceTime(150))
      .subscribe(keyword => this.getPayeeList(keyword));

    this.editForm.controls.company?.valueChanges.pipe(debounceTime(150))
      .subscribe(keyword => this.filterModuleList(keyword, 'edit'));
    
    this.infoForm.controls.company?.valueChanges.pipe(debounceTime(150))
      .subscribe(keyword => this.filterModuleList(keyword, 'info'));
      
    this.isSpinning = false;
  }


  pageIndexChange(value) {
    this.pageIndex = value;
    this.Query();
  }

  pageSizeChange(value) {
    this.pageSize = value;

    // 将分页大小保存到 localStorage
    if( this.pageSize!==9999){
      localStorage.setItem('form101Pagination', value.toString());
    }
    this.Query();
  }

  Query() {
    if (!this.infoForm.value.company) {
      this.errorMessage('tips.select-company-first');
      return;
    }
    const queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        company: this.infoForm.value.company || '',
        modules: this.infoForm.value.module ? [this.infoForm.value.module] : this.filteredInfoModuleList.map(c => c),
        userkey: this.infoForm.value.userkey || '',
      }
    }

    this.service.Post(URLConst.AuthuserCompany_CRUD, queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null && res.body.status == 1) {
        this.total = res.body.total;
        this.userCompanyTableData = (res.body.data || []) as AuthUserCompany[];
      }
      else {
        this.errorMessage( 'operate-failed' + this.translate.instant('server-error'));
      }
    });
  }

  delete(data?: AuthUserCompany) {
    this.isSpinning = true;
    const url = this.environmentConfig.authConfig.ersUrl + URLConst.AuthuserCompany_CRUD + '/remove';
    const params = {
      id: data.id,
      userkey: data.userkey,
    };

    this.service.Post(url, params).subscribe({
      next: (res: any) => {
        if (res && res.status === 200) {
          this.Query();
        }
        this.isSpinning = false;
        this.isModalVisible = false;
      },
      error: (err: any) => {
        this.errorMessage(err.message);
        this.isSpinning = false;
      }
    });
  }

  // 處理彈窗 OK 邏輯
  handleOk() {
    this.isSpinning = true;
    const url = this.environmentConfig.authConfig.ersUrl + URLConst.AuthuserCompany_CRUD + '/' + this.action;
    let params: any = {};
    params = this.editForm.getRawValue();

    this.service.Post(url, params).subscribe({
      next: (res: any) => {
        if (res && res.status === 200) {
          this.Query();
        }
        this.isSpinning = false;
        this.isModalVisible = false;
      },
      error: (err: any) => {
        this.errorMessage(err.message);
        this.isSpinning = false;
      }
    });
  }

  // 處理彈窗取消
  handleCancel() {
    this.isModalVisible = false;
  }

  // 打開彈窗
  openModal(action: 'add' | 'edit', data?: AuthUserCompany) {
    this.action = action;
    switch (action) {
      case 'add':
        this.editForm.reset();
        this.editForm.reset();
        break;
      case 'edit':
        this.editForm.patchValue({
          id: data?.id,
          company: data?.company,
          module: data?.module,
          userkey: data?.userkey,
        });
        break;
    }
    this.isModalVisible = true;
  }

  onPayeeChange(user: string) {
    const selectedProxy = this.payeeList.find(user => user.payeeid === user);
  }

  getPayeeList(keyword: string) {
    if (keyword) {
      this.isSpinning = true;
      this.service.doPost(this.environmentConfig.authConfig.ersUrl + URLConst.GetPayeeInfo + `?keyword=${keyword}`, null).subscribe({
        next: (res) => {
          if (res && res.data != null) { // 判断 res.data 是否存在
            this.payeeList = res.data?.map((o: any) => ({ // 直接使用 res.data
              payeeid: o.payeeid,
              payeename: o.payeename,
              payeename_EN: o.payeename_EN,
              bank: o.bank,
              payeedept: o.payeedept,
            })) ?? [];
          } else {
            this.payeeList = [];
          }
          this.isSpinning = false;
        },
        error: (err) => {
          this.payeeList = [];
          this.isSpinning = false;
        }
      });
    }
  }

  async getCompanyData() {
    const res = await this.commonSrv.getAuthUserRoleCompanys().toPromise();
    this.companyList = res;
    this.defaultCompany = this.companyList.length > 0 ? this.companyList[0] : null;
    this.infoForm.get('company')?.setValue(!this.infoForm.value.company ? this.companyList[0] : this.infoForm.value.company);
    this.filterModuleList(this.infoForm.value.company, 'info');

  }


  filterModuleList(value: string, key: string) {
    let mapCompanyRoleData = this.userRoleData.filter(role => role.company === value);
    let mapRoleKeys = mapCompanyRoleData.map(role => role.rolekey);
    console.log('mapRoleKeys:', mapRoleKeys);
    if (mapRoleKeys.includes(ERSConstants.AuthRole.Admin)) {
      if (key === 'edit') {
        this.filteredEditModuleList = this.moduleList;
      }
      if (key === 'info') {
        this.filteredInfoModuleList = this.moduleList;
      }
    } else if (mapRoleKeys.includes(ERSConstants.AuthRole.AR_FinanceAdmin)) {
      if (key === 'edit') {
        this.filteredEditModuleList = this.moduleList.filter(module => module === 'AR_Application');
      }
      if (key === 'info') {
        this.filteredInfoModuleList = this.moduleList.filter(module => module === 'AR_Application');
      }
    } else if (mapRoleKeys.includes(ERSConstants.AuthRole.FinanceAdmin)) {
      if (key === 'edit') {
        this.filteredEditModuleList = this.moduleList.filter(module => module !== 'AR_Application');
      }
      if (key === 'info') {
        this.filteredInfoModuleList = this.moduleList.filter(module => module !== 'AR_Application');
      }
    }
    if ((this.filteredEditModuleList.length === 0 || !this.filteredEditModuleList.includes(this.editForm.controls.module.value)) && key === 'edit') {
      this.editForm.controls.module.setValue(null);
    }
    if ((this.filteredInfoModuleList.length === 0 || !this.filteredInfoModuleList.includes(this.infoForm.controls.module.value)) && key === 'info') {
      this.infoForm.controls.module.setValue(null);
    }
  }
}
