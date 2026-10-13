import { Injectable } from '@angular/core';
import { CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot, Router, UrlTree, CanActivateChild } from '@angular/router';
import { Observable } from 'rxjs';
import { User } from 'oidc-client';
import { map } from 'rxjs/operators';
import { AuthService } from '../service/sharedDataService/auth.service';
import { IdmService } from '../service/sharedDataService/idm.service';
import { EnvironmentconfigService } from '../service/sharedDataService/environmentconfig.service';

// import { AuthService } from '../services/auth.service';

@Injectable({
  providedIn: 'root'
})
export class IdmLoginGuard implements CanActivate, CanActivateChild {
  constructor(
    private authService: AuthService,
    private router: Router,
    private idmService: IdmService,
    private idmConfig: EnvironmentconfigService
  ) { }
  canActivate(
    next: ActivatedRouteSnapshot,
    state: RouterStateSnapshot
  ):
    | Observable<boolean | UrlTree>
    | Promise<boolean | UrlTree>
    | boolean
    | UrlTree {
    const url: string = state.url;
    // debugger
    return this.authService.tryGetUser().pipe(
      map((user: User | null) => {
        console.log('user', user);
        if (user) {
          let emplid!: string; let name!: string; let email: string; let avatar: string;
          const row = user.profile;
          if (row.sub) { emplid = row.sub; }// employee id
          if (row.name) { name = row.name; }
          if (row.email) { email = row.email; }
          if (row['avatar']) { avatar = row['avatar'] as string; }

          this.authService.userInfo.token = user.access_token;
          this.authService.userInfo.emplid = emplid;
          this.authService.userInfo.ename = name;
          this.authService.userInfo.cname = name;
          const timezoneoffset = new Date().getTimezoneOffset();
          this.authService.userInfo.timezone = -timezoneoffset / 60;
          console.log('用户已登录!');
          return true;
        } else {
          console.log('用户未登录!');
          this.authService.login();
          return false;
        }
      }))
  }

  canActivateChild(
    next: ActivatedRouteSnapshot,
    state: RouterStateSnapshot
  ):
    | Observable<boolean | UrlTree>
    | Promise<boolean | UrlTree>
    | boolean
    | UrlTree {
    return this.checkLogin(state.url);
  }

  async checkLogin(url: string): Promise<boolean | UrlTree> {
    return true;
  }
}
