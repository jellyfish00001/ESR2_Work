import { Injectable } from '@angular/core';
import { ConfigService } from './config.service';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { catchError, Observable, throwError } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class HttpService {
  ROOTURL: string = '';
  httpOptions: any;

  constructor(
    private http: HttpClient,
    private configService: ConfigService,
  ) {
    let config = this.configService.getSpecificConfigure('config');
    this.ROOTURL = config.api;
  }

  get(url: string): any {
    var URL = this.ROOTURL + url;
    var res = this.judgeToken(URL, '', 'get');
    return res;
  }

  async getStream(url: string): Promise<any> {
    var URL = this.ROOTURL + url;
    var res = await this.judgeTokenFile(URL, '', 'get');
    return res;
  }

  post(url: string, params: any): any {
    var URL = this.ROOTURL + url;
    var res = this.judgeToken(URL, params, 'post');
    return res;
  }

  put(url: string, params: any): any {
    var URL = this.ROOTURL + url;
    var res = this.judgeToken(URL, params, 'put');
    return res;
  }

  postuse(url: string, params: any): any {
    var URL = url;
    var res = this.judgeToken(URL, params, 'post');
    return res;
  }
  postfileuse(url: string, params: any): any {
    var URL = this.ROOTURL + url;
    var res = this.judgeToken(URL, params, 'postfile');
    return res;
  }
  getfileuse(url: string): any {
    var URL = this.ROOTURL + url;
    var res = this.judgeToken(URL, '', 'getfile');
    return res;
  }

  delete(url: string, params: any): any {
    // var URL = this.ROOTURL + url;
    var URL = this.ROOTURL + url + params;
    var res = this.judgeToken(URL, params, 'delete');
    return res;
  }



  async judgeToken(URL: any, params: any, type: string
  ): Promise<any> {
    var res: any;
    const accessToken = localStorage.getItem('idToken');
    this.httpOptions = {
      headers: new HttpHeaders({
        'Authorization': 'Bearer ' + accessToken,
        'Content-Type': 'application/json',
      }),
      // withCredentials: true
    };

    if (type == 'get') {
      res = await this.http.get(URL, this.httpOptions).toPromise()
        .then(rs => rs)
        .catch((ex) => {
          const msg = this.getErrorMsg(ex);
          const code = this.getErrorCode(ex);
          // this.message.create('error', msg);
          return {
            status: ex.status,
            result: {
              code: (code == '4000') ? code : 0,
              status: ex.status,
              msg: msg
            }
          };
        });
    }
    else if (type == 'post') {
      res = await this.http.post(URL, params, this.httpOptions).toPromise()
        .then(rs => rs)
        .catch((ex) => {
          const msg = this.getErrorMsg(ex);
          const code = this.getErrorCode(ex);
          return {
            status: ex.status,
            result: {
              code: (code == '4000') ? code : 0,
              status: ex.status,
              msg: msg,
            }
          };

        });
    }
    else if (type == 'postfile') {
      this.httpOptions = {
        headers: new HttpHeaders({
          'Authorization': 'Bearer ' + localStorage.getItem('idToken')
        })
      };

      res = await this.http.post(URL, params, this.httpOptions).toPromise()
        .then(rs => rs)
        .catch((ex) => {
          const msg = this.getErrorMsg(ex);
          const code = this.getErrorCode(ex);
          return {
            status: ex.status,
            result: {
              code: (code == '4000') ? code : 0,
              status: ex.status,
              msg: msg,
            }
          };

        });
    }
    else if (type == 'getfile') {
      this.httpOptions = {
        headers: new HttpHeaders({
          'Authorization': 'Bearer ' + localStorage.getItem('idToken'),
          'Custom-Header': 'custom-value'
        }),
        responseType: 'blob' as 'json'
      };

      res = await this.http.get(URL, this.httpOptions).toPromise()
        .then(rs => rs)
        .catch((ex) => {
          const msg = this.getErrorMsg(ex);
          const code = this.getErrorCode(ex);
          return {
            status: ex.status,
            result: {
              code: (code == '4000') ? code : 0,
              status: ex.status,
              msg: msg,
            }
          };

        });
    }
    else if (type == 'put') {
      res = await this.http.put(URL, params, this.httpOptions).toPromise()
        .then(rs => rs)
        .catch((ex) => {
          const msg = this.getErrorMsg(ex);
          const code = this.getErrorCode(ex);
          return {
            status: ex.status,
            result: {
              code: (code == '4000') ? code : 0,
              status: ex.status,
              msg: msg,
            }
          };

        });
    }
    else if (type == 'delete') {
      res = await this.http.delete(URL, this.httpOptions).toPromise()
        .then(rs => rs)
        .catch((ex) => {
          const msg = this.getErrorMsg(ex);
          const code = this.getErrorCode(ex);
          return {
            status: ex.status,
            result: {
              code: (code == '4000') ? code : 0,
              status: ex.status,
              msg: msg,
            }
          };

        });
    }

    if (res.status == '403') {
      return false;
    } else if (res.result) {
      if (res.result.secret) {
        res.result = res.result.secret;
      }
    }

    return res;
  }

  getErrorMsg(ex: any): any {
    if (ex.hasOwnProperty('error')) {
      return this.getErrorMsg(ex.error);
    } else if (ex.hasOwnProperty('message')) {
      return ex.message;
    } else if (ex.hasOwnProperty('msg')) {
      return ex.msg;
    } else {
      return '';
    }
  }

  getErrorCode(ex: any): any {
    if (ex.hasOwnProperty('error')) {
      return this.getErrorCode(ex.error);
    } else if (ex.hasOwnProperty('code')) {
      return ex.code;
    } else {
      return '';
    }
  }

  async judgeTokenFile(URL: any, params: any, type: string
  ): Promise<any> {
    var res: any;
    const accessToken = localStorage.getItem('idToken');
    this.httpOptions = {
      headers: new HttpHeaders({
        'Authorization': 'Bearer ' + accessToken,
       // 'Content-Type': 'application/json',
        //'responseType': ''
      }),
      responseType: 'text' as 'json',
      // withCredentials: true
    };

    if (type == 'get') {
      res = await this.http.get(URL, this.httpOptions).toPromise()
        .then(rs => rs)
        .catch((ex) => {
          const msg = this.getErrorMsg(ex);
          const code = this.getErrorCode(ex);
          // this.message.create('error', msg);
          return {
            status: ex.status,
            result: {
              code: (code == '4000') ? code : 0,
              status: ex.status,
              msg: msg
            }
          };
        });
    }
    return res;
  }
}


