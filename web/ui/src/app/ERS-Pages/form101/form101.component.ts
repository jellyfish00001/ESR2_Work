import { CommonService } from 'src/app/shared/service/common.service';
import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { TableColumnModel } from 'src/app/shared/models';
import { TranslateService } from '@ngx-translate/core';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from 'src/app/shared/service/environmentconfig.service';
import { format } from 'date-fns';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { Router } from '@angular/router';
import { NzMessageService } from 'ng-zorro-antd/message';
import { SignList } from './classes/data-item';
import { SignTableColumn } from './classes/table-column';
import { BehaviorSubject, Observable } from 'rxjs';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { catchError, debounceTime, filter, map, switchMap } from 'rxjs/operators';
import { Approver } from 'src/app/shared/models/assign-step';
import { ERSConstants } from 'src/app/common/constant';
import { finalize } from 'rxjs/operators';

@Component({
  standalone: false,
  selector: 'app-form101',
  templateUrl: './form101.component.html',
  styleUrls: ['./form101.component.scss']
})
export class Form101Component implements OnInit {
  selectedRows: any[] = [];
  allChecked = false;
  searchChange$ = new BehaviorSubject('');
  SignTableColumn: TableColumnModel[] = [];
  signTableData: SignList[] = [];
  allData: SignList[] = []; // 儲存所有未過濾的數據
  pageIndex: number = 1;
  pageSize: number = 10;
  total: any;
  isSpinning = false;
  isQueryLoading: boolean = false; // 查询按钮loading
  formTypeList: any[] = [];
  companyList: any[] = []; // 公司列表
  userInfo: any;
  queryForm: UntypedFormGroup;
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate?.instant?.('can-not-be-null') || '必填',
      postingdate: this.translate?.instant?.('can-not-be-future-date') || '',
      startdate: this.translate?.instant?.('can-not-later-than-end-date') || '',
      enddate: this.translate?.instant?.('can-not-earlier-than-start-date') || '',
    }
  };
  formCodeNameMap: { [key: string]: string } = {};
  selectedFormnames: string[] = []; // 儲存多選的 formname 過濾值
  selectedScenarioTypeNames: string[] = []; // 儲存多選的報銷情景過濾值
  selectedRequiresPaperAttachment: string[] = [];
  isPaginationEnabled:boolean; // 控制分页的开关
  showTable = false;
  employeeInfoList: Approver[] = [];
  isLoading = false;
  showFlowModal = false;
  isTWRegion = false;
  isAccount1: boolean = false;
  checkboxPaper = [
    { label: 'Necessary', value: 'Y' },
    { label: 'Unnecessary', value: 'N' }
  ];

  private translateCheckboxPaper() {
    this.checkboxPaper = this.checkboxPaper.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));
  }
  isDownloading = false; // 下载按钮loading
  constructor(
    private translate: TranslateService,
    private Service: WebApiService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private crypto: CryptoService,
    private router: Router,
    private message: NzMessageService,
    private commonSrv: CommonService,
    private fb: UntypedFormBuilder,
  ) {
    // 初始化表格欄位
    this.SignTableColumn = SignTableColumn.map(column => ({ ...column }));
    this.setTableColumns();
    // 多语言初始化checkboxPaper
    this.translateCheckboxPaper();
    // 监听语言切换
    this.translate.onLangChange.subscribe(() => {
      this.setTableColumns();
      this.translateCheckboxPaper();
    });

    /**
     * 获取员工信息列表
     */
    const getEmployeeInfoList = (keyword: string): Observable<any> =>
      this.Service
        .doGet(URLConst.QueryEmployeeInfos + `?keyword=${keyword}`, null)
        .pipe(
          catchError((err, caught) => {
            console.log(err);
            throw err;
          }),
          map((res: any) => res.body.data),
          map((list: Approver[]) => list.map((item: any) => {
            return {
              emplid: item.emplid,
              name: item.name,
              nameA: item.nameA,
              display: lodashIsEmpty(lodashTrim(item.nameA)) ? item.name : item.nameA,
              deptid: item.deptid
            } as Approver;
          })
          ),
        );

    const employeeInfoList$: Observable<Approver[]> = this.searchChange$
      .asObservable()
      .pipe(
        filter((keyword: string) => !lodashIsEmpty(lodashTrim(keyword)) && keyword.length >= 2),
        debounceTime(300),
        switchMap(getEmployeeInfoList)
      );

    employeeInfoList$.subscribe(data => {
      this.employeeInfoList = data;
      this.isLoading = false;
    });
  }

  selectedUser(event: Approver) {
    // 选择用户后直接赋值 Approver 对象
    this.queryForm.patchValue({ applicantEmplid: event });
  }
  
  onSearch(value: string): void {
    this.searchChange$.next(value);
  }
  public compareFn(o1: Approver, o2: Approver): boolean {
    return !!o1 && !!o2 && o1.emplid === o2.emplid;
  }

  setTableColumns() {
    this.SignTableColumn.forEach(column => {
      column.title = column.title || `selfsignform.${column.columnKey}`;
    });
  }
  ngOnInit(): void {
    this.isSpinning = true;
    this.isPaginationEnabled = localStorage.getItem('form101Pagination')==='9999'?true:false;
    // 获取用户信息和公司列表
    this.getEmployeeInfo();
    // 判断区域权限
    const userId = this.commonSrv.getUserInfo?.emplid;
    if (userId) {
      this.getAllArea(userId);
    }
    // 初始化表单
    this.initQueryForm();
    // 检查当前用户是否为财务角色，用于控制 paper-remind 按钮显示
    this.checkIsAccount();
    // 从 localStorage 中获取分页大小
    const savedPageSize = localStorage.getItem('form101Pagination');
    if (savedPageSize) {
      this.pageSize = Number(savedPageSize); // 转换为数字并赋值
    }
    this.Query();
    this.getFormCodeList();
  }

  initQueryForm() {
    this.queryForm = this.fb.group({
      rno: [null],
      companyCode: [null], // 设为string
      applicantEmplid: [null],
      startDate: [null],
      endDate: [null],
      requirespaperattachment: [null], // 改为单选字符串
    });
  }

  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    this.getCompanyData(this.userInfo?.emplid);
  }

  getCompanyData(userId: string) {
    if (!userId) {
      return;
    }
    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetPendingCompany, { userId: userId }).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.companyList = res.body.data || [];
      }
    });
  }

  getAllArea(userId: string) {
    this.Service.doGet(URLConst.GetPermissionAreaByUserId, userId).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          const areaArr = res.body.data || [];
          this.isTWRegion = areaArr.includes('TW');
          this.isSpinning = false;
          // 只有TW区域才弹窗
          if (this.isTWRegion && !localStorage.getItem('hasShownFlowModal_form101')) {
            this.showFlowModal = true;
            localStorage.setItem('hasShownFlowModal_form101', '1');
          }
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
      }
      this.isSpinning = false;
    });
  }

  openRobotHelper() {
  window.open('https://columbus.wistron.com/presetKnowledge/3314e6fc-cf65-d5af-7622-4dda1c48a65d/', '_blank');
}

  pageIndexChange(value) {
    this.pageIndex = value;
    this.Query(); // 后端分页需要重新查询
  }

  pageSizeChange(value) {
    this.pageSize = value;

    // 将分页大小保存到 localStorage
    if( this.pageSize!==9999){
      this.isPaginationEnabled=false;
      localStorage.setItem('form101Pagination', value.toString());
    }
    this.Query(); // 后端分页需要重新查询
  }

  isRowSelectable(row: any): boolean {
    const stepName = (row?.stepname || '').trim();
    const requiresPaper = (row?.requirespaperattachment || '').trim().toUpperCase();
    return stepName === ERSConstants.FlowStep.Finance1 && requiresPaper === 'Y';
  }

    /**
   * 处理表格行checkbox勾选/取消
   * 只有 stepname === 'FINANCE 1' 且 requirespaperattachment === 'Y' 的数据才可勾选
   */
  onRowChecked(row: any, checked: boolean) {
    if (!this.isRowSelectable(row)) {
      return;
    }
    if (checked) {
      if (!this.selectedRows.includes(row)) {
        this.selectedRows.push(row);
      }
    } else {
      this.selectedRows = this.selectedRows.filter((r: any) => r !== row);
    }
  }
  // 切换分页开关
  togglePagination() {
    if (!this.isPaginationEnabled) {
      this.isPaginationEnabled=true;
      this.pageIndex = 1; // 重置页码
      this.pageSize = 9999; // 设置为总数以显示所有数据
      localStorage.setItem('form101Pagination', "9999");
    }else{
      this.isPaginationEnabled=false;
      this.pageIndex = 1; // 重置页码
      this.pageSize = 10; // 重置页码
      localStorage.setItem('form101Pagination', "10");
    }
    this.Query(); // 重新查询数据
  }

  Query() {
    // 设置加载状态为 true
    this.isSpinning = true;
    this.isQueryLoading = true;

    // 组装查询参数
    const paramValue = this.queryForm?.getRawValue?.() || {};
    const queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        rno: paramValue.rno,
        company: paramValue.companyCode,
        cemplid: paramValue.applicantEmplid?.emplid,
        startDate: paramValue.startDate,
        endDate: paramValue.endDate,
        requirespaperattachment: paramValue.requirespaperattachment // 直接传字符串
      }
    };

    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.getSelfPendingList, queryParam).subscribe(
      res => {
        this.signTableData = []; // 清空表格数据

        if (res.body.status == 1) {
          // 设置总数（确保不为空）
          this.total = res.body.total || 0;

          if (this.total === 0 || !res.body.data || res.body.data.length === 0) {
          } else {
            // 处理返回数据，直接添加到表格数据中
            res.body.data.forEach(i => {
              this.signTableData.push({
                company: i.company,
                rno: i.rno,
                category: i.formcategory,
                formname: this.formCodeNameMap[i.formcode] || i.formcode,
                scenarioTypeName: i.scenarioTypeName,
                currency: i.currency,
                amount: i.actamt,
                cuser: i.cuser,
                cname: i.cname,
                cdate: i.cdate == null ? null : format(new Date(i.cdate), "yyyy/MM/dd"),
                mdate: i.mdate == null ? null : format(new Date(i.mdate), "yyyy/MM/dd"),
                stepname: i.stepname,
                apid: i.apid,
                vendor: i.vendor,
                requirespaperattachment: i.requirespaperattachment,
                pendingDays: i.pendingDays, // 计算距今的天数并赋值
                applicantDeptId: i.applicantDeptId
              });
            });

            // 动态更新过滤选项
            this.updateFilterOptions();
          }
        }

        // 请求完成，无论成功失败，都关闭加载状态
        this.isSpinning = false;
        this.isQueryLoading = false;
        this.showTable = true;

      },
      error => {
        // 发生错误时也要关闭加载状态
        this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
        this.isSpinning = false;
        this.isQueryLoading = false;
      }
    );
  }

  updateFilterOptions() {
    this.allData = [...this.signTableData];

    // 提取唯一的表单名称
    const uniqueFormnames = [...new Set(this.signTableData.map(item => item.formname))];
    const uniqueScenarioTypeNames = [...new Set(this.signTableData.map(item => item.scenarioTypeName))];

    // `requirespaperattachment` 的唯一值为 'Y' 和 'N'
    const uniqueRequiresPaperAttachmentValues = ['Y', 'N'];

    this.SignTableColumn = this.SignTableColumn.map(column => {
      if (column.columnKey === 'formname') {
        return {
          ...column,
          nzFilters: uniqueFormnames.map(formname => ({ text: formname, value: formname }))
        };
      }
      if (column.columnKey === 'scenarioTypeName') {
        return {
          ...column,
          nzFilters: uniqueScenarioTypeNames.map(name => ({ text: name, value: name }))
        };
      }      
      if (column.columnKey === 'requirespaperattachment') {
        return {
          ...column,
          nzFilters: uniqueRequiresPaperAttachmentValues.map(value => ({
            text: value,
            value: value
          }))
        };
      }
      return column;
    });
  }


  onFilterChange(values: string[], columnKey: string) {
    if (columnKey === 'formname') {
      this.selectedFormnames = values;
    }
    if (columnKey === 'scenarioTypeName') {
      this.selectedScenarioTypeNames = values;
    }
    if (columnKey === 'requirespaperattachment') {
      this.selectedRequiresPaperAttachment = values;
    }
    this.applyFilter();
  }

  applyFilter() {
    this.signTableData = this.allData.filter(item => {
      // formname 过滤
      const formnameFilter =
        !this.selectedFormnames.length || this.selectedFormnames.includes(item.formname);

      // expname 过滤
      const scenarioTypeNameFilter =
        !this.selectedScenarioTypeNames.length || this.selectedScenarioTypeNames.includes(item.scenarioTypeName);

      // requirespaperattachment 过滤
      const requiresPaperAttachmentFilter =
        !this.selectedRequiresPaperAttachment.length ||
        this.selectedRequiresPaperAttachment.includes(item.requirespaperattachment);

      // 同时满足三种过滤条件
      return formnameFilter && scenarioTypeNameFilter && requiresPaperAttachmentFilter;
    });

    // 强制触发表格渲染
    this.signTableData = [...this.signTableData];
  }
  // 催缴纸本按钮
  dunningPaper() {
    if (!this.selectedRows || this.selectedRows.length === 0) {
      this.message.warning(this.translate.instant('请选择需要催缴的单据'));
      return;
    }
    const rnoList = this.selectedRows.map(row => row.rno);
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.RemindPaper,
      rnoList
    ).subscribe(
      (res: any) => {
        if (res && res.message) {
          this.message.info(res.message, { nzDuration: 8000 });
        } else {
          this.message.success(this.translate.instant('操作完成'));
        }
      },
      (err: any) => {
        this.message.error(this.translate.instant('server-error'));
      }
    );
  }

  // 判斷是否為會計人員（直接调接口，不通过 commonSrv 封装）
  checkIsAccount(): void {
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.CheckIsAccount, null).subscribe({
      next: (res: any) => {
        if (res?.status === 200 && res?.body?.status === 1) {
          const data = res?.body?.data;
          this.isAccount1 = data === true || data === 1 || `${data}`.toLowerCase() === 'true';
          return;
        }

        this.isAccount1 = false;
      },
      error: (err: any) => {
        this.isAccount1 = false;
        this.message.error(err?.message ?? this.translate.instant('server-error'), { nzDuration: 6000 });
      }
    });
  }

  // 全选checkbox变更
  onAllChecked(checked: boolean) {
    this.allChecked = checked;
    if (checked) {
      this.selectedRows = this.signTableData.filter((row: any) => this.isRowSelectable(row));
    } else {
      this.selectedRows = [];
    }
  }



  skipForm(item) {
    let data = {
      rno: this.crypto.encrypt(item.rno)
    };
    let target = item.apid.toLowerCase();
    this.router.navigate([`ers/${target}`], { queryParams: { data: JSON.stringify(data), preUrl: 'form101' } })
  }

  getFormCodeList() {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetFormNameList,
      null
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          // 假设res.body.data为 [{formname: '一般费用', formcode: 'CASH_1'}, ...]
          this.formTypeList = res.body.data.map(item => ({
            label: item.formname,
            value: item.formcode,
            checked: false
          }));
          // 构建formCodeNameMap
          this.formCodeNameMap = {};
          res.body.data.forEach(item => {
            this.formCodeNameMap[item.formcode] = item.formname;
          });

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

  calculateDaysFromNow(date: string): number {
    const givenDate = new Date(date);
    const currentDate = new Date();
    const timeDiff = currentDate.getTime() - givenDate.getTime();
    return Math.floor(timeDiff / (1000 * 60 * 60 * 24)); // 转换为天数
  }

    /**
     * 下載報表
     */
    download() {
      // 確保 queryParam 存在
      // 组装查询参数
      const paramValue = this.queryForm?.getRawValue?.() || {};
      const queryParam = {
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        data: {
          rno: paramValue.rno,
          company: paramValue.companyCode,
          cemplid: paramValue.applicantEmplid?.emplid,
          startDate: paramValue.startDate,
          endDate: paramValue.endDate,
          requirespaperattachment: paramValue.requirespaperattachment // 直接传字符串
        }
      };
      if (queryParam != null) {
         this.isDownloading = true;
        this.Service.doPost(
          this.EnvironmentconfigService.authConfig.ersUrl + URLConst.downloadSelfPendingList,
          queryParam,
          true
        )
        .pipe(finalize(() => {
          this.isDownloading = false;
        }))
        .subscribe((res) => {
          this.commonSrv.downloadFlow(res, `${this.translate.instant('Report')}-${format(new Date(), 'yyyyMMdd')}.xlsx`);
        });
      }
    }

}
