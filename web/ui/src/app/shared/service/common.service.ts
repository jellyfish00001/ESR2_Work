import { Injectable } from '@angular/core';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { firstValueFrom, Observable, of, throwError } from 'rxjs';
import { map, switchMap, catchError } from 'rxjs/operators';
import { URLConst } from 'src/app/shared/const/url.const';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { NzMessageService } from 'ng-zorro-antd/message';
import { TranslateService } from '@ngx-translate/core';
import { Router } from '@angular/router';
import { saveAs } from 'file-saver';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item'
import ExcelJS from 'exceljs';
import { format } from 'date-fns';
import { EXCEL_MIME_XLSX } from 'src/app/shared/utils/excel.util';

const getBase64 = (file: File): Promise<string | ArrayBuffer | null> =>
  new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.readAsDataURL(file);
    reader.onload = () => resolve(reader.result);
    reader.onerror = (error) => reject(error);
  });
@Injectable({
  providedIn: 'root',
})
export class CommonService {
  constructor(
    private Service: WebApiService,
    private EnvironmentconfigService: EnvironmentconfigService,
    public domSanitizer: DomSanitizer,
    public translate: TranslateService,
    private router: Router,
    private message: NzMessageService
  ) { }

  private _userInfo: any;
  private _companyByPermission: any;

  public set setUserData(info: any) {
    this._userInfo = info;
  }

  public set setCompanyData(data: any) {
    this._companyByPermission = data;
  }

  public get getUserInfo() {
    if (localStorage.getItem('userInfo') != null) {
      this.setUserData = JSON.parse(localStorage.getItem('userInfo'));
    }
    if (!!this._userInfo) {
      this._userInfo['isMobile'] = this.CheckIsMobile();
    }
    return this._userInfo;
  }
  public get getUserCompany() {
    if (localStorage.getItem('userInfo') != null) {
      var temp = JSON.parse(localStorage.getItem('userInfo'));
      return temp.company;
    }
    return null;
  }

  public get getCompanyQueryOptionsByPermission() {
    if (localStorage.getItem('companyByPermission') != null) {
      this.setCompanyData = JSON.parse(
        localStorage.getItem('companyByPermission')
      );
    }
    return this._companyByPermission;
  }

  public get getCompanyAddOptionsByPermission() {
    if (localStorage.getItem('companyByPermission') != null) {
      this.setCompanyData = JSON.parse(
        localStorage.getItem('companyByPermission')
      );
    }
    return this._companyByPermission;
  }

  changeDomain(url: string): string {
    if (this.EnvironmentconfigService.authConfig.ismicroservices) {
      if (url.startsWith('https://ers-ww-web.k8s-prd.k8s.wistron.com/')) {
        url = url.replace(
          'https://smarters.wistron.com',
          this.EnvironmentconfigService.authConfig.webUrl
        );
      }
      if (url.startsWith('https://ers-ww-web.k8s-qas.k8s.wistron.com/')) {
        url = url.replace(
          'https://smartersq.wistron.com',
          this.EnvironmentconfigService.authConfig.webUrl
        );
      }
      if (url.startsWith('https://ers-ww-web.k8s-dev.k8s.wistron.com')) {
        url = url.replace(
          'https://smartersd.wistron.com',
          this.EnvironmentconfigService.authConfig.webUrl
        );
      }
    }
    return url;
  }
  /**
   * 取得使用者資訊
   */
  getEmployeeInfo(): any {
    // company、emplid、deptid、cname、phone、curr、costdeptid、isaccount、timezone、isproxy、proxylist
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.GetEmployeeInfo,
      null
    ).subscribe((res) => {
      let result;
      if (res && res.status === 200) {
        localStorage.setItem('userInfo', JSON.stringify(res.body));
        result = res.body;
      }
      return result;
    });
  }

  getNetWorkStatus(): any {
    this.Service.doGet(URLConst.GetNetWorkStatus, null).subscribe((res) => {
      let result;
      if (res && res.status === 200) {
        localStorage.setItem('intranet', res.body);
        result = res.body;
      }
      return result;
    });
  }

  getEmployeeInfoById(userId: string): Observable<any> {
    // company、emplid、deptid、cname、phone、curr、costdeptid、isaccount、timezone、isproxy、proxylist
    return this.Service.doGet(
      URLConst.GetEmployeeInfoById + `${userId}`,
      null
    ).pipe(
      map((res) => {
        if (res && res.status === 200) {
          return res.body;
        } else {
          return null;
        }
      })
    );
  }

  // 透過工號查使用者 company
  getCompanyByEmloyeeInfo(): Observable<any> {
    return this.Service.doGet(URLConst.GetCompanyByid, null).pipe(
      map((res) => {
        if (res && res.status === 200) {
          return res.body.data;
        } else {
          return null;
        }
      })
    );
  }

  getCompanyList(userId: string): Observable<BDcompanyCategory[]> {
    return this.Service.doGet(URLConst.QueryCategoryListByUserId, { userId: userId }).pipe(
      map((res) => {
        let result = [];
        if (res && res.status === 200 && !!res.body) {
          result = res.body.data;
        } else {
          this.message.error(
            res.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
        }
        return result;
      })
    );
  }

  excludeWHKHFromFormCompanyList<T>(companyList: T[] = []): T[] {
    return companyList.filter((company) => {
      const companyCategory = typeof company === 'string'
        ? company
        : (company as { companyCategory?: string })?.companyCategory;
      return companyCategory !== 'WHKH';
    });
  }

  // 透過工號查使用者 company Admin 權限
  getCompanyListAdmin(userId: string): Observable<{ companyList: BDcompanyCategory[] }> {
    return this.Service.doGet(URLConst.QueryCategoryListAdminByUserId, { userId }).pipe(
      map((res) => {
        let result: BDcompanyCategory[] = [];
        if (res && res.status === 200 && !!res.body) {
          result = res.body.data;
        } else {
          this.message.error(
            res.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
        }
        return { companyList: result }; // 包裝成物件
      })
    );
  }

  getAuthCompanys(): Observable<string[]> {
    return this.Service.doGet(URLConst.GetAuthCompany, null).pipe(
      map((res) => {
        let result = [];
        if (res && res.status === 200 && !!res.body) {
          result = res.body;
        } else {
          this.message.error(
            res.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
        }
        return result;
      })
    );
  }

  /**
   * 角色權限管理可維護公司：僅 Admin / FinanceAdmin / AR_FinanceAdmin 對應公司
   */
  getAuthUserRoleCompanys(): Observable<string[]> {
    return this.Service.doGet(URLConst.AuthuserRoleCompanys, null).pipe(
      map((res) => {
        let result = [];
        if (res && res.status === 200 && !!res.body) {
          result = res.body;
        } else {
          this.message.error(
            res.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
        }
        return result;
      })
    );
  }

  getUberCompanys(): Observable<string[]> {
    return this.Service.doGet(URLConst.GetUberGroup, null).pipe(
      map((res) => {
        let result = [];
        if (res && res.status === 200 && !!res.body) {
          result = res.body.data || [];
        } else {
          this.message.error(
            res.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
        }
        return result;
      })
    );
  }

  getUberApplicationCompanys(): Observable<string[]> {
    return this.Service.doGet(URLConst.GetUberApplicationCompany, null).pipe(
      map((res) => {
        let result = [];
        if (res && res.status === 200 && !!res.body) {
          result = res.body.data || [];
        } else {
          this.message.error(
            res.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
        }
        return result;
      })
    );
  }

  /**
   * 查詢畫面公司別勾選清單共用：合併 getAuthCompanys + getCompanyList，依 primary 取預設公司。
   * @param userId 登入者 emplid
   * @returns Observable<{ companyList: { label: string, value: string }[], defaultCompany: string | null }>
   */
  getCompanyDataForQuery(userId: string): Observable<{ companyList: { label: string; value: string }[]; defaultCompany: string | null }> {
    return this.getAuthCompanys().pipe(
      switchMap((othersCompanys) =>
        this.getCompanyList(userId || '').pipe(
          map((categoryData: BDcompanyCategory[]) => {
            const data = categoryData || [];
            const categoryCompanys = data.map((o) => o.companyCategory);
            const merged = Array.from(new Set([...othersCompanys, ...categoryCompanys]));
            const companyList = merged.map((o) => ({ label: o, value: o }));
            const sorted = [...data].sort((a, b) => {
              if (a.primary !== b.primary) return a.primary === true ? -1 : 1;
              if (a.companyCategory < b.companyCategory) return -1;
              if (a.companyCategory > b.companyCategory) return 1;
              return 0;
            });
            const defaultCompany =
              sorted.length > 0 && sorted[0].primary && merged.includes(sorted[0].companyCategory)
                ? sorted[0].companyCategory
                : null;
            return { companyList, defaultCompany };
          }),
          catchError((err) => {
            console.error('获取公司类别列表失败', err);
            const companyList = (othersCompanys || []).map((o) => ({ label: o, value: o }));
            return of({ companyList, defaultCompany: null });
          })
        )
      ),
      catchError((err) => {
        console.error('获取其他公司列表失败', err);
        this.message.error(this.translate.instant('failed-to-get-company-list'), { nzDuration: 6000 });
        return throwError(() => err);
      })
    );
  }

  /**
   * 取得可指派角色清單；有 company 時後端會驗證可管理該公司
   */
  getAuthRoles(company?: string): Observable<string[]> {
    const params = company ? { company } : null;
    return this.Service.doGet(URLConst.GetAuthRole, params).pipe(
      map((res) => {
        let result = [];
        if (res && res.status === 200 && !!res.body) {
          result = res.body;
        } else {
          this.message.error(
            res.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
        }
        return result;
      })
    );
  }

  getApplyQueryFormCompanys(): Observable<string[]> {
    return this.Service.doGet(URLConst.GetCompanyByArea, null).pipe(
      map((res) => {
        let result = [];
        if (res && res.status === 200 && !!res.body) {
          if (res.body.status == 1) {
            result = res.body.data;
          } else {
            this.message.error(res.body.message, { nzDuration: 6000 });
          }
        } else {
          this.message.error(
            res.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
        }
        return result;
      })
    );
  }

  getManagerList(userId: string): Observable<string[]> {
    return this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetManager,
      { user: userId }
    ).pipe(
      map((res) => {
        if (res && res.status === 200) {
          return res.body;
        } else {
          return [];
        }
      })
    );
  }

  getResignationList(userId: string): Observable<string[]> {
    return this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetResignation,
      { user: userId }
    ).pipe(
      map((res) => {
        if (res && res.status === 200) {
          return res.body;
        } else {
          return [];
        }
      })
    );
  }

  getEmployeeList(userId: string): Observable<string[]> {
    return this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetManager,
      { user: userId }
    ).pipe(
      map((res) => {
        if (res && res.status === 200) {
          return res.body.map((o) => {
            return {
              emplid: o.emplid,
              name: o.name,
              label: o.emplid + '/' + o.name,
            };
          });
        } else {
          return [];
        }
      })
    );
  }

  async getPicBase64(file: File): Promise<any> {
    return await getBase64(file);
  }

  getFileUrl(file: File): SafeResourceUrl {
    const fileType = file.type;
    const blob = new Blob([file], { type: fileType || 'application/*' });
    let fileUrl = this.domSanitizer.bypassSecurityTrustResourceUrl(
      window.URL.createObjectURL(blob)
    );
    return fileUrl;
  }

  getSafeResourceUrl(url: string): SafeResourceUrl {
    const safeUrl = this.domSanitizer.bypassSecurityTrustResourceUrl(url);
    return safeUrl;
  }

  FormatString(str: string, ...val: any[]) {
    for (let index = 0; index < val.length; index++) {
      str = str.replace(`{${index}}`, val[index]);
    }
    return str;
  }

  getFileData = (url, fileName, filetype): Promise<File> =>
    new Promise((resolve, reject) => {
      if (!!filetype) {
        var xhr = new XMLHttpRequest();
        var blob = null;
        var xhr = new XMLHttpRequest();
        xhr.open('GET', url);
        xhr.setRequestHeader('Accept', filetype);
        xhr.responseType = 'blob';
        xhr.onload = () => {
          if (xhr.status === 200) {
            blob = xhr.response;
            let file = new File([blob], fileName, { type: filetype });
            resolve(file);
          }
        };
        xhr.send();
      }
    });

  async openFileWithHeicDirectDownload(fileUrl: string, fileName?: string): Promise<void> {
    if (!fileUrl) {
      return;
    }

    const normalizedName = this.normalizeDownloadFileName(fileName);
    if (this.isLikelyHeicSource(normalizedName, fileUrl)) {
      this.downloadFromUrl(fileUrl, normalizedName);
      return;
    }

    try {
      const res = await fetch(fileUrl, { cache: 'no-store' });
      if (!res.ok) {
        window.open(fileUrl, '_blank');
        return;
      }

      const fileBlob = await res.blob();
      if (await this.isHeicBlob(fileBlob)) {
        this.downloadBlob(fileBlob, normalizedName);
        return;
      }
    } catch {
      window.open(fileUrl, '_blank');
      return;
    }

    window.open(fileUrl, '_blank');
  }

  private normalizeDownloadFileName(fileName?: string): string {
    const normalized = (fileName ?? '').toString().trim();
    return normalized || 'invoice-file';
  }

  private isLikelyHeicSource(fileName: string, fileUrl: string): boolean {
    const name = (fileName ?? '').toLowerCase();
    const url = (fileUrl ?? '').toLowerCase();
    return name.endsWith('.heic') || name.endsWith('.heif') || url.includes('.heic') || url.includes('.heif');
  }

  private async isHeicBlob(blob: Blob): Promise<boolean> {
    const header = new Uint8Array(await blob.slice(0, 12).arrayBuffer());
    if (header.length < 12) {
      return false;
    }

    const brand = String.fromCharCode(...Array.from(header.slice(4, 12))).toLowerCase();
    return [
      'ftypheic',
      'ftypheix',
      'ftyphevc',
      'ftyphevx',
      'ftypmif1',
      'ftypmsf1',
    ].includes(brand);
  }

  private downloadFromUrl(url: string, fileName: string): void {
    const a = document.createElement('a');
    document.body.appendChild(a);
    a.style.display = 'none';
    a.href = url;
    a.download = fileName;
    a.click();
    document.body.removeChild(a);
  }

  private downloadBlob(blob: Blob, fileName: string): void {
    const blobUrl = URL.createObjectURL(blob);
    const a = document.createElement('a');
    document.body.appendChild(a);
    a.style.display = 'none';
    a.href = blobUrl;
    a.download = fileName;
    a.click();
    URL.revokeObjectURL(blobUrl);
    document.body.removeChild(a);
  }

  Approval(data, preUrl, formData: any = null, onComplete?: () => void) {
    let url = URLConst.SignApi;
    let param = data;
    if (!!formData) {
      url = URLConst.Approval704;
      param = formData;
    }
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + url,
      param
    ).subscribe({
      next: (res) => {
        if (res != null && res.status === 200) {
          var result = res.body;
          if (result.status == 1) {
            this.message.success(this.translate.instant('submit-successfully'));
            if (!!preUrl) {
              this.router.navigateByUrl('ers/' + preUrl);
            } else {
              this.router.navigateByUrl('ers/form101');
            }
          } else {
            this.message.error(result.message, { nzDuration: 5000 });
          }
        } else {
          this.message.error(res.message, { nzDuration: 5000 });
        }
        if (onComplete) { onComplete(); }
      },
      error: () => {
        if (onComplete) { onComplete(); }
      }
    });
  }
  Reject(data, preUrl, onComplete?: () => void) {
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.RejectApi,
      data
    ).subscribe({
      next: (res) => {
        if (res != null && res.status === 200) {
          var result = res.body;
          if (result.status == 1) {
            this.message.success(this.translate.instant('submit-successfully'));
            if (!!preUrl) {
              this.router.navigateByUrl('ers/' + preUrl);
            } else {
              this.router.navigateByUrl('ers/form101');
            }
          } else {
            this.message.error(result.message, { nzDuration: 5000 });
          }
        } else {
          this.message.error(res.message, { nzDuration: 5000 });
        }
        if (onComplete) { onComplete(); }
      },
      error: () => {
        if (onComplete) { onComplete(); }
      }
    });
  }

  OperableTypeReject(data, preUrl, onComplete?: () => void) {
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.OperableTypeReject,
      data
    ).subscribe({
      next: (res) => {
        if (res != null && res.status === 200) {
          var result = res.body;
          if (result.status == 1) {
            this.message.success(this.translate.instant('submit-successfully'));
            if (!!preUrl) {
              this.router.navigateByUrl('ers/' + preUrl);
            } else {
              this.router.navigateByUrl('ers/form101');
            }
          } else {
            this.message.error(result.message, { nzDuration: 5000 });
          }
        } else {
          this.message.error(res.message, { nzDuration: 5000 });
        }
        if (onComplete) { onComplete(); }
      },
      error: () => {
        if (onComplete) { onComplete(); }
      }
    });
  }

  Return(data, preUrl, onComplete?: () => void) {
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.ReturnApi,
      data
    ).subscribe({
      next: (res) => {
        if (res != null && res.status === 200) {
          var result = res.body;
          if (result.status == 1) {
            this.message.success(this.translate.instant('submit-successfully'));
            if (!!preUrl) {
              this.router.navigateByUrl('ers/' + preUrl);
            } else {
              this.router.navigateByUrl('ers/form101');
            }
          } else {
            this.message.error(result.message, { nzDuration: 5000 });
          }
        } else {
          this.message.error(res.message, { nzDuration: 5000 });
        }
        if (onComplete) { onComplete(); }
      },
      error: () => {
        if (onComplete) { onComplete(); }
      }
    });
  }

  Review(data, preUrl, onComplete?: () => void) {
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.ReviewApi,
      data
    ).subscribe({
      next: (res) => {
        if (res != null && res.status === 200) {
          var result = res.body;
          if (result.status == 1) {
            this.message.success(this.translate.instant('submit-successfully'));
            if (!!preUrl) {
              this.router.navigateByUrl('ers/' + preUrl);
            } else {
              this.router.navigateByUrl('ers/form101');
            }
          } else {
            this.message.error(result.message, { nzDuration: 5000 });
          }
        } else {
          this.message.error(res.message, { nzDuration: 5000 });
        }
        if (onComplete) { onComplete(); }
      },
      error: () => {
        if (onComplete) { onComplete(); }
      }
    });
  }

  UberReturn(data, preUrl, onComplete?: () => void) {
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.UberReturnApi,
      data
    ).subscribe({
      next: (res) => {
        if (res != null && res.status === 200) {
          var result = res.body;
          if (result.status == 1) {
            this.message.success(this.translate.instant('submit-successfully'));
            if (!!preUrl) {
              this.router.navigateByUrl('ers/' + preUrl);
            } else {
              this.router.navigateByUrl('ers/form101');
            }
          } else {
            this.message.error(result.message, { nzDuration: 5000 });
          }
        } else {
          this.message.error(res.message, { nzDuration: 5000 });
        }
        if (onComplete) { onComplete(); }
      },
      error: () => {
        if (onComplete) { onComplete(); }
      }
    });
  }


  OperableTypeReturn(data, preUrl, onComplete?: () => void) {
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.OperableTypeReturn,
      data
    ).subscribe({
      next: (res) => {
        if (res != null && res.status === 200) {
          var result = res.body;
          if (result.status == 1) {
            this.message.success(this.translate.instant('submit-successfully'));
            if (!!preUrl) {
              this.router.navigateByUrl('ers/' + preUrl);
            } else {
              this.router.navigateByUrl('ers/form101');
            }
          } else {
            this.message.error(result.message, { nzDuration: 5000 });
          }
        } else {
          this.message.error(res.message, { nzDuration: 5000 });
        }
        if (onComplete) { onComplete(); }
      },
      error: () => {
        if (onComplete) { onComplete(); }
      }
    });
  }

  Transform(data, preUrl, onComplete?: () => void) {
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.TransformSignApi,
      data
    ).subscribe({
      next: (res) => {
        if (res != null && res.status === 200) {
          var result = res.body;
          if (result.status == 1) {
            this.message.success(this.translate.instant('submit-successfully'));
            if (!!preUrl) {
              this.router.navigateByUrl('ers/' + preUrl);
            } else {
              this.router.navigateByUrl('ers/form101');
            }
          } else {
            this.message.error(result.message, { nzDuration: 5000 });
          }
        } else {
          this.message.error(res.message, { nzDuration: 5000 });
        }
        if (onComplete) { onComplete(); }
      },
      error: () => {
        if (onComplete) { onComplete(); }
      }
    });
  }
  /**
   * 以表頭與二維資料列匯出 Excel（前端產生）
   */
  exportTable(
    headers: string[],
    rows: any[][],
    fileName: string,
    sheetName: string = 'Sheet1'
  ): void {
    const workbook = new ExcelJS.Workbook();
    const sheet = workbook.addWorksheet(sheetName || 'Sheet1');
    if (headers && headers.length > 0) {
      sheet.addRow(headers);
    }
    if (rows && rows.length > 0) {
      for (const row of rows) {
        sheet.addRow(row);
      }
    }
    const finalName = fileName.endsWith('.xlsx') ? fileName : `${fileName}.xlsx`;
    workbook.xlsx.writeBuffer().then((data) => {
      const blob = new Blob([data], { type: EXCEL_MIME_XLSX });
      saveAs(blob, finalName);
    }).catch((err) => console.error('Error writing excel export', err));
  }

  ExportDataToExcel(header: string[], body: any, filename) {
    const rows = (body || []).map((item) => Object.values(item));
    this.exportTable(header, rows, filename, 'sheet1');
  }

  CheckIsMobile() {
    var isMobile = false;
    var userAgentInfo = navigator.userAgent;
    var Agents = [
      'Android',
      'iPhone',
      'SymbianOS',
      'Windows Phone',
      'iPad',
      'iPod',
    ];
    for (var v = 0; v < Agents.length; v++) {
      if (userAgentInfo.indexOf(Agents[v]) > 0) {
        isMobile = true;
        break;
      }
    }
    return isMobile;
  }

  /**
   * 依公司別地區取得費用類別名稱（對齊後端 GetExpenseNameByCodeAndArea，非 UI 語系）
   */
  getExpenseNameByArea(
    area: string,
    item: {
      expcode?: string;
      expname?: string;
      expnamezhcn?: string;
      expnamezhtw?: string;
      expnamevn?: string;
      expnamees?: string;
      expnamecz?: string;
    } | null | undefined
  ): string {
    if (!item) {
      return '';
    }
    const normalizedArea = (area ?? '').trim().toUpperCase();
    const fallback = item.expname ?? '';
    switch (normalizedArea) {
      case 'CN':
        return item.expnamezhcn || fallback;
      case 'TW':
        return item.expnamezhtw || fallback;
      case 'VN':
        return item.expnamevn || fallback;
      default:
        return fallback;
    }
  }

  /**
   * 解析報銷情景名稱（senarioname）。
   * DeferredQuery DTO 使用 scenarioTypeName；cash_detail 使用 senarioname。
   */
  resolveScenarioTypeName(
    source: { scenarioTypeName?: string; senarioname?: string } | null | undefined
  ): string {
    if (!source) {
      return '';
    }
    const fromDto = source.scenarioTypeName?.trim();
    if (fromDto) {
      return fromDto;
    }
    return source.senarioname?.trim() ?? '';
  }

  /**
   * 依報銷情景與地區組裝 cash_detail 費用/情景欄位
   */
  buildCashDetailExpenseFields(
    sceneData: { id?: string; senarioname?: string; expensecode?: string } | null | undefined,
    area: string,
    expensecodeList: Array<{
      expcode?: string;
      expname?: string;
      expnamezhcn?: string;
      expnamezhtw?: string;
      expnamevn?: string;
      expnamees?: string;
      expnamecz?: string;
    }>
  ): { senarioid: string | null; senarioname: string; expcode: string; expname: string } {
    if (!sceneData?.id) {
      return { senarioid: null, senarioname: '', expcode: '', expname: '' };
    }
    const expenseItem = expensecodeList.find((item) => item.expcode === sceneData.expensecode);
    return {
      senarioid: sceneData.id,
      senarioname: sceneData.senarioname ?? '',
      expcode: sceneData.expensecode ?? '',
      expname: this.getExpenseNameByArea(area, expenseItem),
    };
  }

  //获取本地化名称
  getLocalizedName(nameEn: any, nameZhcn: any, nameZhtw: any, nameEs: any, nameVn: any, nameCz: any): string {
    const currentLang = this.translate.currentLang;

    switch (currentLang.toLocaleLowerCase()) {
      case 'zh_cn':
        return nameZhcn || nameEn;
      case 'zh_tw':
        return nameZhtw || nameEn;
      case 'es': // 西班牙语
        return nameEs || nameEn;
      case 'vi': // 越南语
        return nameVn || nameEn;
      case 'cs': // 捷克语
        return nameCz || nameEn;
      default:
        return nameEn; // 默认英文
    }
  }

  // 獲取簽核基本資料
  getRnoInfo(rno: string): Observable<any | null> {
    return this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetFormData, { rno }).pipe(
      map(res => {
        if (res?.status === 200 && res.body?.status === 1) {
          return res.body.data;
        } else {
          throw new Error(res?.body?.message || res?.message || 'Unknown error');
        }
      })
    );
  }

  // 獲取簽核基本資料
  getArRnoInfo(rno: string): Observable<any | null> {
    return this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetArPaymentSlip, { rno }).pipe(
      map(res => {
        if (res?.status === 200 && res.body?.status === 1) {
          return res.body.data;
        } else {
          throw new Error(res?.body?.message || res?.message || 'Unknown error');
        }
      })
    );
  }

  // 確認登入是否為會計人員
  CheckIsAccount(): Observable<number> {
    return this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.CheckIsAccount, null).pipe(
      map(res => {
        if (res?.status === 200 && res.body?.status === 1) {
          return res.body.data as number;
        } else {
          throw new Error(res.body?.message ?? 'Server error');
        }
      })
    );
  }

  // data_dictionary 查詢
  getDataDictionaryTypeList(uri: string): Observable<any | null> {
    return this.Service.doGet(URLConst.GetDataDictionary + `?category=${uri}`, null).pipe(
      map(res => {
        if (res?.status === 200 && res.body?.status === 1) {
          return res.body.data;
        } else {
          throw new Error(res?.body?.message || res?.message || 'Unknown error');
        }
      })
    );
  }

  // data_dictionary 單一查詢 by value
  getDataDictionaryByDetail(value: string, uri: string): Observable<any | null> {
    return this.Service.doGet(URLConst.GetDataDictionaryDetail + `?value=${value}&category=${uri}`, null).pipe(
      map(res => {
        if (res?.status === 200 && res.body?.status === 1) {
          return res.body.data;
        } else {
          throw new Error(res?.body?.message || res?.message || 'Unknown error');
        }
      })
    );
  }

  // 銀行列表
  getBankList(): Observable<string[]> {
    const queryParam = {
      pageIndex: 1,
      pageSize: 10,
      data: { category: 'bank' },
    };
    return this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryDataDictionary, queryParam).pipe(
      map((res) => {
        let result = [];
        if (res && res.status === 200 && !!res.body) {
          result = res.body.data;
        } else {
          this.message.error(
            res.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
        }
        return result;
      })
    );
  }

  // 幣別
  getCurrency(): Observable<string[]> {
    return this.Service.doGet(URLConst.GetCurrencyList, null).pipe(
      map((res) => {
        if (res && res.status === 200) {
          return res.body.map((item: any) => item.currency);
        } else {
          throw new Error(res?.body?.message || res?.message || 'Unknown error');
        }
      })
    );
  }

  // 交通車路線
  getBDBusLineList(): Observable<string[]> {
    return this.Service.doGet(URLConst.GetBDBusLineList, null).pipe(
      map((res) => {
        if (res?.status === 200 && res.body?.status === 1) {
          return res.body.data;
        } else {
          throw new Error(res?.body?.message || res?.message || 'Unknown error');
        }
      })
    );
  }

  getInvTypeList(): Observable<string[]> {
    return this.Service.doGet(URLConst.GetAllInvTypes, null).pipe(
      map((res) => {
        if (res?.status === 200 && res.body?.status === 1) {
          return res.body.data;
        } else {
          throw new Error(res?.body?.message || res?.message || 'Unknown error');
        }
      })
    );
  }

  //获取相同信息的单据
  async getDuplicateFormInfo(cashDetailDto: any[]): Promise<any> {
    const formData = new FormData();
    formData.append('cashDetailDto', JSON.stringify(cashDetailDto));
    return firstValueFrom(
      this.Service.Post(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.CheckIsDuplicateFormInfo, formData
      )
    );
  }

  async getInvoiceInfo(invs: any[]): Promise<any> {
    const formData = new FormData();
    formData.append('invs', JSON.stringify(invs));
    return firstValueFrom(
      this.Service.Post(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.CheckInvoiceInfo, formData
      )
    );
  }

  /**
   * [Appconfig] 根據 Key 確認是否吻合公司別 Value
   */
  CheckAppconfigByCompany(key: string, company: string): Observable<boolean> {
    const url = `${this.EnvironmentconfigService.authConfig.ersUrl}${URLConst.GetValueBycompany}?key=${key}&company=${company}`;

    return this.Service.Post(url, null).pipe(
      map((res) => {
        if (res?.status === 200) {
          return res.body;
        } else {
          return false;
        }
      })
    );
  }

  /**
   * [Appconfig] 根據 Key 查詢 Value
   */
  GetValueByKey(key: string): Observable<string> {
    const url = `${this.EnvironmentconfigService.authConfig.ersUrl}${URLConst.GetValueByKey}?key=${key}`;
    return this.Service.Post(url, null).pipe(
      map((res) => {
        let result = '';
        if (res && res.status === 200 && !!res.body) {
          result = res.body.data;
        } else {
          this.message.error(
            res.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
        }
        return result;
      })
    );
  }


  /**
 * 隱藏部分欄位
 * @param columnKey 欄位的key
 * @param hiddenColumns 要隱藏欄位的key數組
 */
  shouldDisplayColumn(columnKey: string, hiddenColumns: string[]): boolean {
    return !hiddenColumns.includes(columnKey);
  }

  async getNoNeedCheckBankCompany(): Promise<any> {
    return firstValueFrom(
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetNoNeedCheckBankCompany, null
      )
    );
  }

  /**
   * 報銷情景查詢依據 code
   */
  GetSenarioByCode(queryParam: any): Observable<any[]> {
    return this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioByCode, queryParam).pipe(
      map((res) => {
        let result = [];
        if (res && res.status === 200 && !!res.body) {
          result = res.body.data;
        } else {
          this.message.error(
            res.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
        }
        return result;
      })
    );
  }

  /**
   * 確認是否為假日
   */
  checkToday(queryParam: any): Observable<boolean> {
    return this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.CheckTodayIsHoliday,
      queryParam
    ).pipe(
      map((res) => {
        if (res && res.status === 200 && res.body !== undefined) {
          return res.body as boolean; // 後端直接回傳布林值
        } else {
          this.message.error(
            res.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
          return false;
        }
      })
    );
  }

  /**
   * 計算匯率
   */
  async calculateExchangeRate(baseCurr: string, targetCurr: string): Promise<number> {
    // 如果是相同幣別，直接返回 1
    if (baseCurr === targetCurr) {
      return 1;
    }
    try {
      const params = {
        ccurfrom: baseCurr,
        ccurto: targetCurr,
      };
      const res = await firstValueFrom(
        this.Service.doGet(
          this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetExchangeRate,
          params
        )
      );
      if (res && res.status === 200) {
        return res.body || 1;
      } else {
        return 1;
      }
    } catch (error) {
      console.error('計算匯率失敗:', error);
      return 1;
    }
  }

  /**
   * 獲取部門列表
   */
  getDeptList(deptid: string): Observable<any[]> {
    if (!deptid) {
      return new Observable(observer => {
        observer.next([]);
        observer.complete();
      });
    }
    const params = { deptid };
    return this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetDeptListByDept,
      params
    ).pipe(
      map((res) => {
        if (res && res.status === 200) {
          return res.body.map((item) => ({
            deptId: item.deptid,
            deptName: item.descr,
            deptLabel: `${item.deptid} : ${item.descr}`,
          }));
        } else {
          this.message.error(res.message, { nzDuration: 6000 });
          return [];
        }
      })
    );
  }

  /**
   * 查詢單據附件
   */
  getCashFile(rno: string): Observable<any | null> {
    return this.Service.doGet(URLConst.GetCashFile + `?rno=${rno}`, null).pipe(
      map(res => {
        if (res?.status === 200 && res.body?.status === 1) {
          return res.body.data;
        } else {
          throw new Error(res?.body?.message || res?.message || 'Unknown error');
        }
      })
    );
  }

  /**
   * 獲取廠商列表
   */
  getVendorList(vendorCode: string, accountGroup: string = 'Z201'): Observable<any[]> {
    if (!vendorCode || !vendorCode.trim()) {
      return new Observable(observer => {
        observer.next([]);
        observer.complete();
      });
    }
    return this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetVCFList,
      {
        vendorCode: vendorCode.trim(),
        accountGroup: accountGroup,
      }
    ).pipe(
      map((res) => {
        if (res && res.status === 200) {
          return (res.body?.data || []).map((o: any) => ({
            vendorCode: o.accountNumber,
            vendorName: o.name1
          }));
        } else {
          this.message.error(res.message ?? this.translate.instant('server-error'), { nzDuration: 6000 });
          return [];
        }
      })
    );
  }

  /**
   * 獲取成本部門
   */
  async getCostDeptid(deptid: string, company: string): Promise<string | null> {
    if (!deptid || !company) return null;

    try {
      const res = await firstValueFrom(
        this.Service.doGet(
          this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCostDeptid + '?deptid=' + deptid + '&company=' + company,
          null
        )
      );

      if (res?.body?.data) {
        return res.body.data;
      }
      return null;
    } catch (error) {
      console.error('Failed to get cost dept info:', error);
      return null;
    }
  }

  // 捕上傳檔案
  async uploadFile(formData: FormData): Promise<string | null> {
    try {
      const url = this.EnvironmentconfigService.authConfig.ersUrl + URLConst.uploadAllFiles;
      const response = await firstValueFrom(this.Service.doPost(url, formData));
      // 處理響應
      if (response?.status === 1) {
        const body = response.body;
        return body.message || '';
      } else {
        return "UpliadFile Faile"
      }
    } catch (error) {
      return error;
    }
  }

  /**
   * 檢查是否可以駁回（所有明細都已迴轉）
   */
  checkRejectPermission(rno: string): Observable<boolean> {
    const url = `${this.EnvironmentconfigService.authConfig.ersUrl}${URLConst.CheckStatusCanReject}?rno=${rno}`;
    return this.Service.Post(url, null).pipe(
      map((res) => {
        if (res && res.status === 200) {
          return res.body as boolean; // 後端直接回傳布林值
        } else {
          this.message.error(
            res.message ?? this.translate.instant('server-error'),
            { nzDuration: 6000 }
          );
          return false;
        }
      })
    );
  }

  DownloadInvs(fileList: any[]) {
    console.log('file info', fileList)
    let headerKeys: string[] = [
      'expense-category', 'Seq', 'invoice-code', 'invoice-no', 'create-invoice-date', 'price-excluding-tax', 'tax-amount', 'total-amount-including-tax', 'exp-invoicecategory', 'fileName'
    ];
    // 多语言转换
    const title = headerKeys.map(key => this.translate.instant(key));

    const workbook = new ExcelJS.Workbook();
    const sheet = workbook.addWorksheet('InvoiceList');

    // 合并第一行A到I
    sheet.mergeCells('A1:I1');
    sheet.getCell('A1').value = this.translate.instant('col.invoice-list');
    sheet.getCell('A1').alignment = { vertical: 'middle', horizontal: 'center' };

    sheet.mergeCells('A2:I2');
    sheet.getCell('A2').value = this.translate.instant('expense-account-no') + ' : ' + (fileList[0]?.rno ?? '');
    sheet.getCell('A2').alignment = { vertical: 'middle', horizontal: 'center' };
    sheet.mergeCells('A3:I3');

    sheet.addRow(title);
    console.log('this.fileList', fileList);
    if (fileList.length > 0) {
      let seq = 1
      fileList.forEach(item => {
        sheet.addRow([
          item.scenarioTypeName,
          seq,
          item.invcode,
          item.invno,
          item.invdate?.substring(0, 10),
          item.amount,
          item.taxamount,
          item.oamount,
          item.invtypename ?? item.invtype,
          item.filename
        ]);
        seq++;
      });
    }

    let totalBaseAmt = 0;
    fileList.forEach(item => {
      totalBaseAmt += Number(item.oamount) || 0;
    });

    sheet.getCell((fileList.length + 6), 8).value = this.translate.instant("inv-count") + ' : ';
    sheet.getCell((fileList.length + 6), 9).value = fileList.length;
    sheet.getCell((fileList.length + 6), 9).alignment = { vertical: 'middle', horizontal: 'center' };

    sheet.getCell((fileList.length + 7), 8).value = this.translate.instant("col.total-invoice-value") + ' : ';
    sheet.getCell((fileList.length + 7), 9).value = totalBaseAmt;
    sheet.getCell((fileList.length + 7), 9).alignment = { vertical: 'middle', horizontal: 'center' };


    workbook.xlsx.writeBuffer().then(buffer => {
      const blob = new Blob([buffer], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
      saveAs(blob, 'Report-' + format(new Date(), 'yyyyMMdd') + '.xlsx');
    }).catch(err => console.error('Error writing excel export', err));

  }

  /**
   * 重新編排序列號（seq）順序，從 1 開始連續編號
   * 用於申請單據明細的序列號重新編排，避免跳號或從非 1 開始的情況
   * 同時可選地同步更新檔案和發票陣列的 seq
   *
   * @param seqProperty 序列號屬性名稱，預設為 'seq'
   * @param detailList 需要重新編排的明細資料陣列
   * @param fileList 需要同步的檔案陣列（可選），例如合併後的 fileList 和 attachList
   *                 陣列中的每個項目需要有 'seq' 或 'id' 屬性，會根據所屬明細的新 seq 更新
   * @param invoiceList 需要同步的發票陣列（可選），例如合併後的 invoiceDetailList
   *                   陣列中的每個項目需要有 'seq' 或 'id' 屬性，會根據所屬明細的新 seq 更新
   * @returns 返回重新編排後的明細陣列（會直接修改原陣列）
   *
   * @example
   * // 只重新編排明細，不同步檔案和發票（rq701 使用）
   * this.commonSrv.reorderSeq('seq', this.listTableData);
   *
   * // 重新編排明細並同步檔案和發票（rq101 使用）
   * let totalFileList = [];
   * let totalAttachList = [];
   * let totalInvoiceList = [];
   * this.listTableData.forEach(detail => {
   *   totalFileList = totalFileList.concat(detail.fileList || []);
   *   totalAttachList = totalAttachList.concat(detail.attachList || []);
   *   totalInvoiceList = totalInvoiceList.concat(detail.invoiceDetailList || []);
   * });
   * const allFileList = totalFileList.concat(totalAttachList);
   * this.commonSrv.reorderSeq('seq', this.listTableData, allFileList, totalInvoiceList);
   *
   * // 只同步發票（rq201 使用）
   * let totalInvoiceList = [];
   * this.listTableData.forEach(detail => {
   *   totalInvoiceList = totalInvoiceList.concat(detail.invoiceDetailList || []);
   * });
   * this.commonSrv.reorderSeq('seq', this.listTableData, null, totalInvoiceList);
   *
   * // 只同步檔案（rq401 使用）
   * let totalFileList = [];
   * this.listTableData.forEach(detail => {
   *   totalFileList = totalFileList.concat(detail.fileList || []);
   * });
   * this.commonSrv.reorderSeq('seq', this.listTableData, totalFileList);
   */
  reorderSeq(
    seqProperty: string = 'seq',
    detailList: any[],
    fileList?: any[],
    invoiceList?: any[]
  ): any[] {
    if (!detailList || detailList.length === 0) {
      return detailList;
    }

    // 建立舊 seq 到新 seq 的映射表
    const seqMapping: { [oldSeq: number]: number } = {};
    detailList.forEach((detail, index) => {
      const oldSeq = detail[seqProperty];
      const newSeq = index + 1;
      seqMapping[oldSeq] = newSeq;
      detail[seqProperty] = newSeq;
    });

    // 如果需要同步檔案列表
    if (fileList && fileList.length > 0) {
      fileList.forEach((fileItem: any) => {
        if (fileItem !== null && typeof fileItem === 'object') {
          // 根據檔案的 id 找到對應的明細，然後使用明細的新 seq
          const fileId = fileItem.id;
          if (fileId !== undefined) {
            const matchedDetail = detailList.find(detail => detail.id === fileId);
            if (matchedDetail) {
              fileItem.seq = matchedDetail[seqProperty];
              // 注意：不更新 fileItem.id，因為 id 是唯一標識，不應該因為 seq 重新編排而改變
            }
          }
        }
      });
    }

    // 如果需要同步發票列表
    if (invoiceList && invoiceList.length > 0) {
      invoiceList.forEach((invoiceItem: any) => {
        if (invoiceItem !== null && typeof invoiceItem === 'object') {
          // 根據發票的 id 找到對應的明細，然後使用明細的新 seq
          const invoiceId = invoiceItem.id;
          if (invoiceId !== undefined) {
            const matchedDetail = detailList.find(detail => detail.id === invoiceId);
            if (matchedDetail) {
              invoiceItem.seq = matchedDetail[seqProperty];
              // 注意：不更新 invoiceItem.id，因為 id 是唯一標識，不應該因為 seq 重新編排而改變
            }
          }
        }
      });
    }

    return detailList;
  }

  /**
   * 通用錯誤處理邏輯
   */
  public errorMessage(error: string, dynamicParams: any[] = []): void {
    const formattedMessage = dynamicParams.length
      ? this.FormatString(this.translate.instant(error), ...dynamicParams)
      : this.translate.instant(error);

    this.message.error(formattedMessage, { nzDuration: 6000 });
  }

  /**
   * 列印選定的單據
   */
  print(rnoList: Set<string>) {
    // Open popup within user click context to avoid browser popup blocking.
    const wind = window.open('', '_blank');
    if (!wind) {
      this.message.error('无法打开打印窗口，请检查浏览器弹窗设置');
      return;
    }

    wind.document.open();
    wind.document.write(`<!doctype html>
<html>
<head>
  <meta charset="utf-8">
  <title>Loading...</title>
  <style>
    body {
      margin: 0;
      min-height: 100vh;
      display: flex;
      align-items: center;
      justify-content: center;
      background: #fafafa;
      color: #333;
      font-family: "Segoe UI", "Microsoft JhengHei", sans-serif;
    }
    .print-loading {
      display: flex;
      align-items: center;
      gap: 12px;
      font-size: 16px;
    }
    .spinner {
      width: 18px;
      height: 18px;
      border: 2px solid #d9d9d9;
      border-top-color: #1890ff;
      border-radius: 50%;
      animation: spin 0.8s linear infinite;
    }
    @keyframes spin {
      to {
        transform: rotate(360deg);
      }
    }
  </style>
</head>
<body>
  <div class="print-loading">
    <span class="spinner"></span>
    <span>Loading print content...</span>
  </div>
</body>
</html>`);
    wind.document.close();

    this.Service.Post(URLConst.Printing, Array.from(rnoList)).subscribe({
      next: (res) => {
        if (res && res.status === 200 && res.body != null) {
          wind.document.open();
          wind.document.write(`<!doctype html><html><head><meta charset="utf-8"></head><body>${res.body.data}</body></html>`);
          wind.document.close();

          setTimeout(() => {
            wind.focus();
            wind.print();
            wind.close();
          }, 200);
        } else {
          wind.close();
          this.message.error(res?.body?.message || '列印資料取得失敗');
        }
      },
      error: () => {
        wind.close();
        this.message.error('列印失敗，請稍後重試');
      }
    });
  }

  /**
   * 下載後端回傳的檔案流（預設 MIME 為 xlsx；可傳 mimeType 覆寫）
   * 現有呼叫端皆為 Excel 下載
   */
  downloadFlow(flow: any, name: string, mimeType?: string) {
    if (!flow || !(flow.size > 0)) {
      return;
    }
    const type = mimeType || 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet';
    const blob = new Blob([flow], { type });
    const objectUrl = URL.createObjectURL(blob);
    const a = document.createElement('a');
    document.body.appendChild(a);
    a.setAttribute('style', 'display:none');
    a.setAttribute('href', objectUrl);
    a.setAttribute('download', name);
    a.click();
    URL.revokeObjectURL(objectUrl);
  }
}
