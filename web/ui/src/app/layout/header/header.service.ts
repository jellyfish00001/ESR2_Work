import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import lodashIsEmpty from 'lodash-es/isEmpty';
import { BehaviorSubject, Observable } from 'rxjs';
import { UserInfo } from 'src/app/common/user-info';
import { Util } from 'src/app/common/util';
import { EnvironmentconfigService } from 'src/app/shared/service/environmentconfig.service';
import { UserService } from 'src/app/shared/service/user.service';

@Injectable({
  providedIn: 'root'
})
export class HeaderService {
  private currentLocateName$: BehaviorSubject<string> = new BehaviorSubject(Util.getPreferredLanguage());  //en_US
  public userEnName$ = new BehaviorSubject<string>(
    UserInfo.getInstance() ? UserInfo.getInstance().enName ?? localStorage.getItem('sessionChangeUserName') : '');
  private userId$ = new BehaviorSubject<string>(
    UserInfo.getInstance() ? UserInfo.getInstance().employeeNo ?? localStorage.getItem('sessionChangeUserNo') : '');

  private firstChar$ = new BehaviorSubject<string>(this.userEnName$.getValue()?.charAt(0));

  constructor(private httpClient: HttpClient,
    private userService: UserService, private environmentConfig: EnvironmentconfigService,) {
    this.userService.getUserInfo().subscribe((userInfo) => {
      if (!lodashIsEmpty(userInfo)) {
        this.userEnName$.next(userInfo.enName ?? localStorage.getItem('sessionChangeUserName'));
        this.userId$.next(userInfo.employeeNo ?? localStorage.getItem('sessionChangeUserNo'));
        this.firstChar$.next(this.userEnName$.getValue()?.charAt(0));

      }
    });
  }



  set language(language: string) {
    this.currentLocateName$.next(language);
  }

  get language(): string {
    return this.currentLocateName$.getValue();
  }

  get currentLanguage$(): BehaviorSubject<string> {
    return this.currentLocateName$;
  }


  public get userEnName(): string {
    return this.userEnName$?.getValue().toUpperCase() ?? localStorage.getItem('sessionChangeUserName');
  }

  public set userEnName(value: string) {
    this.userEnName$.next(value);
    this.firstChar$.next(value.charAt(0));
  }

  public get userId(): string {
    return this.userId$.getValue() ?? localStorage.getItem('sessionChangeUserNo');
  }

  public set userId(value: string) {
    this.userId$.next(value);
  }

  public get firstChar(): string {
    return this.firstChar$.getValue() ?? localStorage.getItem('sessionChangeUserName').charAt(0);
  }

  public get envLabel(): string {
    const env = this.environmentConfig.authConfig.env;
    const configStr = localStorage.getItem('config');
    const env1 = configStr ? (JSON.parse(configStr).env || 'Dev') : 'Dev';
    return env ? env : env1;
  }
}
