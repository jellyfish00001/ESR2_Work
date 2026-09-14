import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { jwtDecode } from 'jwt-decode';
import { ApiService } from '../service/api.service';
import { UserInfoService } from '../service/user-info.service';
import { CryptoService } from '../service/crypto.service';
import { ConfigService } from '../service/config.service';

@Injectable({
  providedIn: 'root'
})
export class LoginGuard implements CanActivate {
  private portalUrl!: string;
  private idToken: string = '';
  private idtoken: string = '';
  private searchParams: any = {};
  // private PortalClientID: string;
  constructor(
    private router: Router,
    private http: HttpClient,
    private api: ApiService,
    private userInfoService: UserInfoService,
    private cryptoService: CryptoService,
    private ConfigService: ConfigService,
  ) {
    this.portalUrl = this.ConfigService.getSpecificConfigure('config').portal.loginUrl;
    // this.PortalClientID = this.ConfigService.getSpecificConfigure('config').portal.clientId;
  }

  async canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): Promise<boolean | UrlTree> {
    //console.log('LoginGuard canActivate called');
    let curl = state.url.split("?")[0];
    this.searchParams = { ...state.root.queryParams };
    //清空cache
    //localStorage.clear();
    const tokenParam = state.url.includes('idToken=') ? 'idToken' : state.url.includes('id_token=') ? 'id_token' : state.url.includes('mcpToken=') ? 'mcpToken' : state.url.includes('token=') ? 'token' : '';
    console.log('tokenParam', tokenParam);

    if (tokenParam) {
      // debugger;
      const idToken = this.searchParams[tokenParam];
      this.idToken = idToken;
      console.log('idToken', this.idToken);
      if (tokenParam === 'token') {
        this.idtoken = this.searchParams[tokenParam].split('&')[0];
      }
      // this.router.navigate([curl]);
      delete this.searchParams[tokenParam];
      let timer: any = setTimeout(() => {
        this.router.navigate([curl]);
        clearTimeout(timer);
        timer = null;
      }, 500);
      if (tokenParam === 'idToken' || tokenParam === 'id_token') {
        // this.router.navigate([curl]);
        const userDate = this.cryptoService.decryptPortalUser(this.idToken);
        const currentTimestamp = Math.floor(Date.now() / 1000); // 当前时间戳（秒）
        if (userDate && Number(userDate) < currentTimestamp) {
          window.location.href = this.portalUrl;
          return false;
        } else {
          return await this.handleIdToken(this.idToken);
        }
      } else if (tokenParam === 'mcpToken') {
        //console.log('mcpToken', this.idToken);

        return await this.handleMcpToken(this.idToken);
      } else if (tokenParam === 'token') {
        //console.log('token', this.idtoken);
        return await this.handleMcpToken(this.idtoken);
      } else {
        return false;
      }
    } else {
      return this.checkLogin();
    }
  }

  async handleIdToken(idToken: string, url?: string): Promise<boolean> {
    try {
      const userInfo: any = jwtDecode(idToken);
      const newToken: any = await this.generateNewToken(userInfo.emplid);
      //console.log('newToken', newToken.token);
      console.log('userInfo', userInfo);
      localStorage.setItem('idToken', newToken.token);
      sessionStorage.setItem('idToken', newToken.token);

      const usermsg = userInfo.emplid || userInfo.name.split('/')[0];
      if (usermsg) {
        localStorage.setItem('userEmpno', usermsg);
        localStorage.setItem('userName', userInfo.name.split('/')[0].toUpperCase());
        await this.getUsrMsg(usermsg);
        return this.checkLogin();
      } else {
        return false;
      }
    } catch (error) {
      console.error('Error decoding ID token', error);
      return false;
    }
    // return false;
  }

  async handleMcpToken(token: string, url?: string): Promise<boolean> {
    try {
      const response = await this.http.get<any>(this.ConfigService.getSpecificConfigure('config').portalapi + `/api/Portal/GetUserId`,
        {
          headers: {
            'Token': token,
            'lang': '2'
          }
        }).toPromise();
      const { uid, englishName } = response.data;
      // console.log('response', response);

      localStorage.setItem('userEmpno', uid);
      localStorage.setItem('userName', englishName);
      localStorage.setItem('rtnMsg', JSON.stringify(response.data));
      const emplid = response.data.uid;
      const newToken = await this.generateNewToken(emplid);
      localStorage.setItem('idToken', newToken);
      sessionStorage.setItem('idToken', newToken);
      await this.getUsrMsg(uid);
      return this.checkLogin();
    } catch (error) {
      return false;
    }
  }
  async generateNewToken(payload: any): Promise<string> {
    //return this.cryptoService.encodeToken(payload);
    return await this.api.getToken$Json();
  }

  async checkLogin(): Promise<boolean> {
    const userEmpno = localStorage.getItem('userEmpno');
    if (userEmpno) {
      return true;
    } else {
      /**portal 登陆 \*/
      window.location.href = this.portalUrl;
      return false;
    }
  }
  // 獲取用戶信息
  async getUsrMsg(empNo: string) {
    try {
      const params = {
        userid: empNo.toUpperCase(),
      };
      const res = await this.api.initOrgetInternal$Json(params);
      if (res && res.code === 200) {
        const userInfo = res.body[0];
        this.userInfoService.setUserInfo(userInfo);
      }
    } catch (error) {
      console.error('Error fetching user information', error);
    }
  }

}




