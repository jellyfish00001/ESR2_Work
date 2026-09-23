  /**
   * 預設 服務 & 變數 & 功能 統一包覆提供其餘的元件繼承使用。
   */

import { Injector } from '@angular/core';
import { UntypedFormBuilder,UntypedFormGroup } from '@angular/forms';
import { ActivatedRoute,Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from 'src/app/shared/service/environmentconfig.service';
import { Observable, of } from 'rxjs';
import { catchError, switchMap } from 'rxjs/operators';


export class BaseComponent {

  // 常用變數
  rno: string = '';
  currency: string = '';
  userInfo: any;
  preUrl: string = ''; // Signs Need

  // 表單
  infoForm: UntypedFormGroup; // Default
  editForm: UntypedFormGroup = null; // Edit

  // UI控制
  isSpinning: boolean = false;  // Page 整個 Loading

  // Button
  btnQueryLoading: boolean = false; // 查詢按鈕

  // Table
  showTable: boolean = false;

  isFinUser: boolean = false; // 待確認
  showTransformButton: boolean = false; // 待確認

  // 將所有依賴通過 Injector 動態注入
  public fb: UntypedFormBuilder;
  public actRoute: ActivatedRoute;
  public crypto: CryptoService;
  public translate: TranslateService;
  public commonSrv: CommonService;
  public message: NzMessageService;
  public service: WebApiService;
  public environmentConfig: EnvironmentconfigService;
  public router: Router;

  // 可以在子類中使用的通用方法和屬性
  constructor(protected injector: Injector) {
    this.fb = this.injector.get(UntypedFormBuilder);
    this.actRoute = this.injector.get(ActivatedRoute);
    this.crypto = this.injector.get(CryptoService);
    this.translate = this.injector.get(TranslateService);
    this.commonSrv = this.injector.get(CommonService);
    this.message = this.injector.get(NzMessageService);
    this.service = this.injector.get(WebApiService);
    this.environmentConfig = this.injector.get(EnvironmentconfigService);
    this.router = this.injector.get(Router);
  }

  // 取得使用者基本資訊
  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) {
      this.errorMessage( 'Can not get user information. Please refresh the page...');
      return;
    }
  }

  // 透過 URL 抓取 RNO
  getRnoInfo(): Observable<any | null> {
    return this.actRoute.queryParams.pipe(
      switchMap(params => {
        const data = params?.data ? JSON.parse(params.data) : null;
        const rno = data?.rno ? this.crypto.decrypt(data.rno) : null;

        if (!rno) {
          return of(null);
        }

        this.rno = rno;

        // 只有簽核需要
        this.preUrl = data?.preUrl ? this.crypto.decrypt(data.preUrl) : null;

        return this.commonSrv.getRnoInfo(rno).pipe(
          catchError(err => {
            this.message.error(err.message, { nzDuration: 6000 });
            return of(null);
          })
        );
      })
    );
  }

  // 透過 URL 抓取 RNO
  getArRnoInfo(): Observable<any | null> {
    return this.actRoute.queryParams.pipe(
      switchMap(params => {
        const data = params?.data ? JSON.parse(params.data) : null;
        const rno = data?.rno ? this.crypto.decrypt(data.rno) : null;

        if (!rno) {
          return of(null);
        }

        this.rno = rno;

        // 只有簽核需要
        this.preUrl = data?.preUrl ? this.crypto.decrypt(data.preUrl) : null;

        return this.commonSrv.getArRnoInfo(rno).pipe(
          catchError(err => {
            this.message.error(err.message, { nzDuration: 6000 });
            return of(null);
          })
        );
      })
    );
  }

  // 判斷是否為會計人員
  checkIsAccount(): void {
    this.commonSrv.CheckIsAccount().subscribe({
      next: (isFinUser: number) => {
        this.isFinUser = isFinUser === 1;
        this.showTransformButton = isFinUser === 1;
        if (isFinUser) {
          this.infoForm.controls.actualAmt.enable();
        }
      },
      error: (err) => {
        this.message.error(err.message, { nzDuration: 6000 });
      }
    });
  }


  /*
  ** 錯誤警示
  */
  errorMessage(error: string, dynamicParams: any[] = []): void {
    const formattedMessage = dynamicParams.length
      ? this.commonSrv.FormatString(this.translate.instant(error), ...dynamicParams)
      : this.translate.instant(error);

    this.message.error(formattedMessage, { nzDuration: 6000 });
    this.isSpinning = false
  }

}
