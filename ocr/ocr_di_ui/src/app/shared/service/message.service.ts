import { Injectable } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { Subject, takeUntil } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class MessageService {
  // 語言
  destroy$ = new Subject();
  tran: any = {};
  constructor(private translate: TranslateService, private message: NzMessageService,) {
    this.languageTranslate();
    // 多語言按鈕被切換時觸發
    this.translate.onLangChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((curLang) => {
        this.languageTranslate();
      });
  }
  languageTranslate() {
    this.translate.get('common').subscribe((res) => {
      this.tran = res;
      // this.translateInit();
    });
  }
  //  translateInit(){};
  handleResponseCode(code: number) {
    console.log('code:' + code);
    switch (code) {
      case 200:
        this.message.create('success', this.tran[code]);
        break;
      case 205:
        this.message.create('error', this.tran[code]);
        break;
      case 206:
        this.message.create('error', this.tran[code]);
        break;
      case 207:
        this.message.create('error', this.tran[code]);
        break;
      case 208:
        this.message.create('error', this.tran[code]);
        break;
      case 209:
        this.message.create('error', this.tran[code]);
        break;
      case 210:
        this.message.create('error', this.tran[code]);
        break;
      case 211:
        this.message.create('error', this.tran[code]);
        break;
      case 212:
        this.message.create('error', this.tran[code]);
        break;
      case 213:
        this.message.create('error', this.tran[code]);
        break;
      case 214:
        this.message.create('error', this.tran[code]);
        break;
      case 215:
        this.message.create('error', this.tran[code]);
        break;
      case 216:
        this.message.create('error', this.tran[code]);
        break;
      case 217:
        this.message.create('error', this.tran[code]);
        break;
      case 218:
        this.message.create('error', this.tran[code]);
        break;
      case 219:
        this.message.create('error', this.tran[code]);
        break;
      case 220:
        this.message.create('error', this.tran[code]);
        break;
      case 221:
        this.message.create('error', this.tran[code]);
        break;
      case 222:
        this.message.create('error', this.tran[code]);
        break;
      case 223:
        this.message.create('error', this.tran[code]);
        break;
      case 224:
        this.message.create('error', this.tran[code]);
        break;
      case 227:
        this.message.create('error', this.tran[code]);
        break;
      case 228:
        this.message.create('error', this.tran[code]);
        break;
      case 230:
        this.message.create('error', this.tran[code]);
        break;
      case 231:
        this.message.create('error', this.tran[code]);
        break;
      case 232:
        this.message.create('error', this.tran[code]);
        break;
      case 233:
        this.message.create('error', this.tran[code]);
        break;
      case 400:
        this.message.create('error', this.tran[code]);
        break;
      case 404:
        this.message.create('error', this.tran[code]);
        break;
      case 500:
        this.message.create('error', this.tran[code]);
        break;
      case 999:
        this.message.create('error', 'Exception');
        break;
      default:
        this.message.create('error', '未知错误');
        break;
    }
  }
}
