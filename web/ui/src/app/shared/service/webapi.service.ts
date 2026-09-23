import { Injectable, Inject } from '@angular/core';
import { HttpClient, HttpResponse, HttpRequest, HttpParams, HttpHeaders } from '@angular/common/http';
import { from, Observable } from 'rxjs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { EnvironmentconfigService } from './environmentconfig.service';
import { filter, switchMap } from 'rxjs/operators';
import { MsalDynamicService } from './msal-service';
import { Util } from 'src/app/common/util';

@Injectable(
  { providedIn: 'root' }
)
export class WebApiService {

  constructor(private httpClient: HttpClient,
    private msalDynamic: MsalDynamicService,
    private EnvironmentconfigService: EnvironmentconfigService,

  ) { }

  private async buildHeaders(): Promise<HttpHeaders> {
    const token = await this.msalDynamic.getAccessToken();
    return new HttpHeaders()
      .set('Authorization', `Bearer ${token}`)
      .set('timezone', (0 - new Date().getTimezoneOffset() / 60).toString())
      .set('Accept-Language', this.getlanguage());
  }

  private getToken(): string {
    return localStorage.getItem('accessToken') || sessionStorage.getItem('accessToken') || '';
  }
  private getlanguage(): string {
    return Util.toAcceptLanguage(Util.getPreferredLanguage());
  }

  /**
   * Return an object of json
   * param url
   * param data
   * param isDownload:判断是否是下载
   * returns {Observable<{}>}
   */
  doPost(url: string, data: any, isDownload?: boolean): Observable<any> {
    if (!url.startsWith('http')) {
      console.log('1-config', this.EnvironmentconfigService.authConfig);

      url = this.EnvironmentconfigService.authConfig.ersUrl + url;
    }
    return from(this.buildHeaders()).pipe(
      switchMap(headers => {
        if (isDownload) {
          return this.httpClient.post(url, data, { headers, responseType: 'blob' });
        }
        return this.httpClient.post(url, data, { headers });
      })
    );
  }

  Post(url: string, data: any): Observable<any> {
    if (!url.startsWith('http')) {
      url = this.EnvironmentconfigService.authConfig.ersUrl + url;
    }
    return from(this.buildHeaders()).pipe(
      switchMap(headers => {
        const req = new HttpRequest('POST', url, data, { headers });
        return this.httpClient.request(req).pipe(filter(e => e instanceof HttpResponse));
      })
    );
  }

  /** 发送 FormData（用于文件上传）*/
  PostFormData(url: string, formData: FormData): Observable<any> {
    if (!url.startsWith('http')) {
      url = this.EnvironmentconfigService.authConfig.ersUrl + url;
    }
    return from(this.buildHeaders()).pipe(
      switchMap(headers => {
        // 不设置 Content-Type，让浏览器自动设置为 multipart/form-data
        const headersWithoutContentType = headers.delete('Content-Type');
        const req = new HttpRequest('POST', url, formData, { headers: headersWithoutContentType });
        return this.httpClient.request(req).pipe(filter(e => e instanceof HttpResponse));
      })
    );
  }

  PostDB(url: string, data: any): Observable<any> {
    if (!url.startsWith('http')) {
      url = this.EnvironmentconfigService.authConfig.ersUrl + url;
    }
    return from(this.buildHeaders()).pipe(
      switchMap(headers => {
        const req = new HttpRequest('POST', url, data, { headers });
        return this.httpClient.request(req).pipe(filter(e => e instanceof HttpResponse));
      })
    );
  }

  doGet(url: string, data: any): Observable<any> {
    if (!url.startsWith('http')) {
      const baseUrl = this.EnvironmentconfigService.authConfig.ersUrl;
      if (!baseUrl) {
        throw new Error('ERS URL is not initialized!');
      }
      url = baseUrl.replace(/\/$/, '') + (url.startsWith('/') ? '' : '/') + url;
    }

    url = this.setUrlQuery(url, data);

    return from(this.buildHeaders()).pipe(
      switchMap(headers => {
        const req = new HttpRequest('GET', url, null, { headers });
        return this.httpClient.request(req).pipe(filter(e => e instanceof HttpResponse));
      })
    );
  }

  Put(url: string, data: any): Observable<any> {
    if (!url.startsWith('http')) {
      url = this.EnvironmentconfigService.authConfig.ersUrl + url;
    }
    return from(this.buildHeaders()).pipe(
      switchMap(headers => {
        const req = new HttpRequest('PUT', url, data, { headers });
        return this.httpClient.request(req).pipe(filter(e => e instanceof HttpResponse));
      })
    );
  }

  Delete(url: string, data: any): Observable<any> {
    if (!url.startsWith('http')) {
      url = this.EnvironmentconfigService.authConfig.ersUrl + url;
    }
    return from(this.buildHeaders()).pipe(
      switchMap(headers => {
        const req = new HttpRequest('DELETE', url, data, { headers });
        return this.httpClient.request(req).pipe(filter(e => e instanceof HttpResponse));
      })
    );
  }

  protected _Download(url: string, data: any): Observable<any> {
    if (!url.startsWith('http')) {
      url = this.EnvironmentconfigService.authConfig.ersUrl + url;
    }
    return from(this.buildHeaders()).pipe(
      switchMap(headers => {
        const req = new HttpRequest('POST', url, data, { headers, responseType: 'arraybuffer' });
        return this.httpClient.request(req).pipe(filter(e => e instanceof HttpResponse));
      })
    );
  }

  Download(url: string, data: any, fileName: string): void {
    this._Download(url, data).subscribe((res) => {
      const blob = new Blob([res.body], {
        type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
      });
      const objectUrl = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = objectUrl;
      a.download = fileName;
      document.body.appendChild(a);
      a.click();
      a.parentNode!.removeChild(a);
      URL.revokeObjectURL(objectUrl);
    });
  }

  setUrlQuery(url: string, data: any) {
    if (data) {
      let queryArr = [];
      for (const key in data) {
        if (data.hasOwnProperty(key)) {
          queryArr.push(`${key}=${data[key]}`);
        }
      }
      if (url.indexOf('?') !== -1) {
        url = `${url}&${queryArr.join('&')}`;
      } else {
        url = `${url}?${queryArr.join('&')}`;
      }
    }
    return url;
  }












}
