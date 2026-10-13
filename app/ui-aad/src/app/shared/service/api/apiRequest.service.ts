import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, switchMap } from 'rxjs';
import { HttpService } from '../../utils';
import { Employee, BDInvoiceFolder } from '../../dto/base-Dto'
import { map } from 'rxjs/operators';
import { MessageService } from 'src/app/shared/service/sharedDataService/message.service';

@Injectable({
  providedIn: 'root'
})
export class ApiRequestService {

  constructor(
    private http: HttpClient,
    private api: HttpService,
    private msgService: MessageService
  ) { }

  private showErrorMessage(message: string) {
    this.msgService.showMessage(message, 'error');
  }

  //取消單據
  cancel(rno?: any): Observable<any> {
    let url = `ERS/api/cash/sign/cancel?rno=${rno}`;
    return this.api.post(url, {});
  }
  // 根据发票类型&上传发票获取发票信息
  // getInvoiceInfo(params?: any): Observable<any> {
  //   let url = `DI/AnalysisFile`;
  //   return this.api.doPost1(url, params);
  // }

  // 獲取单据详情
  getFormDetail(params?: any): Observable<any> {
    let url = `ERS/api/Cash/query`;
    return this.api.post(url, params);
  }

  // 獲取用戶单据
  getFormList(params?: any): Observable<any> {
    let url = `ERS/api/Report/request`;
    return this.api.post(url, params);
  }
  //获取签核记录
  getSignLogList(rno?: any): Observable<any> {
    let url = `ERS/api/cash/sign/logs?rno=${rno}`;
    return this.api.post(url, {});
  }

  // 抛送手机签核
  sendMobileSign(rno?: any): Observable<any> {
    let url = `ERS/api/MobileSign/sendMobileSign`;
    if (rno) {
      url = `ERS/api/MobileSign/sendMobileSign?rno=${rno}`;
    }
    return this.api.post(url, {});
  }

  // 獲取用戶信息
  getUserInfo(params?: any): Observable<any> {
    let url = `ERS/api/EmployeeInfo`;
    if (params) {
      url = `ERS/api/EmployeeInfo/${params}`;
    } else {
      url = `ERS/api/EmployeeInfo`;
    }
    return this.api.get(url);
  }

  // 獲取公司信息
  getCompany(params?: any): Observable<any> {
    let url = `ERS/api/BDCompanyCategory/GetCategoryListByUserId?userId=${params.userId}`;
    return this.api.doGet(url);
  }

  // 獲取付款方式
  getPayMethod(params?: any): Observable<any> {
    let url = `ERS/api/DataDictionary/query`;
    return this.api.post(url, params);
  }


  // project code
  getProjectCode(params?: any): Observable<any> {
    let url = `ERS/api/PjCodes`;
    let param = new HttpParams();
    if (params?.code) {
      param = param.set('code', params.code);
    }
    if (params?.company) {
      param = param.set('company', params.company);
    }
    return this.api.get(url, param);
  }

  // 获取费用类别
  getExpenseType(params?: any): Observable<any> {
    // let url = `ERS/api/bdexpensesenario/options?Companycategory=${params.company}&Category=reimbursement`;
    let url = `ERS/api/bdexpensesenario/options?Companycategory=${params.company}&Category=reimbursement&Keyword=${params.keyword ? params.keyword : ''}`;
    return this.api.doGet(url);
  }

  // 费用归属部门 (自己的部门和下属部门)
  getExpenseDepData(params?: any): Observable<any> {
    let url = `ERS/api/costDeptid`;
    let param = new HttpParams();
    if (params?.deptid) {
      param = param.set('deptid', params.deptid);
    }
    if (params?.company) {
      param = param.set('company', params.company);
    }
    return this.api.get(url, param);
  }


  // 费用归属部门 (依據編號查詢細項)
  getExpenseDepList(params?: any): Observable<any> {
    // let url = `ERS/api/costDeptid`;
    let url = `ERS/api/org/query`;
    let param = new HttpParams();
    if (params?.deptid) {
      param = param.set('deptid', params.deptid);
    }
    if (params?.company) {
      param = param.set('company', params.company);
    }
    return this.api.get(url, param);
  }

  // 获取憑證類型
  getVoucherType(param: any): Observable<any> {
    let url = `ERS/api/BDInvoiceType/invtypes`;
    let params = new HttpParams();
    if (param?.company) {
      params = params.set('company', param.company);
    }
    return this.api.get(url, params);
    // return this.api.doGet(url, params);
  }

  // 获取幣別
  getCurrency(): Observable<any> {
    let url = `ERS/api/currencys`;
    return this.api.doGet(url);
  }

  // 幣別換算匯率
  getCurrencyRate(params?: any): Observable<any> {
    let url = `ERS/api/currency/rate`;
    let param = new HttpParams();
    if (params?.ccurfrom) {
      param = param.set('ccurfrom', params.ccurfrom);
    }
    if (params?.ccurto) {
      param = param.set('ccurto', params.ccurto);
    }
    return this.api.get(url, param);
  }

  // 提交
  submitRq101(params?: any): Observable<any> {
    let url = `ERS/Submit/api/cash1/submit`;
    return this.api.doPost(url, params);
  }
  // 保存
  saveRq101(params?: any): Observable<any> {
    let url = `ERS/Submit/api/cash1/keep`;
    return this.api.doPost(url, params);
  }



  // 一般申請表單
  getGeneralExpense(params?: any): Observable<any> {
    let url = `api/v1/PermissionManagement/GeneralExpense`;
    let param = new HttpParams();
    if (params?.payeeID) {
      param = param.set('payeeID', params.payeeID);
    }
    if (params?.payeeName) {
      param = param.set('payeeName', params.payeeName);
    }
    return this.api.get(url, param);
  }
  // 提交一般申請表單
  submitGeneralExpense(params?: any): Observable<any> {
    let url = `api/v1/PermissionManagement/GeneralExpense`;
    return this.api.post(url, params);
  }



  // 獲取角色信息
  getRoleInfo(params?: any): Observable<any> {
    let url = `api/v1/PermissionManagement/Role`;
    let param = new HttpParams();
    if (params?.role) {
      param = param.set('role', params.role);
    }
    if (params?.roleID) {
      param = param.set('roleID', params.roleID);
    }
    return this.api.get(url, param);
  }


  // 查询数据
  search(params?: any): Observable<any> {
    let url = `api/v1/PermissionManagement/Authority`;
    let param = new HttpParams();
    if (params?.site) {
      param = param.set('site', params.site);
    }
    if (params?.sitecode) {
      param = param.set('sitecode', params.sitecode);
    }
    if (params?.plant) {
      param = param.set('plant', params.plant);
    }

    return this.api.get(url, param);
  }

  initOrGetUserId$Json(params?: any) {
    let url = `/api/v1/PermissionManagement/getEmplidByMailAddress`;
    const queryParams = new URLSearchParams();
    if (params?.username) {
      queryParams.set('mailAddress', params.username);
    }
    const queryString = queryParams.toString();
    if (queryString) {
      url += `?${queryString}`;
    }
    const res = this.http.get(url);
    return res;
  }

  //申请进度追踪/历史资料查询 查询条件受款人工号
  getSearchPayNumber() {
    let url = `ERS/api/Report/payeeList`;
    return this.api.doGet(url);
  }

  // 获取签核记录
  getCurrentFlowList(params?: any): Observable<any> {
    let url = `ERS/api/ApprovalFlow/getCurrentFlowList?rno=${params}`;
    return this.api.doGet(url);
  }

  /**
   * 根據 Key 確認是否吻合公司別 Value
   */
  CheckAppconfigByCompany(key: string, company: string): Observable<any> {
    const url = `ERS/api/AppConfig/checkcCmpanyValue?key=${key}&company=${company}`;
    return this.api.post(url, null);

  }
  /**
   * WTX公司檢查vcfcode是否存在
   */
  VcfCodeIsExit(company: string, payeeId: string): Observable<any> {
    const url = `ERS/api/VCFCode/VcfCodeIsExit?company=${company}&payeeId=${payeeId}`;
    return this.api.post(url, null);
  }

  /**
   * 獲取使用基本資訊
   */
  getEmployeeInfo(params?: any): Observable<Employee> {
    let url = `ERS/api/EmployeeInfo`;
    if (params) {
      url = `ERS/api/EmployeeInfo/${params}`;
    }

    return this.api.get(url).pipe(
      map((response: any) => {
        // 自動映射到 Employee 介面
        return response.body as Employee;
      }),
    );
  }

  /**
   * OCR 發票識別
   */
  getInvoiceInfo(params?: any): Observable<BDInvoiceFolder[]> {
    let url = `ERS/OCR/api/invoice/recognition`;

    return this.api.doPost1(url, params).pipe(
      map((response: any) => {
        if (!response || !response.body || response.status !== 200) {
          this.showErrorMessage(response?.body?.message || 'Unknown error occurred');
        }
        return response.body.data || [];
      }),
    );
  }
}
