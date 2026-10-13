
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams, HttpErrorResponse, HttpResponse, HttpRequest } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, filter } from 'rxjs/operators';
import { ConfigLoaderService } from '../config-loader';
import { AuthService } from '../../service/sharedDataService/auth.service';

@Injectable({
  providedIn: 'root'
})
export class HttpService {
  userLang = 'zh_CN';
  private apiUrl = '';
  private defaultHeaders = new HttpHeaders({
    'Content-Type': 'application/json',
  });

  constructor(private http: HttpClient, private configApi: ConfigLoaderService, private authService: AuthService) {
    const config = this.configApi.getConfig();
    if (config) {
      this.apiUrl = config.api;
    }
  }

  languageChange() {
    this.userLang = this.authService.userInfo.lang ? this.authService.userInfo.lang : 'zh_CN';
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
    // this.defaultHeaders = this.defaultHeaders.set('Accept-Language', lang);
  }


  private createHeaders(headers?: HttpHeaders | { [header: string]: string | string[]; }): HttpHeaders {
    // const accessToken = "eyJhbGciOiJSUzI1NiIsImtpZCI6IjNDQTVCOTNERjA5QzQ2NkYwNzY4REFCNjhFMUMxQTFDIiwidHlwIjoiYXQrand0In0.eyJuYmYiOjE3MzczNDM2ODgsImV4cCI6MTczNzM0NzI4OCwiaXNzIjoiaHR0cHM6Ly9hdXRocXd0Lndpc3Ryb24uY29tL2F1dGgiLCJjbGllbnRfaWQiOiJlcnMiLCJzdWIiOiJLMjQwMjAxMTgiLCJhdXRoX3RpbWUiOjE3MzczNDM2ODYsImlkcCI6ImxvY2FsIiwibmFtZSI6IkF1cm9yYSBMaSIsImVtYWlsIjoiQXVyb3JhX0xpQHdpc3Ryb24uY29tIiwiYWN0X3N1YiI6IiIsImp0aSI6IjNGNDQwREZDMzMxQkQ4MTlGOTNCRjM1MDA5QjNCQkNCIiwic2lkIjoiQ0EzMEQyQzc2MUU0MEU3QUFDQzcwQkI5MTRFMDc0QjkiLCJpYXQiOjE3MzczNDM2ODgsInNjb3BlIjpbIm9wZW5pZCIsInByb2ZpbGUiLCJhcGkxIiwiZW1haWwiXSwiYW1yIjpbInB3ZCJdfQ.fYwKeS1_PuQJGKr-d-yqFqUyxbxtrR9SJzYbcQl-JCSOkkQ-zMFVKmTgvY85yFLTDCrN7pLVbv06JdJg8958RIlmHjoQM9n00QlnaEiIrIdHJwhrWDNFcIemvXb0CBglC1tFAIewn-dlBiu8yQ348cw2UJXPsi4Q5R7U1ErSbYvi4QNGxjB7kmCtytB7QJZOJA1DcD5VQ4njghbX-X9gan9Q25Hqg0j5g3DLJLI6_VZ5RBr6OTWWumkvtd_i9Kr8hks7qXUHaKRmsLrYep6HQf-pVXrwzxSrKL6l2HrkTqSOB8G2oLlxXO0-o7EIyowmmFdImTxzNJhz9rbu4wMaXQ";
    let httpHeaders = this.defaultHeaders;
    if (this.authService.userInfo.token) {
      httpHeaders = httpHeaders.set('Authorization', 'Bearer ' + this.authService.userInfo.token).set('timezone', (0 - new Date().getTimezoneOffset() / 60).toString());
    }
    if (headers) {
      if (headers instanceof HttpHeaders) {
        headers.keys().forEach(key => {
          httpHeaders = httpHeaders.set(key, headers.get(key) as string);
        });
      } else {
        Object.keys(headers).forEach(key => {
          httpHeaders = httpHeaders.set(key, headers[key] as string);
        });
      }
      console.log(httpHeaders);
    }
    return httpHeaders;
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
    const headers = this.defaultHeaders.set('Accept-Language', this.languageChange()).set('Authorization', 'Bearer ' + this.authService.userInfo.token);
    const requestOptions = {
      headers,
      params: params ?? undefined,
    };
    const req = new HttpRequest('GET', url, null, requestOptions);
    return this.http.request(req).pipe(filter(e => e instanceof HttpResponse));
  }

  // POST 请求方法
  post(endpoint: string, body: any): Observable<any> {
    const url = this.buildUrl(endpoint);
    const headers = this.defaultHeaders.set('Authorization', 'Bearer ' + this.authService.userInfo.token).set('Accept-Language', this.languageChange());
    const req = new HttpRequest('POST', url, body, { headers });
    return this.http.request(req).pipe(filter(e => e instanceof HttpResponse));
  }

  doGet(url: string, data?: any): Observable<any> {
    const urls = this.buildUrl(url);
    const _headers = new HttpHeaders().set('Authorization', 'Bearer ' + this.authService.userInfo.token).set('Accept-Language', this.languageChange());
    // url = this.setUrlQuery(url, data);
    const req = new HttpRequest('GET', urls, null, { headers: _headers });
    return this.http.request(req).pipe(filter(e => e instanceof HttpResponse));
  }

  doPost(url: string, body: any): Observable<any> {
    // let acceptLanguage = 'en-US';
    // if (this.userLang === 'zh_CN') {
    //   acceptLanguage = 'zh-CN,zh;q=0.9'; // 简体中文
    // } else if (this.userLang === 'zh_TW') {
    //   acceptLanguage = 'zh-CN,zh;q=0.9'; // 繁体中文
    // } else if (this.userLang === 'en') {
    //   acceptLanguage = 'en-US,en;q=0.9'; // 英语
    // }
    const urls = this.buildUrl(url);
    const _headers = new HttpHeaders()
      .set('Authorization', 'Bearer ' + this.authService.userInfo.token).set('Accept-Language', this.languageChange());
    const req = new HttpRequest('POST', urls, body, { headers: _headers });
    return this.http.request(req).pipe(filter(e => e instanceof HttpResponse));
  }

  // PUT 请求方法
  put(endpoint: string, body: any): Observable<any> {
    const url = this.buildUrl(endpoint);
    const headers = this.defaultHeaders.set('Authorization', 'Bearer ' + this.authService.userInfo.token).set('Accept-Language', this.languageChange());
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
    const headers = this.defaultHeaders.set('Authorization', 'Bearer ' + this.authService.userInfo.token).set('Accept-Language', this.languageChange());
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
    const headers = this.defaultHeaders.set('Authorization', 'Bearer ' + this.authService.userInfo.token).set('Accept-Language', this.languageChange());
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
      'Authorization': 'Bearer ' + this.authService.userInfo.token,
      'Accept-Language': this.languageChange()
    });
    return this.http.post<T>(url, formData, { headers }).pipe(
      catchError(this.handleError)
    );
  }


  // // 请求方法
  // private request<T>(method: string, endpoint: string, options?: { headers?: HttpHeaders | { [header: string]: string | string[]; }, body?: any, params?: HttpParams, responseType?: 'json' | 'blob' | 'arraybuffer' | 'text', observe?: 'body' | 'events' | 'response'; }): Observable<T> {
  //   const url = this.buildUrl(endpoint);
  //   const httpHeaders = this.createHeaders(options?.headers);
  //   const requestOptions = {
  //     headers: httpHeaders,
  //     params: options?.params ?? undefined,
  //     body: options?.body ?? null,
  //     responseType: options?.responseType ?? 'json',
  //     observe: options?.observe ?? 'body'
  //   };
  //   return this.http.request(method, url, requestOptions).pipe(
  //     catchError(this.handleError)
  //   );
  // }

  // get1<T>(endpoint: string, params?: HttpParams, responseType?: 'json' | 'blob' | 'arraybuffer' | 'text', observe?: 'body' | 'events' | 'response'): Observable<T> {
  //   return this.request<T>('GET', endpoint, { params });
  // }

  // post1<T>(endpoint: string, body: any): Observable<T> {
  //   return this.request<T>('POST', endpoint, { body });
  // }

  // put1<T>(endpoint: string, body: any): Observable<T> {
  //   return this.request<T>('PUT', endpoint, { body });
  // }

  // delete1<T>(endpoint: string): Observable<T> {
  //   return this.request<T>('DELETE', endpoint, {});
  // }

  // downloadFile1(endpoint: string): Observable<HttpResponse<Blob>> {
  //   return this.request<HttpResponse<Blob>>('GET', endpoint, { responseType: 'blob' as 'json', observe: 'response' });
  // }

  // // 上传文件
  // uploadFile1<T>(url: string, formData: FormData): Observable<T> {
  //   return this.request<T>('POST', url, { body: formData });
  // }

  // // 获取文件
  // getFile<T>(url: string): Observable<HttpResponse<Blob>> {
  //   const headers = new HttpHeaders({
  //     'Custom-Header': 'custom-value'
  //   });
  //   return this.request<HttpResponse<Blob>>('GET', url, { headers, responseType: 'blob' });
  // }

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
