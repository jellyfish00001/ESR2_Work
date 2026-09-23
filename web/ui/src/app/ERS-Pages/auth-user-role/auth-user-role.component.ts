import { Component, Injector, OnInit } from '@angular/core';
import { AuthUserRole } from './classes/data-item';
import { UserRoleTableColumn } from './classes/table-column';
import { BaseComponent } from '../base.component';
import { URLConst } from 'src/app/shared/const/url.const';
import { UntypedFormGroup, Validators } from '@angular/forms';
import { debounceTime } from 'rxjs';
import { AuthService } from 'src/app/shared/service/auth.service';
import { CommonService } from 'src/app/shared/service/common.service';

/**
 * 角色權限管理：查詢列由 GetUserRoleData master 雙向聯動；
 * 彈窗新增／編輯需先選公司，再依公司 API 載入可指派角色。
 */
@Component({
  standalone: false,
  selector: 'app-auth-user-role',
  templateUrl: './auth-user-role.component.html',
  styleUrls: ['./auth-user-role.component.scss']
})
export class AuthUserRoleComponent extends BaseComponent implements OnInit {
  isSpinning: boolean;
  action: string = '';

  // 彈跳視窗
  isModalVisible = false;
  modalFormData: any = { company: '', id: '', role: '', userkey: '' };
  modalFormFields: any[] = [];

  // 分頁
  pageIndex: number = 1;
  pageSize: number = 10;
  total: number = 0;

  // 表格
  userRoleTableData: AuthUserRole[] = [];
  userRoleTableColumn = UserRoleTableColumn;

  /** 權限範圍內全部列（空條件、大 pageSize）供查詢列下拉衍生 */
  masterList: AuthUserRole[] = [];
  allCompanies: string[] = [];
  allRoles: string[] = [];

  /** 查詢列下拉（聯動） */
  companyList: string[] = [];
  roleList: string[] = [];

  /** 彈窗：公司來自 /api/Auth/user/role/companys；角色來自 /api/Auth/roles?company= */
  modalCompanyList: string[] = [];
  modalRoleList: string[] = [];
  isModalRoleLoading = false;

  listForm: UntypedFormGroup;
  queryForm: UntypedFormGroup;
  addloading = false;
  editloading = false;
  isSaveLoading = false;
  payeeList: any = [];
  keyword: string = '';
  isQueryLoading = false;

  private isSyncingQueryDropdowns = false;
  private isSyncingModalForm = false;

  constructor(
    protected injector: Injector,
    private authService: AuthService,
    private commonService: CommonService) {
    super(injector);
  }

  /**
   * 彈窗尚未選公司時，角色下拉不可選
   */
  get isModalRoleDisabled(): boolean {
    const company = this.listForm?.controls?.company?.value;
    return !company;
  }

  async ngOnInit() {
    this.authService.CheckPermissionByRoleAndRedirect(['Admin', 'FinanceAdmin', 'AR_FinanceAdmin']);
    this.isSpinning = true;
    this.queryForm = this.fb.group({
      company: [null],
      rolekey: [null],
      userkey: [null],
    });
    this.listForm = this.fb.group({
      id: [null],
      company: [null, [Validators.required]],
      rolekey: [null, [Validators.required]],
      userkey: [null, [Validators.required]],
    });

    this.bindQueryDropdownCascade();
    this.bindModalCompanyChange();

    this.listForm.controls.userkey?.valueChanges
      .pipe(debounceTime(300))
      .subscribe(keyword => this.getPayeeList(keyword));
    this.queryForm.controls.userkey?.valueChanges
      .pipe(debounceTime(300))
      .subscribe(keyword => this.getPayeeList(keyword));

    this.loadMasterList(() => {
      this.Query();
      this.isSpinning = false;
    });
  }

  pageIndexChange(value) {
    this.pageIndex = value;
    this.Query();
  }

  pageSizeChange(value) {
    this.pageSize = value;
    if (this.pageSize !== 9999) {
      localStorage.setItem('form101Pagination', value.toString());
    }
    this.Query();
  }

  /**
   * 列表查詢：後端分頁 + 篩選；request 欄位對齊 AuthUserRoleDTO
   */
  Query() {
    this.isQueryLoading = true;
    const queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        userkey: this.queryForm.controls.userkey.value,
        rolekey: this.queryForm.controls.rolekey.value,
        company: this.queryForm.controls.company.value,
      }
    };
    this.service.Post(URLConst.AuthuserRoleQuery, queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null && res.body.status == 1) {
        this.total = res.body.total;
        this.userRoleTableData = (res.body.data || []) as AuthUserRole[];
      }
      else {
        this.errorMessage('operate-failed' + this.translate.instant('server-error'));
      }
      this.isQueryLoading = false;
    });
  }

  update(item) {
    this.listForm.enable();
    this.listForm.controls.userkey.disable();
    this.editloading = true;
    this.addloading = false;
    this.isSyncingModalForm = true;
    this.listForm.reset(item);
    this.isSyncingModalForm = false;
    this.modalRoleList = [];
    this.loadModalCompanys(() => {
      if (item?.company) {
        this.loadModalRoles(item.company, item.rolekey);
      }
    });
    this.isModalVisible = true;
  }

  delete(id: string) {
    this.service.Post(URLConst.AuthuserRoleRemove, { id: id }).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('delete-successfully'));
          this.refreshAfterMutation();
        }
        else this.message.error(this.translate.instant('delete-failed') + (res.body.message == null ? '' : res.body.message));
      }
      else this.message.error(this.translate.instant('operate-failed') + this.translate.instant('server-error'));
      this.editloading = false;
      this.isSaveLoading = false;
      this.isSpinning = false;
    });
  }

  handleOk() {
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

    const url = this.listForm.get('id')?.value == null
      ? this.environmentConfig.authConfig.ersUrl + URLConst.AuthuserRoleAdd
      : this.environmentConfig.authConfig.ersUrl + URLConst.AuthuserRoleEdit;

    const params = this.listForm.getRawValue();
    this.service.Post(url, params).subscribe({
      next: (res: any) => {
        if (res && res.body.status === 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.isModalVisible = false;
          this.refreshAfterMutation();
        } else {
          this.message.error((res.body.message == null ? '' : res.body.message));
        }
        this.isSpinning = false;
        this.isSaveLoading = false;
      },
      error: (err: any) => {
        this.errorMessage(err.message);
        this.isSpinning = false;
        this.isSaveLoading = false;
      }
    });
  }

  openModal(action: 'add' | 'edit', data?: AuthUserRole) {
    this.action = action;
    this.isModalVisible = true;

    if (action === 'add') {
      this.listForm.enable();
      this.isSyncingModalForm = true;
      this.listForm.reset();
      this.isSyncingModalForm = false;
      this.modalRoleList = [];
      this.addloading = true;
      this.editloading = false;
      this.loadModalCompanys();
    }
  }

  handleCancel() {
    this.isModalVisible = false;
  }

  /**
   * 進頁與存檔後：取權限範圍內全列建 master，並刷新查詢列下拉
   */
  private loadMasterList(done?: () => void) {
    const queryParam = {
      pageIndex: 1,
      pageSize: 9999,
      data: {
        userkey: null,
        rolekey: null,
        company: null,
      }
    };
    this.service.Post(URLConst.AuthuserRoleQuery, queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null && res.body.status == 1) {
        this.masterList = (res.body.data || []) as AuthUserRole[];
        this.rebuildBaseOptionsFromMaster();
        this.syncQueryDropdownsFromForm();
      }
      else {
        this.masterList = [];
        this.allCompanies = [];
        this.allRoles = [];
        this.companyList = [];
        this.roleList = [];
        this.errorMessage('operate-failed' + this.translate.instant('server-error'));
      }
      if (done) {
        done();
      }
    });
  }

  /**
   * 刪除／存檔後：權限閘門 + 重建 master + 重查列表
   */
  private refreshAfterMutation() {
    this.authService.CheckPermissionByRoleAndRedirect([
      'Admin',
      'FinanceAdmin',
      'AR_FinanceAdmin'
    ]);
    this.loadMasterList(() => this.Query());
  }

  private rebuildBaseOptionsFromMaster() {
    const companies = new Set<string>();
    const roles = new Set<string>();
    for (const row of this.masterList) {
      if (row.company) {
        companies.add(row.company);
      }
      if (row.rolekey) {
        roles.add(row.rolekey);
      }
    }
    this.allCompanies = Array.from(companies).sort((a, b) => a.localeCompare(b));
    this.allRoles = Array.from(roles).sort((a, b) => a.localeCompare(b));
  }

  private bindQueryDropdownCascade() {
    this.queryForm.controls.company.valueChanges.subscribe(company => {
      if (this.isSyncingQueryDropdowns) {
        return;
      }
      this.isSyncingQueryDropdowns = true;
      this.roleList = this.distinctRolesForCompany(company);
      const currentRole = this.queryForm.controls.rolekey.value;
      if (currentRole && !this.roleList.includes(currentRole)) {
        this.queryForm.controls.rolekey.setValue(null, { emitEvent: false });
      }
      // 若角色有值，公司清單應依角色收斂；僅公司變更時若無角色則公司維持全集
      if (!this.queryForm.controls.rolekey.value) {
        this.companyList = [...this.allCompanies];
      } else {
        this.companyList = this.distinctCompaniesForRole(this.queryForm.controls.rolekey.value);
      }
      this.isSyncingQueryDropdowns = false;
    });

    this.queryForm.controls.rolekey.valueChanges.subscribe(rolekey => {
      if (this.isSyncingQueryDropdowns) {
        return;
      }
      this.isSyncingQueryDropdowns = true;
      this.companyList = this.distinctCompaniesForRole(rolekey);
      const currentCompany = this.queryForm.controls.company.value;
      if (currentCompany && !this.companyList.includes(currentCompany)) {
        this.queryForm.controls.company.setValue(null, { emitEvent: false });
      }
      if (!this.queryForm.controls.company.value) {
        this.roleList = [...this.allRoles];
      } else {
        this.roleList = this.distinctRolesForCompany(this.queryForm.controls.company.value);
      }
      this.isSyncingQueryDropdowns = false;
    });
  }

  /**
   * 彈窗：選公司後才載入角色；清空公司則清空角色並禁用
   */
  private bindModalCompanyChange() {
    this.listForm.controls.company.valueChanges.subscribe(company => {
      if (this.isSyncingModalForm) {
        return;
      }
      this.listForm.controls.rolekey.setValue(null, { emitEvent: false });
      this.modalRoleList = [];
      if (company) {
        this.loadModalRoles(company);
      }
    });
  }

  /**
   * 彈窗公司別：僅 Admin / FinanceAdmin / AR_FinanceAdmin 可維護公司
   * （不含僅有 Finance 等一般角色的公司）
   */
  private loadModalCompanys(done?: () => void) {
    this.commonService.getAuthUserRoleCompanys().subscribe({
      next: (companys) => {
        this.modalCompanyList = (companys || []).slice().sort((a, b) => a.localeCompare(b));
        if (done) {
          done();
        }
      },
      error: () => {
        this.modalCompanyList = [];
        if (done) {
          done();
        }
      }
    });
  }

  /**
   * 依公司查可指派角色（/api/Auth/roles?company=）
   * @param preferredRole 編輯時保留既有 rolekey（若仍在清單內）
   */
  private loadModalRoles(company: string, preferredRole?: string) {
    if (!company) {
      this.modalRoleList = [];
      return;
    }
    this.isModalRoleLoading = true;
    this.commonService.getAuthRoles(company).subscribe({
      next: (roles) => {
        this.modalRoleList = (roles || []).slice().sort((a, b) => a.localeCompare(b));
        const keepRole = preferredRole || this.listForm.controls.rolekey.value;
        if (keepRole && this.modalRoleList.includes(keepRole)) {
          this.isSyncingModalForm = true;
          this.listForm.controls.rolekey.setValue(keepRole, { emitEvent: false });
          this.isSyncingModalForm = false;
        } else if (this.listForm.controls.rolekey.value
          && !this.modalRoleList.includes(this.listForm.controls.rolekey.value)) {
          this.listForm.controls.rolekey.setValue(null, { emitEvent: false });
        }
        this.isModalRoleLoading = false;
      },
      error: () => {
        this.modalRoleList = [];
        this.isModalRoleLoading = false;
      }
    });
  }

  /**
   * 依當前查詢條件重算下拉（master 重建或進頁）
   */
  private syncQueryDropdownsFromForm() {
    const company = this.queryForm?.controls?.company?.value;
    const rolekey = this.queryForm?.controls?.rolekey?.value;
    this.isSyncingQueryDropdowns = true;
    this.companyList = this.distinctCompaniesForRole(rolekey);
    this.roleList = this.distinctRolesForCompany(company);
    if (company && !this.companyList.includes(company)) {
      this.queryForm.controls.company.setValue(null, { emitEvent: false });
      this.roleList = this.distinctRolesForCompany(null);
    }
    if (rolekey && !this.roleList.includes(rolekey)) {
      this.queryForm.controls.rolekey.setValue(null, { emitEvent: false });
      this.companyList = this.distinctCompaniesForRole(null);
    }
    this.isSyncingQueryDropdowns = false;
  }

  private distinctRolesForCompany(company: string | null): string[] {
    if (!company) {
      return [...this.allRoles];
    }
    const roles = new Set<string>();
    for (const row of this.masterList) {
      if (row.company === company && row.rolekey) {
        roles.add(row.rolekey);
      }
    }
    return Array.from(roles).sort((a, b) => a.localeCompare(b));
  }

  private distinctCompaniesForRole(rolekey: string | null): string[] {
    if (!rolekey) {
      return [...this.allCompanies];
    }
    const companies = new Set<string>();
    for (const row of this.masterList) {
      if (row.rolekey === rolekey && row.company) {
        companies.add(row.company);
      }
    }
    return Array.from(companies).sort((a, b) => a.localeCompare(b));
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    }
  };

  getPayeeList(keyword: string) {
    if (keyword) {
      this.isSpinning = true;
      this.service.doPost(this.environmentConfig.authConfig.ersUrl + URLConst.GetPayeeInfo + `?keyword=${keyword}`, null).subscribe({
        next: (res) => {
          if (res && res.data != null) {
            this.payeeList = res.data?.map((o: any) => ({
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
}
