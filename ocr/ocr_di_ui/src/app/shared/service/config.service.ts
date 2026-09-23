import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

interface ConfigureAsset {
  type: string;
  path: string;
}

@Injectable({
  providedIn: 'root'
})
export class ConfigService {

  configure: any = {}

  constructor(private http: HttpClient) { }

  public getSpecificConfigure(type: string): any {
    return this.configure[type];
  }

  public loadConfigure(assets: ConfigureAsset[]): Promise<boolean> {
    let assetsCount = 0;
    return new Promise<boolean>((resolve, reject) => {
      assets.forEach(async (asset) => {
        this.configure[asset.type] = await this.http.get<any>(asset.path)
          .toPromise();
        if (asset.type == 'config') {
          sessionStorage.setItem('config', JSON.stringify(this.configure[asset.type]))
         // if (this.configure[asset.type].environment.toUpperCase() === 'DEV'.toUpperCase()) {
          //  eruda.init();
         // }
        }
        assetsCount++;
        if (assetsCount === assets.length) {
          resolve(true);
        }
      });
    });
  }
}
