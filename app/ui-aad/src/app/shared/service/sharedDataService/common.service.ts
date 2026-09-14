import { Injectable } from '@angular/core';
// import { WebApiService } from 'src/app/shared/service/webapi.service';
// import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { EnvironmentconfigService } from './environmentconfig.service';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
// import { URLConst } from 'src/app/shared/const/url.const';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
// import { NzMessageService } from 'ng-zorro-antd/message';
import { TranslateService } from '@ngx-translate/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ApiRequestService } from '../api/apiRequest.service';
// import { Workbook } from 'exceljs';
// import { saveAs } from 'file-saver';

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
    // private Service: WebApiService,
    private api: ApiRequestService,
    private EnvironmentconfigService: EnvironmentconfigService,
    public domSanitizer: DomSanitizer,
    public translate: TranslateService,
    // private router: Router,
    // private message: NzMessageService
  ) {}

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
      let temp = localStorage.getItem('userInfo');
      this.setUserData = temp ? JSON.parse(temp) : null;
    }
    if (!!this._userInfo) {
      this._userInfo['isMobile'] = this.CheckIsMobile();
    }
    return this._userInfo;
  }
  public get getUserCompany() {
    if (localStorage.getItem('userInfo') != null) {
      var temp = JSON.parse(localStorage.getItem('userInfo') || '{}');
      return temp.company;
    }
    return null;
  }


  // changeDomain(url: string): string {
  //   if (this.EnvironmentconfigService.authConfig.ismicroservices) {
  //     if (url.startsWith('https://ers-ww-web.k8s-prd.k8s.wistron.com/')) {
  //       url = url.replace(
  //         'https://smarters.wistron.com',
  //         this.EnvironmentconfigService.authConfig.webUrl
  //       );
  //     }
  //     if (url.startsWith('https://ers-ww-web.k8s-qas.k8s.wistron.com/')) {
  //       url = url.replace(
  //         'https://smartersq.wistron.com',
  //         this.EnvironmentconfigService.authConfig.webUrl
  //       );
  //     }
  //     if (url.startsWith('https://ers-ww-web.k8s-dev.k8s.wistron.com')) {
  //       url = url.replace(
  //         'https://smartersd.wistron.com',
  //         this.EnvironmentconfigService.authConfig.webUrl
  //       );
  //     }
  //   }
  //   return url;
  // }

  changeDomains(url: string): string {
    url = url.replace(
      'https://smartersd.wistron.com',
      this.EnvironmentconfigService.authConfig.appUrl + "/ERS/GetImage/" + url
    );
    return url;
  }

  getEmployeeInfo(): any {
    // company、emplid、deptid、cname、phone、curr、costdeptid、isaccount、timezone、isproxy、proxylist
    this.api.getUserInfo().subscribe((res) => {
      let result;
      if (res && res.status === 200) {
        localStorage.setItem('userInfo', JSON.stringify(res.body));
        result = res.body;
      }
      return result;
    });
  }

  getEmployeeInfoById(userId: string): Observable<any> {
    // company、emplid、deptid、cname、phone、curr、costdeptid、isaccount、timezone、isproxy、proxylist
    return this.api.getUserInfo(userId).pipe(
      map((res) => {
        if (res && res.status === 200) {
          return res.body;
        } else {
          return null;
        }
      })
    );
  }



  // async getPicBase64(file: File): Promise<any> {
  //   return await getBase64(file);
  // }

  // getFileUrl(file: File): SafeResourceUrl {
  //   const fileType = file.type;
  //   const blob = new Blob([file], { type: fileType || 'application/*' });
  //   let fileUrl = this.domSanitizer.bypassSecurityTrustResourceUrl(
  //     window.URL.createObjectURL(blob)
  //   );
  //   return fileUrl;
  // }

  // FormatString(str: string, ...val: string[]) {
  //   for (let index = 0; index < val.length; index++) {
  //     str = str.replace(`{${index}}`, val[index]);
  //   }
  //   return str;
  // }

  getFileData = (url:any, fileName:any, filetype:any): Promise<File> =>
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

  getFile(url: string | URL, callback: (file: File) => void) {
    var blob = null;
    var xhr = new XMLHttpRequest();
    xhr.open('GET', url);
    xhr.setRequestHeader('Accept', 'image/jpeg');
    xhr.responseType = 'blob';
    xhr.onload = () => {
      if (xhr.status === 200) {
        blob = xhr.response;
        let imgFile = new File([blob], 'imageName', { type: 'image/jpeg' });
        console.log(imgFile);
        callback.call(this, imgFile);
      }
    };
    xhr.send();
  }
  getFiles(url: string | URL, callback: (file: File) => void) {
    var blob = null;
    var xhr = new XMLHttpRequest();
    xhr.open('GET', url);
    xhr.responseType = 'blob';
    xhr.onload = () => {
      if (xhr.status === 200) {
        blob = xhr.response;
        let fileType = blob.type;
        let fileName = url.toString().split('/').pop() || 'file';
        let file = new File([blob], fileName, { type: fileType });
        callback.call(this, file);
      }
    };
    xhr.send();
  }

  // SendMobileSignXMLData(rno: string) {
  //   this.api.sendMobileSign(rno).subscribe((res) => {
  //     console.log('抛手机签核结果' + res);
  //   });
  // }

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

//   formatAmountWithThousandsSeparator(amount: { toString: () => any; }) {
//   // 转换金额为字符串
//   var amountStr = amount.toString();

//   // 检查是否存在小数部分
//   var decimalSeparatorIndex = amountStr.indexOf(".");
//   var hasDecimal = decimalSeparatorIndex !== -1;

//   // 获取整数部分
//   var integerPart = hasDecimal ? amountStr.substr(0, decimalSeparatorIndex) : amountStr;

//   // 格式化整数部分，添加千分位分隔符
//   integerPart = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ",");

//   // 如果存在小数部分，则拼接整数部分和小数部分
//   var formattedAmount = hasDecimal
//     ? integerPart + amountStr.substr(decimalSeparatorIndex)
//     : integerPart;

//   return formattedAmount;
// }
}
