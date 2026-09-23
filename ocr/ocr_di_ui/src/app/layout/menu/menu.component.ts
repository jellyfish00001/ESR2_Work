import { Component, EventEmitter, Input, OnInit, Output, SimpleChanges } from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { NzI18nService } from 'ng-zorro-antd/i18n';
import { NzMessageService } from 'ng-zorro-antd/message';
import { filter, Subscription } from 'rxjs';
import { ApiService } from 'src/app/shared/service/api.service';
import { ConfigService } from 'src/app/shared/service/config.service';
import { CryptoService } from 'src/app/shared/service/crypto.service';

@Component({ standalone: false, 

  selector: 'app-menu',
  templateUrl: './menu.component.html',
  styleUrl: './menu.component.less'
})
export class MenuComponent implements OnInit {
  // (首先设置默认side宽度然后根据视窗宽度决定收缩)
  // 設置手機端的閉合的時候menuList消失; 網頁端閉合的時候默認64px
  //nz-sider-- 網頁端閉合的時候默認64px 設置手機端的閉合的時候 0px  menuList消失;
  collapsedWidth: number = 164;
  //nz-sider-menulist寬度
  @Input('siderWidth') siderWidth: string = '208px';
  @Input('isCollapsed') isCollapsed!: boolean;

  menuList: Array<any> = [];

  public update: string | undefined = undefined;
  ulSelect = 0;

  @Output() sendMenuCloseStatus = new EventEmitter<any>();

  // 语言
  language = 'ch';
  langSet: any = [
    { key: 'zh', value: '繁體中文' },
    { key: 'ch', value: '简体中文' },
    { key: 'en', value: 'English' },
  ];
  userId = localStorage.getItem('userEmpno') ?? 'K1234567';
  eName = localStorage.getItem('userName') ?? 'Tester';
  private portalUrl!: string;
  subscription = new Subscription();

  constructor(private translate: TranslateService,
    private i18n: NzI18nService,
    private readonly router: Router,
    private api: ApiService,
    private message: NzMessageService,
    private ConfigServiceService: ConfigService,
    private CryptoService: CryptoService,) {
      this.portalUrl = this.ConfigServiceService.getSpecificConfigure(
        'config'
      ).portal.loginUrl;
      window.addEventListener('resize', this.mobileScreen.bind(this), false);
      this.mobileScreen();
    }

  async ngOnInit() {
    this.userId = localStorage.getItem('userEmpno')?? 'K1234567';
    this.eName = localStorage.getItem('userName')?? 'Tester';
    Promise.all([await this.getMenuList()]);
    // 第一次加載menulist組件執行
    this.changeToHeader();
    this.router.events.pipe(filter((event) => event instanceof NavigationEnd)).subscribe(() => {
        this.changeToHeader(this.router.url);
      });
      this.mobileScreen();
  }

  public ngOnDestroy(): void { 
    this.subscription.unsubscribe();
  }

    
  // 獲取menu list
  async getMenuList() {
    try {
      this.menuList = [];
      const res = await this.api.initOrgetMenuList$Json();
      if (res) {
       // console.log(res.code);
        if (res.body && res.code === 200) {
          this.menuList = res.body;
          console.log("menuLst", this.menuList);
        } else {
          this.message.error(res.message);
        }
      } else {
        console.log(res.message);
      }

    } catch (error) {
      console.log(error);
    }
  }

  // 傳值給header麵包屑
  changeToHeader(li?: string) {
    // 给header传值
    // 刷新頁面 或者 第一次登錄進來時，是根據url得到path    ['http:', '', 'localhost:4200', 'authority', 'page-permissions']
    const urlArray: Array<any> = window.location.href.split('/');
    let urlValue = urlArray[urlArray.length - 1];  // page-permissions
    // pss 的鏈接有？拼接參數 和編輯操作一般會携帶id  去掉问号和问号后面的参数
    if (/\?/.test(window.location.href.split('/')[urlArray.length - 1])) {
      urlValue = window.location.href
        .split('/')
      [urlArray.length - 1].split('?')[0];
    }
    // console.log('urlValue', urlValue);
    this.update = urlValue;
    // 進行重新渲染menulist的選中狀態
    // this.menuList = this.storage.getSessionStorage('pages');
    if (!this.menuList?.length) return;
    this.menuList.forEach((item: any, index: number) => {
      if (
        item.li?.some((secondItem: any) => {
          return secondItem.class == this.update;
        })
      ) {
        this.ulSelect = index;
      } else if (item.class == this.update) {
        this.ulSelect = index;
      }
    });
  }

    // 获取视窗大小控制nz-sider 收缩以及宽度
    mobileScreen() {
      if (window.innerWidth < 576) {

        this.siderWidth = '100%';
        this.collapsedWidth = 0;
        this.isCollapsed = true;
      } else {

        this.siderWidth = '208px';
        this.collapsedWidth = 64;
        this.isCollapsed = false;
      }
    }

}
