// Angular 及第三方套件模組引入
import { LayoutModule } from './layout/layout.module';
import { BrowserModule } from '@angular/platform-browser';
import { APP_INITIALIZER, Inject, LOCALE_ID, NgModule } from '@angular/core';
import { DecimalPipe, registerLocaleData } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { HTTP_INTERCEPTORS, HttpClientModule, HttpClient } from '@angular/common/http';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { NonPrdEnvNoticeComponent } from 'src/app/shared/components/non-prd-env-notice/non-prd-env-notice.component';
// animations
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
// i18n
import { TranslateModule, TranslateLoader } from '@ngx-translate/core';
import { TranslateService } from '@ngx-translate/core';
import { TranslateHttpLoader } from '@ngx-translate/http-loader';
import { NZ_I18N, zh_CN, zh_TW, en_US, es_ES } from 'ng-zorro-antd/i18n';
import zh from '@angular/common/locales/zh';
import zhTw from '@angular/common/locales/zh-Hant';
import en from '@angular/common/locales/en';
import es from '@angular/common/locales/es';
// NG-ZORRO---NgZorroAntdModule废弃,需要一个个模块的引入,故统一在shareModule引入Zorro需要依赖module
import { NgZorroAntdModule } from 'src/app/ng-zorro-antd.module';
import { ShareModule } from 'src/app/shared/share-module.module';
import { IconsProviderModule } from './icons-provider.module';
import { NzLayoutModule } from 'ng-zorro-antd/layout';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NgxEchartsModule } from 'ngx-echarts';
import * as echarts from 'echarts';
import { MatomoModule } from 'ngx-matomo-client';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { LoginModule } from './pages/login/login.module';

import { ConfigLoaderService } from './shared/service/config-loader-service';
import { CodeHttpInterceptor } from './core/interceptors/code-http-interceptor';
import { MsalDynamicService } from './shared/service/msal-service';

const isIE = window.navigator.userAgent.indexOf('MSIE ') > -1 || window.navigator.userAgent.indexOf('Trident/') > -1;

// 註冊多語系資料
registerLocaleData(zh);
registerLocaleData(zhTw);
registerLocaleData(en);
registerLocaleData(es);
/**
 * 用於初始化全域設定
 */
/**
 * 用於載入 i18n 語言檔
 */
export function HttpLoaderFactory(http: HttpClient) {
  return new TranslateHttpLoader(http, './assets/i18n/', '.json');
}

@NgModule({
  declarations: [
    AppComponent,
  ],
  imports: [
    // AngularMultiSelectModule,
    BrowserModule,
    BrowserAnimationsModule,
    AppRoutingModule,
    FormsModule,
    // LayoutModule,
    ReactiveFormsModule,
    HttpClientModule,
    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient]
      }
    }),
    NgxEchartsModule.forRoot({
      echarts
    }),
    NgZorroAntdModule,
    ShareModule,
    IconsProviderModule,
    NzLayoutModule,
    NzMenuModule,
    MatomoModule.forRoot({
      mode: 'deferred',
    }),
    LoginModule,
    NonPrdEnvNoticeComponent
  ],
  providers: [
    {
      provide: APP_INITIALIZER,
      useFactory: (configLoader: ConfigLoaderService, msalDynamic: MsalDynamicService) => () =>
        configLoader.loadConfig().toPromise().then(() => msalDynamic.initMsalInstance()),
      deps: [ConfigLoaderService, MsalDynamicService],
      multi: true
    },
    {
      provide: HTTP_INTERCEPTORS,
      useClass: CodeHttpInterceptor,
      multi: true,
    },
    { provide: NZ_I18N, useValue: zh_CN }, // 默认中文，动态切换在 app.component.ts 里实现
    DecimalPipe,
    { provide: CryptoService },
  ],
  bootstrap: [AppComponent]  // MsalRedirectComponent
})
export class AppModule { }
