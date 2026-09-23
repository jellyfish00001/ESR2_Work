import { Component, OnInit } from '@angular/core';
import { Location } from '@angular/common';
import { TranslateService } from '@ngx-translate/core';
import { LocaleProviderService } from 'ng-zorro-antd-mobile';
import { en_US, ru_RU, zh_CN, sv_SE, da_DK} from 'ng-zorro-antd-mobile';
import { CommonService } from 'src/app/shared/service/sharedDataService/common.service';
import { AuthService } from 'src/app/shared/service/sharedDataService/auth.service';
@Component({
  selector: 'app-homepage',
  templateUrl: './homepage.component.html',
  styleUrls: ['./homepage.component.css']
})
export class HomepageComponent implements OnInit{
  // language = 'zh';
  public userName: any;
  public userId: any;
  constructor(private location: Location, private translate: TranslateService,private localeProviderService:LocaleProviderService, private commonSrv: CommonService, private authService: AuthService, ) {}
  ngOnInit(): void {
    let idm_token = localStorage.getItem('user_idm_token');
    if (idm_token) {
      this.userName = JSON.parse(idm_token).profile.name;
      this.userId = JSON.parse(idm_token).profile.sub;
      localStorage.setItem('userName', this.userName);
      localStorage.setItem('userId', this.userId);
    }
    if (localStorage.getItem('userInfo') == null || JSON.parse(localStorage.getItem('userInfo') || '{}').emplid != this.userId) {
      this.commonSrv.getEmployeeInfo();
    }
    // let lang = localStorage.getItem('lang');
    // if (lang) {
    //   this.onChangeLang(lang);
    // }
  }
  onLeftClick() {
    // 返回上一頁
    this.location.back();
  }

  onChangeLang(event: any) {
    localStorage.setItem('lang', event);
    this.authService.userInfo.lang = event;
    switch (event) {
      case 'zh_TW':
        this.translate.use('zh_TW');
        this.localeProviderService.setLocale(zh_CN);
        break;
      case 'en':
        this.translate.use('en');
        this.localeProviderService.setLocale(en_US);
        break;
      case 'es':
        this.translate.use('es_ES');
        this.localeProviderService.setLocale(en_US);
        break;
      case 'vn':
        this.translate.use('vn');
        this.localeProviderService.setLocale(en_US);
        break;
      case 'zh_CN':
        this.translate.use('zh_CN');
        this.localeProviderService.setLocale(zh_CN);
        break;
      default:
        this.translate.use('zh_CN');
        this.localeProviderService.setLocale(zh_CN);
        break;
    }
  }

onVisibleChange(event: any) {
    // console.log(event);
  }
}
