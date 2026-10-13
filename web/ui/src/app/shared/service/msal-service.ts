import { Injectable } from '@angular/core';
import { PublicClientApplication, IPublicClientApplication } from '@azure/msal-browser';
import { ConfigLoaderService } from './config-loader-service';
import { BehaviorSubject, Observable, Subject } from 'rxjs';
@Injectable({ providedIn: 'root' })
export class MsalDynamicService {
  private msalInstance: IPublicClientApplication | null = null;
  // 登录流程状态流，初始为 'None'
  private inProgressSubject = new BehaviorSubject<'None' | 'Login' | 'Logout' | 'AcquireToken'>('None');
  public inProgress$: Observable<'None' | 'Login' | 'Logout' | 'AcquireToken'> = this.inProgressSubject.asObservable();

  constructor(private configLoader: ConfigLoaderService) {
  }

  async initMsalInstance(): Promise<void> {
    // 等待配置加载完成
    const config = this.configLoader.getConfig();
    if (!config || !config.aad) throw new Error('AAD config is not loaded');
    const aad = config.aad;
    const origin = window.location.origin;
    this.msalInstance = new PublicClientApplication({
      auth: {
        clientId: aad.clientId,
        authority: aad.authority,
        redirectUri: aad.redirectUri,
        postLogoutRedirectUri: '/login',
        navigateToLoginRequestUrl: false,
      },
      cache: {
        cacheLocation: 'localStorage',
        storeAuthStateInCookie: false,
      }
    });
    await this.msalInstance.initialize(); // 必须加这句
  }

  getInstance(): IPublicClientApplication {
    if (!this.msalInstance) {
      throw new Error('MSAL instance not initialized!');
    }
    return this.msalInstance;
  }
  // 登录流程开始时调用
  startLogin() {
    this.inProgressSubject.next('Login');
  }

  // 登录流程结束时调用
  endLogin() {
    this.inProgressSubject.next('None');
  }

  // 获取accessToken，自动处理silent失败fallback redirect
  async getAccessToken(scopes: string[] = ['user.read']): Promise<string | null> {
    const msalInstance = this.getInstance();
    const account = msalInstance.getActiveAccount() || msalInstance.getAllAccounts()[0];
    if (!account) return null;
    try {
      this.inProgressSubject.next('AcquireToken');
      const result = await msalInstance.acquireTokenSilent({ account, scopes });
      this.inProgressSubject.next('None');
      return result.accessToken;
    } catch (e) {
      // fallback到交互式
      await msalInstance.acquireTokenRedirect({ account, scopes });
      return null;
    }
  }

}
