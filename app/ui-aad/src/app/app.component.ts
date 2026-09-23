import { Component } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { en_US, LocaleProviderService, zh_CN } from 'ng-zorro-antd-mobile';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  title = 'ui';
localeProviderService: any;
  constructor(private translate: TranslateService,public _localeProviderService: LocaleProviderService){
    this.translate.setDefaultLang('zh_CN');
    this._localeProviderService.setLocale(zh_CN);
    localStorage.setItem('lang','zh_CN');
  }
  ngOnInit(){
    // let lang = localStorage.getItem('lang');
    // if(lang){
    // switch (lang) {
    //   case 'zh_TW':
    //     this.translate.use('zh_TW');
    //     this._localeProviderService.setLocale(zh_CN);
    //     break;
    //   case 'en':
    //     this.translate.use('en');
    //     this._localeProviderService.setLocale(en_US);
    //     break;
    //   case 'es':
    //     this.translate.use('es');
    //     this._localeProviderService.setLocale(en_US);
    //     break;
    //   case 'vn':
    //     this.translate.use('vn');
    //     this._localeProviderService.setLocale(en_US);
    //     break;
    //   case 'zh_CN':
    //     this.translate.use('zh_CN');
    //     this._localeProviderService.setLocale(zh_CN);
    //     break;
    //   default:
    //     this.translate.use('zh_CN');
    //     this._localeProviderService.setLocale(zh_CN);
    //     break;
    // }
    // }
  }
}
