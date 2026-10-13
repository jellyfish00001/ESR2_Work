import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import eruda from 'eruda';


interface Config {
  api: string;
  mcpApi: string;
  // matomo: {};
  environment: string;
  aad?: any;
  // add other properties as needed
}
@Injectable({
  providedIn: 'root'
})
export class ConfigLoaderService {
  private config: Config | undefined;
  static aadConfig: any;
  constructor(private http: HttpClient) { }

  loadConfig(): Observable<Config> {
    return this.http.get<Config>('/assets/config.json').pipe(
      tap(config => {
        // console.log('config', config);
        this.config = config;
        if (config) {
          sessionStorage.setItem('config', JSON.stringify(this.config));
          if (config.environment.toUpperCase() === 'DEV'.toUpperCase()) {
            eruda.init();
          }
        }
      })
    );
  }
  loadConfigPromise(): Promise<any> {
  return this.http.get<Config>('/assets/config.json').toPromise().then(config => {
    this.config = config;
    if (config) {
      sessionStorage.setItem('config', JSON.stringify(this.config));
      if (config.environment.toUpperCase() === 'DEV') {
        eruda.init();
      }
    }
  });
}
  public getConfig(): any {
    return this.config;
  }

  // getConfig(): any {
  //   return this.config;
  // }

  setConfig(config: Config): void {
    this.config = config;
  }
  getSettings<T>(key: string): T {
    // console.log('key', key);

    // const config = JSON.parse(sessionStorage.getItem('config') || '{}');
    // console.log('config', config);

    // return config[key];
    if (!this.config) {
      throw new Error('Configuration has not been loaded.');
    }

    const keys = key.split('.');
    let result: any = this.config;

    for (const k of keys) {
      result = result[k];
      if (result === undefined) {
        throw new Error(`Configuration key "${key}" not found.`);
      }
    }

    return result as T;
  }
get aadConfig() {
  return this.config?.aad || {};
}
}
