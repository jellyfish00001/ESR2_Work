import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import * as _ from 'lodash';
import { MsalDynamicService } from '../utils';


@Injectable({
  providedIn: 'root',
})
export class LoginGuard implements CanActivate {

  constructor(
    private router: Router,
    private msalDynamic: MsalDynamicService,
  ) { }

  async canActivate(
    next: ActivatedRouteSnapshot, state: RouterStateSnapshot
  ): Promise<boolean | UrlTree> {
    const msalInstance = this.msalDynamic.getInstance();
    let account = msalInstance.getActiveAccount();
    const accounts = msalInstance.getAllAccounts();
    console.log('MSAL accounts:', accounts);
    if (!account && accounts.length > 0) {
      msalInstance.setActiveAccount(accounts[0]);
      account = accounts[0];
    }
    console.log('this.isTokenExpired(msalInstance)', this.isTokenExpired(account));
    if (accounts.length > 0 && !this.isTokenExpired(account)) {
      const redirectUrl = sessionStorage.getItem("redirect");
      if (redirectUrl) {
        sessionStorage.removeItem("redirect");
        return this.router.parseUrl(redirectUrl);;
      }
      return true;
    } else {
      const currentUrl = state.url;
      sessionStorage.setItem("redirect", currentUrl);
      return this.router.parseUrl('/login');
    }
  }
  // 检查 token 是否过期
  private isTokenExpired(account: any): boolean {
    if (!account || !account.idTokenClaims) {
      return true;
    }
    const idToken = account.idTokenClaims as any;
    if (!idToken.exp) {
      return true;
    }
    const currentTime = Math.floor(Date.now() / 1000);
    return currentTime >= idToken.exp;
  }

}
