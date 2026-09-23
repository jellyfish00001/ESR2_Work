import { Component, OnInit } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { NavigationEnd, Router } from '@angular/router';
import { MatomoInitializerService, MatomoTracker } from 'ngx-matomo-client';
import { TranslateService } from '@ngx-translate/core';
import { ConfigLoaderService } from './shared/service/config-loader-service';
import { en_US, es_ES, NzI18nService, zh_CN, zh_TW } from 'ng-zorro-antd/i18n';
import { MsalDynamicService } from './shared/service/msal-service';
import { AADInitService } from './shared/service/aad-init.service';
import { AppDraggableModalService } from './shared/service/app-draggable-modal.service';
import { HeaderService } from './layout/header/header.service';
import { Util } from './common/util';
import { MenusService } from './shared/service/menus.service';
import { filter } from 'rxjs/operators';
@Component({
  standalone: false,
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss'],
})
export class AppComponent implements OnInit {
  title = 'ERS';
  languageItems: Array<{ value: string }> = [];
  private matomoReady = false;
  private lastTrackedUrl = '';

  constructor(
    private titleService: Title,
    private router: Router,
    private matomoInitializer: MatomoInitializerService,
    private matomoTracker: MatomoTracker,
    private translateService: TranslateService,
    private ConfigService: ConfigLoaderService,
    private aadInit: AADInitService,
    private i18n: NzI18nService,
    private headerService: HeaderService,
    private menusService: MenusService,
    /** 啟用可拖曳 Modal（依 nzWrapClassName 的 `app-draggable-modal` 啟用） */
    private readonly _appDraggableModal: AppDraggableModalService,
  ) {
    const currentLang = Util.getPreferredLanguage(this.translateService.getBrowserCultureLang());
    this.translateService.setDefaultLang(currentLang);
    this.translateService.use(currentLang);
    this.switchNzLang(currentLang);
    this.headerService.language = currentLang;
    Util.persistLanguage(currentLang);
    this.titleService.setTitle(this.title);
    this.translateService.onLangChange.subscribe((event) => {
      this.syncLanguage(event.lang);
    });

  }

  async ngOnInit() {
    await this.aadInit.initData();

    this.initMatomoFromConfig();

    // Start route tracking after Matomo tracker is initialized from runtime config.
    this.router.events.pipe(filter(event => event instanceof NavigationEnd)).subscribe(() => {
      this.trackCurrentPageToMatomo();
    });

    this.languageItems = this.ConfigService.getSettings<Array<{ value: string }>>('language') || [];
    this.trackCurrentPageToMatomo();
  }

  private initMatomoFromConfig(): void {
    const trackerUrl = this.ConfigService.getSettings<string>('matomo.trackerUrl');
    const rawSiteId = this.ConfigService.getSettings<string>('matomo.siteId');
    const siteId = Number(rawSiteId);

    if (!trackerUrl || Number.isNaN(siteId)) {
      console.warn('Matomo config invalid, skip initialization.', { trackerUrl, rawSiteId });
      return;
    }

    this.matomoInitializer.initializeTracker({
      trackerUrl,
      siteId,
    });
    this.matomoReady = true;
  }

  private trackCurrentPageToMatomo(): void {
    if (!this.matomoReady) {
      return;
    }

    const currentUrl = this.router.url;
    if (currentUrl && currentUrl === this.lastTrackedUrl) {
      return;
    }

    const absoluteUrl = `${window.location.origin}${currentUrl || window.location.pathname}`;
    const currentTitle = this.resolveCurrentPageTitle(currentUrl);

    const userId = this.getMatomoUserId();

    if (userId) {
      this.matomoTracker.setUserId(userId);
    }

    this.titleService.setTitle(currentTitle);
    this.matomoTracker.setCustomUrl(absoluteUrl);
    this.matomoTracker.setDocumentTitle(currentTitle);
    this.matomoTracker.trackPageView();
    this.lastTrackedUrl = currentUrl;
  }

  private resolveCurrentPageTitle(currentUrl: string): string {
    const pathWithQuery = (currentUrl || '').replace(/^\//, '');
    const pathOnly = pathWithQuery.split('?')[0] || pathWithQuery;
    const menuTitleKey = this.findMenuTitleByUrl(this.menusService.menus, pathOnly);

    if (!menuTitleKey) {
      return this.titleService.getTitle() || this.title;
    }

    return this.translateService.instant(menuTitleKey) || menuTitleKey;
  }

  private findMenuTitleByUrl(menus: any[], path: string): string {
    for (const menuItem of menus || []) {
      if (menuItem.url === path) {
        return menuItem.title;
      }

      const childTitle = this.findMenuTitleByUrl(menuItem.children, path);
      if (childTitle) {
        return childTitle;
      }
    }

    return '';
  }

  private getMatomoUserId(): string {
    let userInfo:any = localStorage.getItem('userInfo');
    if (userInfo != null) {
      userInfo = JSON.parse(userInfo);
    }
    console.log("getMatomoUserId", userInfo);
    return  userInfo?.emplid || userInfo?.ename ||'';
  }

  private syncLanguage(language: string | null | undefined): void {
    const normalizedLanguage = Util.normalizeLanguage(language);

    this.switchNzLang(normalizedLanguage);
    this.headerService.language = normalizedLanguage;
    Util.persistLanguage(normalizedLanguage);
  }
  /**
   * Switch the language for the NG-ZORRO components
   * @param lang The language code to switch to
   */
  private switchNzLang(lang: string): void {
    switch (lang) {
      case 'en':
        this.i18n.setLocale(en_US);
        break;
      case 'zh_CN':
        this.i18n.setLocale(zh_CN);
        break;
      case 'zh_TW':
        this.i18n.setLocale(zh_TW);
        break;
      case 'es_ES':
        this.i18n.setLocale(es_ES);
        break;
      default:
        this.i18n.setLocale(zh_TW);
        break;
    }
  }
}
