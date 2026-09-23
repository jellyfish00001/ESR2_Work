import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { ReplaySubject } from 'rxjs';
import { AuthService } from './auth.service';
import { EnvironmentconfigService } from './environmentconfig.service';
import { ConfigLoaderService } from '../../utils/config-loader';
@Injectable({
  providedIn: 'root',
})
export class IdmService {
  receiveMsgSender: ReplaySubject<any> = new ReplaySubject<any>(1);

  constructor(
    private http: HttpClient,
    private authService: AuthService,
    private idmConfig: EnvironmentconfigService,
    private translateService: TranslateService,
    private configService: ConfigLoaderService
  ) {}
  getAuthority(): Promise<string[]> {
    const idmAuthConfig = this.idmConfig.authConfig;
    return new Promise((resolve, reject) => {
      const auth: any[] = [];
      this.http
        .get(
          `${this.configService.getConfig().idmConfig.IDM_URL}/PortalAPI/User/GetUserAclByClient`,
          {
            headers: {
              authorization: '' + this.authService.authorizationHeader,
            },
            params: { clientId: idmAuthConfig.client_id },
          }
        )
        .subscribe((res: any) => {
          for (let i = 0; i < res.length; i++) {
            auth[i] = res[i].permissionRequired;
          }
          resolve(auth);
        });
    });
  }

  // public getWigps() {
  //   const WiGPS_URL = this.configService.getSettings<string>('WiGPS_URL');
  //   top.postMessage('ok', WiGPS_URL);
  //   window.addEventListener('message', (event) => {
  //     if (event.origin !== WiGPS_URL) {
  //       return;
  //     } else {
  //       this.receiveMsg(event.data);
  //     }
  //   });
  // }

  private receiveMsg(data: { lang: string; }) {
    this.receiveMsgSender.next(data);
    this.translateService.use(data.lang);
    localStorage.setItem('language', data.lang);
  }
}
