import { Injectable } from '@angular/core';
import { HttpService } from './http.service';
import { DatePipe } from '@angular/common';
import { HttpParams } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class ApiService {

  constructor(private http: HttpService,private datePipe: DatePipe) { }
  formatDate(date: string | number | Date){
    return this.datePipe.transform(date, 'yyyy-MM-dd');
  }

   // menuList - 初始化&查询
   initOrgetMenuList$Json() {
    const res = this.http.get(`/api/ui-permissions/query-authority?emplId=${localStorage.getItem('userEmpno')}`);
    return res;
  }

   // 頁面ID維護-初始化&查询
   initOrgetPageId$Json() {
    let url = `/api/ui-permissions/find-page-ids`;
    const res = this.http.get(url);
    return res;
  }
  // 頁面IDAll-初始化&查询
  initOrgetAllPageId$Json() {
    let url = `/api/ui-permissions/find-page-infos`;
    const res = this.http.get(url);
    return res;
  }
    // 权限页面-初始化-查询
    getAuthority$Json(params?: any) {
      const url = params ? `/api/ui-permissions/find-permissions-type?PermissionsType=${params}` : `/api/ui-permissions/find-permissions-type`;
      return this.http.get(url);
    }
    // 权限页面-新增
    addAuthority$Json(data: any) {
      return this.http.post(`/api/ui-permissions/save-permissions-type`, data);
    }
    // 权限页面-删除
    deleteAuthority$Json(id: string) {
      return this.http.delete(`/api/ui-permissions/delete-permissions-type/`, id);
    }

    // 内部权限-初始化&查询
  initOrgetInternal$Json(params?: any) {
    let url = `/api/ui-permissions/find-internal-permissions`;
    if (params?.permission && params?.userid) {
      url += `?permissionsType=${params.permission}&emplId=${params.userid}`;
    } else if (params?.permission) {
      url += `?permissionsType=${params.permission}`;
    } else if (params?.userid) {
      url += `?emplId=${params.userid}`;
    }
    const res = this.http.get(url);
    return res;
  }

  // 内部权限-用户信息获取
  getInternal$Json(id: any) {
    const url = `/api/ui-permissions/find-employee-info/${id}`;
    return this.http.get(url);
  }

  // 内部权限-新增
  addInternal$Json(data: any) {
    return this.http.post(`/api/ui-permissions/save-internal-permissions`, data);
  }
  // 内部权限-删除
  deleteInternal$Json(id: string) {
    return this.http.delete(`/api/ui-permissions/delete-internal-permissions/`, id);
  }

  // 页面权限维护-初始化&查询
  initOrgetPage$Json(params?: any) {
    let url = `/api/ui-permissions/find-page-permissions`;
    if (params?.pageid && params?.permission) {
      url += `?PageId=${params.pageid}&PermissionsType=${params.permission}`;
    } else if (params?.pageid) {
      url += `?PageId=${params.pageid}`;
    } else if (params?.permission) {
      url += `?PermissionsType=${params.permission}`;
    }
    const res = this.http.get(url);
    return res;
  }

  // 页面权限维护-新增
  addPage$Json(data: any) {
    return this.http.post(`/api/ui-permissions/save-page-permissions`, data);
  }

  // 页面权限维护-删除
  deletePage$Json(id: string) {
    return this.http.delete(`/api/ui-permissions/delete-page-permissions/`, id);
  }

  // 页面权限维护-更新
  updatePage$Json(data: any) {
    return this.http.put(`/api/ui-permissions/update-page-permissions`, data);
  }

    // 内部权限-用户信息获取
    getClientInfo$Json(data?: any) {
      let url = `/api/Client/QueryClientIdInfo`;
      let queryParams = new HttpParams();
      if(data?.eaid){
        queryParams = queryParams.set('ea_id', data.eaid);
      }
      if(data?.systemName){
        queryParams = queryParams.set('system_name', data.systemName);
      }
      url += '?' + queryParams.toString();
      return this.http.get(url);
    }
    genClientInfo$Json(data: any) {
      return this.http.post(`/api/Client/GenClientId`, data);
    }
    checkModelId$Json(data?: any) {
      return this.http.post(`/diapi/init-modelid`, data);
    }
    getModelInfo$Json(data?: any) {
      let url = `/diapi/GetModelInfo`;
      let queryParams = new HttpParams();
      if(data?.region){
        queryParams = queryParams.set('region', data.region);
      }
      if(data?.inv_type){
        queryParams = queryParams.set('inv_type', data.inv_type);
      }
      if(data?.com_model_id){
        queryParams = queryParams.set('com_model_id', data.com_model_id);
      }
      if(data?.endPoint){
        queryParams = queryParams.set('endPoint', data.endPoint);
      }
      if(data?.key){
        queryParams = queryParams.set('key', data.key);
      }
      if(data?.client_id){
        queryParams = queryParams.set('client_id', data.client_id);
      }
      url += '?' + queryParams.toString();
      return this.http.get(url);
    }

    getComposeModelList$Json(data?: any) {
      let url = `/diapi/GetComposeModelID`;
      return this.http.get(url);
    }
    getModelID$Json(data?: any) {
      let url = `/diapi/GetModelID`;
      let queryParams = new HttpParams();
      if(data!=null){
        queryParams = queryParams.set('composeModelId', data);
      }
      url += '?' + queryParams.toString();
      return this.http.get(url);
    }

    getTableColumn$Json(data?: any) {
      let url = `/diapi/GetTableColumn`;
      let queryParams = new HttpParams();
      if(data != null){
        queryParams = queryParams.set('table_name', data);
      }
      url += '?' + queryParams.toString();
      return this.http.get(url);
    }
    getTableData$Json(data?: any) {
      let url = `/diapi/GetTableData`;
      let queryParams = new HttpParams();

      if(data?.model_id){
        queryParams = queryParams.set('table_name', data.model_id);
      }
      if(data?.start_time){
        queryParams = queryParams.set('start_time', data.start_time);
      }
      if(data?.end_time){
        queryParams = queryParams.set('end_time', data.end_time);
      }
      url += '?' + queryParams.toString();
      return this.http.get(url);
    } 
    
    async getFileSteam$Json(data?: any) {
      let url = `/docapi/getfilebase`;
      let queryParams = new HttpParams();
      if(data?.fileLink){
        queryParams = queryParams.set('minioPath', data.fileLink);
      }
      url += '?' + queryParams.toString();
      var result=await this.http.getStream(url);
      return result;
    }

    async getToken$Json() {
       let data = {
        "Username": "ocrservice",
        "Password": "ocr123serviceabc"
      }

       return this.http.post(`/login`, data);
    }

    async getDataFormat$Json(data?: any) {
      let url = `/api/data-formatting/get-data-format-list`;
      let queryParams = new HttpParams();
      if(data?.model){
        queryParams = queryParams.set('model_id', data.model);
      }
      if(data?.sourceName){
        queryParams = queryParams.set('source_keyname', data.sourceName);
      }
      if(data?.targetName){
        queryParams = queryParams.set('target_keyname', data.targetName);
      }
      if(data?.rule){
        queryParams = queryParams.set('rule_name', data.rule);
      }
      url += '?' + queryParams.toString();

      return this.http.get(url);
    }

    async getRuleList$Json() {
      let url = `/api/data-formatting/get-rule-list`;
      return this.http.get(url);
    }

    async saveDataFormat$Json(data?: any) {
      let url = `/api/data-formatting/save-data-format`;
      return this.http.post(url, data);
    }
    async deleteDataFormat$Json(data?: any) {
      let url = `/api/data-formatting/delete-data-format/`;
      let queryParams = new HttpParams();
      if(data?.id){
        queryParams = queryParams.set('id', data.id);
      }
      if(data?.createUser){
        queryParams = queryParams.set('user', data.createUser);
      }
      url += '?' + queryParams.toString();
      return this.http.delete(url,"");
    }

    async updateDataFormat$Json(data?: any) {
      let url = `/api/data-formatting/update-data-format`;
      return this.http.put(url, data);
    }

    async getAllModelFields$Json() {
      let url = `/diapi/GetAllModelFields`;
      return this.http.get(url);
    }

}
