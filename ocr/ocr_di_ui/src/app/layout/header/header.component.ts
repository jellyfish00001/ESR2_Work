import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { en_US, NzI18nInterface, NzI18nService, zh_CN, zh_TW } from 'ng-zorro-antd/i18n';
import { NzModalService } from 'ng-zorro-antd/modal';
import { Subject, Subscription } from 'rxjs';
import { ApiService } from 'src/app/shared/service/api.service';
import { ConfigService } from 'src/app/shared/service/config.service';
import { CryptoService } from 'src/app/shared/service/crypto.service';

@Component({
  standalone: false, 
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrl: './header.component.less'
})
export class HeaderComponent implements OnInit {
//判断显示pc头部还是手机头部
isMobile: boolean = false;
// 小於992px 將麵包屑隱藏(头部的菜单栏信息)
hiddenBreadCrumbContent: boolean = false;
@Input() isSpecialPage: boolean = false; // 是否为特殊页面，特殊页面不显示用户信息

// 接收回傳過來的 menuList 是否被關閉
isClose: boolean = true;
mobileMenuIcon: string = 'menu-fold';
// 儅從櫃檯領鈅掃碼進入 隱藏 右上角的按鈕   当从柜台领钥扫码进入 隐藏 右上角的按钮
@Input('isHidden') isHidden = true;
@Output() showMenuListHasChange = new EventEmitter<any>();

  language = 'zh';
  langSet: any = [
    { key: 'zh', value: '繁體中文' },
    { key: 'ch', value: '简体中文' },
    { key: 'en', value: 'English' },
  ];
  userId = localStorage.getItem('userEmpno');
  eName = localStorage.getItem('userName');
  // 多語言翻譯-翻译面包屑list路径
  trans: any = {};
  destroy$ = new Subject();
  private portalUrl!: string;
  subscription = new Subscription();
  
  constructor(private api: ApiService, private readonly router: Router, private i18n: NzI18nService, 
    private transServe: TranslateService, private modal: NzModalService, 
    private ConfigServiceService: ConfigService, private CryptoService: CryptoService) {}

  ngOnInit() {
    this.userId = localStorage.getItem('userEmpno') ?? 'K1234567';
    this.eName = localStorage.getItem('userName') ?? 'Tester';
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  // 切换语言
  switchLanguage(language: string) {
    this.language = language;
    this.transServe.use(language);
    this.setZorroI18n(language);
  }
  setZorroI18n(language: string) {
    let local!: NzI18nInterface;
    switch (language) {
      case 'en':
        local = en_US;
        break;
      case 'zh':
        local = zh_TW;
        break;
      case 'ch':
        local = zh_CN;
        break;
    }
    this.i18n.setLocale(local);
  }
  languageTranslates() {
    this.transServe.get('menu').subscribe((resParams) => {
      this.trans = resParams;
    });
  }

  async checkLogin() {
    /**portal身份验证 */
    const isLogoin = localStorage.getItem('idToken')!;
    const userEmpno = localStorage.getItem('userEmpno');
    if (userEmpno || (isLogoin && !userEmpno)) {
      let userMsg = this.CryptoService.decryptPortal(isLogoin);
      if (!userMsg){
        window.location.href = this.portalUrl;
        localStorage.clear();
        sessionStorage.clear();
      }
    }
  }

  LoginOut() {
    window.location.href = this.portalUrl;
    this.clearMessage();
  }
  clearMessage() {
    localStorage.clear();
    sessionStorage.clear();
  }
  /**
* 登出
*/
  async loginOut() {
    this.modal.confirm({
      nzTitle: '您確定登出嗎？',
      nzOkText: '是',
      nzOkType: 'primary',
      nzOkDanger: true,
      nzOnOk: () => {
        localStorage.clear();
        sessionStorage.clear();
        window.location.href = this.portalUrl
      },
      nzCancelText: '否',
      nzOnCancel: () => console.log('Cancel')
    });
  }

  showMenuList() {
    this.isClose = !this.isClose;
    if (this.isClose) {
      // 將menuList 閉合
      this.mobileMenuIcon = 'menu-fold';
    } else {
      // 將menuList 展開
      this.mobileMenuIcon = 'menu-unfold';
    }
    this.showMenuListHasChange.emit(this.isClose);
  }

}
