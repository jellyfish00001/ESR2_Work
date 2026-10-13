import { Inject, Injectable } from "@angular/core";
import { BehaviorSubject, Subject } from "rxjs";
import { MsalDynamicService } from "./msal-service";
import { UserService } from "./user.service";
import { UserInfo } from "../../common/user-info";
import { MenusService } from "./menus.service";


@Injectable({
  providedIn: 'root'
})
export class AADInitService {
  isIframe = false;
  public loginDisplay$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);
  public dataReady$ = new BehaviorSubject<boolean>(false);
  private readonly _destroying$ = new Subject<void>();
  public isinit = false;
  public userDetail: any = null;
  public menus: any[] = [];
  constructor(
    private msalDynamic: MsalDynamicService,
    private userService: UserService,
    private menusService: MenusService,
  ) { }


  async initData() {
    this.userService.isInit$.next(false);
    const msalInstance = this.msalDynamic.getInstance();
    // 只处理一次回调
    const result = await msalInstance.handleRedirectPromise();
    let account = result?.account;
    let isLogin = false;

    if (result && result.account) {
      msalInstance.setActiveAccount(result.account);
      this.loginDisplay$.next(true);
      isLogin = true;
    } else {
      // 检查本地是否有账号
      const accounts = msalInstance.getAllAccounts();
      if (accounts.length > 0) {
        msalInstance.setActiveAccount(accounts[0]);
        this.loginDisplay$.next(true);
        isLogin = true;
      } else {
        this.loginDisplay$.next(false);
        this.dataReady$.next(false);
        isLogin = false;
      }
    }
    if (isLogin) {
      const [userDetail, menus] = await Promise.all([
        this.userService.getUser().toPromise(),
        this.menusService.getMenus$().toPromise()
      ]);
      this.userDetail = userDetail;
      this.menus = menus;
      // 全局保存用户信息
      UserInfo.setInstance(userDetail, msalInstance);
      this.userService.setUserInfo(UserInfo.getInstance());
      this.dataReady$.next(true);  // 通知数据已准备好
      this.isinit = true;
    }
  }



  login() {
    this.msalDynamic.startLogin();
    this.msalDynamic.getInstance().loginRedirect();
  }

  logout() {
    localStorage.removeItem('accessToken');
    this.loginDisplay$.next(false);
    this.msalDynamic.getInstance().logoutRedirect();
  }

  setLoginDisplay() {
    const msalInstance = this.msalDynamic.getInstance();
    this.loginDisplay$.next(msalInstance.getAllAccounts().length > 0);
  }

  ngOnDestroy(): void {
    this._destroying$.next(undefined);
    this._destroying$.complete();
  }

}
