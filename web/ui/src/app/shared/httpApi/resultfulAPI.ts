import { Injectable } from '@angular/core';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { firstValueFrom, Observable } from 'rxjs';
import { map,catchError } from 'rxjs/operators';
import { URLConst } from 'src/app/shared/const/url.const';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { NzMessageService } from 'ng-zorro-antd/message';
import { TranslateService } from '@ngx-translate/core';
import { Router } from '@angular/router';
import { CommonService } from '../service/common.service'
import { BDcompanyCategory } from 'src/app/shared/classes/data-item'
import { EmplidData } from '../classes/data-item'
import _ from 'lodash';

@Injectable({
  providedIn: 'root',
})

export class resultfulAPI {
  constructor(
    private Service: WebApiService,
    private EnvironmentconfigService: EnvironmentconfigService,
    public domSanitizer: DomSanitizer,
    public translate: TranslateService,
    public CommonService: CommonService,
    private router: Router,
    private message: NzMessageService
  ) { }

  /**
   * 通用方法：模糊查詢員工數據
   * @param keyword - 查詢關鍵字
   * @param additionalParams - 可選的額外參數，用於擴展查詢
   * @returns Observable - 員工數據的可觀察流
   */
  public getEmployeeInfoList = (keyword: string): Observable<EmplidData[]> => {
    if (_.isEmpty(_.trim(keyword))) {
      // 如果關鍵字無效，直接返回一個空 Observable
      this.CommonService.errorMessage('Invalid keyword. Please enter a valid search term.');
      return new Observable<EmplidData[]>((observer) => {
        observer.next([]);
        observer.complete();
      });
    }

    return this.Service
      .doGet(`${URLConst.QueryEmployeeInfos}?keyword=${keyword}`, null)
      .pipe(
        map((res: any) => res.body.data || []), // 確保避免空值異常
        map((list: EmplidData[]) =>
          list.map((item: any) => ({
            emplid: item.emplid,
            name: item.name,
            nameA: item.nameA,
            display: _.isEmpty(_.trim(item.nameA)) ? item.name : item.nameA,
          }))
        ),
        catchError((err) => {
          // 在發生錯誤時，使用通用錯誤處理，並返回空數據流
          this.CommonService.errorMessage(err.message);
          return new Observable<EmplidData[]>((observer) => {
            observer.next([]);
            observer.complete();
          });
        })
      );
  };

}
