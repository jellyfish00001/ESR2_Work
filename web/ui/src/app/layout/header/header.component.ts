import { Component, inject, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import lodashFind from 'lodash-es/find';
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { UserInfo } from 'src/app/common/user-info';
import { LayoutService } from '../layout.service';
import { HeaderService } from './header.service';
import { Router } from '@angular/router';
import { BehaviorSubject, firstValueFrom, Observable, Observer, Subject } from 'rxjs';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { URLConst } from 'src/app/shared/const/url.const';
import { catchError, debounceTime, filter, map, switchMap } from 'rxjs/operators';
import { NzMessageService } from 'ng-zorro-antd/message';
import { UserService } from 'src/app/shared/service/user.service';
import { en_US, es_ES, NzI18nInterface, NzI18nService, zh_CN, zh_TW } from 'ng-zorro-antd/i18n';
import { MsalDynamicService } from 'src/app/shared/service/msal-service';
import { ConfigLoaderService } from 'src/app/shared/service/config-loader-service';
import { CommonService } from 'src/app/shared/service/common.service';
import { Util } from 'src/app/common/util';

interface LanguageSetting {
  locateName: string,
  displayName: string,
  imageSource: string,
}

@Component({
  standalone: false,
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.scss']
})
export class HeaderComponent implements OnInit {
  public isTWRegion = false;
  canChangeUser = false;
  switchModalVisible = false;
  searchChange$ = new BehaviorSubject('');
  isLoading = false;
  selectUserForm: UntypedFormGroup;
  employeeInfoList: Approver[] = [];
  isSpinning = false;
  isPrdEnv = false;
  showHelpdeskModal = false;
  showFlowModal = false;


  languageSettingList: LanguageSetting[] = [
    {
      locateName: 'zh_CN',
      displayName: '简体中文',
      imageSource: '../../../assets/images/Icon/ic_ch.svg',
    },
    {
      locateName: 'zh_TW',
      displayName: '繁體中文',
      imageSource: '../../../assets/images/Icon/ic_tw.svg',
    },
    {
      locateName: 'en',
      displayName: 'English',
      imageSource: '../../../assets/images/Icon/ic_en.svg',
    },
    {
      locateName: 'es_ES',
      displayName: 'Español',
      imageSource: '../../../assets/images/Icon/ic_es.svg',
    }
  ]

  private i18n = inject(NzI18nService);

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private translate: TranslateService,
    private layoutService: LayoutService,
    public headerService: HeaderService,
    private message: NzMessageService,
    private userService: UserService,
    private router: Router,
    private msalDynamic: MsalDynamicService,
    private configLoader: ConfigLoaderService,
    private commonSrv: CommonService,


  ) {

    this.translate.use(this.headerService.language);

    const getEmployeeInfoList = (keyword: string): Observable<any> =>
      this.Service
        .doGet(URLConst.QueryEmployeeInfos + `?keyword=${keyword}`, null)
        .pipe(
          catchError((err, caught) => {
            console.log(err);
            throw err;
          }),
          map((res: any) => res.body.data),
          map((list: Approver[]) => list.map((item: any) => {
            return {
              emplid: item.emplid,
              cname: item.name,
              nameA: item.nameA,
              display: lodashIsEmpty(lodashTrim(item.nameA)) ? item.name : item.nameA,
              isaccount: true,//暂时放true，将来需要调整！！！
              deptid: item.deptid,
              company: item.company,
            } as Approver;
          })
          ),
        );

    const employeeInfoList$: Observable<Approver[]> = this.searchChange$
      .asObservable()
      .pipe(
        filter((keyword: string) => !lodashIsEmpty(lodashTrim(keyword)) && keyword.length >= 2),
        debounceTime(300),
        switchMap(getEmployeeInfoList)
      );

    employeeInfoList$.subscribe(data => {
      this.employeeInfoList = data;
      this.isLoading = false;
    });
  }
  handleCancel(): void {
    this.switchModalVisible = false;
  }
  ngOnInit() {
    this.selectUserForm = this.fb.group({
      selectedUser: [null],
    })
    const config = this.configLoader.getConfig();
    this.isPrdEnv = config?.env?.toUpperCase() === 'PRD';

    // 判断是否TW区域
    this.getAllArea(this.headerService.userId);
  }

  switchUser() {
    this.switchModalVisible = true;
  }

  onSearch(value: string): void {
    this.isLoading = true;
    this.searchChange$.next(value);
  }
  compareFn = (o1: Approver, o2: Approver): boolean => o1 && o2 && o1.emplid === o2.emplid && o1.cname === o2.cname && o1.nameA === o2.nameA && o1.display === o2.display;

  selectedUser(event: any) {
    this.isSpinning = false;
  }

  onSwitchUser() {
    if (this.selectUserForm.valid) {
      const selectedUser = this.selectUserForm.value.selectedUser;
      // 正确存储切换后的用户信息
      localStorage.setItem('sessionChangeUserNo', selectedUser.emplid);
      localStorage.setItem('sessionChangeUserName', selectedUser.display);
      localStorage.setItem('userInfo', JSON.stringify(selectedUser));
      localStorage.setItem('MockUserId', selectedUser.emplid); // 新增：切换账号时存储MockUserId
      localStorage.setItem('userId', selectedUser.emplid); // 新增：同步更新userId，保证页面显示一致
      this.userService.setUserInfo(selectedUser); // 同步全局用户信息
      UserInfo.setInstance(selectedUser); // 同步 UserInfo
      this.switchModalVisible = false; // 关闭模态框
      this.message.success('切换成功');

      this.router.navigateByUrl('ers/home').then(() => {
        window.location.reload();
      });

    } else {
      // 校验失败提示
      this.message.error('请输入有效工号');
    }
  }

  /**
   * TW区域不显示小帮手
   */
  getAllArea(userId: string) {
    this.Service.doGet(URLConst.GetPermissionAreaByUserId, userId).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          const areaArr = res.body.data || [];
          this.isTWRegion = areaArr.includes('TW');
          this.isSpinning = false;
        }
        else { this.message.error(res.body.message, { nzDuration: 6000 }); }
      }
      else { this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 }); }
      this.isSpinning = false;
    });
  }

  openFlowModal() {
    this.showFlowModal = true;
  }

  closeFlowModal() {
    this.showFlowModal = false;
  }

  signout() {
    UserInfo.getInstance().logout();
    localStorage.clear();
    sessionStorage.clear();
    this.msalDynamic.getInstance().logoutRedirect({
      postLogoutRedirectUri: '/login'
    });
  }

  setI18n(language: any) {
    const normalizedLanguage = Util.normalizeLanguage(language);
    this.translate.use(normalizedLanguage);
    let zorroLocale: NzI18nInterface = zh_TW as NzI18nInterface;
    switch (normalizedLanguage) {
      case 'en':
        zorroLocale = en_US as NzI18nInterface;
        break;
      case 'zh_TW':
        zorroLocale = zh_TW as NzI18nInterface;
        break;
      case 'es_ES':
        zorroLocale = es_ES as NzI18nInterface;
        break;
      case 'zh_CN':
        zorroLocale = zh_CN as NzI18nInterface;
        break;
      default:
        zorroLocale = en_US as NzI18nInterface;
    }
    this.i18n.setLocale(zorroLocale);
    // 记录当前设置的语言
    Util.persistLanguage(normalizedLanguage);
    window.location.reload();

    this.headerService.language = normalizedLanguage;
  }

  toggleCollapsed(): void {
    this.layoutService.menuStatus = !this.layoutService.menuStatus;
  }

  get languageSetting(): LanguageSetting {
    return lodashFind(this.languageSettingList, (languageSetting: LanguageSetting) => languageSetting.locateName === this.headerService.language) || this.languageSettingList[0];
  }




}

export interface Approver {
  emplid: string; // 工號
  cname: string; // 中文名
  nameA: string; // 英文名
  display: string; // 顯示Label 顯示為英文名(若無，則顯示中文名)
  deptid: string; // 部門ID
  company: string; // 公司
}
