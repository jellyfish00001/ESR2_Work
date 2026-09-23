import { Injectable } from '@angular/core';
import { ConfigLoaderService } from './config-loader-service';
import { BehaviorSubject } from 'rxjs';
@Injectable({
  providedIn: 'root'
})
export class EnvironmentconfigService {
  authConfig: any = {};
  public ready$ = new BehaviorSubject<boolean>(false);
  constructor(private ConfigService: ConfigLoaderService) {
    const config = this.ConfigService.getConfig();
    if (!config) {
      throw new Error('Config not loaded yet!');
    }
    this.authConfig.ersUrl = config.ersUrl;
    this.authConfig.language = config.language || [{
      "lable": "繁體中文",
      "value": "zh_TW"
    }];
    this.authConfig.env = config.env || 'Dev';
    this.authConfig.ismicroservices = window.location.host.includes("wzsapi") ? true : false;
    this.authConfig.webUrl = window.location.host.includes("wzsapi") ? window.location.protocol + '//' + window.location.host + this.ConfigService.getSettings<string>('RelativePath') : window.location.protocol + '//' + window.location.host;
    this.authConfig.envirenment = config.envirenment;
    // 其他配置...
    console.log('ersUrl loaded:', this.authConfig.ersUrl);
  }

}
