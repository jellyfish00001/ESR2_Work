import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { MsalDynamicService } from 'src/app/shared/service/msal-service';
import { catchError, concatMap, from, Observable, of } from 'rxjs';
import { AADInitService } from 'src/app/shared/service/aad-init.service';
@Injectable({
  providedIn: 'root',
})
export class LoginGuard implements CanActivate {

  constructor(
    private router: Router,
    private msalDynamic: MsalDynamicService,
  ) { }
  canActivate(
    next: ActivatedRouteSnapshot, state: RouterStateSnapshot
  ): Promise<boolean> {
    const msalInstance = this.msalDynamic.getInstance();
    // 先确保 MSAL 回调解析完成
    return msalInstance.handleRedirectPromise().then(() => {
      const accounts = msalInstance.getAllAccounts();
      if (accounts.length > 0) {
        return true;
      } else {
        this.router.navigate(['/login']);
        return false;
      }
    });
  }

  // 检查 token 是否过期
  private isTokenExpired(msalInstance: any): boolean {
    const accounts = msalInstance.getAllAccounts();
    if (accounts.length === 0) {
      return true;
    }
    const activeAccount = msalInstance.getActiveAccount();
    if (!activeAccount || !activeAccount.idTokenClaims) {
      return true;
    }
    const idToken = activeAccount.idTokenClaims as any;
    if (!idToken.exp) {
      return true;
    }
    const currentTime = Math.floor(Date.now() / 1000);
    return currentTime >= idToken.exp;
  }
}

