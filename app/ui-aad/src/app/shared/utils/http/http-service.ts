
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams, HttpErrorResponse, HttpResponse, HttpRequest } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, filter } from 'rxjs/operators';
import { ConfigLoaderService } from '../config-loader';
// import { AuthService } from '../../service/sharedDataService/auth.service';

@Injectable({
  providedIn: 'root'
})
export class HttpService {
  userLang = 'zh_CN';
  private apiUrl = '';
  private defaultHeaders = new HttpHeaders({
    'Content-Type': 'application/json',
  });
  //accessToken?:any;
  constructor(private http: HttpClient, private configApi: ConfigLoaderService,
    //  private authService: AuthService
    ) {
    const config = this.configApi.getConfig();
    if (config) {
      this.apiUrl = config.api;
      // this.apiUrl = config.aapiaad;
    }
  }

  languageChange() {
    let acceptLanguage = 'zh_CN';
    if (this.userLang === 'zh_CN') {
      acceptLanguage = 'zh-CN,zh;q=0.9'; // 简体中文
    } else if (this.userLang === 'zh_TW') {
      acceptLanguage = 'zh-CN,zh;q=0.9'; // 繁体中文
    } else if (this.userLang === 'en') {
      acceptLanguage = 'en-US,en;q=0.9'; // 英语
    }else if (this.userLang === 'vn') {
      acceptLanguage = 'en-US,en;q=0.9'; // 西班牙语
    }
    return acceptLanguage;
  }
  // url拼接
  private buildUrl(endpoint: string): string {
    return `${this.apiUrl}/${endpoint}`;
  }

  // 错误处理
  private handleError(error: HttpErrorResponse): Observable<never> {
    let errorMessage = 'An unknown error occurred!';
    if (error.error instanceof ErrorEvent) {
      errorMessage = `Error: ${error.error.message}`;
    } else {
      errorMessage = `Error Code: ${error.status}\nMessage: ${error.message}`;
    }
    return throwError(errorMessage);
  }

  // zhengzaiyong
  get(endpoint: string, params?: HttpParams, responseType?: 'json' | 'blob' | 'arraybuffer' | 'text', observe?: 'body' | 'events' | 'response'): Observable<any> {
    const url = this.buildUrl(endpoint);
    // const timezone = Intl.DateTimeFormat().resolvedOptions().timeZone;
         // .set('Time-Zone', timezone)
    const headers = this.defaultHeaders
      .set('Accept-Language', this.languageChange())
      .set('Authorization', 'Bearer ' + localStorage.getItem('accessToken'))
      .set('timezone', (0 - new Date().getTimezoneOffset() / 60).toString());
    const requestOptions = {
      headers,
      params: params ?? undefined,
    };
    const req = new HttpRequest('GET', url, null, requestOptions);
    console.log("headersmailAddress2:=>",  req.context);
    return this.http.request(req).pipe(filter(e => e instanceof HttpResponse));
  }

  // POST 请求方法
  post(endpoint: string, body: any): Observable<any> {
    const url = this.buildUrl(endpoint);
    const headers = this.defaultHeaders
    .set('Authorization', 'Bearer ' + localStorage.getItem('accessToken'))
    .set('Accept-Language', this.languageChange())
    .set('timezone', (0 - new Date().getTimezoneOffset() / 60).toString());
    const req = new HttpRequest('POST', url, body, { headers });
    return this.http.request(req).pipe(filter(e => e instanceof HttpResponse));
  }

  doGet(url: string, data?: any): Observable<any> {
    const urls = this.buildUrl(url);
    const _headers = new HttpHeaders()
      .set('Authorization', 'Bearer ' + localStorage.getItem('accessToken'))
      .set('Accept-Language', this.languageChange())
      .set('timezone', (0 - new Date().getTimezoneOffset() / 60).toString());
    const req = new HttpRequest('GET', urls, null, { headers: _headers });
    return this.http.request(req).pipe(filter(e => e instanceof HttpResponse));
  }

  doPost(url: string, body: any): Observable<any> {
    const urls = this.buildUrl(url);
    const _headers = new HttpHeaders()
      //.set('Authorization', 'Bearer ' + this.authService.userInfo.token).set('Accept-Language', this.languageChange());
      .set('Authorization', 'Bearer ' + localStorage.getItem('accessToken'))
      .set('Accept-Language', this.languageChange())
      .set('timezone', (0 - new Date().getTimezoneOffset() / 60).toString());

    const req = new HttpRequest('POST', urls, body, { headers: _headers });
    return this.http.request(req).pipe(filter(e => e instanceof HttpResponse));
  }

  // doPost1(url: string, body: any): Observable<any> {
  //   const urls = this.buildUrl(url);
  //   const _headers = new HttpHeaders()
  //     //.set('Authorization', 'Bearer ' + this.authService.userInfo.token).set('Accept-Language', this.languageChange());
  //     .set('Authorization', 'Bearer ' + localStorage.getItem('accessToken'))
  //     .set('Accept-Language', this.languageChange())
  //     // .set('timezone', (0 - new Date().getTimezoneOffset() / 60).toString());

  //   const req = new HttpRequest('POST', urls, body, { headers: _headers });
  //   return this.http.request(req).pipe(filter(e => e instanceof HttpResponse));
  // }

  // OCR 發票識別 走ERS API
  doPost1(url: string, formData: FormData): Observable<any> {
    const urls = this.buildUrl(url);
    const _headers = new HttpHeaders()
      .set('Authorization', 'Bearer ' + localStorage.getItem('accessToken')) // 设置 Authorization
      .set('Accept-Language', this.languageChange()); // 设置语言

    const req = new HttpRequest('POST', urls, formData, { headers: _headers });
    return this.http.request(req).pipe(filter(e => e instanceof HttpResponse)); // 过滤返回 HttpResponse
  }

  // PUT 请求方法
  put(endpoint: string, body: any): Observable<any> {
    const url = this.buildUrl(endpoint);
    const headers = this.defaultHeaders
      .set('Authorization', 'Bearer ' + localStorage.getItem('accessToken'))
      .set('Accept-Language', this.languageChange())
      .set('timezone', (0 - new Date().getTimezoneOffset() / 60).toString());

    const requestOptions = {
      headers,
      body
    };
    const req = new HttpRequest('PUT', url, body, requestOptions);
    return this.http.request(req).pipe(filter(e => e instanceof HttpResponse));
  }

  // DELETE 请求方法
  delete(endpoint: string): Observable<any> {
    const url = this.buildUrl(endpoint);
    const headers = this.defaultHeaders
      .set('Authorization', 'Bearer ' + localStorage.getItem('accessToken'))
      .set('Accept-Language', this.languageChange())
      .set('timezone', (0 - new Date().getTimezoneOffset() / 60).toString());

    const requestOptions = {

      headers
    };
    const req = new HttpRequest('DELETE', url, null, requestOptions);
    return this.http.request(req).pipe(filter(e => e instanceof HttpResponse));
    // return this.http.delete<T>(url, { headers }).pipe(
    //   catchError(this.handleError)
    // );
  }

  // 下载文件
  downloadFile(endpoint: string): Observable<HttpResponse<Blob>> {
    const url = this.buildUrl(endpoint);
    //const headers = this.defaultHeaders.set('Authorization', 'Bearer ' + this.authService.userInfo.token).set('Accept-Language', this.languageChange());
    const headers = this.defaultHeaders
      .set('Authorization', 'Bearer ' + localStorage.getItem('accessToken'))
      .set('Accept-Language', this.languageChange())
      .set('timezone', (0 - new Date().getTimezoneOffset() / 60).toString());

    const requestOptions = {
      headers,
      responseType: 'blob' as 'json',
      observe: 'response' as 'body'
    };
    return this.http.get<HttpResponse<Blob>>(url, requestOptions).pipe(
      catchError(this.handleError)
    );
  }

  // 上传文件
  uploadFile<T>(url: string, formData: FormData): Observable<T> {
    const headers = new HttpHeaders({
      //'Authorization': 'Bearer ' + this.authService.userInfo.token,
      'Authorization': 'Bearer ' + localStorage.getItem('accessToken'),
      'Accept-Language': this.languageChange(),
      'timezone': (0 - new Date().getTimezoneOffset() / 60).toString()
    });
    return this.http.post<T>(url, formData, { headers }).pipe(
      catchError(this.handleError)
    );
  }


  setUrlQuery(url: string, data: any) {
    if (data) {
      let queryArr = [];
      for (const key in data) {
        if (data.hasOwnProperty(key)) {
          queryArr.push(`${key}=${data[key]}`)
        }
      }
      if (url.indexOf('?') !== -1) {
        url = `${url}&${queryArr.join('&')}`
      } else {
        url = `${url}?${queryArr.join('&')}`
      }
    }
    return url;
  }
}
