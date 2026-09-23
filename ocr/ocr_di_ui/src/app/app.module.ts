import { APP_INITIALIZER, LOCALE_ID, NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { ConfigService } from './shared/service/config.service';
import { AuthInterceptorService } from './shared/service/auth-interceptor.service';
import { MainPageModule } from './pages/main-page/main-page.module';
import { HTTP_INTERCEPTORS, HttpClient, provideHttpClient, withInterceptorsFromDi } from '@angular/common/http';
import { JwtHelperService, JWT_OPTIONS } from '@auth0/angular-jwt';
import { FormsModule } from '@angular/forms';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { LazyLoadImageModule } from 'ng-lazyload-image';
import { TranslateModule, TranslateLoader } from '@ngx-translate/core';
import { TranslateHttpLoader } from '@ngx-translate/http-loader';
import { DatePipe, registerLocaleData } from '@angular/common';
import zh from '@angular/common/locales/zh';
import { NZ_I18N, en_US, zh_TW } from 'ng-zorro-antd/i18n';

registerLocaleData(zh);

// 导入config中静态资源
export function configureProvider(loader: ConfigService): () => Promise<void> {
  return async () => {
    await loader.loadConfigure([
      { path: 'assets/config/config.json', type: 'config' }
      // { path: 'assets/config/config_dev.json', type: 'config' }
    ]);
  };
}
@NgModule({
  declarations: [
    AppComponent
  ],
  bootstrap: [AppComponent],
  imports: [
    BrowserModule,
    AppRoutingModule,
    FormsModule,
    BrowserAnimationsModule,
    MainPageModule,
    LazyLoadImageModule,
    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: (http: HttpClient) => {
          return new TranslateHttpLoader(http, '../assets/i18n/', '.json?nocache=' + new Date().getTime());
        },
        deps: [HttpClient],
      },
    })],
    providers: [
      { provide: HTTP_INTERCEPTORS, useClass: AuthInterceptorService, multi: true },
      { provide: JWT_OPTIONS, useValue: JWT_OPTIONS },
      JwtHelperService,
      {
        provide: NZ_I18N,
        useFactory: (localId: string) => {
          switch (localId) {
            case 'en':
              return en_US;
            /** 与 angular.json i18n/locales 配置一致 **/
            case 'zh':
              return zh_TW;
            default:
              return zh_TW;
          }
        },
        deps: [LOCALE_ID],
      },
      {
        provide: APP_INITIALIZER,
        useFactory: configureProvider,
        deps: [ConfigService],
        multi: true
      },
      DatePipe,
      provideHttpClient(withInterceptorsFromDi())
    ]
})
export class AppModule { }

