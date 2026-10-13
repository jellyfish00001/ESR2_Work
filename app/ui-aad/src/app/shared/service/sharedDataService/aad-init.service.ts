import { Injectable } from "@angular/core";
import { BehaviorSubject, Subject } from "rxjs";
import * as _ from 'lodash';
import { MsalDynamicService } from "../../utils";

@Injectable({
  providedIn: 'root'
})
export class AADInitService {
  isIframe = false;
  public loginDisplay$: BehaviorSubject<Boolean> = new BehaviorSubject<Boolean>(false);
  public token = "";
  private readonly _destroying$ = new Subject<void>();
  public isinit = false;
  email: string | null = null;

  constructor(private msalDynamic: MsalDynamicService) { }

  // 新增：获取 accessToken
  // async getAccessToken(scopes: string[] = ['user.read']): Promise<string | null> {
  //   const msalInstance = this.msalDynamic.getInstance();
  //   const account = msalInstance.getActiveAccount() || msalInstance.getAllAccounts()[0];
  //   if (!account) return null;
  //   try {
  //     const result = await msalInstance.acquireTokenSilent({
  //       account,
  //       scopes
  //     });
  //     return result.accessToken;
  //   } catch (error) {
  //     console.error('acquireTokenSilent error:', error);
  //     return null;
  //   }
  // }


  login() {
    const msalInstance = this.msalDynamic.getInstance();
    msalInstance.loginRedirect();
  }

  logout() {
    const msalInstance = this.msalDynamic.getInstance();
    msalInstance.logoutRedirect({ postLogoutRedirectUri: window.location.origin + '/home' });
    localStorage.removeItem('accessToken');
  }

  // unsubscribe to events when component is destroyed
  ngOnDestroy(): void {
    this._destroying$.next(undefined);
    this._destroying$.complete();
  }
  async initData() {
    console.log("来这了没initData called");
    // 处理登录回调
    const msalInstance = this.msalDynamic.getInstance();
    await msalInstance.handleRedirectPromise().then(result => {
      console.log("来这了result", result);
      if (result && result.account) {
        msalInstance.setActiveAccount(result.account);
        localStorage.setItem('accessToken', result.accessToken);
        this.loginDisplay$.next(true);
      } else {
        this.loginDisplay$.next(false);
      }
    });
    return Promise.resolve();
  }
}
