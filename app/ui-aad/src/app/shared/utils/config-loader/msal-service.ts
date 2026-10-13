import { Injectable } from '@angular/core';
import { PublicClientApplication, IPublicClientApplication } from '@azure/msal-browser';
import { ConfigLoaderService } from './config-loader-service';

@Injectable({ providedIn: 'root' })
export class MsalDynamicService {
  private msalInstance: IPublicClientApplication | null = null;

  constructor(private configLoader: ConfigLoaderService) {}

  async initMsalInstance(): Promise<void> {
    // 等待配置加载完成
    const config = this.configLoader.getConfig();
    if (!config || !config.aad) {
      throw new Error('AAD config is not loaded');
    }
    const aad = config.aad;
    const origin = window.location.origin;
    console.log('origin',origin)
    this.msalInstance = new PublicClientApplication({
      auth: {
        clientId: aad.clientId,
        authority: aad.authority,
        redirectUri: aad.redirectUri,
        postLogoutRedirectUri:'/login',
        navigateToLoginRequestUrl: false,
      },
      cache: {
        cacheLocation: 'localStorage',
        storeAuthStateInCookie: false,
      }
    });
    console.log('MSAL instance initialized:', this.msalInstance);
    await this.msalInstance.initialize(); // 必须加这句
  }

  getInstance(): IPublicClientApplication {
    if (!this.msalInstance) {
      throw new Error('MSAL instance not initialized!');
    }
    return this.msalInstance;
  }
}
