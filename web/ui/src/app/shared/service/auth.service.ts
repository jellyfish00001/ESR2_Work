
import { EventEmitter, Injectable } from '@angular/core';

import { from, Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { EnvironmentconfigService } from './environmentconfig.service';
import { URLConst } from '../const/url.const';
import { HttpClient, HttpResponse, HttpRequest, HttpParams, HttpHeaders } from '@angular/common/http';
import { filter, map } from 'rxjs/operators';
import { Router } from '@angular/router';
import { WebApiService } from './webapi.service';


@Injectable({
  providedIn: 'root'
})
export class AuthService {
  userPermission = [
    { apid: '*', c: false, r: false, u: false, d: false }
  ];

  public localStorage: any;
  public loginStatusChanged: EventEmitter<any> = new EventEmitter();

  public userKey = '';

  constructor(
    private httpClient: HttpClient,
    private idmenvironment: EnvironmentconfigService,
    private router: Router,
    private Service: WebApiService
  ) {

    if (!localStorage) {
      throw new Error('Current browser does not support Local Storage');
    }
    this.localStorage = localStorage;
  }


  get type(): string {
    return 'Bearer';
  }


  get token(): string | null {
    const temp = localStorage.getItem(this.userKey);
    if (temp) {
      const user: any = JSON.parse(temp);
      return user.access_token;
    }
    return null;
  }

  get authorizationHeader(): string | null {
    if (this.token) {
      return `${this.type} ${this.token}`;
    }
    return null;
  }



  CheckPermissionByRole(roleKeys: string[]): Observable<boolean> {
    return this.Service.doPost(this.idmenvironment.authConfig.ersUrl + URLConst.GetAuth, roleKeys);
  }
  CheckPermissionByRoleAndRedirect(roleKeys: string[]): void {
    this.Service.doPost(this.idmenvironment.authConfig.ersUrl + URLConst.GetAuth, roleKeys)
      .subscribe((hasPermission: boolean) => {
        if (!hasPermission) {
          this.router.navigateByUrl(`ers/permissiondenied`);
        }
      })
  }

  public set(key: string, value: string): void {
    this.localStorage[key] = value;
  }

  public get(key: string): string {
    return this.localStorage[key] || false;
  }

  public setArr(key: string, value: Array<any>): void {
    this.localStorage[key] = value;
  }

  public setObject(key: string, value: any): void {
    this.localStorage[key] = JSON.stringify(value);
  }

  public getObject(key: string): any {
    return JSON.parse(this.localStorage[key] || '{}');
  }

  public remove(key: string): any {
    this.localStorage.removeItem(key);
  }
  public removeAll(): any {

    this.localStorage.clear();
  }
}

